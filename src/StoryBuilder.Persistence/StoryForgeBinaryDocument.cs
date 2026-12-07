using System.Text;
using StoryBuilder.StoryForge;
using TheSingularityWorkshop.FSM_Serialization;

namespace StoryBuilder.Persistence;

/// <summary>
/// A durable snapshot of Story Forge's temporal records. This is separate from
/// StoryWorkspaceBinaryDocument so Core remains independent of the StoryForge package.
/// </summary>
public sealed class StoryForgeArchive
{
    public StoryForgeArchive(
        IEnumerable<StoryTimeline>? timelines = null,
        IEnumerable<TimelineMarker>? markers = null,
        IEnumerable<StoryEvent>? events = null,
        IEnumerable<EntityStateFact>? stateFacts = null,
        IEnumerable<PublishedEdition>? editions = null)
    {
        Timelines = Array.AsReadOnly((timelines ?? []).ToArray());
        Markers = Array.AsReadOnly((markers ?? []).ToArray());
        Events = Array.AsReadOnly((events ?? []).ToArray());
        StateFacts = Array.AsReadOnly((stateFacts ?? []).ToArray());
        Editions = Array.AsReadOnly((editions ?? []).ToArray());
        Validate();
    }

    public IReadOnlyList<StoryTimeline> Timelines { get; }
    public IReadOnlyList<TimelineMarker> Markers { get; }
    public IReadOnlyList<StoryEvent> Events { get; }
    public IReadOnlyList<EntityStateFact> StateFacts { get; }
    public IReadOnlyList<PublishedEdition> Editions { get; }

    public TemporalQueryEngine CreateQueryEngine() => new(Events, StateFacts);

    private void Validate()
    {
        EnsureUnique(Timelines.Select(item => item.Id), "timeline");
        EnsureUnique(Markers.Select(item => item.Id), "marker");
        EnsureUnique(Events.Select(item => item.Id), "event");
        EnsureUnique(StateFacts.Select(item => item.Id), "state fact");
        EnsureUnique(Editions.Select(item => item.EditionId), "edition");

        var timelineIds = Timelines.Select(item => item.Id).ToHashSet(StringComparer.Ordinal);
        foreach (var marker in Markers)
            EnsureTimelineExists(marker.Time, timelineIds, $"marker '{marker.Id}'");
        foreach (var item in Events)
            EnsureTimelineExists(item.Time, timelineIds, $"event '{item.Id}'");
        foreach (var item in StateFacts)
        {
            EnsureTimelineExists(item.ValidDuring.Start, timelineIds, $"state fact '{item.Id}'");
            EnsureTimelineExists(item.ValidDuring.End, timelineIds, $"state fact '{item.Id}'");
        }
        foreach (var edition in Editions)
        foreach (var coverage in edition.Coverage)
        {
            EnsureTimelineExists(coverage.StoryRange.Start, timelineIds, $"edition '{edition.EditionId}' coverage '{coverage.UnitId}'");
            EnsureTimelineExists(coverage.StoryRange.End, timelineIds, $"edition '{edition.EditionId}' coverage '{coverage.UnitId}'");
        }
    }

    private static void EnsureUnique(IEnumerable<string> ids, string kind)
    {
        var duplicate = ids.GroupBy(id => id, StringComparer.Ordinal).FirstOrDefault(group => group.Count() > 1);
        if (duplicate is not null)
            throw new InvalidDataException($"Duplicate {kind} identifier '{duplicate.Key}'.");
    }

    private static void EnsureTimelineExists(StoryTime time, HashSet<string> timelineIds, string owner)
    {
        if (!timelineIds.Contains(time.TimelineId))
            throw new InvalidDataException($"The {owner} references missing timeline '{time.TimelineId}'.");
    }
}

/// <summary>Versioned FSM_Serialization document for Story Forge temporal records.</summary>
public sealed class StoryForgeBinaryDocument : IBinarySerializable
{
    private const int FormatVersion = 1;
    private static readonly byte[] Magic = Encoding.ASCII.GetBytes("SFG1");

    public StoryForgeBinaryDocument()
    {
    }

    public StoryForgeBinaryDocument(StoryForgeArchive archive) =>
        Archive = archive ?? throw new ArgumentNullException(nameof(archive));

    public StoryForgeArchive Archive { get; private set; } = new();

    public void Pack(IBinaryStream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);
        if (!stream.CanWrite)
            throw new ArgumentException("The binary stream is not writable.", nameof(stream));

        stream.Write(Magic);
        BinaryCodec.WriteInt32(stream, FormatVersion);
        BinaryCodec.WriteList(stream, Archive.Timelines, WriteTimeline);
        BinaryCodec.WriteList(stream, Archive.Markers, WriteMarker);
        BinaryCodec.WriteList(stream, Archive.Events, WriteEvent);
        BinaryCodec.WriteList(stream, Archive.StateFacts, WriteStateFact);
        BinaryCodec.WriteList(stream, Archive.Editions, WriteEdition);
    }

    public void Unpack(IBinaryStream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);
        if (!stream.CanRead)
            throw new ArgumentException("The binary stream is not readable.", nameof(stream));

        Span<byte> magic = stackalloc byte[4];
        BinaryCodec.ReadExactly(stream, magic);
        if (!magic.SequenceEqual(Magic))
            throw new InvalidDataException("The payload is not a Story Forge archive.");

        var version = BinaryCodec.ReadInt32(stream);
        if (version != FormatVersion)
            throw new InvalidDataException($"Unsupported Story Forge archive format version: {version}.");

        var timelines = BinaryCodec.ReadList(stream, ReadTimeline);
        var markers = BinaryCodec.ReadList(stream, ReadMarker);
        var events = BinaryCodec.ReadList(stream, ReadEvent);
        var facts = BinaryCodec.ReadList(stream, ReadStateFact);
        var editions = BinaryCodec.ReadList(stream, ReadEdition);
        if (stream.Position != stream.Length)
            throw new InvalidDataException("The Story Forge archive contains trailing bytes.");

        Archive = new StoryForgeArchive(timelines, markers, events, facts, editions);
    }

    private static void WriteDecimal(IBinaryStream stream, decimal value)
    {
        foreach (var part in decimal.GetBits(value))
            BinaryCodec.WriteInt32(stream, part);
    }

    private static decimal ReadDecimal(IBinaryStream stream)
    {
        var bits = new int[4];
        for (var index = 0; index < bits.Length; index++)
            bits[index] = BinaryCodec.ReadInt32(stream);
        try { return new decimal(bits); }
        catch (ArgumentException exception) { throw new InvalidDataException("Invalid decimal value in Story Forge archive.", exception); }
    }

    private static void WriteTime(IBinaryStream stream, StoryTime value)
    {
        BinaryCodec.WriteString(stream, value.TimelineId);
        WriteDecimal(stream, value.Value);
    }

    private static StoryTime ReadTime(IBinaryStream stream) =>
        new(BinaryCodec.ReadRequiredString(stream, "TimelineId"), ReadDecimal(stream));

    private static void WriteRange(IBinaryStream stream, StoryTimeRange value)
    {
        WriteTime(stream, value.Start);
        WriteTime(stream, value.End);
    }

    private static StoryTimeRange ReadRange(IBinaryStream stream) =>
        new(ReadTime(stream), ReadTime(stream));

    private static void WriteTimeline(IBinaryStream stream, StoryTimeline value)
    {
        BinaryCodec.WriteString(stream, value.Id);
        BinaryCodec.WriteString(stream, value.Name);
        BinaryCodec.WriteString(stream, value.Unit);
        WriteDecimal(stream, value.TickInterval);
    }

    private static StoryTimeline ReadTimeline(IBinaryStream stream) =>
        new(
            BinaryCodec.ReadRequiredString(stream, "Timeline.Id"),
            BinaryCodec.ReadRequiredString(stream, "Timeline.Name"),
            BinaryCodec.ReadRequiredString(stream, "Timeline.Unit"),
            ReadDecimal(stream));

    private static void WriteProvenance(IBinaryStream stream, StoryProvenance value)
    {
        BinaryCodec.WriteString(stream, value.SourceId);
        BinaryCodec.WriteString(stream, value.Description);
        BinaryCodec.WriteString(stream, value.Locator);
    }

    private static StoryProvenance ReadProvenance(IBinaryStream stream) =>
        new(
            BinaryCodec.ReadRequiredString(stream, "Provenance.SourceId"),
            BinaryCodec.ReadRequiredString(stream, "Provenance.Description"),
            BinaryCodec.ReadString(stream));

    private static void WriteMarker(IBinaryStream stream, TimelineMarker value)
    {
        BinaryCodec.WriteString(stream, value.Id);
        BinaryCodec.WriteString(stream, value.Label);
        WriteTime(stream, value.Time);
        BinaryCodec.WriteString(stream, value.TargetId);
        BinaryCodec.WriteString(stream, value.TargetKind);
    }

    private static TimelineMarker ReadMarker(IBinaryStream stream) =>
        new(
            BinaryCodec.ReadRequiredString(stream, "Marker.Id"),
            BinaryCodec.ReadRequiredString(stream, "Marker.Label"),
            ReadTime(stream),
            BinaryCodec.ReadRequiredString(stream, "Marker.TargetId"),
            BinaryCodec.ReadRequiredString(stream, "Marker.TargetKind"));

    private static void WriteEvent(IBinaryStream stream, StoryEvent value)
    {
        BinaryCodec.WriteString(stream, value.Id);
        BinaryCodec.WriteString(stream, value.Title);
        WriteTime(stream, value.Time);
        BinaryCodec.WriteStringList(stream, value.ParticipantIds);
        BinaryCodec.WriteEnum(stream, value.Certainty);
        BinaryCodec.WriteList(stream, value.Provenance, WriteProvenance);
        BinaryCodec.WriteString(stream, value.Description);
    }

    private static StoryEvent ReadEvent(IBinaryStream stream) =>
        new(
            BinaryCodec.ReadRequiredString(stream, "Event.Id"),
            BinaryCodec.ReadRequiredString(stream, "Event.Title"),
            ReadTime(stream),
            BinaryCodec.ReadStringList(stream),
            BinaryCodec.ReadEnum<StoryCertainty>(stream),
            BinaryCodec.ReadList(stream, ReadProvenance),
            BinaryCodec.ReadString(stream));

    private static void WriteStateFact(IBinaryStream stream, EntityStateFact value)
    {
        BinaryCodec.WriteString(stream, value.Id);
        BinaryCodec.WriteString(stream, value.EntityId);
        BinaryCodec.WriteString(stream, value.Property);
        BinaryCodec.WriteString(stream, value.Value);
        WriteRange(stream, value.ValidDuring);
        BinaryCodec.WriteEnum(stream, value.Certainty);
        BinaryCodec.WriteList(stream, value.Provenance, WriteProvenance);
    }

    private static EntityStateFact ReadStateFact(IBinaryStream stream) =>
        new(
            BinaryCodec.ReadRequiredString(stream, "StateFact.Id"),
            BinaryCodec.ReadRequiredString(stream, "StateFact.EntityId"),
            BinaryCodec.ReadRequiredString(stream, "StateFact.Property"),
            BinaryCodec.ReadRequiredString(stream, "StateFact.Value"),
            ReadRange(stream),
            BinaryCodec.ReadEnum<StoryCertainty>(stream),
            BinaryCodec.ReadList(stream, ReadProvenance));

    private static void WriteCoverage(IBinaryStream stream, PublicationCoverage value)
    {
        BinaryCodec.WriteString(stream, value.WorkId);
        BinaryCodec.WriteString(stream, value.UnitId);
        BinaryCodec.WriteString(stream, value.UnitKind);
        BinaryCodec.WriteInt32(stream, value.Sequence);
        WriteRange(stream, value.StoryRange);
    }

    private static PublicationCoverage ReadCoverage(IBinaryStream stream) =>
        new(
            BinaryCodec.ReadRequiredString(stream, "Coverage.WorkId"),
            BinaryCodec.ReadRequiredString(stream, "Coverage.UnitId"),
            BinaryCodec.ReadRequiredString(stream, "Coverage.UnitKind"),
            BinaryCodec.ReadInt32(stream),
            ReadRange(stream));

    private static void WriteEdition(IBinaryStream stream, PublishedEdition value)
    {
        BinaryCodec.WriteString(stream, value.EditionId);
        BinaryCodec.WriteString(stream, value.WorkId);
        BinaryCodec.WriteString(stream, value.Version);
        BinaryCodec.WriteString(stream, value.ContentHash);
        BinaryCodec.WriteList(stream, value.Coverage, WriteCoverage);
    }

    private static PublishedEdition ReadEdition(IBinaryStream stream) =>
        new(
            BinaryCodec.ReadRequiredString(stream, "Edition.EditionId"),
            BinaryCodec.ReadRequiredString(stream, "Edition.WorkId"),
            BinaryCodec.ReadRequiredString(stream, "Edition.Version"),
            BinaryCodec.ReadRequiredString(stream, "Edition.ContentHash"),
            BinaryCodec.ReadList(stream, ReadCoverage));
}
