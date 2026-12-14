using System.Text.RegularExpressions;
using StoryBuilder.Core.Models;

namespace StoryBuilder.Core.Services;

/// <summary>
/// In-memory domain-wide vocabulary index. It preserves surface wording and attribution,
/// and treats synonyms as an explicit, editable author-maintained mapping.
/// </summary>
public sealed class VocabularyIndex
{
    private readonly List<WordOccurrence> _occurrences = [];
    private readonly Dictionary<string, VocabularyConcept> _concepts = new(StringComparer.OrdinalIgnoreCase);
    private readonly object _gate = new();
    private static readonly Regex WordPattern = new(@"[\p{L}\p{M}\p{N}'’\-]+", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    /// <summary>Returns one copy of each explicit synonym concept, suitable for durable storage.</summary>
    public IReadOnlyList<VocabularyConcept> ExportConcepts()
    {
        lock (_gate)
        {
            return _concepts.Values
                .GroupBy(concept => Normalize(concept.CanonicalTerm), StringComparer.OrdinalIgnoreCase)
                .Select(group => group.First() with { Synonyms = group.First().Synonyms.ToList() })
                .OrderBy(concept => concept.CanonicalTerm, StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }
    }

    /// <summary>Clears indexed occurrences and synonym mappings before restoring a workspace.</summary>
    public void Clear()
    {
        lock (_gate)
        {
            _occurrences.Clear();
            _concepts.Clear();
        }
    }

    /// <summary>Restores explicit synonym mappings and reconciles any occurrences already indexed.</summary>
    public void ImportConcepts(IEnumerable<VocabularyConcept> concepts)
    {
        ArgumentNullException.ThrowIfNull(concepts);

        // Materialize and validate the complete import before changing the index. This keeps
        // a malformed later concept (or synonym) from leaving an earlier partial restore.
        var importedConcepts = concepts.ToArray();
        foreach (var concept in importedConcepts)
        {
            if (string.IsNullOrWhiteSpace(concept.CanonicalTerm))
                throw new ArgumentException("A persisted vocabulary concept must have a canonical term.", nameof(concepts));
            ValidateCategory(concept.Category, nameof(concepts));
            if (concept.Synonyms is null)
                throw new ArgumentException("A persisted vocabulary concept must provide a synonym collection.", nameof(concepts));

            foreach (var synonym in concept.Synonyms)
                ValidateTerm(synonym, nameof(concepts));
        }

        lock (_gate)
        {
            foreach (var concept in importedConcepts)
            {
                foreach (var synonym in concept.Synonyms)
                    AddSynonym(concept.CanonicalTerm, synonym, concept.Category);
            }
        }
    }

    public IReadOnlyList<WordOccurrence> Occurrences
    {
        get { lock (_gate) return _occurrences.ToArray(); }
    }

    public VocabularyConcept AddSynonym(string canonicalTerm, string synonym, VocabularyCategory category = VocabularyCategory.Adjective)
    {
        ValidateTerm(canonicalTerm, nameof(canonicalTerm));
        ValidateTerm(synonym, nameof(synonym));
        ValidateCategory(category, nameof(category));
        lock (_gate)
        {
            var requestedCanonical = Normalize(canonicalTerm);
            var concept = _concepts.TryGetValue(requestedCanonical, out var existing)
                ? existing
                : new VocabularyConcept { CanonicalTerm = canonicalTerm.Trim(), Category = category };
            var canonical = Normalize(concept.CanonicalTerm);
            var alias = Normalize(synonym);

            var synonyms = concept.Synonyms
                .Where(s => !string.Equals(Normalize(s), alias, StringComparison.OrdinalIgnoreCase))
                .Append(synonym.Trim())
                .Where(s => !string.Equals(Normalize(s), canonical, StringComparison.OrdinalIgnoreCase))
                .ToList();

            concept = concept with { Synonyms = synonyms, Category = category };
            _concepts[canonical] = concept;
            foreach (var knownSynonym in synonyms)
                _concepts[Normalize(knownSynonym)] = concept;

            // Reconcile older occurrences too: authors can add or revise synonyms at any time.
            var knownTerms = synonyms.Select(Normalize).Append(canonical).ToHashSet(StringComparer.OrdinalIgnoreCase);
            for (var i = 0; i < _occurrences.Count; i++)
            {
                if (knownTerms.Contains(Normalize(_occurrences[i].SurfaceForm)) ||
                    knownTerms.Contains(Normalize(_occurrences[i].CanonicalTerm)))
                {
                    _occurrences[i] = _occurrences[i] with { CanonicalTerm = concept.CanonicalTerm };
                }
            }

            return concept;
        }
    }

    public WordOccurrence Record(
        string surfaceForm,
        VocabularyCategory category,
        Guid targetId,
        string targetLabel,
        string field,
        string? context = null,
        string attribution = "Author",
        string? sourceId = null,
        CanonStatus status = CanonStatus.Draft,
        int startIndex = 0,
        int length = 0)
    {
        ValidateTerm(surfaceForm, nameof(surfaceForm));
        ValidateCategory(category, nameof(category));
        if (!Enum.IsDefined(status))
            throw new ArgumentOutOfRangeException(nameof(status), status, "Vocabulary occurrence canon status must be defined.");
        var normalized = Normalize(surfaceForm);
        lock (_gate)
        {
            var canonical = _concepts.TryGetValue(normalized, out var concept)
                ? concept.CanonicalTerm
                : surfaceForm.Trim();
            var occurrence = new WordOccurrence
            {
                SurfaceForm = surfaceForm.Trim(),
                CanonicalTerm = canonical,
                Category = category,
                TargetId = targetId,
                TargetLabel = targetLabel?.Trim() ?? string.Empty,
                Field = field?.Trim() ?? string.Empty,
                StartIndex = Math.Max(0, startIndex),
                Length = length > 0 ? length : surfaceForm.Trim().Length,
                Context = context,
                Attribution = string.IsNullOrWhiteSpace(attribution) ? "Author" : attribution.Trim(),
                SourceId = sourceId,
                Status = status
            };
            _occurrences.Add(occurrence);
            return occurrence;
        }
    }

    /// <summary>Records each whitespace-delimited word in text while retaining the original token and source context.</summary>
    public IReadOnlyList<WordOccurrence> RecordText(
        string? text,
        VocabularyCategory category,
        Guid targetId,
        string targetLabel,
        string field,
        string? context = null,
        string attribution = "Author",
        string? sourceId = null,
        CanonStatus status = CanonStatus.Draft)
    {
        if (string.IsNullOrWhiteSpace(text))
            return Array.Empty<WordOccurrence>();

        var occurrences = new List<WordOccurrence>();
        foreach (Match match in WordPattern.Matches(text))
        {
            occurrences.Add(Record(match.Value, category, targetId, targetLabel, field, context ?? text,
                attribution, sourceId, status, match.Index, match.Length));
        }

        return occurrences;
    }

    /// <summary>Removes indexed occurrences for one target before that record is re-indexed after editing.</summary>
    public int RemoveTarget(Guid targetId)
    {
        lock (_gate)
            return _occurrences.RemoveAll(o => o.TargetId == targetId);
    }

    public IReadOnlyList<VocabularyUsage> Search(string query)
    {
        ValidateTerm(query, nameof(query));
        var normalized = Normalize(query);
        lock (_gate)
        {
            var canonical = _concepts.TryGetValue(normalized, out var concept)
                ? concept.CanonicalTerm
                : query.Trim();

            var matches = _occurrences
                .Where(o => string.Equals(Normalize(o.CanonicalTerm), Normalize(canonical), StringComparison.OrdinalIgnoreCase)
                    || string.Equals(Normalize(o.SurfaceForm), normalized, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (matches.Count == 0)
                return Array.Empty<VocabularyUsage>();

            return
            [
                new VocabularyUsage
                {
                    CanonicalTerm = canonical,
                    OccurrenceCount = matches.Count,
                    DistinctTargetCount = matches.Select(o => o.TargetId).Distinct().Count(),
                    Occurrences = matches
                }
            ];
        }
    }

    public IReadOnlyList<VocabularyUsage> GetMostUsed(int take = 20)
    {
        if (take < 1)
            throw new ArgumentOutOfRangeException(nameof(take), "Take must be at least one.");

        lock (_gate)
        {
            return _occurrences
                .GroupBy(o => Normalize(o.CanonicalTerm), StringComparer.OrdinalIgnoreCase)
                .Select(group => new VocabularyUsage
                {
                    CanonicalTerm = group.First().CanonicalTerm,
                    OccurrenceCount = group.Count(),
                    DistinctTargetCount = group.Select(o => o.TargetId).Distinct().Count(),
                    Occurrences = group.ToArray()
                })
                .OrderByDescending(u => u.OccurrenceCount)
                .ThenBy(u => u.CanonicalTerm, StringComparer.OrdinalIgnoreCase)
                .Take(take)
                .ToArray();
        }
    }

    private static string Normalize(string value) => string.Join(' ', value.Trim().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private static void ValidateCategory(VocabularyCategory category, string parameterName)
    {
        if (!Enum.IsDefined(category))
            throw new ArgumentOutOfRangeException(parameterName, category, "Vocabulary category must be defined.");
    }

    private static void ValidateTerm(string? value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("A non-empty term is required.", parameterName);
    }
}
