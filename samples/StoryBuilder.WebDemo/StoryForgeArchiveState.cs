using StoryBuilder.Persistence;
using StoryBuilder.StoryForge;

namespace StoryBuilder.WebDemo;

/// <summary>
/// Scoped host state for the independent Story Forge temporal archive. Every mutation
/// replaces the immutable archive snapshot, so the persistence coordinator can save it atomically.
/// </summary>
public sealed class StoryForgeArchiveState
{
    public StoryForgeArchive Current { get; private set; } = new();

    public event Action? Changed;

    public void Restore(StoryForgeArchive archive)
    {
        Current = archive ?? throw new ArgumentNullException(nameof(archive));
        Changed?.Invoke();
    }

    public void AddTimeline(StoryTimeline timeline)
    {
        ArgumentNullException.ThrowIfNull(timeline);
        Replace(Current.Timelines.Append(timeline), Current.Markers, Current.Events, Current.StateFacts, Current.Editions);
    }

    public void AddMarker(TimelineMarker marker)
    {
        ArgumentNullException.ThrowIfNull(marker);
        Replace(Current.Timelines, Current.Markers.Append(marker), Current.Events, Current.StateFacts, Current.Editions);
    }

    public void AddEvent(StoryEvent storyEvent)
    {
        ArgumentNullException.ThrowIfNull(storyEvent);
        Replace(Current.Timelines, Current.Markers, Current.Events.Append(storyEvent), Current.StateFacts, Current.Editions);
    }

    public void AddStateFact(EntityStateFact stateFact)
    {
        ArgumentNullException.ThrowIfNull(stateFact);
        Replace(Current.Timelines, Current.Markers, Current.Events, Current.StateFacts.Append(stateFact), Current.Editions);
    }

    public void AddEdition(PublishedEdition edition)
    {
        ArgumentNullException.ThrowIfNull(edition);
        Replace(Current.Timelines, Current.Markers, Current.Events, Current.StateFacts, Current.Editions.Append(edition));
    }

    private void Replace(
        IEnumerable<StoryTimeline> timelines,
        IEnumerable<TimelineMarker> markers,
        IEnumerable<StoryEvent> events,
        IEnumerable<EntityStateFact> stateFacts,
        IEnumerable<PublishedEdition> editions)
    {
        // StoryForgeArchive validates uniqueness and all cross-record timeline references
        // before the new snapshot becomes visible to the rest of the host.
        var replacement = new StoryForgeArchive(timelines, markers, events, stateFacts, editions);
        Current = replacement;
        Changed?.Invoke();
    }
}
