namespace StoryBuilder.Core.Models;

/// <summary>
/// A consumer-neutral declaration that projects one canonical Experience revision into a
/// requested medium and host. It carries references, never copies story canon or runtime state.
/// </summary>
public sealed record ExperienceProjection
{
    public Guid WorkspaceId { get; init; }
    public Guid ExperienceId { get; init; }
    public Guid ExperienceRevisionId { get; init; }
    public string Medium { get; init; } = string.Empty;
    public string Host { get; init; } = string.Empty;
    public string OutputProfile { get; init; } = string.Empty;
    public List<ExperienceProjectionContentReference> Content { get; init; } = [];
    public List<ExperienceProjectionChildReference> Children { get; init; } = [];
}

/// <summary>A projection-local ordered pointer to a record owned by its canonical domain.</summary>
public sealed record ExperienceProjectionContentReference
{
    public Guid ReferenceId { get; init; }
    public ExperienceContentReferenceKind Kind { get; init; }
    public Guid TargetId { get; init; }
    public Guid? TargetRevisionId { get; init; }
    public int Sequence { get; init; }
    public string Attribution { get; init; } = string.Empty;
}

/// <summary>A child Experience link; the child retains its own identity, revision, and ownership.</summary>
public sealed record ExperienceProjectionChildReference
{
    public Guid ExperienceId { get; init; }
    public Guid RevisionId { get; init; }
    public int Sequence { get; init; }
    public string Attribution { get; init; } = string.Empty;
}
