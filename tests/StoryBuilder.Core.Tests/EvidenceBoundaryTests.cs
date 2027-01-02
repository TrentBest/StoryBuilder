using StoryBuilder.Core.Models;
using StoryBuilder.Persistence;
using TheSingularityWorkshop.FSM_Serialization;
using Xunit;

namespace StoryBuilder.Core.Tests;

public sealed class EvidenceBoundaryTests
{
    [Fact]
    public void SourceArtifactAndInvestigatorClaimRemainDistinctAndUnacceptedAfterPersistence()
    {
        var workspace = new StoryWorkspace { Name = "Evidence boundary fixture" };
        var source = new SourceRecord
        {
            Title = "Publicly released record",
            SourceType = "Government document",
            LocationOrUri = "https://example.invalid/release/document-001",
            Perspective = "Issuing office",
            ReliabilityNote = "Authenticity and interpretation require separate review."
        };
        workspace.AddSource(source);

        var corroboratingSource = new SourceRecord
        {
            Title = "Independent transcript",
            SourceType = "Transcript",
            LocationOrUri = "archive:transcript-002"
        };
        workspace.AddSource(corroboratingSource);

        var claim = new HistoricalClaim
        {
            Statement = "The records describe a meeting.",
            Attribution = "Investigator draft",
            SourceIds = [source.Id, corroboratingSource.Id],
            Status = CanonStatus.Proposed
        };
        workspace.AddClaim(claim);

        using var output = new MemoryBinaryStream();
        new StoryWorkspaceBinaryDocument(workspace).Pack(output);
        using var input = new MemoryBinaryStream(output.ToArray());
        var restored = new StoryWorkspaceBinaryDocument();
        restored.Unpack(input);

        var restoredSource = Assert.Single(restored.Workspace.Sources, item => item.Id == source.Id);
        var restoredCorroboratingSource = Assert.Single(
            restored.Workspace.Sources, item => item.Id == corroboratingSource.Id);
        var restoredClaim = Assert.Single(restored.Workspace.HistoricalClaims);

        Assert.IsType<SourceRecord>(restoredSource);
        Assert.IsType<HistoricalClaim>(restoredClaim);
        Assert.NotEqual(restoredSource.Id, restoredClaim.Id);
        Assert.Equal("Publicly released record", restoredSource.Title);
        Assert.Equal("https://example.invalid/release/document-001", restoredSource.LocationOrUri);
        Assert.Equal("Independent transcript", restoredCorroboratingSource.Title);
        Assert.Equal(claim.Id, restoredClaim.Id);
        Assert.Equal(CanonStatus.Proposed, restoredClaim.Status);
        Assert.Equal("Investigator draft", restoredClaim.Attribution);
        Assert.Equal(
            new[] { source.Id, corroboratingSource.Id },
            restoredClaim.SourceIds);
    }

    [Fact]
    public void UnresolvedEventTimeRemainsUnresolvedInsteadOfBeingInferredFromSourceOrder()
    {
        var workspace = new StoryWorkspace { Name = "Unresolved evidence chronology" };
        var source = new SourceRecord
        {
            Title = "Undated public record",
            SourceType = "Government document",
            LocationOrUri = "archive:undated-record"
        };
        workspace.AddSource(source);

        var storyEvent = new StoryEvent
        {
            Title = "Event described by undated record",
            Summary = "The source describes an event but supplies no usable date.",
            InWorldDateOrPeriod = null,
            PlacementKind = TimelinePlacementKind.Unresolved,
            SourceIds = [source.Id],
            Status = CanonStatus.Proposed
        };
        workspace.AddEvent(storyEvent);

        using var output = new MemoryBinaryStream();
        new StoryWorkspaceBinaryDocument(workspace).Pack(output);
        using var input = new MemoryBinaryStream(output.ToArray());
        var restored = new StoryWorkspaceBinaryDocument();
        restored.Unpack(input);

        var restoredEvent = Assert.Single(restored.Workspace.Events);
        Assert.Null(restoredEvent.InWorldDateOrPeriod);
        Assert.Equal(TimelinePlacementKind.Unresolved, restoredEvent.PlacementKind);
        Assert.Equal(CanonStatus.Proposed, restoredEvent.Status);
        Assert.Equal(source.Id, Assert.Single(restoredEvent.SourceIds));
    }
}
