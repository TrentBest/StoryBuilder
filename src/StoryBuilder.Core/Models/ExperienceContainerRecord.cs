namespace StoryBuilder.Core.Models;

/// <summary>
/// A medium-neutral container for authored or composed experiences. This record describes
/// identity and composition; it does not prescribe runtime activation or presentation.
/// </summary>
public sealed record ExperienceContainerRecord
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; init; } = "Untitled Experience";
    public string Purpose { get; init; } = string.Empty;
    public Guid? ParentExperienceId { get; init; }
    public int Sequence { get; init; } = 1;
    public Guid RevisionId { get; init; } = Guid.NewGuid();
    public int RevisionNumber { get; init; } = 1;
    public Guid? SupersedesRevisionId { get; init; }
    public string Attribution { get; init; } = "Author";
    public List<ExperienceContentReference> ContentReferences { get; init; } = [];
}

/// <summary>A typed reference to content owned by its source domain; content is never copied into the container.</summary>
public sealed record ExperienceContentReference
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public ExperienceContentReferenceKind Kind { get; init; }
    public Guid TargetId { get; init; }
    /// <summary>Optional exact revision pin supplied by the owning domain.</summary>
    public Guid? TargetRevisionId { get; init; }
    public int Sequence { get; init; } = 1;
    public string Attribution { get; init; } = "Author";
}

public enum ExperienceContentReferenceKind
{
    Story,
    Scene,
    Campaign,
    PublicationEdition
}

/// <summary>A non-mutating graph validation finding.</summary>
public sealed record ExperienceContainerGraphIssue(Guid ExperienceId, string Relationship, string Message);
