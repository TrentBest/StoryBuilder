using StoryBuilder.Core.Services;
using StoryBuilder.Persistence;
using StoryBuilder.StoryForge;
using TheSingularityWorkshop.FSM_Serialization;
using Xunit;

namespace StoryBuilder.StoryForge.Tests;

public sealed class StoryBuilderAuthoringBinaryDocumentTests
{
    [Fact]
    public void AuthoringSnapshotRoundTripsCanonicalWorkspaceAndIndependentTemporalArchive()
    {
        var session = new StoryBuilderSession("Unified authoring snapshot");
        session.CreateCharacter("Mara");

        var timeline = new StoryTimeline("world", "World History", "year", 1m);
        var provenance = new StoryProvenance("source-1", "Captain's log", "entry/7");
        var archive = new StoryForgeArchive(
            timelines: [timeline],
            events: [new StoryEvent(
                "temporal-event-1",
                "The first signal",
                timeline.At(42m),
                ["mara"],
                StoryCertainty.Inferred,
                [provenance],
                "A signal is detected beyond the relay.")],
            stateFacts: [new EntityStateFact(
                "fact-1",
                "mara",
                "assignment",
                "Relay watch",
                new StoryTimeRange(timeline.At(40m), timeline.At(50m)),
                StoryCertainty.Confirmed,
                [provenance])]);

        using var output = new MemoryBinaryStream();
        new StoryBuilderAuthoringBinaryDocument(session, archive).Pack(output);

        using var input = new MemoryBinaryStream(output.ToArray());
        var restored = new StoryBuilderAuthoringBinaryDocument();
        restored.Unpack(input);

        var restoredSession = new StoryBuilderSession("Empty");
        restored.RestoreWorkspaceInto(restoredSession);

        Assert.Equal("Unified authoring snapshot", restoredSession.Workspace.Name);
        Assert.Equal("Mara", Assert.Single(restoredSession.Workspace.Characters).Name);

        var query = restored.StoryForge.CreateQueryEngine().QueryAt(
            new TemporalQuery(timeline.At(42m), "mara"));
        Assert.Equal("The first signal", Assert.Single(query.Events).Title);
        Assert.Equal("Relay watch", Assert.Single(query.StateFacts).Value);
        Assert.Equal("entry/7", Assert.Single(query.Events[0].Provenance).Locator);
    }

    [Fact]
    public void AuthoringSnapshotReadsVersionOneEnvelopeWithoutSourceIdentityMap()
    {
        var session = new StoryBuilderSession("Version one snapshot");
        using var workspaceStream = new MemoryBinaryStream();
        StoryWorkspaceBinaryDocument.FromSession(session).Pack(workspaceStream);
        using var archiveStream = new MemoryBinaryStream();
        new StoryForgeBinaryDocument(new StoryForgeArchive()).Pack(archiveStream);

        using var legacy = new MemoryBinaryStream();
        legacy.Write(System.Text.Encoding.ASCII.GetBytes("SBA1"));
        BinaryCodecVersion(legacy, 1);
        var workspaceBytes = workspaceStream.ToArray();
        BinaryCodecVersion(legacy, workspaceBytes.Length);
        legacy.Write(workspaceBytes);
        var archiveBytes = archiveStream.ToArray();
        BinaryCodecVersion(legacy, archiveBytes.Length);
        legacy.Write(archiveBytes);

        using var input = new MemoryBinaryStream(legacy.ToArray());
        var restored = new StoryBuilderAuthoringBinaryDocument();
        restored.Unpack(input);

        var restoredSession = new StoryBuilderSession("Empty");
        restored.RestoreWorkspaceInto(restoredSession);
        Assert.Equal("Version one snapshot", restoredSession.Workspace.Name);
        Assert.Null(restored.SourceIdentityMap);
    }

    [Fact]
    public void AuthoringSnapshotRejectsUnsupportedEnvelopeVersion()
    {
        using var output = new MemoryBinaryStream();
        output.Write(System.Text.Encoding.ASCII.GetBytes("SBA1"));
        BinaryCodecVersion(output, 99);

        using var input = new MemoryBinaryStream(output.ToArray());
        Assert.Throws<InvalidDataException>(() => new StoryBuilderAuthoringBinaryDocument().Unpack(input));
    }

    [Fact]
    public void AuthoringSnapshotRejectsTruncatedNestedDocuments()
    {
        using var output = new MemoryBinaryStream();
        output.Write(System.Text.Encoding.ASCII.GetBytes("SBA1"));
        BinaryCodecVersion(output, 1);
        BinaryCodecVersion(output, 12);
        output.Write(new byte[] { 0x53, 0x42 });

        using var input = new MemoryBinaryStream(output.ToArray());
        Assert.Throws<EndOfStreamException>(() => new StoryBuilderAuthoringBinaryDocument().Unpack(input));
    }

    [Fact]
    public void AuthoringSnapshotRejectsTrailingBytes()
    {
        using var output = new MemoryBinaryStream();
        new StoryBuilderAuthoringBinaryDocument(
            new StoryBuilder.Core.Services.StoryBuilderSession("Empty"),
            new StoryForgeArchive()).Pack(output);
        var payload = output.ToArray().Concat(new byte[] { 0x42 }).ToArray();

        using var input = new MemoryBinaryStream(payload);
        Assert.Throws<InvalidDataException>(() => new StoryBuilderAuthoringBinaryDocument().Unpack(input));
    }

    private static void BinaryCodecVersion(MemoryBinaryStream stream, int value)
    {
        Span<byte> bytes = stackalloc byte[sizeof(int)];
        System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(bytes, value);
        stream.Write(bytes);
    }
}
