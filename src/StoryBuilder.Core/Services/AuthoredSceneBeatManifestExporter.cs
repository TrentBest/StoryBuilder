using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using StoryBuilder.Core.Models;

namespace StoryBuilder.Core.Services;

/// <summary>Exports a validated, deterministic snapshot of one current authored scene revision.</summary>
public static class AuthoredSceneBeatManifestExporter
{
    private static readonly JsonSerializerOptions JsonOptions = CreateJsonOptions();

    public static AuthoredSceneBeatManifest Export(StoryWorkspace workspace, Guid sceneId)
    {
        ArgumentNullException.ThrowIfNull(workspace);
        var issues = StoryWorkspaceValidator.Validate(workspace);
        if (issues.Count > 0)
            throw new InvalidDataException(
                $"The workspace has {issues.Count} integrity issue(s); an authored scene manifest cannot be exported.");

        var scene = workspace.Scenes.FirstOrDefault(item => item.Id == sceneId)
            ?? throw new KeyNotFoundException($"Scene '{sceneId}' does not exist in this workspace.");

        return new AuthoredSceneBeatManifest
        {
            WorkspaceId = workspace.Id,
            SceneId = scene.Id,
            SceneRevisionId = scene.RevisionId,
            SceneRevisionNumber = scene.RevisionNumber,
            SupersedesRevisionId = scene.SupersedesRevisionId,
            Title = scene.Title,
            Location = scene.Location,
            PlaceId = scene.PlaceId,
            Purpose = scene.Purpose,
            CaptureMode = scene.CaptureMode,
            Status = scene.Status,
            Beats = scene.Beats
                .OrderBy(item => item.Sequence)
                .Select(beat => new AuthoredSceneBeatManifestBeat
                {
                    Id = beat.Id,
                    Sequence = beat.Sequence,
                    Kind = beat.Kind,
                    ActorId = beat.ActorId,
                    ActorLabel = beat.ActorLabel,
                    Action = beat.Action,
                    Reaction = beat.Reaction,
                    Dialogue = beat.Dialogue,
                    PoseOrPosition = beat.PoseOrPosition,
                    EmotionalTone = beat.EmotionalTone,
                    CaptureNote = beat.CaptureNote,
                    Intent = beat.Intent,
                    IntendedDurationMilliseconds = beat.IntendedDurationMilliseconds,
                    Attribution = beat.Attribution,
                    Status = beat.Status,
                    EventIds = [.. beat.EventIds],
                    TextAlternatives = beat.TextAlternatives.Select(item => new AuthoredSceneBeatManifestTextAlternative
                    {
                        Id = item.Id,
                        Kind = item.Kind,
                        LanguageTag = item.LanguageTag,
                        Text = item.Text,
                        Attribution = item.Attribution,
                        SourceIds = [.. item.SourceIds]
                    }).ToList(),
                    MediaReferences = beat.MediaReferences.Select(reference =>
                    {
                        var asset = workspace.VisualAssets.Single(item => item.Id == reference.VisualAssetId);
                        var revision = asset.Revisions.Single(item => item.Id == reference.VisualAssetRevisionId);
                        return new AuthoredSceneBeatManifestMediaReference
                        {
                            Id = reference.Id,
                            VisualAssetId = asset.Id,
                            VisualAssetRevisionId = revision.Id,
                            Role = reference.Role,
                            UsageNote = reference.UsageNote,
                            AssetLocation = revision.AssetLocation,
                            MediaType = revision.MediaType,
                            ContentSha256 = revision.ContentSha256,
                            AssetSourceIds = [.. asset.SourceIds],
                            RightsStatus = revision.RightsStatus,
                            RightsHolder = revision.RightsHolder,
                            AttributionText = revision.AttributionText,
                            RightsStatement = revision.RightsStatement,
                            LicenseIdentifier = revision.LicenseIdentifier,
                            LicenseUri = revision.LicenseUri,
                            RightsEvidenceSourceId = revision.RightsEvidenceSourceId
                        };
                    }).ToList()
                }).ToList()
        };
    }

    public static string ExportJson(StoryWorkspace workspace, Guid sceneId) =>
        JsonSerializer.Serialize(Export(workspace, sceneId), JsonOptions);

    private static JsonSerializerOptions CreateJsonOptions()
    {
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            WriteIndented = true
        };
        options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
        return options;
    }
}
