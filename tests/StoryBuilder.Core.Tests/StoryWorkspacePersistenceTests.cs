using StoryBuilder.Core.Models;
using StoryBuilder.Core.Services;
using StoryBuilder.Persistence;
using TheSingularityWorkshop.FSM_Serialization;
using Xunit;

namespace StoryBuilder.Core.Tests;

public sealed class StoryWorkspacePersistenceTests
{
    [Fact]
    public void LegacyImportPreservesOriginalJsonAcrossBinarySaveAndRestore()
    {
        const string legacyJson = """
        {
          "schemaVersion": 1,
          "projectId": "8b3b46e8-1d37-4a92-a2ce-2d08b37d4bb1",
          "title": "Offset Test",
          "premise": "A promise is broken.",
          "manuscript": "Line one.\r\nLine two.",
          "createdUtc": "2024-01-02T03:04:05-08:00",
          "updatedUtc": "2024-02-03T04:05:06+05:30",
          "passages": [
            { "id": "8b3b46e8-1d37-4a92-a2ce-2d08b37d4bb2", "text": "Line two." }
          ],
          "timeline": [
            {
              "id": "8b3b46e8-1d37-4a92-a2ce-2d08b37d4bb3",
              "title": "The promise",
              "description": "It is broken.",
              "occurredAt": "2025-06-07T08:09:10+05:30",
              "passageId": "8b3b46e8-1d37-4a92-a2ce-2d08b37d4bb2",
              "observerId": "witness-17"
            }
          ]
        }
        """;

        var workspace = LegacyStoryProjectImporter.Import(legacyJson);

        Assert.Equal(Guid.Parse("8b3b46e8-1d37-4a92-a2ce-2d08b37d4bb1"), workspace.Id);
        Assert.Equal(legacyJson, workspace.LegacyProjectSourceJson);
        Assert.Equal("A promise is broken.", Assert.Single(workspace.Premises).Vision);
        Assert.Equal("Line one.\r\nLine two.", Assert.Single(Assert.Single(workspace.Manuscripts).Sections).Body);
        var importedEvent = Assert.Single(workspace.Events);
        Assert.Equal(Guid.Parse("8b3b46e8-1d37-4a92-a2ce-2d08b37d4bb3"), importedEvent.Id);
        Assert.NotNull(importedEvent.InWorldDateOrPeriod);
        Assert.NotNull(importedEvent.InWorldDateOrPeriod);
        Assert.StartsWith("2025-06-07T08:09:10", importedEvent.InWorldDateOrPeriod);
        Assert.EndsWith("+05:30", importedEvent.InWorldDateOrPeriod);
        Assert.Contains("Line two.", importedEvent.Summary);

        var document = new StoryWorkspaceBinaryDocument(workspace);
        using var output = new MemoryBinaryStream();
        document.Pack(output);
        using var input = new MemoryBinaryStream(output.ToArray());
        var restored = new StoryWorkspaceBinaryDocument();
        restored.Unpack(input);

        Assert.Equal(legacyJson, restored.Workspace.LegacyProjectSourceJson);
        Assert.Equal(importedEvent.Id, Assert.Single(restored.Workspace.Events).Id);
    }

    [Fact]
    public void BinaryDocumentRoundTripsWorkspaceRecordsAndSynonymMappings()
    {
        var session = new StoryBuilderSession("Persistence campaign");
        var premise = session.CreatePremise(
            "A starship cartographer returns to a vanished Earth.",
            title: "The Lost Cartographer",
            scale: "Connected series",
            genre: "Science fiction",
            primaryTarget: "Novel");
        var character = session.CreateCharacter("Mara", "Investigator") with { NarrativeRole = CharacterNarrativeRole.Hero };
        character = character.WithDescription("A brave explorer.")
            .AddTrait(new CharacterTrait { Term = "methodical", Attribution = "Author" });
        session.UpdateCharacter(character);
        session.AddSynonym("courageous", "brave");

        var place = session.CreatePlace("North Gate", "The old stone entrance.", "Gate");
        var scene = session.CreateScene("North Gate", "Old wall", SceneCaptureMode.Claymation)
            .AddBeat(new SceneBeat
            {
                Kind = SceneBeatKind.Pose,
                ActorId = character.Id,
                ActorLabel = character.Name,
                PoseOrPosition = "left hand on the latch",
                Attribution = "Participant",
                Status = CanonStatus.Proposed
            });
        session.UpdateScene(scene);
        scene = session.AssignSceneToPlace(scene.Id, place.Id);

        var source = session.AddSource(new SourceRecord
        {
            Title = "Recorder transcript",
            SourceType = "Artifact",
            Perspective = "Recovered from the north gate"
        });
        session.AddHistoricalClaim(new HistoricalClaim
        {
            Statement = "The gate was sealed.",
            InWorldDateOrPeriod = "Late Expansion Age",
            SourceIds = [source.Id],
            Status = CanonStatus.Accepted
        });

        var campaign = session.AddCampaign(new CampaignRecord { Name = "Lost Cartographers" });
        var campaignSession = session.CreateCampaignSession(campaign.Id, "First expedition");
        campaignSession = session.TransitionCampaignSession(campaignSession.Id, CampaignSessionStatus.Prepared);
        campaignSession = session.TransitionCampaignSession(campaignSession.Id, CampaignSessionStatus.InProgress);
        campaignSession = session.TransitionCampaignSession(campaignSession.Id, CampaignSessionStatus.Completed);
        campaignSession = session.UpdateCampaignSession(campaignSession with
        {
            Summary = "The party reached the north gate.",
            GameMasterNotes = "The keeper recognized the old seal."
        });
        var sourcebook = session.AttachSourcebook(new SourcebookAttachment
        {
            CampaignId = campaign.Id,
            SourcebookId = "fsm-dungeon.fantasy.elves",
            Title = "Elves: Peoples of the Long Memory",
            Edition = "0.1.0",
            ContentSha256 = new string('A', 64),
            SourceUri = "https://github.com/TrentBest/FSM_Dungeon/blob/development/docs/books/elves.md",
            EntryIds = ["people.aelvarin", "story.archive-beneath-the-roots"]
        });
        var adventure = session.CreateAdventure(campaign.Id, "The Broken Gate", "A route into the buried archive.");
        var quest = session.CreateQuest(campaign.Id, adventure.Id, "Find the keeper", "Locate the witness before the gate opens.");
        var objective = session.CreateQuestObjective(quest.Id, "Trace the signal", "Follow the signal to its source.");
        session.AddParticipantAction(new ParticipantAction
        {
            CampaignId = campaign.Id,
            CharacterId = character.Id,
            Description = "We open the gate.",
            Attribution = "Player",
            Status = CanonStatus.Proposed
        });

        var originalTimeline = new TimelineDefinition { Name = "Original timeline", Description = "Shared history." };
        var branchTimeline = new TimelineDefinition
        {
            Name = "Changed history",
            Description = "A divergent branch.",
            ParentTimelineId = originalTimeline.Id
        };
        session.Workspace.AddTimeline(originalTimeline);
        session.Workspace.AddTimeline(branchTimeline);

        var planningPoint = session.CreatePlanningPoint(originalTimeline.Id, "Plot Twist", "Near the midpoint", "Reveal a hidden relationship later.");
        var timelineEvent = session.CreateTimelineEvent(originalTimeline.Id, "The reveal", "A hidden relationship is exposed.", "Near the midpoint");
        var manuscript = session.CreateManuscript("The Lost Cartographer", "A book in progress", "T. Best");
        var chapter = session.AddManuscriptSection(manuscript.Id, ManuscriptSectionKind.Chapter, "The North Gate");
        session.UpdateManuscriptSection(manuscript.Id, chapter.Sections[0].Id, "The North Gate", "Mara placed her hand on the latch.");
        session.LinkSceneToManuscriptSection(manuscript.Id, chapter.Sections[0].Id, scene.Id);
        session.LinkEventToManuscriptSection(manuscript.Id, chapter.Sections[0].Id, timelineEvent.Id);
        session.LinkEventToSceneBeat(scene.Id, scene.Beats[0].Id, timelineEvent.Id);
        var observerKnowledge = session.AddObserverKnowledge(new ObserverKnowledgeRecord
        {
            ObserverId = character.Id,
            EventId = timelineEvent.Id,
            Kind = ObserverKnowledgeKind.Witnessed,
            AcquiredAtEventId = timelineEvent.Id,
            Status = CanonStatus.Accepted
        });

        var currentBeat = session.Workspace.Scenes.Single(item => item.Id == scene.Id).Beats.Single();
        var narrationRequest = new NarrationDraftRequest
        {
            SceneId = scene.Id,
            ManuscriptId = manuscript.Id,
            SectionId = chapter.Sections[0].Id,
            SourceBeats =
            [
                new NarrationSourceBeat(
                    currentBeat.Id,
                    currentBeat.Sequence,
                    currentBeat.Kind,
                    currentBeat.ActorId,
                    currentBeat.ActorLabel,
                    currentBeat.Action,
                    currentBeat.Reaction,
                    currentBeat.Dialogue,
                    currentBeat.PoseOrPosition,
                    currentBeat.EmotionalTone,
                    currentBeat.CaptureNote,
                    currentBeat.Attribution,
                    currentBeat.EventIds)
            ]
        };
        var narrationText = "Mara placed her hand on the latch.";
        var narrationProposal = new NarrationDraftProposal
        {
            RequestId = narrationRequest.RequestId,
            Text = narrationText,
            ProviderId = "persistence-test-provider",
            ModelId = "test-model",
            Segments =
            [
                new NarrationDraftSegment(0, narrationText.Length, [currentBeat.Id], [timelineEvent.Id])
            ],
            Claims = [new NarrationEventClaim(timelineEvent.Id, NarrationClaimMode.DirectFact)]
        };
        session.AcceptNarrationDraft(narrationRequest, narrationProposal, "T. Best");

        var document = StoryWorkspaceBinaryDocument.FromSession(session);
        using var output = new MemoryBinaryStream();
        document.Pack(output);
        var payload = output.ToArray();

        using var input = new MemoryBinaryStream(payload);
        var restoredDocument = new StoryWorkspaceBinaryDocument();
        restoredDocument.Unpack(input);
        var restoredSession = new StoryBuilderSession("temporary");
        restoredDocument.RestoreInto(restoredSession);

        Assert.Equal(session.Workspace.Id, restoredSession.Workspace.Id);
        Assert.Equal("Persistence campaign", restoredSession.Workspace.Name);
        var restoredSourcebook = Assert.Single(restoredSession.Workspace.SourcebookAttachments);
        Assert.Equal(sourcebook.Id, restoredSourcebook.Id);
        Assert.Equal(campaign.Id, restoredSourcebook.CampaignId);
        Assert.Equal(sourcebook.SourcebookId, restoredSourcebook.SourcebookId);
        Assert.Equal(sourcebook.ContentSha256, restoredSourcebook.ContentSha256);
        Assert.Equal(sourcebook.EntryIds, restoredSourcebook.EntryIds);
        Assert.Equal(place.Id, Assert.Single(restoredSession.Workspace.Places).Id);
        Assert.Equal(place.Id, Assert.Single(restoredSession.Workspace.Scenes).PlaceId);
        var restoredManuscript = Assert.Single(restoredSession.Workspace.Manuscripts);
        Assert.Equal(manuscript.Id, restoredManuscript.Id);
        Assert.Equal("The Lost Cartographer", restoredManuscript.Title);
        Assert.Equal("T. Best", restoredManuscript.Author);
        Assert.Equal("Mara placed her hand on the latch.", Assert.Single(restoredManuscript.Sections).Body);
        Assert.Contains(scene.Id, Assert.Single(restoredManuscript.Sections).SceneIds);
        Assert.Contains(timelineEvent.Id, Assert.Single(restoredManuscript.Sections).EventIds);
        var restoredNarration = Assert.Single(Assert.Single(restoredManuscript.Sections).NarrationAcceptances);
        Assert.Equal(narrationRequest.RequestId, restoredNarration.RequestId);
        Assert.Equal(narrationRequest.SceneId, restoredNarration.SceneId);
        Assert.Equal(narrationText, restoredNarration.AcceptedText);
        Assert.Equal("T. Best", restoredNarration.Author);
        Assert.Equal("persistence-test-provider", restoredNarration.ProviderId);
        Assert.Equal("test-model", restoredNarration.ModelId);
        var restoredNarrationSegment = Assert.Single(restoredNarration.Segments);
        Assert.Equal(currentBeat.Id, Assert.Single(restoredNarrationSegment.SourceBeatIds));
        Assert.Equal(timelineEvent.Id, Assert.Single(restoredNarrationSegment.EventIds));
        Assert.Equal(timelineEvent.Id, Assert.Single(restoredNarration.Claims).EventId);
        var restoredTimelineEvent = Assert.Single(restoredSession.Workspace.Events);
        Assert.Equal(timelineEvent.Id, restoredTimelineEvent.Id);
        Assert.Equal(originalTimeline.Id, restoredTimelineEvent.TimelineId);
        Assert.Equal(TimelinePlacementKind.Approximate, restoredTimelineEvent.PlacementKind);
        var restoredKnowledge = Assert.Single(restoredSession.Workspace.ObserverKnowledge);
        Assert.Equal(observerKnowledge.Id, restoredKnowledge.Id);
        Assert.Equal(character.Id, restoredKnowledge.ObserverId);
        Assert.Equal(timelineEvent.Id, restoredKnowledge.EventId);
        Assert.Equal(ObserverKnowledgeKind.Witnessed, restoredKnowledge.Kind);
        var restoredPoint = Assert.Single(restoredSession.Workspace.PlanningPoints);
        Assert.Equal(planningPoint.Id, restoredPoint.Id);
        Assert.Equal(originalTimeline.Id, restoredPoint.TimelineId);
        Assert.Equal("Plot Twist", restoredPoint.Label);
        Assert.Equal("Near the midpoint", restoredPoint.ApproximatePlacement);
        Assert.Equal(TimelinePlanningStatus.Placeholder, restoredPoint.Status);
        Assert.Equal(TimelinePlacementKind.Approximate, restoredPoint.PlacementKind);
        Assert.Equal(2, restoredSession.Workspace.Timelines.Count);
        Assert.Equal(originalTimeline.Id, restoredSession.Workspace.Timelines[0].Id);
        Assert.Equal(branchTimeline.Id, restoredSession.Workspace.Timelines[1].Id);
        Assert.Equal(originalTimeline.Id, restoredSession.Workspace.Timelines[1].ParentTimelineId);
        Assert.True(restoredSession.Workspace.Timelines[1].IsBranch);
        var restoredPremise = Assert.Single(restoredSession.Workspace.Premises);
        Assert.Equal(premise.Id, restoredPremise.Id);
        Assert.Equal("The Lost Cartographer", restoredPremise.Title);
        Assert.Equal("Connected series", restoredPremise.Scale);
        var restoredCharacter = Assert.Single(restoredSession.Workspace.Characters);
        Assert.Equal(character.Id, restoredCharacter.Id);
        Assert.Equal(CharacterNarrativeRole.Hero, restoredCharacter.NarrativeRole);
        Assert.Equal(scene.Id, Assert.Single(restoredSession.Workspace.Scenes).Id);
        Assert.Equal("left hand on the latch", Assert.Single(restoredSession.Workspace.Scenes[0].Beats).PoseOrPosition);
        Assert.Contains(timelineEvent.Id, Assert.Single(restoredSession.Workspace.Scenes[0].Beats).EventIds);
        Assert.Equal(source.Id, Assert.Single(restoredSession.Workspace.Sources).Id);
        Assert.Equal(campaign.Id, Assert.Single(restoredSession.Workspace.Campaigns).Id);
        var restoredCampaignSession = Assert.Single(restoredSession.Workspace.CampaignSessions);
        Assert.Equal(campaignSession.Id, restoredCampaignSession.Id);
        Assert.Equal(CampaignSessionStatus.Completed, restoredCampaignSession.Status);
        Assert.NotNull(restoredCampaignSession.StartedAtUtc);
        Assert.NotNull(restoredCampaignSession.EndedAtUtc);
        Assert.Equal("The party reached the north gate.", restoredCampaignSession.Summary);
        Assert.Equal("The keeper recognized the old seal.", restoredCampaignSession.GameMasterNotes);
        Assert.Equal(CanonStatus.Proposed, Assert.Single(restoredSession.Workspace.ParticipantActions).Status);
        var restoredAdventure = Assert.Single(restoredSession.Workspace.Adventures);
        Assert.Equal(adventure.Id, restoredAdventure.Id);
        Assert.Equal(campaign.Id, restoredAdventure.CampaignId);
        Assert.Equal("The Broken Gate", restoredAdventure.Title);
        var restoredQuest = Assert.Single(restoredSession.Workspace.Quests);
        Assert.Equal(quest.Id, restoredQuest.Id);
        Assert.Equal(adventure.Id, restoredQuest.AdventureId);
        var restoredObjective = Assert.Single(restoredSession.Workspace.QuestObjectives);
        Assert.Equal(objective.Id, restoredObjective.Id);
        Assert.Equal(quest.Id, restoredObjective.QuestId);
        Assert.Equal(campaign.Id, restoredObjective.CampaignId);
        Assert.Equal("courageous", Assert.Single(restoredSession.Vocabulary.Search("brave")).CanonicalTerm);
        Assert.Contains(restoredSession.Vocabulary.Search("brave"), usage => usage.OccurrenceCount >= 1);
    }

    [Fact]
    public void BinaryFormatSevenRoundTripsCompositionManifestProvenance()
    {
        var session = new StoryBuilderSession("Manifest provenance");
        var manuscript = session.CreateManuscript("Imported manuscript");
        var section = session.AddManuscriptSection(manuscript.Id, ManuscriptSectionKind.Scene, "Page 1");
        var sectionId = section.Sections[0].Id;
        var provenance = new CompositionManifestProvenance
        {
            ManuscriptId = manuscript.Id,
            SourcePath = "experiences/Lenny/SourceManuscript.md",
            SourceBlobSha = "0123456789012345678901234567890123456789",
            SourceSectionIds = new Dictionary<string, Guid>(StringComparer.Ordinal)
            {
                ["lenny-page-01"] = sectionId
            }
        };
        session.Workspace.AddCompositionManifestProvenance(provenance);

        using var output = new MemoryBinaryStream();
        StoryWorkspaceBinaryDocument.FromSession(session).Pack(output);
        using var input = new MemoryBinaryStream(output.ToArray());
        var restored = new StoryWorkspaceBinaryDocument();
        restored.Unpack(input);

        var actual = Assert.Single(restored.Workspace.CompositionManifestProvenance);
        Assert.Equal(provenance.Id, actual.Id);
        Assert.Equal(provenance.ManuscriptId, actual.ManuscriptId);
        Assert.Equal(provenance.SourcePath, actual.SourcePath);
        Assert.Equal(provenance.SourceBlobSha, actual.SourceBlobSha);
        Assert.Equal(sectionId, actual.SourceSectionIds["lenny-page-01"]);
    }

    [Fact]
    public void CompositionManifestProvenanceRejectsMappingsOutsideItsManuscript()
    {
        var session = new StoryBuilderSession("Invalid provenance");
        var manuscript = session.CreateManuscript("Manuscript");
        var otherManuscript = session.CreateManuscript("Other manuscript");
        var foreignSection = session.AddManuscriptSection(otherManuscript.Id, ManuscriptSectionKind.Scene, "Foreign page").Sections[0];

        var provenance = new CompositionManifestProvenance
        {
            ManuscriptId = manuscript.Id,
            SourcePath = "source.md",
            SourceBlobSha = "0123456789012345678901234567890123456789",
            SourceSectionIds = new Dictionary<string, Guid> { ["source-page"] = foreignSection.Id }
        };

        Assert.Throws<ArgumentException>(() => session.Workspace.AddCompositionManifestProvenance(provenance));
        Assert.Empty(session.Workspace.CompositionManifestProvenance);
    }

    [Fact]
    public void BinaryDocumentRejectsBrokenCrossRecordReferencesBeforeWriting()
    {
        var workspace = new StoryWorkspace { Name = "Broken workspace" };
        workspace.AddEvent(new StoryEvent
        {
            Title = "An event with a missing participant",
            ParticipantIds = [Guid.NewGuid()]
        });
        var document = new StoryWorkspaceBinaryDocument(workspace);
        using var output = new MemoryBinaryStream();

        var exception = Assert.Throws<InvalidDataException>(() => document.Pack(output));

        Assert.Contains("broken reference", exception.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(0, output.Length);
    }

    [Fact]
    public void BinaryDocumentRejectsLegacyDevelopmentWorkspaceSignature()
    {
        var session = new StoryBuilderSession("Current schema");
        using var output = new MemoryBinaryStream();
        StoryWorkspaceBinaryDocument.FromSession(session).Pack(output);
        var payload = output.ToArray();
        System.Text.Encoding.ASCII.GetBytes("SBWS").CopyTo(payload, 0);

        using var input = new MemoryBinaryStream(payload);
        var document = new StoryWorkspaceBinaryDocument();
        var exception = Assert.Throws<InvalidDataException>(() => document.Unpack(input));

        Assert.Contains("not a StoryBuilder workspace document", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void BinaryDocumentRejectsUnknownFormatVersion()
    {
        var session = new StoryBuilderSession("Version test");
        using var output = new MemoryBinaryStream();
        StoryWorkspaceBinaryDocument.FromSession(session).Pack(output);
        var payload = output.ToArray();
        payload[4] = 99;

        using var input = new MemoryBinaryStream(payload);
        var document = new StoryWorkspaceBinaryDocument();
        Assert.Throws<InvalidDataException>(() => document.Unpack(input));
    }

    [Fact]
    public void BinaryDocumentRejectsTruncatedPayload()
    {
        var session = new StoryBuilderSession("Truncation test");
        using var output = new MemoryBinaryStream();
        StoryWorkspaceBinaryDocument.FromSession(session).Pack(output);
        var payload = output.ToArray()[..^1];

        using var input = new MemoryBinaryStream(payload);
        var document = new StoryWorkspaceBinaryDocument();
        Assert.ThrowsAny<IOException>(() => document.Unpack(input));
    }

    [Fact]
    public void BinaryRestoreRejectsPlaceContainmentCyclesInsteadOfFailingOnInsertionOrder()
    {
        var workspace = new StoryWorkspace();
        var parent = new PlaceRecord { Name = "Parent", Kind = "Region" };
        var child = new PlaceRecord { Name = "Child", Kind = "City", ParentPlaceId = parent.Id };
        workspace.AddPlace(parent);
        workspace.AddPlace(child);
        workspace.ReplacePlace(parent with { ParentPlaceId = child.Id });

        var document = new StoryWorkspaceBinaryDocument(workspace);
        using var output = new MemoryBinaryStream();
        document.Pack(output);
        using var input = new MemoryBinaryStream(output.ToArray());
        var restored = new StoryWorkspaceBinaryDocument();

        var exception = Assert.Throws<InvalidDataException>(() => restored.Unpack(input));

        Assert.Contains("containment cycle", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void VisualAssetRevisionsRoundTripWithProvenanceAndApprovalEvidence()
    {
        var session = new StoryBuilderSession("Lenny visual composition");
        var character = session.CreateCharacter("Lenny", "Child");
        var source = new SourceRecord { Title = "Lenny source manuscript", SourceType = "Author manuscript" };
        session.Workspace.AddSource(source);
        var manuscript = session.CreateManuscript("Lenny");
        var section = session.AddManuscriptSection(manuscript.Id, ManuscriptSectionKind.Passage, "Page 1");

        var asset = session.CreateVisualAsset(
            "Lenny character turnaround",
            VisualAssetKind.CharacterDesign,
            characterId: character.Id,
            manuscriptSectionId: section.Sections[0].Id,
            sourceIds: [source.Id]);
        var firstRevision = session.AddVisualAssetRevision(asset.Id, new VisualAssetRevision
        {
            RevisionNumber = 1,
            AssetLocation = "experiences/Lenny/Visuals/lenny-turnaround-v1.png",
            CreationPrompt = "Provisional character design; do not infer unspecified traits as canon."
        });
        var secondRevision = session.AddVisualAssetRevision(asset.Id, new VisualAssetRevision
        {
            RevisionNumber = 2,
            AssetLocation = "experiences/Lenny/Visuals/lenny-turnaround-v2.png"
        });
        session.ReviewVisualAssetRevision(
            asset.Id,
            secondRevision.Id,
            VisualAssetReviewDecision.Approved,
            "Author",
            "Approved character design.",
            DateTimeOffset.Parse("2026-11-08T07:00:00Z"));
        var thirdRevision = session.AddVisualAssetRevision(asset.Id, new VisualAssetRevision
        {
            RevisionNumber = 3,
            AssetLocation = "experiences/Lenny/Visuals/lenny-turnaround-v3.png",
            CreationPrompt = "Refinement after the earlier approved revision."
        });

        Assert.Empty(StoryWorkspaceValidator.Validate(session.Workspace));
        using var output = new MemoryBinaryStream();
        StoryWorkspaceBinaryDocument.FromSession(session).Pack(output);
        using var input = new MemoryBinaryStream(output.ToArray());
        var restored = new StoryWorkspaceBinaryDocument();
        restored.Unpack(input);

        var restoredAsset = Assert.Single(restored.Workspace.VisualAssets);
        Assert.Equal(asset.Id, restoredAsset.Id);
        Assert.Equal(character.Id, restoredAsset.CharacterId);
        Assert.Equal(section.Sections[0].Id, restoredAsset.ManuscriptSectionId);
        Assert.Equal(source.Id, Assert.Single(restoredAsset.SourceIds));
        Assert.Equal(3, restoredAsset.Revisions.Count);
        Assert.Equal(thirdRevision.Id, restoredAsset.Revisions[2].Id);
        var review = Assert.Single(restored.Workspace.VisualAssetReviews);
        Assert.Equal(asset.Id, review.AssetId);
        Assert.Equal(secondRevision.Id, review.RevisionId);
        Assert.NotEqual(thirdRevision.Id, review.RevisionId);
        Assert.Equal(VisualAssetReviewDecision.Approved, review.Decision);
        Assert.Equal("Author", review.Reviewer);
        Assert.Equal(DateTimeOffset.Parse("2026-11-08T07:00:00Z"), review.ReviewedAtUtc);
    }


    [Fact]
    public void PageDiscoverySettingsRoundTripWithWorkspaceBinaryDocument()
    {
        var session = new StoryBuilderSession("Discovery persistence");
        var manuscript = session.CreateManuscript("A small discovery story");
        var section = session.AddManuscriptSection(manuscript.Id, ManuscriptSectionKind.Passage, "The beach");
        var asset = session.CreateVisualAsset(
            "Beach illustration", VisualAssetKind.PageIllustration,
            manuscriptSectionId: section.Sections[0].Id);
        var revision = new VisualAssetRevision
        {
            RevisionNumber = 1,
            AssetLocation = "visuals/beach.png",
            MediaType = "image/png"
        };
        session.AddVisualAssetRevision(asset.Id, revision);
        var composition = new PageComposition
        {
            ManuscriptSectionId = section.Sections[0].Id,
            VisualAssetId = asset.Id,
            VisualAssetRevisionId = revision.Id,
            Name = "Find the shell",
            DiscoveryRegion = new PageCompositionRegion
            {
                X = 0.62,
                Y = 0.38,
                Width = 0.16,
                Height = 0.12
            },
            DiscoveryPrompt = "Can you find the shell?",
            DiscoveryHintDelaySeconds = 27
        };
        session.Workspace.AddPageComposition(composition);

        using var output = new MemoryBinaryStream();
        StoryWorkspaceBinaryDocument.FromSession(session).Pack(output);
        using var input = new MemoryBinaryStream(output.ToArray());
        var restored = new StoryWorkspaceBinaryDocument();
        restored.Unpack(input);

        var restoredComposition = Assert.Single(restored.Workspace.PageCompositions);
        Assert.Equal(composition.Id, restoredComposition.Id);
        Assert.Equal(composition.ManuscriptSectionId, restoredComposition.ManuscriptSectionId);
        Assert.Equal(composition.VisualAssetId, restoredComposition.VisualAssetId);
        Assert.Equal(composition.VisualAssetRevisionId, restoredComposition.VisualAssetRevisionId);
        Assert.Equal(composition.DiscoveryRegion, restoredComposition.DiscoveryRegion);
        Assert.Equal("Can you find the shell?", restoredComposition.DiscoveryPrompt);
        Assert.Equal(27, restoredComposition.DiscoveryHintDelaySeconds);
    }



    [Theory]
    [InlineData(-0.01, 0.2, 0.1, 0.1)]
    [InlineData(0.95, 0.2, 0.1, 0.1)]
    [InlineData(0.2, 0.2, 0, 0.1)]
    [InlineData(double.NaN, 0.2, 0.1, 0.1)]
    public void PageCompositionRejectsInvalidDiscoveryRegion(double x, double y, double width, double height)
    {
        var session = new StoryBuilderSession("Invalid discovery geometry");
        var manuscript = session.CreateManuscript("A discovery story");
        var section = session.AddManuscriptSection(manuscript.Id, ManuscriptSectionKind.Passage, "Beach");

        var composition = new PageComposition
        {
            ManuscriptSectionId = section.Sections[0].Id,
            DiscoveryRegion = new PageCompositionRegion { X = x, Y = y, Width = width, Height = height }
        };

        var exception = Assert.Throws<InvalidOperationException>(() => session.Workspace.AddPageComposition(composition));

        Assert.Contains("normalized page bounds", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void PageCompositionReplacementRejectsInvalidDiscoveryRegion()
    {
        var session = new StoryBuilderSession("Invalid discovery replacement");
        var manuscript = session.CreateManuscript("A discovery story");
        var section = session.AddManuscriptSection(manuscript.Id, ManuscriptSectionKind.Passage, "Beach");
        var composition = new PageComposition { ManuscriptSectionId = section.Sections[0].Id };
        session.Workspace.AddPageComposition(composition);

        var exception = Assert.Throws<InvalidOperationException>(() =>
            session.Workspace.ReplacePageComposition(composition with
            {
                DiscoveryRegion = new PageCompositionRegion { X = 0.9, Y = 0.2, Width = 0.2, Height = 0.1 }
            }));

        Assert.Contains("normalized page bounds", exception.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Null(Assert.Single(session.Workspace.PageCompositions).DiscoveryRegion);
    }


    [Theory]
    [InlineData(-1)]
    [InlineData(121)]
    public void PageCompositionRejectsDiscoveryHintDelayOutsideSupportedRange(int delaySeconds)
    {
        var session = new StoryBuilderSession("Invalid discovery delay");
        var manuscript = session.CreateManuscript("A discovery story");
        var section = session.AddManuscriptSection(manuscript.Id, ManuscriptSectionKind.Passage, "Beach");
        var composition = new PageComposition
        {
            ManuscriptSectionId = section.Sections[0].Id,
            DiscoveryHintDelaySeconds = delaySeconds
        };

        var exception = Assert.Throws<InvalidOperationException>(() =>
            session.Workspace.AddPageComposition(composition));

        Assert.Contains("between 0 and 120 seconds", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void PageCompositionReplacementRejectsUnsupportedDiscoveryHintDelay()
    {
        var session = new StoryBuilderSession("Invalid discovery delay replacement");
        var manuscript = session.CreateManuscript("A discovery story");
        var section = session.AddManuscriptSection(manuscript.Id, ManuscriptSectionKind.Passage, "Beach");
        var composition = new PageComposition { ManuscriptSectionId = section.Sections[0].Id };
        session.Workspace.AddPageComposition(composition);

        var exception = Assert.Throws<InvalidOperationException>(() =>
            session.Workspace.ReplacePageComposition(composition with { DiscoveryHintDelaySeconds = 121 }));

        Assert.Contains("between 0 and 120 seconds", exception.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(12, Assert.Single(session.Workspace.PageCompositions).DiscoveryHintDelaySeconds);
    }


    [Fact]
    public void PageCompositionAdditionRejectsVisualRevisionFromAnotherAsset()
    {
        var session = new StoryBuilderSession("Reject mismatched visual revision on add");
        var manuscript = session.CreateManuscript("A visual story");
        var section = session.AddManuscriptSection(manuscript.Id, ManuscriptSectionKind.Passage, "Beach");
        var firstAsset = session.CreateVisualAsset("Beach artwork", VisualAssetKind.PageIllustration,
            manuscriptSectionId: section.Sections[0].Id);
        var secondAsset = session.CreateVisualAsset("Alternate artwork", VisualAssetKind.PageIllustration,
            manuscriptSectionId: section.Sections[0].Id);
        var firstRevision = session.AddVisualAssetRevision(firstAsset.Id, new VisualAssetRevision
        {
            RevisionNumber = 1,
            AssetLocation = "visuals/beach.png"
        });
        var secondRevision = session.AddVisualAssetRevision(secondAsset.Id, new VisualAssetRevision
        {
            RevisionNumber = 1,
            AssetLocation = "visuals/alternate.png"
        });

        var exception = Assert.Throws<KeyNotFoundException>(() => session.Workspace.AddPageComposition(
            new PageComposition
            {
                ManuscriptSectionId = section.Sections[0].Id,
                VisualAssetId = firstAsset.Id,
                VisualAssetRevisionId = secondRevision.Id
            }));

        Assert.Contains("does not belong to the selected visual asset", exception.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Empty(session.Workspace.PageCompositions);
        Assert.NotEqual(firstRevision.Id, secondRevision.Id);
    }

    [Fact]
    public void PageCompositionReplacementRejectsVisualRevisionFromAnotherAssetWithoutMutation()
    {
        var session = new StoryBuilderSession("Reject mismatched visual revision on replace");
        var manuscript = session.CreateManuscript("A visual story");
        var section = session.AddManuscriptSection(manuscript.Id, ManuscriptSectionKind.Passage, "Beach");
        var firstAsset = session.CreateVisualAsset("Beach artwork", VisualAssetKind.PageIllustration,
            manuscriptSectionId: section.Sections[0].Id);
        var secondAsset = session.CreateVisualAsset("Alternate artwork", VisualAssetKind.PageIllustration,
            manuscriptSectionId: section.Sections[0].Id);
        var firstRevision = session.AddVisualAssetRevision(firstAsset.Id, new VisualAssetRevision
        {
            RevisionNumber = 1,
            AssetLocation = "visuals/beach.png"
        });
        var secondRevision = session.AddVisualAssetRevision(secondAsset.Id, new VisualAssetRevision
        {
            RevisionNumber = 1,
            AssetLocation = "visuals/alternate.png"
        });
        var original = new PageComposition
        {
            ManuscriptSectionId = section.Sections[0].Id,
            VisualAssetId = firstAsset.Id,
            VisualAssetRevisionId = firstRevision.Id
        };
        session.Workspace.AddPageComposition(original);

        var exception = Assert.Throws<KeyNotFoundException>(() => session.Workspace.ReplacePageComposition(
            original with { VisualAssetRevisionId = secondRevision.Id }));

        Assert.Contains("does not belong to the selected visual asset", exception.Message, StringComparison.OrdinalIgnoreCase);
        var retained = Assert.Single(session.Workspace.PageCompositions);
        Assert.Equal(firstAsset.Id, retained.VisualAssetId);
        Assert.Equal(firstRevision.Id, retained.VisualAssetRevisionId);
    }


    [Fact]
    public void BinaryFormatFifteenRetainsAppendOnlyPublicationApprovalAttestations()
    {
        var session = new StoryBuilderSession("Approval persistence");
        var manuscript = session.CreateManuscript("Approved manuscript");
        const string emptyContentSha256 = "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855";
        var edition = new PublishedBookEdition
        {
            ManuscriptId = manuscript.Id,
            Title = "Approved manuscript",
            Author = "Author",
            Markdown = string.Empty,
            ContentSha256 = emptyContentSha256,
            PublishedAtUtc = DateTimeOffset.Parse("2026-12-04T00:00:00Z")
        };
        session.Workspace.AddPublishedEdition(edition);
        var approval = new PublicationApprovalAttestation
        {
            PublishedEditionId = edition.Id,
            PublishedEditionContentSha256 = emptyContentSha256,
            PublicationSnapshotId = Guid.NewGuid(),
            PublicationSnapshotContentSha256 = new string('A', 64),
            Approver = "Author",
            DecidedAtUtc = DateTimeOffset.Parse("2026-12-04T00:01:00Z"),
            Decision = PublicationApprovalDecision.Approved,
            Notes = "Reviewed exact publication snapshot."
        };
        session.Workspace.AddPublicationApprovalAttestation(approval);
        var rejection = approval with
        {
            Id = Guid.NewGuid(),
            DecidedAtUtc = DateTimeOffset.Parse("2026-12-04T00:02:00Z"),
            Decision = PublicationApprovalDecision.Rejected,
            Notes = "A later review superseded the earlier approval."
        };
        session.Workspace.AddPublicationApprovalAttestation(rejection);

        using var output = new MemoryBinaryStream();
        StoryWorkspaceBinaryDocument.FromSession(session).Pack(output);
        var payload = output.ToArray();
        Assert.Equal(15, payload[4]);

        using var input = new MemoryBinaryStream(payload);
        var restored = new StoryWorkspaceBinaryDocument();
        restored.Unpack(input);

        var restoredApprovals = restored.Workspace.PublicationApprovalAttestations;
        Assert.Equal(2, restoredApprovals.Count);
        Assert.Equal(approval, restoredApprovals[0]);
        Assert.Equal(rejection, restoredApprovals[1]);
        Assert.Equal(edition.Id, restoredApprovals[1].PublishedEditionId);
    }

    [Fact]
    public void BinaryFormatFifteenWriterPreservesFormatsFourThroughTwelveCompatibility()
    {
        using var output = new MemoryBinaryStream();
        new StoryWorkspaceBinaryDocument(new StoryWorkspace()).Pack(output);
        var versionFifteenPayload = output.ToArray();
        Assert.Equal(15, versionFifteenPayload[4]);

        // Format 15 appends entity and alias collections before the unchanged synonym list.
        var versionFourteenPayload = versionFifteenPayload[..(versionFifteenPayload.Length - 3 * sizeof(int))]
            .Concat(versionFifteenPayload[^sizeof(int)..]).ToArray();
        versionFourteenPayload[4] = 14;

        // Format 14 appends the investigative-claim collection before the unchanged synonym list.
        var versionThirteenPayload = versionFourteenPayload[..(versionFourteenPayload.Length - 2 * sizeof(int))]
            .Concat(versionFourteenPayload[^sizeof(int)..]).ToArray();
        versionThirteenPayload[4] = 13;

        // Format 13 appends six evidence collections before the unchanged synonym list.
        // Remove those empty collection counts to reconstruct the format-12 payload.
        var versionTwelvePayload = versionThirteenPayload[..(versionThirteenPayload.Length - 7 * sizeof(int))]
            .Concat(versionThirteenPayload[^sizeof(int)..]).ToArray();
        versionTwelvePayload[4] = 12;

        // Format 12 appends the Experience container collection before the unchanged synonym list.
        var versionElevenPayload = versionTwelvePayload[..(versionTwelvePayload.Length - 2 * sizeof(int))]
            .Concat(versionTwelvePayload[^sizeof(int)..]).ToArray();
        versionElevenPayload[4] = 11;

        // Format 11 appends adjudication and intervention collection counts before the
        // unchanged synonym list. Remove both workspace counts, preserving the final
        // synonym count, to reconstruct format 10.
        var versionTenPayload = versionElevenPayload[..(versionElevenPayload.Length - 3 * sizeof(int))]
            .Concat(versionElevenPayload[^sizeof(int)..]).ToArray();
        versionTenPayload[4] = 10;

        // Format 10 adds the campaign-session journal count immediately before the unchanged
        // synonym list. Remove that count while preserving the final synonym count.
        var versionNinePayload = versionTenPayload[..(versionTenPayload.Length - 2 * sizeof(int))]
            .Concat(versionTenPayload[^sizeof(int)..]).ToArray();
        versionNinePayload[4] = 9;
        using var versionNineInput = new MemoryBinaryStream(versionNinePayload);
        var versionNineRestored = new StoryWorkspaceBinaryDocument();
        versionNineRestored.Unpack(versionNineInput);
        Assert.Empty(versionNineRestored.Workspace.CampaignSessionJournal);
        Assert.Empty(versionNineRestored.Workspace.ParticipantActionAdjudications);
        Assert.Empty(versionNineRestored.Workspace.GameMasterInterventions);

        // An empty workspace contains no scene or media revision extension bytes, so format 8
        // retains the exact historical layout apart from the version marker.
        var versionEightPayload = versionNinePayload.ToArray();
        versionEightPayload[4] = 8;
        using var versionEightInput = new MemoryBinaryStream(versionEightPayload);
        var versionEightRestored = new StoryWorkspaceBinaryDocument();
        versionEightRestored.Unpack(versionEightInput);
        Assert.Empty(versionEightRestored.Workspace.OrganizationRelationships);
        Assert.Empty(versionEightRestored.Workspace.CampaignSessionJournal);

        // Remove the format-8 organization relationship count before the unchanged synonym list.
        var versionSevenPayload = versionEightPayload[..(versionEightPayload.Length - 2 * sizeof(int))]
            .Concat(versionEightPayload[^sizeof(int)..]).ToArray();
        versionSevenPayload[4] = 7;
        using var versionSevenInput = new MemoryBinaryStream(versionSevenPayload);
        var versionSevenRestored = new StoryWorkspaceBinaryDocument();
        versionSevenRestored.Unpack(versionSevenInput);
        Assert.Empty(versionSevenRestored.Workspace.OrganizationRelationships);

        // Remove the format-7 provenance count while retaining the trailing synonym collection.
        var versionSixPayload = versionSevenPayload[..(versionSevenPayload.Length - 2 * sizeof(int))]
            .Concat(versionSevenPayload[^sizeof(int)..]).ToArray();
        versionSixPayload[4] = 6;
        using var versionSixInput = new MemoryBinaryStream(versionSixPayload);
        var versionSixRestored = new StoryWorkspaceBinaryDocument();
        versionSixRestored.Unpack(versionSixInput);
        Assert.Empty(versionSixRestored.Workspace.PublicationApprovalAttestations);
        Assert.Empty(versionSixRestored.Workspace.CompositionManifestProvenance);

        // Remove the format-6 approval count while retaining the trailing synonym collection.
        var versionFivePayload = versionSixPayload[..(versionSixPayload.Length - 2 * sizeof(int))]
            .Concat(versionSixPayload[^sizeof(int)..]).ToArray();
        versionFivePayload[4] = 5;
        using var versionFiveInput = new MemoryBinaryStream(versionFivePayload);
        var versionFiveRestored = new StoryWorkspaceBinaryDocument();
        versionFiveRestored.Unpack(versionFiveInput);
        Assert.Empty(versionFiveRestored.Workspace.PublicationApprovalAttestations);
        Assert.Empty(versionFiveRestored.Workspace.CompositionManifestProvenance);

        // The empty workspace contains no format-5 narration-acceptance extensions.
        var versionFourPayload = versionFivePayload.ToArray();
        versionFourPayload[4] = 4;
        using var versionFourInput = new MemoryBinaryStream(versionFourPayload);
        var versionFourRestored = new StoryWorkspaceBinaryDocument();
        versionFourRestored.Unpack(versionFourInput);
        Assert.Empty(versionFourRestored.Workspace.ParticipantActionAdjudications);
        Assert.Empty(versionFourRestored.Workspace.GameMasterInterventions);
    }



    [Fact]
    public void BinaryFormatFifteenRoundTripsEvidenceProvenanceAndReviewHistory()
    {
        var workspace = new StoryWorkspace { Name = "Evidence persistence" };
        var artifact = new SourceArtifactRecord
        {
            Title = "Publicly released document",
            IntakeKind = EvidenceIntakeKind.OfficialPublication,
            IssuingAuthority = "Publishing authority",
            CanonicalUri = "https://example.invalid/document",
            Attribution = "Official release"
        };
        var revision = new SourceArtifactRevision
        {
            ArtifactId = artifact.Id,
            RevisionNumber = 1,
            Sha256 = new string('a', 64),
            MediaType = "application/pdf",
            ByteLength = 2048,
            OriginalFileName = "release.pdf"
        };
        var locator = new SourceLocator
        {
            ArtifactRevisionId = revision.Id,
            Kind = SourceLocatorKind.PageLineRange,
            PageNumber = 4,
            StartLine = 10,
            EndLine = 12,
            LocatorNote = "Visible passage"
        };
        var assertion = new SourceAssertion
        {
            ArtifactRevisionId = revision.Id,
            SourceLocatorId = locator.Id,
            AssertedBy = "Document text",
            Text = "The document contains this statement."
        };
        var redaction = new SourceRedactionAnnotation
        {
            SourceLocatorId = locator.Id,
            VisibleStartOffset = 20,
            VisibleLength = 8,
            VisibleMarker = "[REDACTED]"
        };
        var review = new EvidenceReviewEntry
        {
            SubjectRecordId = assertion.Id,
            SubjectRecordType = nameof(SourceAssertion),
            Decision = EvidenceReviewDecision.ContextUnresolved,
            Reviewer = "Independent reviewer",
            Rationale = "The surrounding context remains unresolved."
        };
        var claim = new InvestigativeClaim
        {
            Statement = "A proposition whose evidentiary basis remains reviewable.",
            SupportingAssertionIds = [assertion.Id]
        };
        workspace.AddSourceArtifact(artifact);
        workspace.AddSourceArtifactRevision(revision);
        workspace.AddSourceLocator(locator);
        workspace.AddSourceRedaction(redaction);
        workspace.AddSourceAssertion(assertion);
        workspace.AppendEvidenceReviewEntry(review);
        workspace.AddInvestigativeClaim(claim);

        using var output = new MemoryBinaryStream();
        new StoryWorkspaceBinaryDocument(workspace).Pack(output);
        Assert.Equal(15, output.ToArray()[4]);

        using var input = new MemoryBinaryStream(output.ToArray());
        var restored = new StoryWorkspaceBinaryDocument();
        restored.Unpack(input);

        Assert.Equal(artifact, Assert.Single(restored.Workspace.SourceArtifacts));
        Assert.Equal(revision, Assert.Single(restored.Workspace.SourceArtifactRevisions));
        Assert.Equal(locator, Assert.Single(restored.Workspace.SourceLocators));
        Assert.Equal(redaction, Assert.Single(restored.Workspace.SourceRedactions));
        Assert.Equal(assertion, Assert.Single(restored.Workspace.SourceAssertions));
        Assert.Equal(review, Assert.Single(restored.Workspace.EvidenceReviewEntries));
        var restoredClaim = Assert.Single(restored.Workspace.InvestigativeClaims);
        Assert.Equal(claim.Id, restoredClaim.Id);
        Assert.Equal(claim.Statement, restoredClaim.Statement);
        Assert.Equal(claim.State, restoredClaim.State);
        Assert.Equal(claim.SupportingAssertionIds, restoredClaim.SupportingAssertionIds);
        Assert.Empty(StoryWorkspaceValidator.Validate(restored.Workspace));
    }

    [Fact]
    public void BinaryFormatFifteenRoundTripsInvestigativeEntitiesAndAttributedAliases()
    {
        var workspace = new StoryWorkspace { Name = "Investigative entity persistence" };
        var artifact = new SourceArtifactRecord { Title = "Source", CanonicalUri = "https://example.invalid/source" };
        workspace.AddSourceArtifact(artifact);
        var revision = new SourceArtifactRevision { ArtifactId = artifact.Id, Sha256 = new string('b', 64) };
        workspace.AddSourceArtifactRevision(revision);
        var locator = new SourceLocator { ArtifactRevisionId = revision.Id, Kind = SourceLocatorKind.DocumentPage, PageNumber = 3 };
        workspace.AddSourceLocator(locator);
        var assertion = new SourceAssertion
        {
            ArtifactRevisionId = revision.Id,
            SourceLocatorId = locator.Id,
            AssertedBy = "Document",
            Text = "The source uses this alternate name."
        };
        workspace.AddSourceAssertion(assertion);
        var entity = new InvestigativeEntity
        {
            Kind = InvestigativeEntityKind.Person,
            DisplayName = "Subject A",
            Description = "An explicitly authored investigative subject."
        };
        workspace.AddInvestigativeEntity(entity);
        var alias = new InvestigativeEntityAlias
        {
            EntityId = entity.Id,
            SourceAssertionId = assertion.Id,
            Value = "A. Subject",
            ReviewState = EvidenceReviewState.Unreviewed
        };
        workspace.AddInvestigativeEntityAlias(alias);

        using var output = new MemoryBinaryStream();
        new StoryWorkspaceBinaryDocument(workspace).Pack(output);
        var payload = output.ToArray();
        Assert.Equal(15, payload[4]);

        using var input = new MemoryBinaryStream(payload);
        var restored = new StoryWorkspaceBinaryDocument();
        restored.Unpack(input);

        Assert.Equal(entity, Assert.Single(restored.Workspace.InvestigativeEntities));
        Assert.Equal(alias, Assert.Single(restored.Workspace.InvestigativeEntityAliases));
        Assert.Empty(StoryWorkspaceValidator.Validate(restored.Workspace));
    }

}
