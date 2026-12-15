using StoryBuilder.Core.Models;

namespace StoryBuilder.Core.Models;

public sealed partial class StoryWorkspace
{
    private readonly List<CampaignSessionJournalEntry> _campaignSessionJournal = [];

    /// <summary>Append-only actual-play journal entries; these are not canonical StoryEvents.</summary>
    public IReadOnlyList<CampaignSessionJournalEntry> CampaignSessionJournal => _campaignSessionJournal.AsReadOnly();

    /// <summary>Appends a journal entry to its owning campaign session.</summary>
    public void AppendCampaignSessionJournalEntry(CampaignSessionJournalEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        EnsureUnique(_campaignSessionJournal.Select(item => item.Id), entry.Id, nameof(entry));
        var session = _campaignSessions.FirstOrDefault(item => item.Id == entry.SessionId)
            ?? throw new KeyNotFoundException($"Campaign session '{entry.SessionId}' must exist before a journal entry can be appended.");
        if (session.CampaignId != entry.CampaignId)
            throw new InvalidOperationException("A journal entry must belong to the same campaign as its session.");
        if (entry.Sequence < 1 ||
            _campaignSessionJournal.Any(item => item.SessionId == entry.SessionId && item.Sequence == entry.Sequence))
            throw new InvalidOperationException("A session journal sequence must be positive and unique within its session.");
        if (!Enum.IsDefined(entry.Kind))
            throw new ArgumentOutOfRangeException(nameof(entry), entry.Kind, "Journal entry kind must be defined.");
        if (string.IsNullOrWhiteSpace(entry.Actor) || string.IsNullOrWhiteSpace(entry.Narrative))
            throw new ArgumentException("A session journal entry requires an actor and narrative.", nameof(entry));
        if (entry.RecordedAtUtc == default || entry.RecordedAtUtc.Offset != TimeSpan.Zero)
            throw new ArgumentException("A session journal entry timestamp must be a non-default UTC timestamp.", nameof(entry));
        _campaignSessionJournal.Add(entry);
    }
}
