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
        Assert.Equal(12, payload[4]);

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

    [Fact]
    public async Task PersistedWorkspaceCanBeReopenedAndExportedAsThePinnedAuthoredSceneManifest()
    {
        var root = Path.Combine(Path.GetTempPath(), "StoryBuilder", Guid.NewGuid().ToString("N"));
        var repository = new LocalStoryWorkspaceRepository(root);
        const ulong bundleId = 0x4845524D4954UL;
        var workspace = new StoryWorkspace
        {
            Id = Guid.Parse("42000000-0000-4000-8000-000000000001"),
            Name = "Hermit's First Lap"
        };
        var session = new StoryBuilderSession();
        session.RestoreFrom(workspace);
        var scene = new SceneRecord
        {
            Id = Guid.Parse("42000000-0000-4000-8000-000000000002"),
            RevisionId = Guid.Parse("42000000-0000-4000-8000-000000000003"),
            RevisionNumber = 1,
            Title = "Hermit's First Lap",
            Location = "Model Railway Table, Experimental Workshop",
            Purpose = "Author a 20–30 second, evidence-led making-of sequence that introduces the railway, shows only session-supported detail and movement, records one honest production note, and closes with the Experimental Workshop end card.",
            CaptureMode = SceneCaptureMode.BeatByBeat,
            Status = SceneStatus.InProgress
        };
        var authoredBeats = new[]
        {
            new
            {
                Kind = SceneBeatKind.Transition,
                Actor = "Hermit",
                Action = "The title resolves over the Model Railway table: one small railway, one first lap, and a creator's view of how it is being made.",
                Dialogue = "A little railway. A first lap. Let's see what we've actually built.",
                Intent = "The title and premise are authored intent; imagery must come from an approved Experience capture or labelled illustrative artwork.",
                Caption = "The title resolves over the Model Railway table: one small railway, one first lap, and a creator's view of how it is being made.",
                Accessibility = "A title card gives way to a miniature HO railway table.",
                Duration = 3000
            },
            new
            {
                Kind = SceneBeatKind.Action,
                Actor = "Narrator",
                Action = "Frame the complete visible HO layout and its track path, holding long enough to understand the small world.",
                Dialogue = "First, the whole table: the route, the scenery, and the little world the train has to travel through.",
                Intent = "The exact layout revision and captured frame must be supplied by the Experience session.",
                Caption = "The complete visible HO layout and track path are shown.",
                Accessibility = "A wide view shows the complete visible HO layout and track path.",
                Duration = 4000
            },
            new
            {
                Kind = SceneBeatKind.Action,
                Actor = "Narrator",
                Action = "Move from the table to the locomotive and the cars currently attached; show specifications only when supplied by pinned catalogue and Experience evidence.",
                Dialogue = "Then the locomotive and its consist. We show the train that's here—not a catalogue guess.",
                Intent = "Vehicle identity and consist membership require exact owner evidence.",
                Caption = "The locomotive and currently attached cars are shown.",
                Accessibility = "A close view identifies the locomotive and the cars actually present.",
                Duration = 4000
            },
            new
            {
                Kind = SceneBeatKind.Action,
                Actor = "Narrator",
                Action = "Show movement only when the referenced Experience session contains a movement observation; otherwise hold on a still frame with an explicit movement-not-captured slate.",
                Dialogue = "And if the session captured it, the first movement. Otherwise, we leave the moment honestly unclaimed.",
                Intent = "A requested movement is not proof of movement; never animate a fabricated lap.",
                Caption = "Movement is shown only when supported by the referenced Experience session; otherwise it is explicitly marked not captured.",
                Accessibility = "A source-session-backed movement capture or a still frame with a not-captured note is shown.",
                Duration = 5000
            },
            new
            {
                Kind = SceneBeatKind.Narration,
                Actor = "Hermit",
                Action = "Distinguish the deterministic browser kinematic preview from the separate tested longitudinal Physics stepper and its 120-step trace.",
                Dialogue = "A small workshop note: the browser preview and the Physics trace are not connected yet. That's the next piece of track to lay.",
                Intent = "This is a verified production limitation, not an invented blooper.",
                Caption = "The browser preview and the separate Physics observation trace are not connected yet.",
                Accessibility = "A readable production note distinguishes the browser preview from the separate Physics observation trace.",
                Duration = 4000
            },
            new
            {
                Kind = SceneBeatKind.Transition,
                Actor = "Hermit",
                Action = "Fade to the Experimental Workshop end card and identify the making-of as a private creator draft awaiting review.",
                Dialogue = "That's our first lap. Back to the Workshop—there's more to build.",
                Intent = "The sequence remains an authored beat plan until a Workshop-owned producer renders media and CreatorNetwork completes review.",
                Caption = "The Experimental Workshop end card closes the sequence as a private draft pending review.",
                Accessibility = "The Experimental Workshop end card closes the sequence; publication status is private draft pending creator review.",
                Duration = 5000
            }
        };

        for (var index = 0; index < authoredBeats.Length; index++)
        {
            var beat = authoredBeats[index];
            scene = scene.AddBeat(new SceneBeat
            {
                Id = Guid.Parse($"40000000-0000-4000-8000-{index + 1:D12}"),
                Sequence = index + 1,
                Kind = beat.Kind,
                ActorLabel = beat.Actor,
                Action = beat.Action,
                Dialogue = beat.Dialogue,
                Intent = beat.Intent,
                IntendedDurationMilliseconds = beat.Duration,
                Attribution = "StoryBuilder authored proposal",
                Status = CanonStatus.Proposed,
                TextAlternatives =
                [
                    new SceneBeatTextAlternative
                    {
                        Id = Guid.Parse($"41000000-0000-4000-8000-{index * 2 + 1:D12}"),
                        Kind = SceneBeatTextKind.Caption,
                        LanguageTag = "en-US",
                        Text = beat.Caption,
                        Attribution = "StoryBuilder authored proposal"
                    },
                    new SceneBeatTextAlternative
                    {
                        Id = Guid.Parse($"41000000-0000-4000-8000-{index * 2 + 2:D12}"),
                        Kind = SceneBeatTextKind.AccessibilityDescription,
                        LanguageTag = "en-US",
                        Text = beat.Accessibility,
                        Attribution = "StoryBuilder authored proposal"
                    }
                ]
            });
        }
        scene = scene with { Status = SceneStatus.ReadyForReview };
        workspace.AddScene(scene);

        try
        {
            await repository.SaveAsync(bundleId, session);

            var restored = await repository.LoadAsync(bundleId);

            Assert.NotNull(restored);
            Assert.Equal(session.Workspace.Id, restored!.Workspace.Id);
            var restoredScene = Assert.Single(restored.Workspace.Scenes);
            Assert.Equal(scene.Id, restoredScene.Id);
            Assert.Equal(scene.RevisionId, restoredScene.RevisionId);
            Assert.Equal(scene.RevisionNumber, restoredScene.RevisionNumber);

            var manifest = AuthoredSceneBeatManifestExporter.Export(restored.Workspace, scene.Id);
            var json = AuthoredSceneBeatManifestExporter.ExportJson(restored.Workspace, scene.Id);
            Assert.Equal(json, AuthoredSceneBeatManifestExporter.ExportJson(restored.Workspace, scene.Id));
            Assert.Equal(AuthoredSceneBeatManifest.CurrentSchema, manifest.Schema);
            Assert.Equal(Guid.Parse("42000000-0000-4000-8000-000000000001"), manifest.WorkspaceId);
            Assert.Equal(Guid.Parse("42000000-0000-4000-8000-000000000002"), manifest.SceneId);
            Assert.Equal(Guid.Parse("42000000-0000-4000-8000-000000000003"), manifest.SceneRevisionId);
            Assert.Equal(scene.Id, manifest.SceneId);
            Assert.Equal(scene.RevisionId, manifest.SceneRevisionId);
            Assert.Equal(SceneStatus.ReadyForReview, manifest.Status);
            Assert.Equal(6, manifest.Beats.Count);
            Assert.Equal(new[] { 1, 2, 3, 4, 5, 6 }, manifest.Beats.Select(beat => beat.Sequence));
            Assert.Equal(new int?[] { 3000, 4000, 4000, 5000, 4000, 5000 },
                manifest.Beats.Select(beat => beat.IntendedDurationMilliseconds));
            Assert.Equal(25000, manifest.Beats.Sum(beat => beat.IntendedDurationMilliseconds ?? 0));
            Assert.All(manifest.Beats, beat =>
            {
                Assert.Equal(CanonStatus.Proposed, beat.Status);
                Assert.Equal(2, beat.TextAlternatives.Count);
            });
            Assert.Contains("movement observation", manifest.Beats[3].Action, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("not connected yet", manifest.Beats[4].Dialogue, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("private creator draft", manifest.Beats[5].Action, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, recursive: true);
        }
    }

}
