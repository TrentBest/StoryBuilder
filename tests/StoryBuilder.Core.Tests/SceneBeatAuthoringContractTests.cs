using System.Text.Json;
using StoryBuilder.Core.Models;
using StoryBuilder.Core.Services;
using StoryBuilder.Persistence;
using TheSingularityWorkshop.FSM_Serialization;
using Xunit;

namespace StoryBuilder.Core.Tests;

public sealed class SceneBeatAuthoringContractTests
{
    [Fact]
    public void UpdatingSceneAdvancesRevisionAndRecordsTheSupersededIdentity()
    {
        var session = new StoryBuilderSession("Scene revision");
        var original = session.CreateScene("Arrival", "Observatory");
        var updated = session.UpdateScene(original with { Purpose = "Reveal the world beyond the glass." });

        Assert.NotEqual(original.RevisionId, updated.RevisionId);
        Assert.Equal(2, updated.RevisionNumber);
        Assert.Equal(original.RevisionId, updated.SupersedesRevisionId);
        Assert.Equal(updated, Assert.Single(session.Workspace.Scenes));
    }

    [Fact]
    public void ManifestIsDeterministicAndWorkspaceRoundTripsAuthoredBeatAndRightsMetadata()
    {
        var workspace = new StoryWorkspace { Name = "Observer's Edge" };
        var rightsSource = new SourceRecord
        {
            Title = "Asset permission record",
            SourceType = "Permission evidence",
            LocationOrUri = "https://example.org/permission-record",
            Perspective = "Asset owner",
            ReliabilityNote = "Author supplied evidence reference."
        };
        workspace.AddSource(rightsSource);

        var assetRevision = new VisualAssetRevision
        {
            AssetLocation = "assets/observatory-opening.png",
            MediaType = "image/png",
            ContentSha256 = new string('a', 64),
            RightsStatus = MediaRightsStatus.DocumentedPermission,
            RightsHolder = "Workshop Art Studio",
            AttributionText = "Workshop Art Studio",
            RightsStatement = "Permission recorded for this authored scene use.",
            RightsEvidenceSourceId = rightsSource.Id
        };
        var asset = new VisualAssetRecord
        {
            Title = "Observatory opening still",
            Kind = VisualAssetKind.EnvironmentDesign,
            SourceIds = [rightsSource.Id],
            Revisions = [assetRevision]
        };
        workspace.AddVisualAsset(asset);

        var beat = new SceneBeat
        {
            Sequence = 1,
            Kind = SceneBeatKind.Action,
            Action = "The observation chamber opens onto the planetary horizon.",
            Intent = "Establish scale before the visitor changes observer distance.",
            IntendedDurationMilliseconds = 2800,
            Attribution = "Author",
            Status = CanonStatus.Accepted,
            TextAlternatives =
            [
                new SceneBeatTextAlternative
                {
                    Kind = SceneBeatTextKind.Caption,
                    LanguageTag = "en-US",
                    Text = "The world opens beyond the glass.",
                    Attribution = "Author",
                    SourceIds = [rightsSource.Id]
                },
                new SceneBeatTextAlternative
                {
                    Kind = SceneBeatTextKind.Transcript,
                    LanguageTag = "en-US",
                    Text = "A quiet voice introduces the observer's question.",
                    Attribution = "Narrator"
                }
            ],
            MediaReferences =
            [
                new SceneBeatMediaReference
                {
                    VisualAssetId = asset.Id,
                    VisualAssetRevisionId = assetRevision.Id,
                    Role = "Opening environment",
                    UsageNote = "Use only this exact approved source revision."
                }
            ]
        };
        var scene = new SceneRecord
        {
            Title = "The Observer's Edge — Arrival",
            Location = "Orbital observatory",
            Purpose = "Introduce observer-relative representation.",
            CaptureMode = SceneCaptureMode.BeatByBeat,
            Status = SceneStatus.ReadyForReview,
            Beats = [beat]
        };
        workspace.AddScene(scene);

        var manifest = AuthoredSceneBeatManifestExporter.Export(workspace, scene.Id);
        var json = AuthoredSceneBeatManifestExporter.ExportJson(workspace, scene.Id);
        Assert.Equal(json, AuthoredSceneBeatManifestExporter.ExportJson(workspace, scene.Id));
        Assert.Equal(AuthoredSceneBeatManifest.CurrentSchema, manifest.Schema);
        Assert.Equal(scene.RevisionId, manifest.SceneRevisionId);
        var exportedBeat = Assert.Single(manifest.Beats);
        Assert.Equal(beat.Intent, exportedBeat.Intent);
        Assert.Equal<int?>(2800, exportedBeat.IntendedDurationMilliseconds);
        Assert.Equal(2, exportedBeat.TextAlternatives.Count);
        var exportedMedia = Assert.Single(exportedBeat.MediaReferences);
        Assert.Equal(assetRevision.Id, exportedMedia.VisualAssetRevisionId);
        Assert.Equal(asset.SourceIds, exportedMedia.AssetSourceIds);
        Assert.Equal(MediaRightsStatus.DocumentedPermission, exportedMedia.RightsStatus);
        Assert.Equal(rightsSource.Id, exportedMedia.RightsEvidenceSourceId);
        using (var jsonDocument = JsonDocument.Parse(json))
        {
            Assert.Equal(AuthoredSceneBeatManifest.CurrentSchema,
                jsonDocument.RootElement.GetProperty("schema").GetString());
            Assert.Equal(scene.RevisionId.ToString(),
                jsonDocument.RootElement.GetProperty("sceneRevisionId").GetString());
        }

        using var output = new MemoryBinaryStream();
        new StoryWorkspaceBinaryDocument(workspace).Pack(output);
        var payload = output.ToArray();
        Assert.Equal(10, payload[4]);

        using var input = new MemoryBinaryStream(payload);
        var restored = new StoryWorkspaceBinaryDocument();
        restored.Unpack(input);
        var restoredScene = Assert.Single(restored.Workspace.Scenes);
        var restoredBeat = Assert.Single(restoredScene.Beats);
        var restoredAssetRevision = Assert.Single(Assert.Single(restored.Workspace.VisualAssets).Revisions);
        Assert.Equal(scene.RevisionId, restoredScene.RevisionId);
        Assert.Equal(scene.RevisionNumber, restoredScene.RevisionNumber);
        Assert.Equal(beat.Intent, restoredBeat.Intent);
        Assert.Equal(beat.IntendedDurationMilliseconds, restoredBeat.IntendedDurationMilliseconds);
        Assert.Equal(beat.TextAlternatives[0].Id, restoredBeat.TextAlternatives[0].Id);
        Assert.Equal(beat.TextAlternatives[0].SourceIds, restoredBeat.TextAlternatives[0].SourceIds);
        Assert.Equal(beat.MediaReferences, restoredBeat.MediaReferences);
        Assert.Equal(MediaRightsStatus.DocumentedPermission, restoredAssetRevision.RightsStatus);
        Assert.Equal(rightsSource.Id, restoredAssetRevision.RightsEvidenceSourceId);
    }

    [Fact]
    public void ValidatorRejectsForeignMediaRevisionAndUnsupportedRightsClaims()
    {
        var workspace = new StoryWorkspace();
        var owningAsset = new VisualAssetRecord
        {
            Title = "Owning asset",
            Revisions = [new VisualAssetRevision { AssetLocation = "assets/owner.png" }]
        };
        var foreignAsset = new VisualAssetRecord
        {
            Title = "Foreign asset",
            Revisions = [new VisualAssetRevision { AssetLocation = "assets/foreign.png" }]
        };
        var unsupportedRightsAsset = new VisualAssetRecord
        {
            Title = "Undocumented permission",
            Revisions =
            [
                new VisualAssetRevision
                {
                    AssetLocation = "assets/unresolved.png",
                    RightsStatus = MediaRightsStatus.DocumentedPermission
                }
            ]
        };
        workspace.AddVisualAsset(owningAsset);
        workspace.AddVisualAsset(foreignAsset);
        workspace.AddVisualAsset(unsupportedRightsAsset);
        workspace.AddScene(new SceneRecord
        {
            Title = "Broken media reference",
            Beats =
            [
                new SceneBeat
                {
                    Sequence = 1,
                    MediaReferences =
                    [
                        new SceneBeatMediaReference
                        {
                            VisualAssetId = owningAsset.Id,
                            VisualAssetRevisionId = foreignAsset.Revisions[0].Id
                        }
                    ]
                }
            ]
        });

        var issues = StoryWorkspaceValidator.Validate(workspace);
        Assert.Contains(issues, item => item.Message.Contains("does not belong to visual asset", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(issues, item => item.Message.Contains("without a rights statement", StringComparison.OrdinalIgnoreCase));
    }
}
