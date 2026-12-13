namespace StoryBuilder.Core.Models;

public sealed record AuthoredSceneBeatManifest
{
    public const string CurrentSchema = "storybuilder.authored-scene-beat.v1";
    public string Schema { get; init; } = CurrentSchema;
    public Guid WorkspaceId { get; init; }
    public Guid SceneId { get; init; }
    public Guid SceneRevisionId { get; init; }
    public int SceneRevisionNumber { get; init; }
    public Guid? SupersedesRevisionId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? Location { get; init; }
    public Guid? PlaceId { get; init; }
    public string? Purpose { get; init; }
    public SceneCaptureMode CaptureMode { get; init; }
    public SceneStatus Status { get; init; }
    public List<AuthoredSceneBeatManifestBeat> Beats { get; init; } = [];
}

public sealed record AuthoredSceneBeatManifestBeat
{
    public Guid Id { get; init; }
    public int Sequence { get; init; }
    public SceneBeatKind Kind { get; init; }
    public Guid? ActorId { get; init; }
    public string? ActorLabel { get; init; }
    public string? Action { get; init; }
    public string? Reaction { get; init; }
    public string? Dialogue { get; init; }
    public string? PoseOrPosition { get; init; }
    public string? EmotionalTone { get; init; }
    public string? CaptureNote { get; init; }
    public string? Intent { get; init; }
    public int? IntendedDurationMilliseconds { get; init; }
    public string Attribution { get; init; } = string.Empty;
    public CanonStatus Status { get; init; }
    public List<Guid> EventIds { get; init; } = [];
    public List<AuthoredSceneBeatManifestTextAlternative> TextAlternatives { get; init; } = [];
    public List<AuthoredSceneBeatManifestMediaReference> MediaReferences { get; init; } = [];
}

public sealed record AuthoredSceneBeatManifestTextAlternative
{
    public Guid Id { get; init; }
    public SceneBeatTextKind Kind { get; init; }
    public string LanguageTag { get; init; } = string.Empty;
    public string Text { get; init; } = string.Empty;
    public string Attribution { get; init; } = string.Empty;
    public List<Guid> SourceIds { get; init; } = [];
}

public sealed record AuthoredSceneBeatManifestMediaReference
{
    public Guid Id { get; init; }
    public Guid VisualAssetId { get; init; }
    public Guid VisualAssetRevisionId { get; init; }
    public string Role { get; init; } = string.Empty;
    public string? UsageNote { get; init; }
    public string AssetLocation { get; init; } = string.Empty;
    public string MediaType { get; init; } = string.Empty;
    public string? ContentSha256 { get; init; }
    public List<Guid> AssetSourceIds { get; init; } = [];
    public MediaRightsStatus RightsStatus { get; init; }
    public string? RightsHolder { get; init; }
    public string? AttributionText { get; init; }
    public string? RightsStatement { get; init; }
    public string? LicenseIdentifier { get; init; }
    public string? LicenseUri { get; init; }
    public Guid? RightsEvidenceSourceId { get; init; }
}
