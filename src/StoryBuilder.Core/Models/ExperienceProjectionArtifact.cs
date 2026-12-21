namespace StoryBuilder.Core.Models;

/// <summary>
/// Versioned, host-neutral transport envelope for an Experience projection.
/// It contains canonical references, not copied story content or runtime state.
/// </summary>
public sealed record ExperienceProjectionArtifact
{
    public const string CurrentSchema = "storybuilder.experience-projection.v1";

    public string Schema { get; init; } = CurrentSchema;
    public ExperienceProjection Projection { get; init; } = new();
}
