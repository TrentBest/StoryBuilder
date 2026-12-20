using StoryBuilder.Core.Models;

namespace StoryBuilder.Core.Services;

/// <summary>Validates nested Experience identity, parentage, revision metadata, and local references.</summary>
public static class ExperienceContainerGraphValidator
{
    public static IReadOnlyList<ExperienceContainerGraphIssue> Validate(IEnumerable<ExperienceContainerRecord> experiences)
    {
        ArgumentNullException.ThrowIfNull(experiences);
        var records = experiences.ToArray();
        var issues = new List<ExperienceContainerGraphIssue>();
        var byId = records.GroupBy(item => item.Id).ToDictionary(group => group.Key, group => group.ToArray());
        var unique = byId.Where(pair => pair.Value.Length == 1).ToDictionary(pair => pair.Key, pair => pair.Value[0]);

        foreach (var duplicate in byId.Where(pair => pair.Value.Length > 1))
            issues.Add(new(duplicate.Key, "identity", $"Experience identity '{duplicate.Key}' occurs more than once."));
        foreach (var item in records)
        {
            if (item.Id == Guid.Empty)
                issues.Add(new(item.Id, "identity", "Experience identity must not be empty."));
            if (item.RevisionId == Guid.Empty || item.RevisionNumber < 1)
                issues.Add(new(item.Id, "revision", "Experience revision identity must be non-empty and its number positive."));
            if (item.RevisionNumber == 1 && item.SupersedesRevisionId is not null)
                issues.Add(new(item.Id, "revision lineage", "An initial Experience revision cannot supersede an earlier revision."));
            if (item.RevisionNumber > 1 && (item.SupersedesRevisionId is null || item.SupersedesRevisionId == item.RevisionId))
                issues.Add(new(item.Id, "revision lineage", "A later Experience revision must identify a distinct superseded revision."));
            if (item.Sequence < 1)
                issues.Add(new(item.Id, "sequence", "Experience sibling sequence must be positive."));
            if (string.IsNullOrWhiteSpace(item.Name) || string.IsNullOrWhiteSpace(item.Attribution))
                issues.Add(new(item.Id, "authorship", "Experience name and attribution are required."));
            if (item.ParentExperienceId is Guid parentId)
            {
                if (parentId == item.Id)
                    issues.Add(new(item.Id, "parent", "An Experience cannot be its own parent."));
                else if (!unique.ContainsKey(parentId))
                    issues.Add(new(item.Id, "parent", $"Parent Experience '{parentId}' is missing or ambiguous."));
            }

            foreach (var reference in item.ContentReferences)
            {
                if (reference.Id == Guid.Empty || reference.TargetId == Guid.Empty ||
                    !Enum.IsDefined(reference.Kind) || reference.Sequence < 1 ||
                    string.IsNullOrWhiteSpace(reference.Attribution))
                    issues.Add(new(item.Id, "content reference", $"Content reference '{reference.Id}' has incomplete identity, type, order, or attribution."));
            }
            foreach (var duplicateReference in item.ContentReferences.GroupBy(reference => reference.Id).Where(group => group.Count() > 1))
                issues.Add(new(item.Id, "content reference identity", $"Content reference identity '{duplicateReference.Key}' occurs more than once."));
        }

        foreach (var siblingGroup in records.GroupBy(item => item.ParentExperienceId))
        foreach (var duplicateSequence in siblingGroup.GroupBy(item => item.Sequence).Where(group => group.Count() > 1))
        foreach (var item in duplicateSequence)
            issues.Add(new(item.Id, "sequence", $"Sibling sequence '{duplicateSequence.Key}' is duplicated under parent '{siblingGroup.Key}'."));

        foreach (var duplicateRevision in records.GroupBy(item => item.RevisionId).Where(group => group.Count() > 1))
        foreach (var item in duplicateRevision)
            issues.Add(new(item.Id, "revision identity", $"Revision identity '{duplicateRevision.Key}' occurs more than once."));

        var state = new Dictionary<Guid, int>();
        bool Visit(Guid id)
        {
            if (state.TryGetValue(id, out var current))
                return current == 1;
            state[id] = 1;
            var parent = unique[id].ParentExperienceId;
            if (parent is Guid parentId && unique.ContainsKey(parentId) && Visit(parentId))
                return true;
            state[id] = 2;
            return false;
        }

        foreach (var item in unique.Values)
            if (Visit(item.Id))
                issues.Add(new(item.Id, "parent cycle", "Experience parentage must be acyclic."));

        return issues
            .OrderBy(issue => issue.ExperienceId)
            .ThenBy(issue => issue.Relationship, StringComparer.Ordinal)
            .ThenBy(issue => issue.Message, StringComparer.Ordinal)
            .ToArray();
    }
}
