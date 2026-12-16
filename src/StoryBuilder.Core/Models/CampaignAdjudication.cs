namespace StoryBuilder.Core.Models;

/// <summary>The explicit disposition of a participant action after a GM review.</summary>
public enum ParticipantActionDecisionKind
{
    AcceptedIntoCanon,
    Rejected,
    ReturnedForRevision,
    Deferred
}

/// <summary>The workspace record families that may be named in a campaign decision's affected scope.</summary>
public enum CampaignAffectedRecordKind
{
    Campaign,
    CampaignSession,
    ParticipantAction,
    StoryEvent,
    Character,
    Scene,
    Adventure,
    Quest,
    QuestObjective
}

/// <summary>A typed, workspace-local reference included in an auditable GM decision.</summary>
public sealed record CampaignAffectedRecordReference
{
    public CampaignAffectedRecordKind Kind { get; init; }
    public Guid RecordId { get; init; }
}

/// <summary>
/// An immutable GM adjudication of a participant action. Private rationale and participant-facing
/// summary are separate fields; this record documents a decision but does not evaluate game rules.
/// </summary>
public sealed record ParticipantActionAdjudication
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid CampaignId { get; init; }
    public Guid ParticipantActionId { get; init; }
    public Guid? CampaignSessionId { get; init; }
    public ParticipantActionDecisionKind Decision { get; init; }
    public string GameMaster { get; init; } = string.Empty;
    public string Rationale { get; init; } = string.Empty;
    public string ParticipantSummary { get; init; } = string.Empty;
    public bool ParticipantSummaryVisible { get; init; }
    public DateTimeOffset RecordedAtUtc { get; init; } = DateTimeOffset.UtcNow;
    public IReadOnlyList<CampaignAffectedRecordReference> AffectedRecords { get; init; } = Array.Empty<CampaignAffectedRecordReference>();
    public Guid? CanonicalStoryEventId { get; init; }
    public Guid? SupersedesAdjudicationId { get; init; }
}

/// <summary>A GM-initiated intervention that is not necessarily a response to a participant action.</summary>
public enum GameMasterInterventionKind
{
    Ruling,
    Retcon,
    ContinuityCorrection,
    SafetyPause,
    SessionDirection,
    Other
}

/// <summary>An attributed, append-only GM intervention with distinct private and participant-facing text.</summary>
public sealed record GameMasterInterventionRecord
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid CampaignId { get; init; }
    public Guid? CampaignSessionId { get; init; }
    public GameMasterInterventionKind Kind { get; init; } = GameMasterInterventionKind.Other;
    public string GameMaster { get; init; } = string.Empty;
    public string PrivateRationale { get; init; } = string.Empty;
    public string ParticipantSummary { get; init; } = string.Empty;
    public bool ParticipantSummaryVisible { get; init; }
    public DateTimeOffset RecordedAtUtc { get; init; } = DateTimeOffset.UtcNow;
    public IReadOnlyList<CampaignAffectedRecordReference> AffectedRecords { get; init; } = Array.Empty<CampaignAffectedRecordReference>();
    public IReadOnlyList<Guid> ResultingCanonicalEventIds { get; init; } = Array.Empty<Guid>();
    public Guid? SupersedesInterventionId { get; init; }
}

public sealed partial class StoryWorkspace
{
    private readonly List<ParticipantActionAdjudication> _participantActionAdjudications = [];
    private readonly List<GameMasterInterventionRecord> _gameMasterInterventions = [];

    /// <summary>Append-only GM adjudications; existing decisions are superseded, never edited.</summary>
    public IReadOnlyList<ParticipantActionAdjudication> ParticipantActionAdjudications => _participantActionAdjudications.AsReadOnly();

    /// <summary>Append-only GM-initiated interventions.</summary>
    public IReadOnlyList<GameMasterInterventionRecord> GameMasterInterventions => _gameMasterInterventions.AsReadOnly();

    public void AddParticipantActionAdjudication(ParticipantActionAdjudication item)
    {
        ArgumentNullException.ThrowIfNull(item);
        EnsureUnique(_participantActionAdjudications.Select(x => x.Id), item.Id, nameof(item));
        if (!Enum.IsDefined(item.Decision))
            throw new ArgumentOutOfRangeException(nameof(item), item.Decision, "Adjudication decision must be defined.");
        if (string.IsNullOrWhiteSpace(item.GameMaster) || string.IsNullOrWhiteSpace(item.Rationale))
            throw new ArgumentException("An adjudication requires GM attribution and a private rationale.", nameof(item));
        if (item.ParticipantSummaryVisible && string.IsNullOrWhiteSpace(item.ParticipantSummary))
            throw new ArgumentException("A visible participant summary must contain text.", nameof(item));
        if (item.RecordedAtUtc == default || item.RecordedAtUtc.Offset != TimeSpan.Zero)
            throw new ArgumentException("An adjudication timestamp must be a non-default UTC timestamp.", nameof(item));

        var campaign = _campaigns.FirstOrDefault(x => x.Id == item.CampaignId)
            ?? throw new KeyNotFoundException($"Campaign '{item.CampaignId}' does not exist.");
        if (!_participantActions.Any(x => x.Id == item.ParticipantActionId && x.CampaignId == item.CampaignId))
            throw new KeyNotFoundException("The participant action must belong to the adjudication campaign.");
        if (item.CampaignSessionId is Guid sessionId &&
            !_campaignSessions.Any(x => x.Id == sessionId && x.CampaignId == item.CampaignId))
            throw new KeyNotFoundException("The adjudication session must belong to the same campaign.");
        if (item.Decision == ParticipantActionDecisionKind.AcceptedIntoCanon)
        {
            if (item.CanonicalStoryEventId is not Guid eventId ||
                !_events.Any(x => x.Id == eventId && x.Status == CanonStatus.Accepted) || !campaign.EventIds.Contains(eventId))
                throw new InvalidOperationException("An accepted adjudication must link an existing StoryEvent already included in the campaign's event set.");
        }
        else if (item.CanonicalStoryEventId is not null)
        {
            throw new InvalidOperationException("Only an accepted-into-canon adjudication may link a canonical StoryEvent.");
        }

        if (item.SupersedesAdjudicationId is Guid previousId)
        {
            var previous = _participantActionAdjudications.FirstOrDefault(x => x.Id == previousId)
                ?? throw new KeyNotFoundException("The adjudication being superseded must already exist.");
            if (previous.CampaignId != item.CampaignId || previous.ParticipantActionId != item.ParticipantActionId)
                throw new InvalidOperationException("An adjudication may only supersede a decision for the same action in the same campaign.");
            if (_participantActionAdjudications.Any(x => x.SupersedesAdjudicationId == previousId))
                throw new InvalidOperationException("That adjudication has already been superseded.");
            var alreadySuperseded = _participantActionAdjudications
                .Where(x => x.SupersedesAdjudicationId is not null)
                .Select(x => x.SupersedesAdjudicationId!.Value).ToHashSet();
            var otherCurrent = _participantActionAdjudications.Any(x =>
                x.ParticipantActionId == item.ParticipantActionId &&
                x.Id != previousId && !alreadySuperseded.Contains(x.Id));
            if (otherCurrent)
                throw new InvalidOperationException("The prior current adjudication must be the only unsuperseded decision for this action.");
        }
        else
        {
            var alreadySuperseded = _participantActionAdjudications
                .Where(x => x.SupersedesAdjudicationId is not null)
                .Select(x => x.SupersedesAdjudicationId!.Value).ToHashSet();
            if (_participantActionAdjudications.Any(x =>
                x.ParticipantActionId == item.ParticipantActionId && !alreadySuperseded.Contains(x.Id)))
                throw new InvalidOperationException("A later adjudication must explicitly identify the current decision it supersedes.");
        }

        ValidateAffectedRecords(item.CampaignId, item.AffectedRecords);
        _participantActionAdjudications.Add(item with { AffectedRecords = Array.AsReadOnly(item.AffectedRecords.ToArray()) });
    }

    public void AddGameMasterIntervention(GameMasterInterventionRecord item)
    {
        ArgumentNullException.ThrowIfNull(item);
        EnsureUnique(_gameMasterInterventions.Select(x => x.Id), item.Id, nameof(item));
        if (!Enum.IsDefined(item.Kind))
            throw new ArgumentOutOfRangeException(nameof(item), item.Kind, "Intervention kind must be defined.");
        if (string.IsNullOrWhiteSpace(item.GameMaster) || string.IsNullOrWhiteSpace(item.PrivateRationale))
            throw new ArgumentException("A GM intervention requires attribution and a private rationale.", nameof(item));
        if (item.ParticipantSummaryVisible && string.IsNullOrWhiteSpace(item.ParticipantSummary))
            throw new ArgumentException("A visible participant summary must contain text.", nameof(item));
        if (item.RecordedAtUtc == default || item.RecordedAtUtc.Offset != TimeSpan.Zero)
            throw new ArgumentException("An intervention timestamp must be a non-default UTC timestamp.", nameof(item));
        if (!_campaigns.Any(x => x.Id == item.CampaignId))
            throw new KeyNotFoundException($"Campaign '{item.CampaignId}' does not exist.");
        if (item.CampaignSessionId is Guid sessionId &&
            !_campaignSessions.Any(x => x.Id == sessionId && x.CampaignId == item.CampaignId))
            throw new KeyNotFoundException("The intervention session must belong to the same campaign.");
        ValidateAffectedRecords(item.CampaignId, item.AffectedRecords);
        var campaign = _campaigns.First(x => x.Id == item.CampaignId);
        if (item.ResultingCanonicalEventIds.Any(eventId =>
            !_events.Any(storyEvent => storyEvent.Id == eventId && storyEvent.Status == CanonStatus.Accepted) || !campaign.EventIds.Contains(eventId)))
            throw new InvalidOperationException("Every resulting canonical event must already exist and belong to the intervention campaign.");
        if (item.ResultingCanonicalEventIds.Distinct().Count() != item.ResultingCanonicalEventIds.Count)
            throw new ArgumentException("Resulting canonical event IDs must be unique.", nameof(item));
        if (item.SupersedesInterventionId is Guid previousId)
        {
            var previous = _gameMasterInterventions.FirstOrDefault(x => x.Id == previousId)
                ?? throw new KeyNotFoundException("The intervention being superseded must already exist.");
            if (previous.CampaignId != item.CampaignId)
                throw new InvalidOperationException("An intervention may only supersede a record in the same campaign.");
            if (_gameMasterInterventions.Any(x => x.SupersedesInterventionId == previousId))
                throw new InvalidOperationException("That intervention has already been superseded.");
        }
        _gameMasterInterventions.Add(item with
        {
            AffectedRecords = Array.AsReadOnly(item.AffectedRecords.ToArray()),
            ResultingCanonicalEventIds = Array.AsReadOnly(item.ResultingCanonicalEventIds.ToArray())
        });
    }

    private void ValidateAffectedRecords(Guid campaignId, IReadOnlyCollection<CampaignAffectedRecordReference> references)
    {
        foreach (var reference in references)
        {
            var exists = reference.Kind switch
            {
                CampaignAffectedRecordKind.Campaign => _campaigns.Any(x => x.Id == reference.RecordId && x.Id == campaignId),
                CampaignAffectedRecordKind.CampaignSession => _campaignSessions.Any(x => x.Id == reference.RecordId && x.CampaignId == campaignId),
                CampaignAffectedRecordKind.ParticipantAction => _participantActions.Any(x => x.Id == reference.RecordId && x.CampaignId == campaignId),
                CampaignAffectedRecordKind.StoryEvent => _events.Any(x => x.Id == reference.RecordId) && _campaigns.Any(x => x.Id == campaignId && x.EventIds.Contains(reference.RecordId)),
                CampaignAffectedRecordKind.Character => _characters.Any(x => x.Id == reference.RecordId) &&
                    _campaigns.Any(x => x.Id == campaignId && x.ParticipantCharacterIds.Contains(reference.RecordId)),
                CampaignAffectedRecordKind.Scene => _scenes.Any(x => x.Id == reference.RecordId) &&
                    _campaigns.Any(x => x.Id == campaignId && x.SceneIds.Contains(reference.RecordId)),
                CampaignAffectedRecordKind.Adventure => _adventures.Any(x => x.Id == reference.RecordId && x.CampaignId == campaignId),
                CampaignAffectedRecordKind.Quest => _quests.Any(x => x.Id == reference.RecordId && x.CampaignId == campaignId),
                CampaignAffectedRecordKind.QuestObjective => _questObjectives.Any(x => x.Id == reference.RecordId && x.CampaignId == campaignId),
                _ => false
            };
            if (!exists)
                throw new KeyNotFoundException($"Affected record '{reference.RecordId}' of kind '{reference.Kind}' is missing or outside campaign '{campaignId}'.");
        }
        if (references.Any(x => !Enum.IsDefined(x.Kind)) ||
            references.Select(x => (x.Kind, x.RecordId)).Distinct().Count() != references.Count)
            throw new ArgumentException("Affected-record references must use defined kinds and unique typed identities.", nameof(references));
    }
}
