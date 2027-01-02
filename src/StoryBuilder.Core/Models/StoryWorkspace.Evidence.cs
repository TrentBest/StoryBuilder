namespace StoryBuilder.Core.Models;

/// <summary>
/// Evidence-board collections owned by the workspace. Source artifacts, captured revisions,
/// locators, assertions, redaction annotations, and review events remain distinct record types.
/// </summary>
public sealed partial class StoryWorkspace
{
    private readonly List<SourceArtifactRecord> _sourceArtifacts = [];
    private readonly List<SourceArtifactRevision> _sourceArtifactRevisions = [];
    private readonly List<SourceLocator> _sourceLocators = [];
    private readonly List<SourceRedactionAnnotation> _sourceRedactions = [];
    private readonly List<SourceAssertion> _sourceAssertions = [];
    private readonly List<EvidenceReviewEntry> _evidenceReviewEntries = [];
    private readonly List<InvestigativeClaim> _investigativeClaims = [];
    private readonly List<InvestigativeEntity> _investigativeEntities = [];
    private readonly List<InvestigativeEntityAlias> _investigativeEntityAliases = [];

    public IReadOnlyList<SourceArtifactRecord> SourceArtifacts => _sourceArtifacts.AsReadOnly();
    public IReadOnlyList<SourceArtifactRevision> SourceArtifactRevisions => _sourceArtifactRevisions.AsReadOnly();
    public IReadOnlyList<SourceLocator> SourceLocators => _sourceLocators.AsReadOnly();
    public IReadOnlyList<SourceRedactionAnnotation> SourceRedactions => _sourceRedactions.AsReadOnly();
    public IReadOnlyList<SourceAssertion> SourceAssertions => _sourceAssertions.AsReadOnly();
    public IReadOnlyList<EvidenceReviewEntry> EvidenceReviewEntries => _evidenceReviewEntries.AsReadOnly();
    public IReadOnlyList<InvestigativeClaim> InvestigativeClaims => _investigativeClaims.AsReadOnly();
    public IReadOnlyList<InvestigativeEntity> InvestigativeEntities => _investigativeEntities.AsReadOnly();
    public IReadOnlyList<InvestigativeEntityAlias> InvestigativeEntityAliases => _investigativeEntityAliases.AsReadOnly();

    public void AddSourceArtifact(SourceArtifactRecord artifact)
    {
        ArgumentNullException.ThrowIfNull(artifact);
        EnsureUnique(_sourceArtifacts.Select(item => item.Id), artifact.Id, nameof(artifact));
        if (!Enum.IsDefined(artifact.IntakeKind) || !Enum.IsDefined(artifact.ReviewState))
            throw new ArgumentOutOfRangeException(nameof(artifact), "Evidence intake and review states must be defined.");
        _sourceArtifacts.Add(artifact);
    }

    public void AddSourceArtifactRevision(SourceArtifactRevision revision)
    {
        ArgumentNullException.ThrowIfNull(revision);
        EnsureUnique(_sourceArtifactRevisions.Select(item => item.Id), revision.Id, nameof(revision));
        if (!_sourceArtifacts.Any(item => item.Id == revision.ArtifactId))
            throw new KeyNotFoundException($"Source artifact '{revision.ArtifactId}' must exist before a revision can be added.");
        if (revision.RevisionNumber < 1 || revision.ByteLength < 0 || string.IsNullOrWhiteSpace(revision.Sha256))
            throw new ArgumentException("A source revision requires a positive revision number, non-negative byte length, and digest.", nameof(revision));
        if (_sourceArtifactRevisions.Any(item => item.ArtifactId == revision.ArtifactId && item.RevisionNumber == revision.RevisionNumber))
            throw new InvalidOperationException("Source artifact revision numbers must be unique within an artifact.");
        _sourceArtifactRevisions.Add(revision);
    }

    public void AddSourceLocator(SourceLocator locator)
    {
        ArgumentNullException.ThrowIfNull(locator);
        EnsureUnique(_sourceLocators.Select(item => item.Id), locator.Id, nameof(locator));
        if (!_sourceArtifactRevisions.Any(item => item.Id == locator.ArtifactRevisionId))
            throw new KeyNotFoundException($"Source artifact revision '{locator.ArtifactRevisionId}' must exist before a locator can be added.");
        if (!Enum.IsDefined(locator.Kind)) throw new ArgumentOutOfRangeException(nameof(locator));
        if (locator.PageNumber is < 1 || locator.StartLine is < 1 || locator.EndLine is < 1 ||
            (locator.StartLine is not null && locator.EndLine is not null && locator.EndLine < locator.StartLine) ||
            locator.StartMilliseconds is < 0 || locator.EndMilliseconds is < 0 ||
            (locator.StartMilliseconds is not null && locator.EndMilliseconds is not null && locator.EndMilliseconds < locator.StartMilliseconds) ||
            locator.StartByte is < 0 || locator.EndByteExclusive is < 0 ||
            (locator.StartByte is not null && locator.EndByteExclusive is not null && locator.EndByteExclusive < locator.StartByte))
            throw new ArgumentException("Source locator ranges must be non-negative, positive where one-based, and ordered.", nameof(locator));
        _sourceLocators.Add(locator);
    }

    public void AddSourceRedaction(SourceRedactionAnnotation annotation)
    {
        ArgumentNullException.ThrowIfNull(annotation);
        EnsureUnique(_sourceRedactions.Select(item => item.Id), annotation.Id, nameof(annotation));
        if (!_sourceLocators.Any(item => item.Id == annotation.SourceLocatorId))
            throw new KeyNotFoundException($"Source locator '{annotation.SourceLocatorId}' must exist before a redaction annotation can be added.");
        if (annotation.VisibleStartOffset < 0 || annotation.VisibleLength < 0 || string.IsNullOrWhiteSpace(annotation.VisibleMarker))
            throw new ArgumentException("A redaction annotation requires a non-negative visible span and visible marker.", nameof(annotation));
        _sourceRedactions.Add(annotation);
    }

    public void AddSourceAssertion(SourceAssertion assertion)
    {
        ArgumentNullException.ThrowIfNull(assertion);
        EnsureUnique(_sourceAssertions.Select(item => item.Id), assertion.Id, nameof(assertion));
        if (!_sourceArtifactRevisions.Any(item => item.Id == assertion.ArtifactRevisionId))
            throw new KeyNotFoundException($"Source artifact revision '{assertion.ArtifactRevisionId}' must exist before an assertion can be added.");
        if (!_sourceLocators.Any(item => item.Id == assertion.SourceLocatorId && item.ArtifactRevisionId == assertion.ArtifactRevisionId))
            throw new KeyNotFoundException("A source assertion must reference a locator belonging to its exact artifact revision.");
        if (!Enum.IsDefined(assertion.Kind) || !Enum.IsDefined(assertion.ReviewState))
            throw new ArgumentOutOfRangeException(nameof(assertion), "Assertion kind and review state must be defined.");
        _sourceAssertions.Add(assertion);
    }

    public void AppendEvidenceReviewEntry(EvidenceReviewEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        EnsureUnique(_evidenceReviewEntries.Select(item => item.Id), entry.Id, nameof(entry));
        if (!Enum.IsDefined(entry.Decision) || string.IsNullOrWhiteSpace(entry.SubjectRecordType) ||
            string.IsNullOrWhiteSpace(entry.Reviewer) || string.IsNullOrWhiteSpace(entry.Rationale) || entry.ReviewedAtUtc == default)
            throw new ArgumentException("An evidence review entry requires a defined decision, subject type, reviewer, rationale, and timestamp.", nameof(entry));
        if (entry.SupersedesReviewEntryId is Guid priorId && !_evidenceReviewEntries.Any(item => item.Id == priorId &&
            item.SubjectRecordId == entry.SubjectRecordId && item.SubjectRecordType == entry.SubjectRecordType))
            throw new KeyNotFoundException("A superseded review entry must already exist for the same subject.");
        _evidenceReviewEntries.Add(entry);
    }

    /// <summary>Adds a real-world investigative entity without resolving it against any other entity.</summary>
    public void AddInvestigativeEntity(InvestigativeEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        EnsureUnique(_investigativeEntities.Select(item => item.Id), entity.Id, nameof(entity));
        if (!Enum.IsDefined(entity.Kind) || string.IsNullOrWhiteSpace(entity.DisplayName) || entity.CreatedAtUtc == default)
            throw new ArgumentException("An investigative entity requires a defined kind, display name, and timestamp.", nameof(entity));
        _investigativeEntities.Add(entity);
    }

    /// <summary>Adds an attributed alias; matching text never merges or resolves entity identities.</summary>
    public void AddInvestigativeEntityAlias(InvestigativeEntityAlias alias)
    {
        ArgumentNullException.ThrowIfNull(alias);
        EnsureUnique(_investigativeEntityAliases.Select(item => item.Id), alias.Id, nameof(alias));
        if (!_investigativeEntities.Any(item => item.Id == alias.EntityId))
            throw new KeyNotFoundException($"Investigative entity '{alias.EntityId}' must exist before an alias can be added.");
        if (!_sourceAssertions.Any(item => item.Id == alias.SourceAssertionId))
            throw new KeyNotFoundException($"Source assertion '{alias.SourceAssertionId}' must exist before an alias can be added.");
        if (string.IsNullOrWhiteSpace(alias.Value) || !Enum.IsDefined(alias.ReviewState) || alias.RecordedAtUtc == default)
            throw new ArgumentException("An investigative alias requires a value, defined review state, and timestamp.", nameof(alias));
        _investigativeEntityAliases.Add(alias);
    }

    /// <summary>Adds an investigative proposition linked only to source assertions, never raw artifacts.</summary>
    public void AddInvestigativeClaim(InvestigativeClaim claim)
    {
        ArgumentNullException.ThrowIfNull(claim);
        EnsureUnique(_investigativeClaims.Select(item => item.Id), claim.Id, nameof(claim));
        if (string.IsNullOrWhiteSpace(claim.Statement) || !Enum.IsDefined(claim.State) || claim.CreatedAtUtc == default)
            throw new ArgumentException("An investigative claim requires a statement, defined state, and timestamp.", nameof(claim));
        if (claim.SupportingAssertionIds is null || claim.ContradictingAssertionIds is null)
            throw new ArgumentException("Investigative claim assertion links must be supplied.", nameof(claim));
        if (claim.SupportingAssertionIds.Intersect(claim.ContradictingAssertionIds).Any())
            throw new ArgumentException("An assertion cannot be both supporting and contradicting the same claim.", nameof(claim));
        if (claim.SupportingAssertionIds.Count != claim.SupportingAssertionIds.Distinct().Count() ||
            claim.ContradictingAssertionIds.Count != claim.ContradictingAssertionIds.Distinct().Count())
            throw new ArgumentException("Investigative claim assertion links must be unique within each role.", nameof(claim));
        foreach (var id in claim.SupportingAssertionIds.Concat(claim.ContradictingAssertionIds))
            if (!_sourceAssertions.Any(item => item.Id == id))
                throw new KeyNotFoundException($"Source assertion '{id}' must exist before an investigative claim can reference it.");
        _investigativeClaims.Add(claim with
        {
            SupportingAssertionIds = claim.SupportingAssertionIds.ToList(),
            ContradictingAssertionIds = claim.ContradictingAssertionIds.ToList()
        });
    }
}
