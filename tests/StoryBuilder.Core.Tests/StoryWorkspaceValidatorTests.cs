using StoryBuilder.Core.Models;
using StoryBuilder.Core.Services;
using Xunit;

namespace StoryBuilder.Core.Tests;

public sealed class StoryWorkspaceValidatorTests
{
    [Fact]
    public void ValidateReportsDanglingReferencesWithoutChangingWorkspace()
    {
        var workspace = new StoryWorkspace();
        var timeline = new TimelineDefinition { Name = "Main" };
        workspace.AddTimeline(timeline);

        var missingCauseId = Guid.NewGuid();
        var missingSourceId = Guid.NewGuid();
        var storyEvent = new StoryEvent
        {
            Title = "Broken imported event",
            TimelineId = timeline.Id,
            CauseEventIds = [missingCauseId],
            SourceIds = [missingSourceId]
        };
        workspace.AddEvent(storyEvent);

        var missingEventId = Guid.NewGuid();
        var manuscript = new ManuscriptEdition
        {
            Title = "Draft",
            Sections =
            [
                new ManuscriptSection
                {
                    Title = "Chapter 1",
                    EventIds = [missingEventId]
                }
            ]
        };
        workspace.AddManuscript(manuscript);

        var issues = StoryWorkspaceValidator.Validate(workspace);

        Assert.Contains(issues, issue => issue.OwnerId == storyEvent.Id &&
            issue.Relationship == "cause event" && issue.MissingTargetId == missingCauseId);
        Assert.Contains(issues, issue => issue.OwnerId == storyEvent.Id &&
            issue.Relationship == "source" && issue.MissingTargetId == missingSourceId);
        Assert.Contains(issues, issue => issue.OwnerId == manuscript.Sections[0].Id &&
            issue.Relationship == "event" && issue.MissingTargetId == missingEventId);
        Assert.Single(workspace.Events);
        Assert.Equal(missingCauseId, Assert.Single(workspace.Events).CauseEventIds[0]);
    }

    [Fact]
    public void RelatedRecordReferencesAcceptNestedSectionAndBeatIdentities()
    {
        var workspace = new StoryWorkspace();
        var manuscript = new ManuscriptEdition
        {
            Title = "Draft",
            Sections = [new ManuscriptSection { Title = "Chapter 1" }]
        };
        var scene = new SceneRecord
        {
            Title = "Arrival",
            Beats = [new SceneBeat { Action = "Enter the harbor" }]
        };
        workspace.AddManuscript(manuscript);
        workspace.AddScene(scene);
        workspace.AddClaim(new HistoricalClaim
        {
            Statement = "The arrival was recorded in the harbor log.",
            RelatedEntityIds = [manuscript.Sections[0].Id, scene.Beats[0].Id]
        });
        workspace.AddContinuityIssue(new ContinuityIssue
        {
            Description = "Check the chapter against the scene.",
            RelatedRecordIds = [manuscript.Sections[0].Id, scene.Beats[0].Id]
        });

        Assert.Empty(StoryWorkspaceValidator.Validate(workspace));
    }

    [Fact]
    public void ValidateReportsMissingCanonicalScenePlace()
    {
        var workspace = new StoryWorkspace();
        var missingPlaceId = Guid.NewGuid();
        var scene = new SceneRecord { Title = "The arrival", PlaceId = missingPlaceId };
        workspace.AddScene(scene);

        var issue = Assert.Single(StoryWorkspaceValidator.Validate(workspace));
        Assert.Equal(nameof(SceneRecord), issue.OwnerType);
        Assert.Equal(scene.Id, issue.OwnerId);
        Assert.Equal("place", issue.Relationship);
        Assert.Equal(missingPlaceId, issue.MissingTargetId);
    }

    [Fact]
    public void SessionCreatesAndAssignsCanonicalPlaces()
    {
        var session = new StoryBuilderSession();
        var region = session.CreatePlace("The North", "A cold northern region.", "Region");
        var city = session.CreatePlace("Greyhaven", "A port city.", "City", region.Id);
        var scene = session.CreateScene("Arrival", "Harbor");
        scene = session.AssignSceneToPlace(scene.Id, city.Id);

        Assert.Equal(city.Id, scene.PlaceId);
        Assert.Contains(session.Workspace.Places, place => place.Id == region.Id);
        Assert.Empty(StoryWorkspaceValidator.Validate(session.Workspace));
    }

    [Fact]
    public void ValidateReportsIdentityReusedAcrossRecordTypes()
    {
        var workspace = new StoryWorkspace();
        var sharedId = Guid.NewGuid();
        workspace.AddCharacter(new CharacterProfile { Id = sharedId, Name = "Mara" });
        workspace.AddEvent(new StoryEvent { Id = sharedId, Title = "The reveal" });

        var issue = Assert.Single(StoryWorkspaceValidator.Validate(workspace));
        Assert.Equal("Workspace", issue.OwnerType);
        Assert.Equal("cross-type duplicate identity", issue.Relationship);
        Assert.Equal(sharedId, issue.MissingTargetId);
        Assert.Contains(nameof(CharacterProfile), issue.Message);
        Assert.Contains(nameof(StoryEvent), issue.Message);
    }

    [Fact]
    public void ValidateIncludesExperienceAndDesignDecisionsInIdentityChecks()
    {
        var workspace = new StoryWorkspace();
        var sharedId = Guid.NewGuid();
        workspace.Experience = new ExperienceDefinition
        {
            Id = sharedId,
            Decisions = [new DesignDecision { Id = sharedId, Decision = "Use stable identity." }, new DesignDecision { Id = sharedId, Decision = "Keep references stable." }]
        };

        var issues = StoryWorkspaceValidator.Validate(workspace);

        Assert.Contains(issues, issue => issue.Relationship == "duplicate identity" &&
            issue.OwnerType == nameof(DesignDecision) && issue.MissingTargetId == sharedId);
        Assert.Contains(issues, issue => issue.Relationship == "cross-type duplicate identity" &&
            issue.MissingTargetId == sharedId);
    }

    [Fact]
    public void ValidateReportsCharacterRelationshipsToMissingCharacters()
    {
        var workspace = new StoryWorkspace();
        var missingCharacterId = Guid.NewGuid();
        var character = new CharacterProfile
        {
            Name = "Mara",
            Relationships =
            [
                new CharacterRelationship
                {
                    TargetCharacterId = missingCharacterId,
                    Label = "sibling",
                    Status = CanonStatus.Accepted
                }
            ]
        };
        workspace.AddCharacter(character);

        var issues = StoryWorkspaceValidator.Validate(workspace);

        var issue = Assert.Single(issues);
        Assert.Equal(nameof(CharacterProfile), issue.OwnerType);
        Assert.Equal(character.Id, issue.OwnerId);
        Assert.Equal("related character", issue.Relationship);
        Assert.Equal(missingCharacterId, issue.MissingTargetId);
    }

    [Fact]
    public void ValidateAcceptsCharacterRelationshipsBetweenExistingCharacters()
    {
        var workspace = new StoryWorkspace();
        var sibling = new CharacterProfile { Name = "Mara" };
        var character = new CharacterProfile
        {
            Name = "Ivo",
            Relationships =
            [
                new CharacterRelationship
                {
                    TargetCharacterId = sibling.Id,
                    Label = "sibling",
                    Status = CanonStatus.Accepted
                }
            ]
        };
        workspace.AddCharacter(sibling);
        workspace.AddCharacter(character);

        Assert.Empty(StoryWorkspaceValidator.Validate(workspace));
    }

    [Fact]
    public void ValidateAcceptsLinkedAuthoringWorkflow()
    {
        var session = new StoryBuilderSession();
        var timeline = session.CreateTimeline("Main");
        var storyEvent = session.CreateTimelineEvent(timeline.Id, "The reveal");
        var manuscript = session.CreateManuscript("A book");
        var section = session.AddManuscriptSection(manuscript.Id, ManuscriptSectionKind.Chapter, "Chapter 1");
        session.LinkEventToManuscriptSection(manuscript.Id, section.Sections[0].Id, storyEvent.Id);

        Assert.Empty(StoryWorkspaceValidator.Validate(session.Workspace));
    }
    [Fact]
    public void ValidateRejectsDuplicateStableIdsAcrossNestedManuscriptSections()
    {
        var workspace = new StoryWorkspace();
        var sharedSectionId = Guid.NewGuid();
        workspace.AddManuscript(new ManuscriptEdition
        {
            Title = "First draft",
            Sections = [new ManuscriptSection { Id = sharedSectionId, Title = "Chapter 1", Body = "First text." }]
        });
        workspace.AddManuscript(new ManuscriptEdition
        {
            Title = "Second draft",
            Sections = [new ManuscriptSection { Id = sharedSectionId, Title = "Chapter 1", Body = "Different text." }]
        });

        var issues = StoryWorkspaceValidator.Validate(workspace);

        var duplicate = Assert.Single(issues, issue =>
            issue.Relationship == "duplicate identity" &&
            issue.MissingTargetId == sharedSectionId);
        Assert.Equal(nameof(ManuscriptSection), duplicate.OwnerType);
        Assert.Contains("2 records", duplicate.Message);
        Assert.Equal(2, workspace.Manuscripts.Count);
    }

    [Fact]
    public void AddVisualAssetReviewRequiresReviewerAndDefinedDecision()
    {
        var workspace = new StoryWorkspace();
        var asset = new VisualAssetRecord
        {
            Title = "Reviewed illustration",
            Revisions = [new VisualAssetRevision { RevisionNumber = 1, AssetLocation = "assets/reviewed.png" }]
        };
        workspace.AddVisualAsset(asset);
        var stored = Assert.Single(workspace.VisualAssets);
        var revision = Assert.Single(stored.Revisions);

        Assert.Throws<ArgumentException>(() => workspace.AddVisualAssetReview(new VisualAssetReview
        {
            AssetId = stored.Id,
            RevisionId = revision.Id,
            Reviewer = " "
        }));
        Assert.Throws<ArgumentOutOfRangeException>(() => workspace.AddVisualAssetReview(new VisualAssetReview
        {
            AssetId = stored.Id,
            RevisionId = revision.Id,
            Reviewer = "Reviewer",
            Decision = (VisualAssetReviewDecision)999
        }));
        Assert.Empty(workspace.VisualAssetReviews);

        workspace.AddVisualAssetReview(new VisualAssetReview
        {
            AssetId = stored.Id,
            RevisionId = revision.Id,
            Reviewer = "Reviewer",
            Decision = VisualAssetReviewDecision.Approved
        });

        Assert.Single(workspace.VisualAssetReviews);
    }

    [Fact]
    public void AddAndReplacePageCompositionRequireDefinedEnumsAndValidRegions()
    {
        var workspace = new StoryWorkspace();
        var manuscript = new ManuscriptEdition
        {
            Title = "Composition source",
            Sections = [new ManuscriptSection { Title = "Opening", Body = "A page." }]
        };
        workspace.AddManuscript(manuscript);
        var sectionId = manuscript.Sections[0].Id;
        var composition = new PageComposition { ManuscriptSectionId = sectionId };

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.AddPageComposition(composition with { Orientation = (PageCompositionOrientation)999 }));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.AddPageComposition(composition with { ImageFit = (PageCompositionFit)999 }));
        Assert.Throws<InvalidOperationException>(() =>
            workspace.AddPageComposition(composition with { TextRegion = new PageCompositionRegion { X = 0.9, Width = 0.2, Height = 0.2 } }));
        Assert.Throws<InvalidOperationException>(() =>
            workspace.AddPageComposition(composition with { DiscoveryHintDelaySeconds = 121 }));
        Assert.Empty(workspace.PageCompositions);

        workspace.AddPageComposition(composition);
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.ReplacePageComposition(composition with { ImageFit = (PageCompositionFit)999 }));
        Assert.Throws<InvalidOperationException>(() =>
            workspace.ReplacePageComposition(composition with { DiscoveryRegion = new PageCompositionRegion { X = double.NaN } }));
        Assert.Equal(composition, Assert.Single(workspace.PageCompositions));
    }

    [Fact]
    public void AddVisualAssetRequiresDefinedKindAndRightsStatus()
    {
        var workspace = new StoryWorkspace();
        var asset = new VisualAssetRecord { Title = "Enum-checked asset" };

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.AddVisualAsset(asset with { Kind = (VisualAssetKind)999 }));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.AddVisualAsset(asset with
            {
                Revisions = [new VisualAssetRevision
                {
                    RevisionNumber = 1,
                    RightsStatus = (MediaRightsStatus)999
                }]
            }));
        Assert.Empty(workspace.VisualAssets);

        workspace.AddVisualAsset(asset);
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.AddVisualAssetRevision(asset.Id, new VisualAssetRevision
            {
                RevisionNumber = 1,
                RightsStatus = (MediaRightsStatus)999
            }));
        Assert.Empty(workspace.VisualAssets.Single().Revisions);
    }

    [Fact]
    public void ValidatorReportsUndefinedRestoredCanonAndSessionStatuses()
    {
        var workspace = new StoryWorkspace
        {
            Experience = new ExperienceDefinition
            {
                Decisions = [new DesignDecision { Status = (CanonStatus)999 }]
            }
        };
        var premiseField = typeof(StoryWorkspace).GetField("_premises",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("Premise storage field was not found.");
        ((List<StoryPremise>)premiseField.GetValue(workspace)!).Add(
            new StoryPremise { Status = (CanonStatus)999 });

        var sessionField = typeof(StoryWorkspace).GetField("_campaignSessions",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("Campaign session storage field was not found.");
        ((List<CampaignSessionRecord>)sessionField.GetValue(workspace)!).Add(
            new CampaignSessionRecord { Status = (CampaignSessionStatus)999 });

        var issues = StoryWorkspaceValidator.Validate(workspace);

        Assert.Contains(issues, issue => issue.OwnerType == nameof(DesignDecision) &&
            issue.Relationship == "canon status");
        Assert.Contains(issues, issue => issue.OwnerType == nameof(StoryPremise) &&
            issue.Relationship == "canon status");
        Assert.Contains(issues, issue => issue.OwnerType == nameof(CampaignSessionRecord) &&
            issue.Relationship == "session status");
    }

    [Fact]
    public void ValidatorReportsUndefinedRestoredVisualAssetEnums()
    {
        var workspace = new StoryWorkspace();
        var asset = new VisualAssetRecord
        {
            Title = "Restored invalid asset",
            Kind = (VisualAssetKind)999,
            Revisions =
            [
                new VisualAssetRevision
                {
                    RevisionNumber = 1,
                    RightsStatus = (MediaRightsStatus)999
                }
            ]
        };
        var field = typeof(StoryWorkspace).GetField("_visualAssets",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("Visual asset storage field was not found.");
        var records = (List<VisualAssetRecord>)field.GetValue(workspace)!;
        records.Add(asset);

        var issues = StoryWorkspaceValidator.Validate(workspace);

        Assert.Contains(issues, issue => issue.OwnerType == nameof(VisualAssetRecord) && issue.Relationship == "asset kind");
        Assert.Contains(issues, issue => issue.OwnerType == nameof(VisualAssetRevision) && issue.Relationship == "rights status");
    }

    [Fact]
    public void AddVisualAssetRejectsNonContiguousInitialRevisionNumbers()
    {
        var workspace = new StoryWorkspace();
        var asset = new VisualAssetRecord
        {
            Title = "Archive illustration",
            Revisions =
            [
                new VisualAssetRevision { RevisionNumber = 1, AssetLocation = "assets/archive-v1.png" },
                new VisualAssetRevision { RevisionNumber = 3, AssetLocation = "assets/archive-v3.png" }
            ]
        };

        Assert.Throws<InvalidOperationException>(() => workspace.AddVisualAsset(asset));
        Assert.Empty(workspace.VisualAssets);
    }

    [Fact]
    public void AddVisualAssetSnapshotsInitialRevisionAndSourceCollections()
    {
        var workspace = new StoryWorkspace();
        var sourceId = Guid.NewGuid();
        workspace.AddSource(new SourceRecord
        {
            Id = sourceId,
            Title = "Archive illustration source"
        });
        var firstRevision = new VisualAssetRevision
        {
            RevisionNumber = 1,
            AssetLocation = "assets/archive-v1.png"
        };
        var secondRevision = new VisualAssetRevision
        {
            RevisionNumber = 2,
            AssetLocation = "assets/archive-v2.png"
        };
        var sourceIds = new List<Guid> { sourceId };
        var revisions = new List<VisualAssetRevision> { firstRevision, secondRevision };
        var asset = new VisualAssetRecord
        {
            Title = "Archive illustration",
            SourceIds = sourceIds,
            Revisions = revisions
        };

        workspace.AddVisualAsset(asset);
        sourceIds.Add(Guid.NewGuid());
        revisions.Clear();

        var stored = Assert.Single(workspace.VisualAssets);
        Assert.Equal(new[] { sourceId }, stored.SourceIds);
        Assert.Equal(new[] { firstRevision, secondRevision }, stored.Revisions);

        workspace.AddVisualAssetRevision(stored.Id, new VisualAssetRevision
        {
            RevisionNumber = 3,
            AssetLocation = "assets/archive-v3.png"
        });

        Assert.Equal(new[] { 1, 2, 3 }, workspace.VisualAssets.Single().Revisions.Select(item => item.RevisionNumber));
    }

    [Fact]
    public void AddVisualAssetRejectsMissingOwnedReferencesWithoutMutatingWorkspace()
    {
        var workspace = new StoryWorkspace();
        var missingId = Guid.NewGuid();
        var asset = new VisualAssetRecord { Title = "Unbound asset" };

        Assert.Throws<KeyNotFoundException>(() =>
            workspace.AddVisualAsset(asset with { CharacterId = missingId }));
        Assert.Throws<KeyNotFoundException>(() =>
            workspace.AddVisualAsset(asset with { SceneId = missingId }));
        Assert.Throws<KeyNotFoundException>(() =>
            workspace.AddVisualAsset(asset with { ManuscriptSectionId = missingId }));
        Assert.Throws<KeyNotFoundException>(() =>
            workspace.AddVisualAsset(asset with { SourceIds = [missingId] }));
        Assert.Throws<InvalidOperationException>(() =>
            workspace.AddVisualAsset(asset with { SourceIds = [missingId, missingId] }));
        Assert.Throws<KeyNotFoundException>(() =>
            workspace.AddVisualAsset(asset with
            {
                Revisions = [new VisualAssetRevision { RightsEvidenceSourceId = missingId }]
            }));

        Assert.Empty(workspace.VisualAssets);
    }

    [Fact]
    public void AddVisualAssetRevisionRejectsMissingRightsEvidenceSourceWithoutAppending()
    {
        var workspace = new StoryWorkspace();
        var asset = new VisualAssetRecord { Title = "Rights-reviewed asset" };
        workspace.AddVisualAsset(asset);

        Assert.Throws<KeyNotFoundException>(() =>
            workspace.AddVisualAssetRevision(asset.Id, new VisualAssetRevision
            {
                RevisionNumber = 1,
                AssetLocation = "assets/rights-reviewed.png",
                RightsEvidenceSourceId = Guid.NewGuid()
            }));

        Assert.Empty(workspace.VisualAssets.Single().Revisions);
    }

    [Fact]
    public void ReplaceParticipantActionRejectsMissingReferencesAndPreservesExistingAction()
    {
        var workspace = new StoryWorkspace();
        var campaign = new CampaignRecord { Name = "The expedition" };
        var character = new CharacterProfile { Name = "Mara" };
        var storyEvent = new StoryEvent { Title = "The signal" };
        workspace.AddCampaign(campaign);
        workspace.AddCharacter(character);
        workspace.AddEvent(storyEvent);

        var original = new ParticipantAction
        {
            CampaignId = campaign.Id,
            CharacterId = character.Id,
            ResultingEventId = storyEvent.Id,
            Description = "Record the signal."
        };
        workspace.AddParticipantAction(original);

        Assert.Throws<KeyNotFoundException>(() =>
            workspace.ReplaceParticipantAction(original with { CampaignId = Guid.NewGuid() }));
        Assert.Throws<KeyNotFoundException>(() =>
            workspace.ReplaceParticipantAction(original with { CharacterId = Guid.NewGuid() }));
        Assert.Throws<KeyNotFoundException>(() =>
            workspace.ReplaceParticipantAction(original with { ResultingEventId = Guid.NewGuid() }));

        Assert.Equal(original, Assert.Single(workspace.ParticipantActions));
        Assert.Empty(StoryWorkspaceValidator.Validate(workspace));
    }

    [Fact]
    public void ReplaceParticipantActionAcceptsExistingCampaignCharacterAndEvent()
    {
        var workspace = new StoryWorkspace();
        var campaign = new CampaignRecord { Name = "The expedition" };
        var character = new CharacterProfile { Name = "Mara" };
        var storyEvent = new StoryEvent { Title = "The signal" };
        workspace.AddCampaign(campaign);
        workspace.AddCharacter(character);
        workspace.AddEvent(storyEvent);

        var original = new ParticipantAction { CampaignId = campaign.Id };
        workspace.AddParticipantAction(original);
        var replacement = original with
        {
            CharacterId = character.Id,
            ResultingEventId = storyEvent.Id,
            Description = "Mara records the signal."
        };

        workspace.ReplaceParticipantAction(replacement);

        Assert.Equal(replacement, Assert.Single(workspace.ParticipantActions));
        Assert.Empty(StoryWorkspaceValidator.Validate(workspace));
    }

    [Fact]
    public void AddAndReplaceRejectUndefinedOrganizationRelationshipKinds()
    {
        var workspace = new StoryWorkspace();
        var source = new OrganizationRecord { Name = "Source" };
        var target = new OrganizationRecord { Name = "Target" };
        workspace.AddOrganization(source);
        workspace.AddOrganization(target);
        var relationship = new OrganizationRelationshipRecord
        {
            SourceOrganizationId = source.Id,
            TargetOrganizationId = target.Id
        };

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.AddOrganizationRelationship(relationship with { Kind = (OrganizationRelationshipKind)999 }));
        Assert.Empty(workspace.OrganizationRelationships);

        workspace.AddOrganizationRelationship(relationship);
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.ReplaceOrganizationRelationship(relationship with { Kind = (OrganizationRelationshipKind)999 }));
        Assert.Equal(relationship, Assert.Single(workspace.OrganizationRelationships));
    }

    [Fact]
    public void AddAndReplaceRejectUndefinedTimelinePlacementKinds()
    {
        var workspace = new StoryWorkspace();
        var storyEvent = new StoryEvent { Title = "Placement checked" };

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.AddEvent(storyEvent with { PlacementKind = (TimelinePlacementKind)999 }));
        Assert.Empty(workspace.Events);

        workspace.AddEvent(storyEvent);
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.ReplaceEvent(storyEvent with { PlacementKind = (TimelinePlacementKind)999 }));
        Assert.Equal(storyEvent, Assert.Single(workspace.Events));
    }

    [Fact]
    public void ValidatorReportsUndefinedRestoredOrganizationAndEventEnums()
    {
        var workspace = new StoryWorkspace();
        var source = new OrganizationRecord { Name = "Source" };
        var target = new OrganizationRecord { Name = "Target" };
        workspace.AddOrganization(source);
        workspace.AddOrganization(target);
        var relationship = new OrganizationRelationshipRecord
        {
            SourceOrganizationId = source.Id,
            TargetOrganizationId = target.Id,
            Kind = (OrganizationRelationshipKind)999
        };
        var storyEvent = new StoryEvent
        {
            Title = "Restored event",
            PlacementKind = (TimelinePlacementKind)999
        };

        var relationships = (List<OrganizationRelationshipRecord>)typeof(StoryWorkspace)
            .GetField("_organizationRelationships", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
            .GetValue(workspace)!;
        var events = (List<StoryEvent>)typeof(StoryWorkspace)
            .GetField("_events", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
            .GetValue(workspace)!;
        relationships.Add(relationship);
        events.Add(storyEvent);

        var issues = StoryWorkspaceValidator.Validate(workspace);

        Assert.Contains(issues, issue => issue.OwnerId == relationship.Id && issue.Relationship == "relationship kind");
        Assert.Contains(issues, issue => issue.OwnerId == storyEvent.Id && issue.Relationship == "timeline placement kind");
    }

    [Fact]
    public void WorkspaceAuthoringRejectsUndefinedCanonAndSessionStatusesWithoutMutation()
    {
        var workspace = new StoryWorkspace();
        var source = new OrganizationRecord { Name = "Source" };
        var target = new OrganizationRecord { Name = "Target" };
        workspace.AddOrganization(source);
        workspace.AddOrganization(target);
        var relationship = new OrganizationRelationshipRecord
        {
            SourceOrganizationId = source.Id,
            TargetOrganizationId = target.Id
        };
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.AddOrganization(source with { Id = Guid.NewGuid(), Status = (CanonStatus)999 }));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.AddOrganizationRelationship(relationship with { Status = (CanonStatus)999 }));
        workspace.AddOrganizationRelationship(relationship);
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.ReplaceOrganizationRelationship(relationship with { Status = (CanonStatus)999 }));
        Assert.Equal(relationship, Assert.Single(workspace.OrganizationRelationships));

        var premise = new StoryPremise { Title = "Premise" };
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.AddPremise(premise with { Status = (CanonStatus)999 }));
        workspace.AddPremise(premise);
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.ReplacePremise(premise with { Status = (CanonStatus)999 }));
        Assert.Equal(premise, Assert.Single(workspace.Premises));

        var claim = new HistoricalClaim { Statement = "A claim" };
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.AddClaim(claim with { Status = (CanonStatus)999 }));
        var storyEvent = new StoryEvent { Title = "Event" };
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.AddEvent(storyEvent with { Status = (CanonStatus)999 }));
        workspace.AddEvent(storyEvent);
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.ReplaceEvent(storyEvent with { Status = (CanonStatus)999 }));
        Assert.Equal(storyEvent, Assert.Single(workspace.Events));

        var campaign = new CampaignRecord { Name = "Campaign" };
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.AddCampaign(campaign with { Status = (CanonStatus)999 }));
        workspace.AddCampaign(campaign);
        var adventure = new AdventureRecord { CampaignId = campaign.Id };
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.AddAdventure(adventure with { Status = (CanonStatus)999 }));
        workspace.AddAdventure(adventure);
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.ReplaceAdventure(adventure with { Status = (CanonStatus)999 }));

        var quest = new QuestRecord { CampaignId = campaign.Id, AdventureId = adventure.Id };
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.AddQuest(quest with { Status = (CanonStatus)999 }));
        workspace.AddQuest(quest);
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.ReplaceQuest(quest with { Status = (CanonStatus)999 }));

        var objective = new QuestObjectiveRecord { CampaignId = campaign.Id, QuestId = quest.Id };
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.AddQuestObjective(objective with { Status = (CanonStatus)999 }));
        workspace.AddQuestObjective(objective);
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.ReplaceQuestObjective(objective with { Status = (CanonStatus)999 }));

        var action = new ParticipantAction { CampaignId = campaign.Id };
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.AddParticipantAction(action with { Status = (CanonStatus)999 }));
        workspace.AddParticipantAction(action);
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.ReplaceParticipantAction(action with { Status = (CanonStatus)999 }));
        Assert.Equal(action, Assert.Single(workspace.ParticipantActions));

        var continuityIssue = new ContinuityIssue { Description = "Review" };
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.AddContinuityIssue(continuityIssue with { Status = (CanonStatus)999 }));

        var session = new CampaignSessionRecord { CampaignId = campaign.Id };
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.AddCampaignSession(session with { Status = (CampaignSessionStatus)999 }));
        workspace.AddCampaignSession(session);
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.ReplaceCampaignSession(session with { Status = (CampaignSessionStatus)999 }));
        Assert.Single(workspace.CampaignSessions);
        Assert.Empty(StoryWorkspaceValidator.Validate(workspace));
    }

    [Fact]
    public void ReplaceExperienceDefinitionValidatesAndSnapshotsDesignDecisions()
    {
        var workspace = new StoryWorkspace();
        var original = workspace.Experience;
        var decisionId = Guid.NewGuid();

        Assert.Throws<ArgumentOutOfRangeException>(() => workspace.ReplaceExperienceDefinition(
            new ExperienceDefinition
            {
                Decisions = [new DesignDecision { Status = (CanonStatus)999 }]
            }));
        Assert.Throws<InvalidOperationException>(() => workspace.ReplaceExperienceDefinition(
            new ExperienceDefinition
            {
                Decisions =
                [
                    new DesignDecision { Id = decisionId },
                    new DesignDecision { Id = decisionId }
                ]
            }));
        var sharedIdentity = Guid.NewGuid();
        Assert.Throws<InvalidOperationException>(() => workspace.ReplaceExperienceDefinition(
            new ExperienceDefinition
            {
                Id = sharedIdentity,
                Decisions = [new DesignDecision { Id = sharedIdentity }]
            }));

        Assert.Same(original, workspace.Experience);

        var decisions = new List<DesignDecision>
        {
            new() { Decision = "Keep the domain boundary explicit." }
        };
        workspace.ReplaceExperienceDefinition(new ExperienceDefinition
        {
            Name = "StoryBuilder",
            Decisions = decisions
        });
        decisions.Add(new DesignDecision { Decision = "Late caller mutation." });

        Assert.Single(workspace.Experience.Decisions);
        Assert.Equal("Keep the domain boundary explicit.", workspace.Experience.Decisions[0].Decision);
        Assert.Empty(StoryWorkspaceValidator.Validate(workspace));
    }


    [Fact]
    public void SessionUpdatesExperienceDefinitionThroughWorkspaceValidation()
    {
        var session = new StoryBuilderSession();
        var changed = false;
        session.Changed += () => changed = true;

        var updated = session.UpdateExperienceDefinition(new ExperienceDefinition
        {
            Name = "Updated StoryBuilder",
            Decisions = [new DesignDecision { Decision = "Preserve author intent." }]
        });

        Assert.Equal("Updated StoryBuilder", updated.Name);
        Assert.Single(session.Workspace.Experience.Decisions);
        Assert.True(changed);
    }


}
