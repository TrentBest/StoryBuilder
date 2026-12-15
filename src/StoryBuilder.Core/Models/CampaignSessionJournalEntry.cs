namespace StoryBuilder.Core.Models;

/// <summary>
/// An append-only observation or decision note captured during a specific campaign session.
/// It records what was said or observed without making that content canonical world history.
/// </summary>
public sealed record CampaignSessionJournalEntry
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid CampaignId { get; init; }
    public Guid SessionId { get; init; }
    public int Sequence { get; init; }
    public CampaignJournalEntryKind Kind { get; init; } = CampaignJournalEntryKind.Observation;
    public string Actor { get; init; } = string.Empty;
    public string Narrative { get; init; } = string.Empty;
    public DateTimeOffset RecordedAtUtc { get; init; } = DateTimeOffset.UtcNow;
}

/// <summary>Describes the provenance category of a session journal entry, not its canon status.</summary>
public enum CampaignJournalEntryKind
{
    Observation,
    ParticipantDeclaration,
    GameMasterRuling,
    Consequence,
    TableNote
}
