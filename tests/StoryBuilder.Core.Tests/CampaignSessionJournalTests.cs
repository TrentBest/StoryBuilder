using StoryBuilder.Core.Models;
using StoryBuilder.Core.Services;
using StoryBuilder.Persistence;
using TheSingularityWorkshop.FSM_Serialization;
using Xunit;

namespace StoryBuilder.Core.Tests;

public sealed class CampaignSessionJournalTests
{
    [Fact]
    public void JournalEntriesAppendInSequenceAndRoundTripWithoutBecomingCanon()
    {
        var session = new StoryBuilderSession("Journal test");
        var campaign = session.AddCampaign(new CampaignRecord { Name = "The Long Night" });
        var campaignSession = session.CreateCampaignSession(campaign.Id, "The first watch");

        var first = session.AppendCampaignSessionJournalEntry(
            campaignSession.Id,
            CampaignJournalEntryKind.Observation,
            "Game Master",
            "The station lights flickered twice.");
        var second = session.AppendCampaignSessionJournalEntry(
            campaignSession.Id,
            CampaignJournalEntryKind.ParticipantDeclaration,
            "Mara",
            "I inspect the damaged relay.");

        Assert.Equal(1, first.Sequence);
        Assert.Equal(2, second.Sequence);
        Assert.Empty(session.Workspace.Events);

        using var output = new MemoryBinaryStream();
        StoryWorkspaceBinaryDocument.FromSession(session).Pack(output);
        using var input = new MemoryBinaryStream(output.ToArray());
        var restored = new StoryWorkspaceBinaryDocument();
        restored.Unpack(input);

        var entries = restored.Workspace.CampaignSessionJournal;
        Assert.Equal(2, entries.Count);
        Assert.Equal(first.Id, entries[0].Id);
        Assert.Equal(second.Id, entries[1].Id);
        Assert.Equal(campaign.Id, entries[0].CampaignId);
        Assert.Equal(campaignSession.Id, entries[0].SessionId);
        Assert.Equal(CampaignJournalEntryKind.ParticipantDeclaration, entries[1].Kind);
        Assert.Empty(restored.Workspace.Events);
    }

    [Fact]
    public void JournalRejectsCrossCampaignSessionOwnershipWithoutMutatingWorkspace()
    {
        var session = new StoryBuilderSession("Journal ownership");
        var firstCampaign = session.AddCampaign(new CampaignRecord { Name = "First" });
        var secondCampaign = session.AddCampaign(new CampaignRecord { Name = "Second" });
        var firstSession = session.CreateCampaignSession(firstCampaign.Id);
        var before = session.Workspace.CampaignSessionJournal.Count;

        var exception = Assert.Throws<InvalidOperationException>(() =>
            session.Workspace.AppendCampaignSessionJournalEntry(new CampaignSessionJournalEntry
            {
                CampaignId = secondCampaign.Id,
                SessionId = firstSession.Id,
                Sequence = 1,
                Actor = "GM",
                Narrative = "A cross-campaign entry must be rejected.",
                RecordedAtUtc = DateTimeOffset.UtcNow
            }));

        Assert.Contains("same campaign", exception.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(before, session.Workspace.CampaignSessionJournal.Count);
    }

    [Fact]
    public void JournalRejectsDuplicateSequenceWithoutReplacingExistingEntry()
    {
        var session = new StoryBuilderSession("Journal sequence");
        var campaign = session.AddCampaign(new CampaignRecord { Name = "Sequence" });
        var campaignSession = session.CreateCampaignSession(campaign.Id);
        var original = session.AppendCampaignSessionJournalEntry(
            campaignSession.Id, CampaignJournalEntryKind.TableNote, "GM", "Original entry.");

        Assert.Throws<InvalidOperationException>(() =>
            session.Workspace.AppendCampaignSessionJournalEntry(new CampaignSessionJournalEntry
            {
                CampaignId = campaign.Id,
                SessionId = campaignSession.Id,
                Sequence = original.Sequence,
                Actor = "GM",
                Narrative = "Duplicate sequence.",
                RecordedAtUtc = DateTimeOffset.UtcNow
            }));

        var retained = Assert.Single(session.Workspace.CampaignSessionJournal);
        Assert.Equal(original.Id, retained.Id);
        Assert.Equal("Original entry.", retained.Narrative);
    }
}
