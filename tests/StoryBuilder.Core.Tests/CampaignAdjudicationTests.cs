using System.Buffers.Binary;
using StoryBuilder.Core.Models;
using StoryBuilder.Core.Services;
using StoryBuilder.Persistence;
using TheSingularityWorkshop.FSM_Serialization;
using Xunit;

namespace StoryBuilder.Core.Tests;

public sealed class CampaignAdjudicationTests
{
    [Fact]
    public void AdjudicationIsAppendOnlyAndLaterDecisionExplicitlySupersedesPriorDecision()
    {
        var session = new StoryBuilderSession("Adjudication");
        var storyEvent = new StoryEvent { Title = "The gate opens", Status = CanonStatus.Accepted };
        session.Workspace.AddEvent(storyEvent);
        var campaign = session.AddCampaign(new CampaignRecord
        {
            Name = "The North Gate",
            EventIds = [storyEvent.Id]
        });
        var action = session.AddParticipantAction(new ParticipantAction
        {
            CampaignId = campaign.Id,
            Description = "I open the gate.",
            Attribution = "Mara",
            Status = CanonStatus.Proposed
        });

        var first = session.AddParticipantActionAdjudication(new ParticipantActionAdjudication
        {
            CampaignId = campaign.Id,
            ParticipantActionId = action.Id,
            Decision = ParticipantActionDecisionKind.AcceptedIntoCanon,
            CanonicalStoryEventId = storyEvent.Id,
            GameMaster = "GM",
            Rationale = "The table established that the mechanism was unlocked.",
            ParticipantSummary = "The gate opens.",
            ParticipantSummaryVisible = true
        });
        var second = session.AddParticipantActionAdjudication(new ParticipantActionAdjudication
        {
            CampaignId = campaign.Id,
            ParticipantActionId = action.Id,
            Decision = ParticipantActionDecisionKind.ReturnedForRevision,
            GameMaster = "GM",
            Rationale = "The earlier ruling is superseded after a continuity review.",
            SupersedesAdjudicationId = first.Id
        });

        Assert.Equal(2, session.Workspace.ParticipantActionAdjudications.Count);
        Assert.Equal(first.Id, second.SupersedesAdjudicationId);
        Assert.Equal(storyEvent.Id, first.CanonicalStoryEventId);
        Assert.Equal("I open the gate.", session.Workspace.ParticipantActions.Single().Description);
        Assert.Empty(StoryWorkspaceValidator.Validate(session.Workspace));
    }

    [Fact]
    public void AcceptedDecisionRequiresCampaignOwnedCanonicalEventAndFailureIsAtomic()
    {
        var session = new StoryBuilderSession("Missing canonical link");
        var storyEvent = new StoryEvent { Title = "Unlinked event" };
        session.Workspace.AddEvent(storyEvent);
        var campaign = session.AddCampaign(new CampaignRecord { Name = "No event link" });
        var action = session.AddParticipantAction(new ParticipantAction
        {
            CampaignId = campaign.Id,
            Description = "I declare the result.",
            Status = CanonStatus.Proposed
        });

        Assert.Throws<InvalidOperationException>(() => session.AddParticipantActionAdjudication(
            new ParticipantActionAdjudication
            {
                CampaignId = campaign.Id,
                ParticipantActionId = action.Id,
                Decision = ParticipantActionDecisionKind.AcceptedIntoCanon,
                CanonicalStoryEventId = storyEvent.Id,
                GameMaster = "GM",
                Rationale = "Must not be recorded."
            }));

        Assert.Empty(session.Workspace.ParticipantActionAdjudications);
    }

    [Fact]
    public void AdjudicationAndInterventionRoundTripInFormatTwelve()
    {
        var session = new StoryBuilderSession("Format eleven");
        var campaign = session.AddCampaign(new CampaignRecord { Name = "The Watch" });
        var campaignSession = session.CreateCampaignSession(campaign.Id, "Night watch");
        var action = session.AddParticipantAction(new ParticipantAction
        {
            CampaignId = campaign.Id,
            Description = "I question the keeper.",
            Status = CanonStatus.Proposed
        });
        var adjudication = session.AddParticipantActionAdjudication(new ParticipantActionAdjudication
        {
            CampaignId = campaign.Id,
            ParticipantActionId = action.Id,
            CampaignSessionId = campaignSession.Id,
            Decision = ParticipantActionDecisionKind.Deferred,
            GameMaster = "GM",
            Rationale = "The evidence is incomplete.",
            ParticipantSummary = "The question remains unresolved.",
            ParticipantSummaryVisible = true,
            AffectedRecords =
            [
                new CampaignAffectedRecordReference
                {
                    Kind = CampaignAffectedRecordKind.ParticipantAction,
                    RecordId = action.Id
                }
            ]
        });
        var intervention = session.AddGameMasterIntervention(new GameMasterInterventionRecord
        {
            CampaignId = campaign.Id,
            CampaignSessionId = campaignSession.Id,
            Kind = GameMasterInterventionKind.SafetyPause,
            GameMaster = "GM",
            PrivateRationale = "Pause to check in with the table.",
            ParticipantSummary = "The session pauses.",
            ParticipantSummaryVisible = true
        });

        using var output = new MemoryBinaryStream();
        StoryWorkspaceBinaryDocument.FromSession(session).Pack(output);
        using var input = new MemoryBinaryStream(output.ToArray());
        var restored = new StoryWorkspaceBinaryDocument();
        restored.Unpack(input);

        var restoredAdjudication = Assert.Single(restored.Workspace.ParticipantActionAdjudications);
        var restoredIntervention = Assert.Single(restored.Workspace.GameMasterInterventions);
        Assert.Equal(adjudication.Id, restoredAdjudication.Id);
        Assert.Equal(adjudication.ParticipantActionId, restoredAdjudication.ParticipantActionId);
        Assert.Equal(adjudication.ParticipantSummary, restoredAdjudication.ParticipantSummary);
        Assert.True(restoredAdjudication.ParticipantSummaryVisible);
        Assert.Equal(CampaignAffectedRecordKind.ParticipantAction, Assert.Single(restoredAdjudication.AffectedRecords).Kind);
        Assert.Equal(intervention.Id, restoredIntervention.Id);
        Assert.Equal("Pause to check in with the table.", restoredIntervention.PrivateRationale);
        Assert.Empty(StoryWorkspaceValidator.Validate(restored.Workspace));
    }

    [Fact]
    public void FormatTenPayloadRestoresEmptyDecisionCollections()
    {
        var session = new StoryBuilderSession("Format ten compatibility");
        using var currentOutput = new MemoryBinaryStream();
        StoryWorkspaceBinaryDocument.FromSession(session).Pack(currentOutput);
        var currentBytes = currentOutput.ToArray();

        // Format 13 adds six evidence collections, format 12 adds Experience containers,
        // format 11 adds two decision collections, and format 14 adds investigative claims.
        // Remove all ten appended counts while preserving the trailing synonyms count.
        const int formatElevenThroughFourteenCollectionCounts = 10;
        var removedCountBytes = sizeof(int) * formatElevenThroughFourteenCollectionCounts;
        var formatTenBytes = new byte[currentBytes.Length - removedCountBytes];
        Array.Copy(currentBytes, 0, formatTenBytes, 0, currentBytes.Length - removedCountBytes);
        Array.Copy(currentBytes, currentBytes.Length - sizeof(int), formatTenBytes,
            formatTenBytes.Length - sizeof(int), sizeof(int));
        BinaryPrimitives.WriteInt32LittleEndian(formatTenBytes.AsSpan(4, sizeof(int)), 10);

        using var legacyInput = new MemoryBinaryStream(formatTenBytes);
        var restored = new StoryWorkspaceBinaryDocument();
        restored.Unpack(legacyInput);

        Assert.Empty(restored.Workspace.ParticipantActionAdjudications);
        Assert.Empty(restored.Workspace.GameMasterInterventions);
        Assert.Empty(restored.Workspace.Campaigns);
    }

    [Fact]
    public void IndependentInterventionCanLinkCampaignEventAndBeSuperseded()
    {
        var session = new StoryBuilderSession("Intervention lineage");
        var storyEvent = new StoryEvent { Title = "The evacuation begins", Status = CanonStatus.Accepted };
        session.Workspace.AddEvent(storyEvent);
        var campaign = session.AddCampaign(new CampaignRecord
        {
            Name = "Station emergency",
            EventIds = [storyEvent.Id]
        });

        var first = session.AddGameMasterIntervention(new GameMasterInterventionRecord
        {
            CampaignId = campaign.Id,
            Kind = GameMasterInterventionKind.Retcon,
            GameMaster = "GM",
            PrivateRationale = "Correct the recorded evacuation trigger.",
            ResultingCanonicalEventIds = [storyEvent.Id]
        });
        var second = session.AddGameMasterIntervention(new GameMasterInterventionRecord
        {
            CampaignId = campaign.Id,
            Kind = GameMasterInterventionKind.ContinuityCorrection,
            GameMaster = "GM",
            PrivateRationale = "Clarify the correction without erasing its history.",
            SupersedesInterventionId = first.Id
        });

        Assert.Equal(first.Id, second.SupersedesInterventionId);
        Assert.Equal(storyEvent.Id, Assert.Single(first.ResultingCanonicalEventIds));
        Assert.Equal(2, session.Workspace.GameMasterInterventions.Count);
        Assert.Empty(StoryWorkspaceValidator.Validate(session.Workspace));
    }

    [Fact]
    public void LaterAdjudicationMustExplicitlySupersedeCurrentDecision()
    {
        var session = new StoryBuilderSession("Explicit supersession");
        var campaign = session.AddCampaign(new CampaignRecord { Name = "Campaign" });
        var action = session.AddParticipantAction(new ParticipantAction
        {
            CampaignId = campaign.Id,
            Description = "I signal the tower."
        });
        session.AddParticipantActionAdjudication(new ParticipantActionAdjudication
        {
            CampaignId = campaign.Id,
            ParticipantActionId = action.Id,
            Decision = ParticipantActionDecisionKind.Deferred,
            GameMaster = "GM",
            Rationale = "Awaiting more information."
        });

        Assert.Throws<InvalidOperationException>(() => session.AddParticipantActionAdjudication(
            new ParticipantActionAdjudication
            {
                CampaignId = campaign.Id,
                ParticipantActionId = action.Id,
                Decision = ParticipantActionDecisionKind.Rejected,
                GameMaster = "GM",
                Rationale = "This must name the prior decision."
            }));
        Assert.Single(session.Workspace.ParticipantActionAdjudications);
    }

    [Fact]
    public void InterventionRejectsCrossCampaignSessionWithoutAppending()
    {
        var session = new StoryBuilderSession("Intervention ownership");
        var first = session.AddCampaign(new CampaignRecord { Name = "First" });
        var second = session.AddCampaign(new CampaignRecord { Name = "Second" });
        var firstSession = session.CreateCampaignSession(first.Id);
        var before = session.Workspace.GameMasterInterventions.Count;

        Assert.Throws<KeyNotFoundException>(() => session.AddGameMasterIntervention(new GameMasterInterventionRecord
        {
            CampaignId = second.Id,
            CampaignSessionId = firstSession.Id,
            GameMaster = "GM",
            PrivateRationale = "Cross-campaign link must fail."
        }));

        Assert.Equal(before, session.Workspace.GameMasterInterventions.Count);
    }
}
