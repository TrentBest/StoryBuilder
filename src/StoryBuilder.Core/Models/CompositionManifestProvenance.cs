namespace StoryBuilder.Core.Models;

/// <summary>
/// Durable provenance connecting an imported composition manifest to the exact manuscript
/// sections created from its source identities. The manifest remains authoritative.
/// </summary>
public sealed record CompositionManifestProvenance
{
    public int SchemaVersion { get; init; } = 1;
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid ManuscriptId { get; init; }
    public string SourcePath { get; init; } = string.Empty;
    public string SourceBlobSha { get; init; } = string.Empty;
    public Dictionary<string, Guid> SourceSectionIds { get; init; } = new(StringComparer.Ordinal);
}
