using StoryBuilder.Persistence;
using StoryBuilder.StoryForge;
using TheSingularityWorkshop.FSM_Serialization;
using Xunit;

namespace StoryBuilder.StoryForge.Tests;

public sealed class StoryForgePersistenceTests
{
    [Fact]
    public void ArchiveRoundTripsTemporalRecordsProvenanceAndEditionCoverage()
    {
        var timeline = new StoryTimeline("world", "World History", "year", 0.25m);
        var range = new StoryTimeRange(timeline.At(10.125m), timeline.At(20.875m));
        var provenance = new StoryProvenance("source-1", "Chronicle entry", "chapter/4");
        var archive = new StoryForgeArchive(
            timelines: [timeline],
            markers: [new TimelineMarker("marker-1", "First Contact", timeline.At(12.5m), "event-1", "event")],
            events: [new StoryEvent("event-1", "First Contact", timeline.At(12.5m),
                ["captain-1"], StoryCertainty.Inferred, [provenance], "A disputed arrival.")],
            stateFacts: [new EntityStateFact("fact-1", "captain-1", "allegiance", "North",
                range, StoryCertainty.Confirmed, [provenance])],
            editions: [new PublishedEdition("edition-1", "saga-1", "1.0.0", "sha256:abc",
                [new PublicationCoverage("saga-1", "chapter-1", "chapter", 0, range)])]);

        using var output = new MemoryBinaryStream();
        new StoryForgeBinaryDocument(archive).Pack(output);

        using var input = new MemoryBinaryStream(output.ToArray());
        var restored = new StoryForgeBinaryDocument();
        restored.Unpack(input);

        Assert.Single(restored.Archive.Timelines);
        Assert.Equal(0.25m, restored.Archive.Timelines[0].TickInterval);
        Assert.Equal("event-1", Assert.Single(restored.Archive.Events).Id);
        Assert.Equal(StoryCertainty.Inferred, restored.Archive.Events[0].Certainty);
        Assert.Equal("chapter/4", Assert.Single(restored.Archive.Events[0].Provenance).Locator);
        Assert.Equal(20.875m, Assert.Single(restored.Archive.StateFacts).ValidDuring.End.Value);
        Assert.Equal("sha256:abc", Assert.Single(restored.Archive.Editions).ContentHash);
        Assert.Equal("chapter-1", Assert.Single(restored.Archive.Editions[0].Coverage).UnitId);
        Assert.Single(restored.Archive.Markers);
    }

    [Fact]
    public void ArchiveBuildsQueryEngineFromRestoredEventsAndStateFacts()
    {
        var timeline = new StoryTimeline("world", "World", "year", 1);
        var archive = new StoryForgeArchive(
            timelines: [timeline],
            events: [new StoryEvent("event-1", "Arrival", timeline.At(5), ["hero"])],
            stateFacts: [new EntityStateFact("fact-1", "hero", "location", "Harbor",
                new StoryTimeRange(timeline.At(4), timeline.At(6))) ]);

        var result = archive.CreateQueryEngine().QueryAt(new TemporalQuery(timeline.At(5), "hero"));

        Assert.True(result.HasEvidence);
        Assert.Single(result.Events);
        Assert.Equal("Harbor", Assert.Single(result.StateFacts).Value);
    }

    [Fact]
    public void ArchiveRejectsRecordsThatReferenceUnknownTimelines()
    {
        var timeline = new StoryTimeline("world", "World", "year", 1);
        Assert.Throws<InvalidDataException>(() => new StoryForgeArchive(
            timelines: [timeline],
            events: [new StoryEvent("event-1", "Arrival", new StoryTime("missing", 5))]));
    }

    [Fact]
    public void ArchiveRejectsDuplicateStableIdentifiers()
    {
        var timeline = new StoryTimeline("world", "World", "year", 1);
        Assert.Throws<InvalidDataException>(() => new StoryForgeArchive(
            timelines: [timeline, timeline]));
    }

    [Fact]
    public void DocumentRejectsTrailingBytes()
    {
        var timeline = new StoryTimeline("world", "World", "year", 1);
        using var output = new MemoryBinaryStream();
        new StoryForgeBinaryDocument(new StoryForgeArchive(timelines: [timeline])).Pack(output);
        var payload = output.ToArray().Concat(new byte[] { 0x42 }).ToArray();

        using var input = new MemoryBinaryStream(payload);
        Assert.Throws<InvalidDataException>(() => new StoryForgeBinaryDocument().Unpack(input));
    }
}
