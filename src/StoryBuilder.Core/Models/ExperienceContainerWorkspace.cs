namespace StoryBuilder.Core.Models;

public sealed partial class StoryWorkspace
{
    private readonly List<ExperienceContainerRecord> _experienceContainers = [];

    /// <summary>
    /// Medium-neutral Experience composition records. The format-12 binary document persists
    /// this collection while formats 4-11 restore an empty collection for compatibility.
    /// </summary>
    public IReadOnlyList<ExperienceContainerRecord> ExperienceContainers => _experienceContainers.AsReadOnly();

    public void AddExperienceContainer(ExperienceContainerRecord experience)
    {
        ArgumentNullException.ThrowIfNull(experience);
        if (_experienceContainers.Any(item => item.Id == experience.Id))
            throw new InvalidOperationException($"Experience container '{experience.Id}' already exists.");
        _experienceContainers.Add(experience);
    }

    public void ReplaceExperienceContainer(ExperienceContainerRecord experience)
    {
        ArgumentNullException.ThrowIfNull(experience);
        var index = _experienceContainers.FindIndex(item => item.Id == experience.Id);
        if (index < 0)
            throw new KeyNotFoundException($"Experience container '{experience.Id}' does not exist.");
        _experienceContainers[index] = experience;
    }

    /// <summary>
    /// Validates both the Experience hierarchy and references to records owned by this workspace.
    /// Story references currently target StoryPremise records; publication references may target
    /// either a published book edition or an in-world publication edition.
    /// </summary>
    public IReadOnlyList<ExperienceContainerGraphIssue> ValidateExperienceContainers()
    {
        var issues = Services.ExperienceContainerGraphValidator.Validate(_experienceContainers).ToList();
        foreach (var experience in _experienceContainers)
        foreach (var reference in experience.ContentReferences)
        {
            var exists = reference.Kind switch
            {
                ExperienceContentReferenceKind.Story => _premises.Any(item => item.Id == reference.TargetId),
                ExperienceContentReferenceKind.Scene => _scenes.Any(item => item.Id == reference.TargetId),
                ExperienceContentReferenceKind.Campaign => _campaigns.Any(item => item.Id == reference.TargetId),
                ExperienceContentReferenceKind.PublicationEdition =>
                    _publishedEditions.Any(item => item.Id == reference.TargetId) ||
                    _inWorldPublicationEditions.Any(item => item.Id == reference.TargetId),
                _ => false
            };
            if (!exists)
                issues.Add(new(experience.Id, "content target",
                    $"Experience content reference '{reference.Id}' targets missing {reference.Kind} record '{reference.TargetId}'."));
            else if (reference.Kind == ExperienceContentReferenceKind.Scene &&
                     reference.TargetRevisionId is Guid revisionId &&
                     !_scenes.Any(item => item.Id == reference.TargetId && item.RevisionId == revisionId))
                issues.Add(new(experience.Id, "content revision",
                    $"Experience content reference '{reference.Id}' pins missing scene revision '{revisionId}' on scene '{reference.TargetId}'."));
        }

        return issues
            .OrderBy(issue => issue.ExperienceId)
            .ThenBy(issue => issue.Relationship, StringComparer.Ordinal)
            .ThenBy(issue => issue.Message, StringComparer.Ordinal)
            .ToArray();
    }
}
