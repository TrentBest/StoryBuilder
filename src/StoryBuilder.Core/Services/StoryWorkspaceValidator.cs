using System.Security.Cryptography;
using System.Text;
using StoryBuilder.Core.Models;

namespace StoryBuilder.Core.Services;

/// <summary>
/// Checks cross-record references after a workspace has been assembled or restored.
/// Validation is non-mutating: it reports broken links rather than guessing replacements.
/// </summary>
public static class StoryWorkspaceValidator
{
    public static IReadOnlyList<WorkspaceIntegrityIssue> Validate(StoryWorkspace workspace)
    {
        ArgumentNullException.ThrowIfNull(workspace);
        var issues = new List<WorkspaceIntegrityIssue>();
        var timelines = workspace.Timelines.Select(x => x.Id).ToHashSet();
        var planningPoints = workspace.PlanningPoints.Select(x => x.Id).ToHashSet();
        var events = workspace.Events.Select(x => x.Id).ToHashSet();
        var characters = workspace.Characters.Select(x => x.Id).ToHashSet();
        var organizations = workspace.Organizations.Select(x => x.Id).ToHashSet();
        var places = workspace.Places.Select(x => x.Id).ToHashSet();
        var scenes = workspace.Scenes.Select(x => x.Id).ToHashSet();
        var manuscripts = workspace.Manuscripts.Select(x => x.Id).ToHashSet();
        var publishedEditions = workspace.PublishedEditions.Select(x => x.Id).ToHashSet();
        var publicationOutlets = workspace.PublicationOutlets.Select(x => x.Id).ToHashSet();
        var inWorldPublicationEditions = workspace.InWorldPublicationEditions.Select(x => x.Id).ToHashSet();
        var sources = workspace.Sources.Select(x => x.Id).ToHashSet();
        var campaigns = workspace.Campaigns.Select(x => x.Id).ToHashSet();
        var adventures = workspace.Adventures.Select(x => x.Id).ToHashSet();
        var quests = workspace.Quests.Select(x => x.Id).ToHashSet();
        var campaignSessions = workspace.CampaignSessions.Select(x => x.Id).ToHashSet();
        var premises = workspace.Premises.Select(x => x.Id).ToHashSet();
        var claims = workspace.HistoricalClaims.Select(x => x.Id).ToHashSet();
        var knowledgeRecords = workspace.ObserverKnowledge.Select(x => x.Id).ToHashSet();
        var participantActions = workspace.ParticipantActions.Select(x => x.Id).ToHashSet();
        var continuityIssues = workspace.ContinuityIssues.Select(x => x.Id).ToHashSet();
        var visualAssets = workspace.VisualAssets.Select(x => x.Id).ToHashSet();
        var visualAssetRevisions = workspace.VisualAssets.SelectMany(item => item.Revisions).Select(item => item.Id).ToHashSet();
        var knownRecords = timelines.Concat(planningPoints).Concat(events).Concat(characters)
            .Concat(scenes).Concat(manuscripts).Concat(publishedEditions).Concat(publicationOutlets).Concat(inWorldPublicationEditions).Concat(sources).Concat(campaigns).Concat(premises)
            .Concat(claims).Concat(knowledgeRecords).Concat(participantActions).Concat(continuityIssues).Concat(places).Concat(organizations)
            .Concat(workspace.OrganizationRelationships.Select(item => item.Id)).Concat(visualAssets)
            .Concat(adventures).Concat(quests).Concat(workspace.QuestObjectives.Select(x => x.Id)).Concat(campaignSessions)
            .Concat(workspace.VisualAssets.SelectMany(item => item.Revisions).Select(item => item.Id))
            .Concat(workspace.VisualAssetReviews.Select(item => item.Id))
            .Concat(workspace.Manuscripts.SelectMany(item => item.Sections).Select(item => item.Id))
            .Concat(workspace.Scenes.SelectMany(item => item.Beats).Select(item => item.Id))
            .Concat(workspace.Scenes.SelectMany(item => item.Beats).SelectMany(item => item.TextAlternatives).Select(item => item.Id))
            .Concat(workspace.Scenes.SelectMany(item => item.Beats).SelectMany(item => item.MediaReferences).Select(item => item.Id))
            .Append(workspace.Experience.Id)
            .Concat(workspace.Experience.Decisions.Select(item => item.Id))
            .Concat(workspace.ExperienceContainers.Select(item => item.Id))
            .Concat(workspace.ExperienceContainers.SelectMany(item => item.ContentReferences).Select(item => item.Id))
            .Concat(workspace.SourceArtifacts.Select(item => item.Id))
            .Concat(workspace.SourceArtifactRevisions.Select(item => item.Id))
            .Concat(workspace.SourceLocators.Select(item => item.Id))
            .Concat(workspace.SourceRedactions.Select(item => item.Id))
            .Concat(workspace.SourceAssertions.Select(item => item.Id))
            .Concat(workspace.EvidenceReviewEntries.Select(item => item.Id))
            .Concat(workspace.InvestigativeClaims.Select(item => item.Id))
            .Concat(workspace.InvestigativeEntities.Select(item => item.Id))
            .Concat(workspace.InvestigativeEntityAliases.Select(item => item.Id)).ToHashSet();

        void Missing(string ownerType, Guid ownerId, string relationship, Guid targetId, HashSet<Guid> targetIds)
        {
            if (!targetIds.Contains(targetId))
                issues.Add(new WorkspaceIntegrityIssue(ownerType, ownerId, relationship, targetId,
                    $"'{ownerType}' record '{ownerId}' references missing {relationship} record '{targetId}'."));
        }

        // IDs are the identity boundary used by every relationship in a workspace.
        // A HashSet alone would silently collapse duplicate IDs and let ambiguous records persist.
        void DuplicateIds<T>(IEnumerable<T> records, Func<T, Guid> getId, string recordType)
        {
            foreach (var duplicate in records.GroupBy(getId).Where(group => group.Count() > 1))
                issues.Add(new WorkspaceIntegrityIssue(recordType, duplicate.Key, "duplicate identity",
                    duplicate.Key, $"'{recordType}' contains {duplicate.Count()} records with duplicate ID '{duplicate.Key}'."));
        }

        DuplicateIds(new[] { workspace.Experience }, item => item.Id, nameof(ExperienceDefinition));
        DuplicateIds(workspace.Experience.Decisions, item => item.Id, nameof(DesignDecision));
        DuplicateIds(workspace.Timelines, item => item.Id, nameof(TimelineDefinition));
        DuplicateIds(workspace.PlanningPoints, item => item.Id, nameof(TimelinePlanningPoint));
        DuplicateIds(workspace.Events, item => item.Id, nameof(StoryEvent));
        DuplicateIds(workspace.Characters, item => item.Id, nameof(CharacterProfile));
        DuplicateIds(workspace.Organizations, item => item.Id, nameof(OrganizationRecord));
        DuplicateIds(workspace.OrganizationRelationships, item => item.Id, nameof(OrganizationRelationshipRecord));
        DuplicateIds(workspace.Places, item => item.Id, nameof(PlaceRecord));
        DuplicateIds(workspace.Scenes, item => item.Id, nameof(SceneRecord));
        DuplicateIds(workspace.Scenes, item => item.RevisionId, "SceneRevision");
        DuplicateIds(workspace.Scenes.SelectMany(item => item.Beats).SelectMany(item => item.TextAlternatives),
            item => item.Id, nameof(SceneBeatTextAlternative));
        DuplicateIds(workspace.Scenes.SelectMany(item => item.Beats).SelectMany(item => item.MediaReferences),
            item => item.Id, nameof(SceneBeatMediaReference));
        DuplicateIds(workspace.Manuscripts, item => item.Id, nameof(ManuscriptEdition));
        DuplicateIds(workspace.PublishedEditions, item => item.Id, nameof(PublishedBookEdition));
        DuplicateIds(workspace.PublicationOutlets, item => item.Id, nameof(PublicationOutlet));
        DuplicateIds(workspace.InWorldPublicationEditions, item => item.Id, nameof(InWorldPublicationEdition));
        DuplicateIds(workspace.Premises, item => item.Id, nameof(StoryPremise));
        DuplicateIds(workspace.Sources, item => item.Id, nameof(SourceRecord));
        DuplicateIds(workspace.Campaigns, item => item.Id, nameof(CampaignRecord));
        DuplicateIds(workspace.Adventures, item => item.Id, nameof(AdventureRecord));
        DuplicateIds(workspace.Quests, item => item.Id, nameof(QuestRecord));
        DuplicateIds(workspace.QuestObjectives, item => item.Id, nameof(QuestObjectiveRecord));
        DuplicateIds(workspace.CampaignSessions, item => item.Id, nameof(CampaignSessionRecord));
        DuplicateIds(workspace.CampaignSessionJournal, item => item.Id, nameof(CampaignSessionJournalEntry));
        DuplicateIds(workspace.ParticipantActionAdjudications, item => item.Id, nameof(ParticipantActionAdjudication));
        DuplicateIds(workspace.GameMasterInterventions, item => item.Id, nameof(GameMasterInterventionRecord));
        DuplicateIds(workspace.HistoricalClaims, item => item.Id, nameof(HistoricalClaim));
        DuplicateIds(workspace.ObserverKnowledge, item => item.Id, nameof(ObserverKnowledgeRecord));
        DuplicateIds(workspace.ParticipantActions, item => item.Id, nameof(ParticipantAction));
        DuplicateIds(workspace.ContinuityIssues, item => item.Id, nameof(ContinuityIssue));
        DuplicateIds(workspace.VisualAssets, item => item.Id, nameof(VisualAssetRecord));
        DuplicateIds(workspace.VisualAssets.SelectMany(item => item.Revisions), item => item.Id, nameof(VisualAssetRevision));
        DuplicateIds(workspace.VisualAssetReviews, item => item.Id, nameof(VisualAssetReview));
        DuplicateIds(workspace.ExperienceContainers.SelectMany(item => item.ContentReferences), item => item.Id, nameof(ExperienceContentReference));
        DuplicateIds(workspace.SourceArtifacts, item => item.Id, nameof(SourceArtifactRecord));
        DuplicateIds(workspace.SourceArtifactRevisions, item => item.Id, nameof(SourceArtifactRevision));
        DuplicateIds(workspace.SourceLocators, item => item.Id, nameof(SourceLocator));
        DuplicateIds(workspace.SourceRedactions, item => item.Id, nameof(SourceRedactionAnnotation));
        DuplicateIds(workspace.SourceAssertions, item => item.Id, nameof(SourceAssertion));
        DuplicateIds(workspace.EvidenceReviewEntries, item => item.Id, nameof(EvidenceReviewEntry));
        DuplicateIds(workspace.InvestigativeClaims, item => item.Id, nameof(InvestigativeClaim));
        DuplicateIds(workspace.InvestigativeEntities, item => item.Id, nameof(InvestigativeEntity));
        DuplicateIds(workspace.InvestigativeEntityAliases, item => item.Id, nameof(InvestigativeEntityAlias));
        DuplicateIds(workspace.Manuscripts.SelectMany(item => item.Sections), item => item.Id, nameof(ManuscriptSection));
        DuplicateIds(workspace.Scenes.SelectMany(item => item.Beats), item => item.Id, nameof(SceneBeat));

        void ValidateCanonStatuses<T>(IEnumerable<T> records, Func<T, Guid> getId, Func<T, CanonStatus> getStatus, string recordType)
        {
            foreach (var record in records)
                if (!Enum.IsDefined(getStatus(record)))
                    issues.Add(new WorkspaceIntegrityIssue(recordType, getId(record), "canon status", getId(record),
                        $"'{recordType}' record '{getId(record)}' has an undefined canon status."));
        }

        ValidateCanonStatuses(workspace.Experience.Decisions, item => item.Id, item => item.Status, nameof(DesignDecision));
        ValidateCanonStatuses(workspace.HistoricalClaims, item => item.Id, item => item.Status, nameof(HistoricalClaim));
        ValidateCanonStatuses(workspace.Events, item => item.Id, item => item.Status, nameof(StoryEvent));
        ValidateCanonStatuses(workspace.Organizations, item => item.Id, item => item.Status, nameof(OrganizationRecord));
        ValidateCanonStatuses(workspace.OrganizationRelationships, item => item.Id, item => item.Status, nameof(OrganizationRelationshipRecord));
        ValidateCanonStatuses(workspace.Campaigns, item => item.Id, item => item.Status, nameof(CampaignRecord));
        ValidateCanonStatuses(workspace.Adventures, item => item.Id, item => item.Status, nameof(AdventureRecord));
        ValidateCanonStatuses(workspace.Quests, item => item.Id, item => item.Status, nameof(QuestRecord));
        ValidateCanonStatuses(workspace.QuestObjectives, item => item.Id, item => item.Status, nameof(QuestObjectiveRecord));
        ValidateCanonStatuses(workspace.ParticipantActions, item => item.Id, item => item.Status, nameof(ParticipantAction));
        ValidateCanonStatuses(workspace.ContinuityIssues, item => item.Id, item => item.Status, nameof(ContinuityIssue));
        ValidateCanonStatuses(workspace.Premises, item => item.Id, item => item.Status, nameof(StoryPremise));

        // IDs are workspace-wide identities. Per-collection checks above catch duplicates
        // within a type; this catches a GUID reused by different record types, which would
        // make generic related-record links ambiguous.
        var typedIds = new List<(Guid Id, string Type)>();
        typedIds.Add((workspace.Experience.Id, nameof(ExperienceDefinition)));
        typedIds.AddRange(workspace.Experience.Decisions.Select(item => (item.Id, nameof(DesignDecision))));
        typedIds.AddRange(workspace.Timelines.Select(item => (item.Id, nameof(TimelineDefinition))));
        typedIds.AddRange(workspace.PlanningPoints.Select(item => (item.Id, nameof(TimelinePlanningPoint))));
        typedIds.AddRange(workspace.Events.Select(item => (item.Id, nameof(StoryEvent))));
        typedIds.AddRange(workspace.Characters.Select(item => (item.Id, nameof(CharacterProfile))));
        typedIds.AddRange(workspace.Organizations.Select(item => (item.Id, nameof(OrganizationRecord))));
        typedIds.AddRange(workspace.OrganizationRelationships.Select(item => (item.Id, nameof(OrganizationRelationshipRecord))));
        typedIds.AddRange(workspace.Places.Select(item => (item.Id, nameof(PlaceRecord))));
        typedIds.AddRange(workspace.Scenes.Select(item => (item.Id, nameof(SceneRecord))));
        typedIds.AddRange(workspace.Scenes.SelectMany(item => item.Beats).Select(item => (item.Id, nameof(SceneBeat))));
        typedIds.AddRange(workspace.Scenes.SelectMany(item => item.Beats).SelectMany(item => item.TextAlternatives).Select(item => (item.Id, nameof(SceneBeatTextAlternative))));
        typedIds.AddRange(workspace.Scenes.SelectMany(item => item.Beats).SelectMany(item => item.MediaReferences).Select(item => (item.Id, nameof(SceneBeatMediaReference))));
        typedIds.AddRange(workspace.Manuscripts.Select(item => (item.Id, nameof(ManuscriptEdition))));
        typedIds.AddRange(workspace.PublishedEditions.Select(item => (item.Id, nameof(PublishedBookEdition))));
        typedIds.AddRange(workspace.PublicationOutlets.Select(item => (item.Id, nameof(PublicationOutlet))));
        typedIds.AddRange(workspace.InWorldPublicationEditions.Select(item => (item.Id, nameof(InWorldPublicationEdition))));
        typedIds.AddRange(workspace.Manuscripts.SelectMany(item => item.Sections).Select(item => (item.Id, nameof(ManuscriptSection))));
        typedIds.AddRange(workspace.Sources.Select(item => (item.Id, nameof(SourceRecord))));
        typedIds.AddRange(workspace.Campaigns.Select(item => (item.Id, nameof(CampaignRecord))));
        typedIds.AddRange(workspace.Adventures.Select(item => (item.Id, nameof(AdventureRecord))));
        typedIds.AddRange(workspace.Quests.Select(item => (item.Id, nameof(QuestRecord))));
        typedIds.AddRange(workspace.QuestObjectives.Select(item => (item.Id, nameof(QuestObjectiveRecord))));
        typedIds.AddRange(workspace.CampaignSessions.Select(item => (item.Id, nameof(CampaignSessionRecord))));
        typedIds.AddRange(workspace.CampaignSessionJournal.Select(item => (item.Id, nameof(CampaignSessionJournalEntry))));
        typedIds.AddRange(workspace.ParticipantActionAdjudications.Select(item => (item.Id, nameof(ParticipantActionAdjudication))));
        typedIds.AddRange(workspace.GameMasterInterventions.Select(item => (item.Id, nameof(GameMasterInterventionRecord))));
        typedIds.AddRange(workspace.Premises.Select(item => (item.Id, nameof(StoryPremise))));
        typedIds.AddRange(workspace.HistoricalClaims.Select(item => (item.Id, nameof(HistoricalClaim))));
        typedIds.AddRange(workspace.ObserverKnowledge.Select(item => (item.Id, nameof(ObserverKnowledgeRecord))));
        typedIds.AddRange(workspace.ParticipantActions.Select(item => (item.Id, nameof(ParticipantAction))));
        typedIds.AddRange(workspace.ContinuityIssues.Select(item => (item.Id, nameof(ContinuityIssue))));
        typedIds.AddRange(workspace.VisualAssets.Select(item => (item.Id, nameof(VisualAssetRecord))));
        typedIds.AddRange(workspace.VisualAssets.SelectMany(item => item.Revisions).Select(item => (item.Id, nameof(VisualAssetRevision))));
        typedIds.AddRange(workspace.VisualAssetReviews.Select(item => (item.Id, nameof(VisualAssetReview))));
        typedIds.AddRange(workspace.ExperienceContainers.Select(item => (item.Id, nameof(ExperienceContainerRecord))));
        typedIds.AddRange(workspace.ExperienceContainers.SelectMany(item => item.ContentReferences)
            .Select(item => (item.Id, nameof(ExperienceContentReference))));
        typedIds.AddRange(workspace.SourceArtifacts.Select(item => (item.Id, nameof(SourceArtifactRecord))));
        typedIds.AddRange(workspace.SourceArtifactRevisions.Select(item => (item.Id, nameof(SourceArtifactRevision))));
        typedIds.AddRange(workspace.SourceLocators.Select(item => (item.Id, nameof(SourceLocator))));
        typedIds.AddRange(workspace.SourceRedactions.Select(item => (item.Id, nameof(SourceRedactionAnnotation))));
        typedIds.AddRange(workspace.SourceAssertions.Select(item => (item.Id, nameof(SourceAssertion))));
        typedIds.AddRange(workspace.EvidenceReviewEntries.Select(item => (item.Id, nameof(EvidenceReviewEntry))));
        typedIds.AddRange(workspace.InvestigativeClaims.Select(item => (item.Id, nameof(InvestigativeClaim))));
        typedIds.AddRange(workspace.InvestigativeEntities.Select(item => (item.Id, nameof(InvestigativeEntity))));
        typedIds.AddRange(workspace.InvestigativeEntityAliases.Select(item => (item.Id, nameof(InvestigativeEntityAlias))));

        foreach (var collision in typedIds.GroupBy(item => item.Id)
            .Where(group => group.Select(item => item.Type).Distinct().Count() > 1))
        {
            var types = string.Join(", ", collision.Select(item => item.Type).Distinct().OrderBy(type => type));
            issues.Add(new WorkspaceIntegrityIssue("Workspace", collision.Key, "cross-type duplicate identity",
                collision.Key, $"Workspace ID '{collision.Key}' is reused across record types: {types}."));
        }


        var adjudicationsById = workspace.ParticipantActionAdjudications.GroupBy(item => item.Id).ToDictionary(group => group.Key, group => group.First());
        var supersededIds = workspace.ParticipantActionAdjudications
            .Where(item => item.SupersedesAdjudicationId is not null)
            .Select(item => item.SupersedesAdjudicationId!.Value).ToHashSet();
        foreach (var adjudication in workspace.ParticipantActionAdjudications)
        {
            Missing(nameof(ParticipantActionAdjudication), adjudication.Id, "campaign", adjudication.CampaignId, campaigns);
            Missing(nameof(ParticipantActionAdjudication), adjudication.Id, "participant action", adjudication.ParticipantActionId, participantActions);
            if (!Enum.IsDefined(adjudication.Decision) || string.IsNullOrWhiteSpace(adjudication.GameMaster) ||
                string.IsNullOrWhiteSpace(adjudication.Rationale) || adjudication.RecordedAtUtc == default ||
                adjudication.RecordedAtUtc.Offset != TimeSpan.Zero)
                issues.Add(new WorkspaceIntegrityIssue(nameof(ParticipantActionAdjudication), adjudication.Id, "decision metadata",
                    adjudication.Id, "An adjudication requires a defined decision, GM attribution, rationale, and UTC timestamp."));
            if (adjudication.CampaignSessionId is Guid sessionId)
                Missing(nameof(ParticipantActionAdjudication), adjudication.Id, "campaign session", sessionId, campaignSessions);
            if (adjudication.Decision == ParticipantActionDecisionKind.AcceptedIntoCanon)
            {
                if (adjudication.CanonicalStoryEventId is not Guid canonicalEventId)
                    issues.Add(new WorkspaceIntegrityIssue(nameof(ParticipantActionAdjudication), adjudication.Id, "canonical event",
                        adjudication.Id, "An accepted adjudication must link a canonical StoryEvent."));
                else
                {
                    Missing(nameof(ParticipantActionAdjudication), adjudication.Id, "canonical event", canonicalEventId, events);
                    if (!workspace.Events.Any(item => item.Id == canonicalEventId && item.Status == CanonStatus.Accepted))
                        issues.Add(new WorkspaceIntegrityIssue(nameof(ParticipantActionAdjudication), adjudication.Id, "canonical event status",
                            canonicalEventId, "The accepted StoryEvent must itself have Accepted canon status."));
                    if (!workspace.Campaigns.Any(item => item.Id == adjudication.CampaignId && item.EventIds.Contains(canonicalEventId)))
                        issues.Add(new WorkspaceIntegrityIssue(nameof(ParticipantActionAdjudication), adjudication.Id, "campaign event ownership",
                            canonicalEventId, "The accepted StoryEvent must be included in the adjudication's campaign event set."));
                }
            }
            else if (adjudication.CanonicalStoryEventId is not null)
                issues.Add(new WorkspaceIntegrityIssue(nameof(ParticipantActionAdjudication), adjudication.Id, "unexpected canonical event",
                    adjudication.CanonicalStoryEventId.Value, "Only an accepted adjudication may link a canonical StoryEvent."));

            if (adjudication.SupersedesAdjudicationId is Guid priorId)
            {
                if (!adjudicationsById.TryGetValue(priorId, out var prior))
                    issues.Add(new WorkspaceIntegrityIssue(nameof(ParticipantActionAdjudication), adjudication.Id, "superseded adjudication",
                        priorId, "The superseded adjudication does not exist."));
                else if (prior.CampaignId != adjudication.CampaignId || prior.ParticipantActionId != adjudication.ParticipantActionId)
                    issues.Add(new WorkspaceIntegrityIssue(nameof(ParticipantActionAdjudication), adjudication.Id, "supersession ownership",
                        priorId, "A decision may only supersede an adjudication for the same action and campaign."));
            }

            if (adjudication.ParticipantSummaryVisible && string.IsNullOrWhiteSpace(adjudication.ParticipantSummary))
                issues.Add(new WorkspaceIntegrityIssue(nameof(ParticipantActionAdjudication), adjudication.Id, "participant summary",
                    adjudication.Id, "A visible participant summary must contain text."));
            foreach (var reference in adjudication.AffectedRecords)
                if (!CampaignAffectedRecordExists(workspace, adjudication.CampaignId, reference))
                    issues.Add(new WorkspaceIntegrityIssue(nameof(ParticipantActionAdjudication), adjudication.Id, "affected record",
                        reference.RecordId, "An affected-record reference is missing or outside the owning campaign."));
            if (adjudication.AffectedRecords.Select(item => (item.Kind, item.RecordId)).Distinct().Count() != adjudication.AffectedRecords.Count)
                issues.Add(new WorkspaceIntegrityIssue(nameof(ParticipantActionAdjudication), adjudication.Id, "duplicate affected record",
                    adjudication.Id, "An adjudication contains duplicate typed affected-record references."));
        }

        foreach (var group in workspace.ParticipantActionAdjudications.GroupBy(item => item.ParticipantActionId))
        {
            var currentCount = group.Count(item => !supersededIds.Contains(item.Id));
            if (currentCount > 1)
                issues.Add(new WorkspaceIntegrityIssue(nameof(ParticipantActionAdjudication), group.Key, "multiple current decisions",
                    group.Key, "A participant action has more than one unsuperseded adjudication."));
        }
        foreach (var duplicateSuccessor in workspace.ParticipantActionAdjudications
            .Where(item => item.SupersedesAdjudicationId is not null)
            .GroupBy(item => item.SupersedesAdjudicationId))
            if (duplicateSuccessor.Count() > 1)
                issues.Add(new WorkspaceIntegrityIssue(nameof(ParticipantActionAdjudication), duplicateSuccessor.Key!.Value,
                    "multiple superseding adjudications", duplicateSuccessor.Key.Value,
                    "An adjudication cannot be superseded by more than one later decision."));

        var interventionsById = workspace.GameMasterInterventions.GroupBy(item => item.Id)
            .ToDictionary(group => group.Key, group => group.First());
        foreach (var intervention in workspace.GameMasterInterventions)
        {
            Missing(nameof(GameMasterInterventionRecord), intervention.Id, "campaign", intervention.CampaignId, campaigns);
            if (intervention.CampaignSessionId is Guid sessionId)
                Missing(nameof(GameMasterInterventionRecord), intervention.Id, "campaign session", sessionId, campaignSessions);
            if (!Enum.IsDefined(intervention.Kind) || string.IsNullOrWhiteSpace(intervention.GameMaster) ||
                string.IsNullOrWhiteSpace(intervention.PrivateRationale) || intervention.RecordedAtUtc == default ||
                intervention.RecordedAtUtc.Offset != TimeSpan.Zero)
                issues.Add(new WorkspaceIntegrityIssue(nameof(GameMasterInterventionRecord), intervention.Id, "intervention metadata",
                    intervention.Id, "A GM intervention requires a defined kind, attribution, private rationale, and UTC timestamp."));
            foreach (var reference in intervention.AffectedRecords)
                if (!CampaignAffectedRecordExists(workspace, intervention.CampaignId, reference))
                    issues.Add(new WorkspaceIntegrityIssue(nameof(GameMasterInterventionRecord), intervention.Id, "affected record",
                        reference.RecordId, "An affected-record reference is missing or outside the owning campaign."));
            if (intervention.AffectedRecords.Select(item => (item.Kind, item.RecordId)).Distinct().Count() != intervention.AffectedRecords.Count)
                issues.Add(new WorkspaceIntegrityIssue(nameof(GameMasterInterventionRecord), intervention.Id, "duplicate affected record",
                    intervention.Id, "An intervention contains duplicate typed affected-record references."));
            if (intervention.ParticipantSummaryVisible && string.IsNullOrWhiteSpace(intervention.ParticipantSummary))
                issues.Add(new WorkspaceIntegrityIssue(nameof(GameMasterInterventionRecord), intervention.Id, "participant summary",
                    intervention.Id, "A visible participant summary must contain text."));
            foreach (var eventId in intervention.ResultingCanonicalEventIds)
            {
                Missing(nameof(GameMasterInterventionRecord), intervention.Id, "resulting canonical event", eventId, events);
                if (!workspace.Events.Any(item => item.Id == eventId && item.Status == CanonStatus.Accepted))
                    issues.Add(new WorkspaceIntegrityIssue(nameof(GameMasterInterventionRecord), intervention.Id, "resulting event status",
                        eventId, "A resulting canonical event must have Accepted canon status."));
                if (!workspace.Campaigns.Any(item => item.Id == intervention.CampaignId && item.EventIds.Contains(eventId)))
                    issues.Add(new WorkspaceIntegrityIssue(nameof(GameMasterInterventionRecord), intervention.Id, "campaign event ownership",
                        eventId, "A resulting canonical event must belong to the intervention's campaign."));
            }
            if (intervention.ResultingCanonicalEventIds.Distinct().Count() != intervention.ResultingCanonicalEventIds.Count)
                issues.Add(new WorkspaceIntegrityIssue(nameof(GameMasterInterventionRecord), intervention.Id, "duplicate resulting event",
                    intervention.Id, "An intervention contains duplicate resulting canonical event IDs."));
            if (intervention.SupersedesInterventionId is Guid priorId)
            {
                if (!interventionsById.TryGetValue(priorId, out var prior))
                    issues.Add(new WorkspaceIntegrityIssue(nameof(GameMasterInterventionRecord), intervention.Id, "superseded intervention",
                        priorId, "The superseded intervention does not exist."));
                else if (prior.CampaignId != intervention.CampaignId)
                    issues.Add(new WorkspaceIntegrityIssue(nameof(GameMasterInterventionRecord), intervention.Id, "supersession ownership",
                        priorId, "An intervention may only supersede a record in the same campaign."));
            }
        }
        foreach (var duplicateSuccessor in workspace.GameMasterInterventions
            .Where(item => item.SupersedesInterventionId is not null)
            .GroupBy(item => item.SupersedesInterventionId))
            if (duplicateSuccessor.Count() > 1)
                issues.Add(new WorkspaceIntegrityIssue(nameof(GameMasterInterventionRecord), duplicateSuccessor.Key!.Value,
                    "multiple superseding interventions", duplicateSuccessor.Key.Value,
                    "An intervention cannot be superseded by more than one later intervention."));

        static bool CampaignAffectedRecordExists(StoryWorkspace source, Guid campaignId, CampaignAffectedRecordReference reference) =>
            reference.Kind switch
            {
                CampaignAffectedRecordKind.Campaign => source.Campaigns.Any(item => item.Id == campaignId && item.Id == reference.RecordId),
                CampaignAffectedRecordKind.CampaignSession => source.CampaignSessions.Any(item => item.Id == reference.RecordId && item.CampaignId == campaignId),
                CampaignAffectedRecordKind.ParticipantAction => source.ParticipantActions.Any(item => item.Id == reference.RecordId && item.CampaignId == campaignId),
                CampaignAffectedRecordKind.StoryEvent => source.Events.Any(item => item.Id == reference.RecordId) &&
                    source.Campaigns.Any(item => item.Id == campaignId && item.EventIds.Contains(reference.RecordId)),
                CampaignAffectedRecordKind.Character => source.Characters.Any(item => item.Id == reference.RecordId) &&
                    source.Campaigns.Any(item => item.Id == campaignId && item.ParticipantCharacterIds.Contains(reference.RecordId)),
                CampaignAffectedRecordKind.Scene => source.Scenes.Any(item => item.Id == reference.RecordId) &&
                    source.Campaigns.Any(item => item.Id == campaignId && item.SceneIds.Contains(reference.RecordId)),
                CampaignAffectedRecordKind.Adventure => source.Adventures.Any(item => item.Id == reference.RecordId && item.CampaignId == campaignId),
                CampaignAffectedRecordKind.Quest => source.Quests.Any(item => item.Id == reference.RecordId && item.CampaignId == campaignId),
                CampaignAffectedRecordKind.QuestObjective => source.QuestObjectives.Any(item => item.Id == reference.RecordId && item.CampaignId == campaignId),
                _ => false
            };

        foreach (var timeline in workspace.Timelines)
            if (timeline.ParentTimelineId is Guid parentId)
                Missing(nameof(TimelineDefinition), timeline.Id, "parent timeline", parentId, timelines);

        foreach (var place in workspace.Places)
            if (place.ParentPlaceId is Guid parentPlaceId)
                Missing(nameof(PlaceRecord), place.Id, "parent place", parentPlaceId, places);

        foreach (var point in workspace.PlanningPoints)
            Missing(nameof(TimelinePlanningPoint), point.Id, "timeline", point.TimelineId, timelines);

        foreach (var point in workspace.PlanningPoints)
        {
            foreach (var sceneId in point.RelatedSceneIds)
                Missing(nameof(TimelinePlanningPoint), point.Id, "related scene", sceneId, scenes);
            foreach (var eventId in point.RelatedEventIds)
                Missing(nameof(TimelinePlanningPoint), point.Id, "related event", eventId, events);
            if (point.PromotedEventId is Guid promotedEventId)
            {
                Missing(nameof(TimelinePlanningPoint), point.Id, "promoted event", promotedEventId, events);
                if (point.Status != TimelinePlanningStatus.Superseded)
                    issues.Add(new WorkspaceIntegrityIssue(nameof(TimelinePlanningPoint), point.Id, "promotion status", promotedEventId,
                        $"Planning point '{point.Id}' has a promoted event but is not marked Superseded."));
            }
        }

        // Character relationships are domain links, not merely vocabulary text.
        // Validate them against the workspace so imported/restored profiles cannot silently
        // point at characters that do not exist.
        foreach (var character in workspace.Characters)
        {
            foreach (var relationship in character.Relationships)
                Missing(nameof(CharacterProfile), character.Id, "related character",
                    relationship.TargetCharacterId, characters);
        }

        foreach (var organization in workspace.Organizations)
        {
            foreach (var sourceId in organization.SourceIds)
                Missing(nameof(OrganizationRecord), organization.Id, "source", sourceId, sources);
            if (organization.SourceIds.Distinct().Count() != organization.SourceIds.Count)
                issues.Add(new WorkspaceIntegrityIssue(nameof(OrganizationRecord), organization.Id, "duplicate source reference",
                    organization.Id, $"Organization '{organization.Id}' contains duplicate source references."));
        }

        foreach (var relationship in workspace.OrganizationRelationships)
        {
            if (!Enum.IsDefined(relationship.Kind))
                issues.Add(new WorkspaceIntegrityIssue(nameof(OrganizationRelationshipRecord), relationship.Id, "relationship kind",
                    relationship.Id, $"Organization relationship '{relationship.Id}' has an undefined kind."));
            Missing(nameof(OrganizationRelationshipRecord), relationship.Id, "source organization",
                relationship.SourceOrganizationId, organizations);
            Missing(nameof(OrganizationRelationshipRecord), relationship.Id, "target organization",
                relationship.TargetOrganizationId, organizations);
            if (relationship.SourceOrganizationId == relationship.TargetOrganizationId)
                issues.Add(new WorkspaceIntegrityIssue(nameof(OrganizationRelationshipRecord), relationship.Id, "self relationship",
                    relationship.SourceOrganizationId, "An organization relationship cannot target its own source organization."));
            foreach (var sourceId in relationship.SourceIds)
                Missing(nameof(OrganizationRelationshipRecord), relationship.Id, "source", sourceId, sources);
            if (relationship.SourceIds.Distinct().Count() != relationship.SourceIds.Count)
                issues.Add(new WorkspaceIntegrityIssue(nameof(OrganizationRelationshipRecord), relationship.Id, "duplicate source reference",
                    relationship.Id, $"Organization relationship '{relationship.Id}' contains duplicate source references."));
            if (string.IsNullOrWhiteSpace(relationship.Attribution))
                issues.Add(new WorkspaceIntegrityIssue(nameof(OrganizationRelationshipRecord), relationship.Id, "attribution",
                    relationship.Id, $"Organization relationship '{relationship.Id}' must preserve attribution."));
        }

        // Parent hierarchy and temporal succession are directed graphs that must remain acyclic.
        var cycleGraphs = new (string Name, (Guid Id, Guid From, Guid To)[] Edges)[]
        {
            ("ParentOf", workspace.OrganizationRelationships
                .Where(item => item.Kind == OrganizationRelationshipKind.ParentOf)
                .Select(item => (item.Id, item.SourceOrganizationId, item.TargetOrganizationId)).ToArray()),
            ("PredecessorOf/SuccessorOf", workspace.OrganizationRelationships
                .Where(item => item.Kind is OrganizationRelationshipKind.PredecessorOf or OrganizationRelationshipKind.SuccessorOf)
                .Select(item => item.Kind == OrganizationRelationshipKind.PredecessorOf
                    ? (item.Id, item.SourceOrganizationId, item.TargetOrganizationId)
                    : (item.Id, item.TargetOrganizationId, item.SourceOrganizationId)).ToArray())
        };

        foreach (var graph in cycleGraphs)
        {
            var visited = new HashSet<Guid>();
            var active = new HashSet<Guid>();
            bool Visit(Guid current)
            {
                if (active.Contains(current))
                    return true;
                if (!visited.Add(current))
                    return false;
                active.Add(current);
                foreach (var edge in graph.Edges.Where(item => item.From == current))
                {
                    if (Visit(edge.To))
                    {
                        issues.Add(new WorkspaceIntegrityIssue(nameof(OrganizationRelationshipRecord), edge.Id,
                            $"{graph.Name} cycle", edge.To,
                            $"Organization {graph.Name} relationships contain a directed cycle."));
                        return true;
                    }
                }
                active.Remove(current);
                return false;
            }

            foreach (var organizationId in organizations)
                if (Visit(organizationId))
                    break;
        }

        foreach (var storyEvent in workspace.Events)
        {
            if (!Enum.IsDefined(storyEvent.PlacementKind))
                issues.Add(new WorkspaceIntegrityIssue(nameof(StoryEvent), storyEvent.Id, "timeline placement kind",
                    storyEvent.Id, $"Story event '{storyEvent.Id}' has an undefined timeline placement kind."));
            if (storyEvent.TimelineId is Guid timelineId)
                Missing(nameof(StoryEvent), storyEvent.Id, "timeline", timelineId, timelines);
            foreach (var id in storyEvent.ParticipantIds)
                Missing(nameof(StoryEvent), storyEvent.Id, "participant character", id, characters);
            foreach (var id in storyEvent.OrganizationParticipantIds)
                Missing(nameof(StoryEvent), storyEvent.Id, "participant organization", id, organizations);
            foreach (var id in storyEvent.CauseEventIds)
                Missing(nameof(StoryEvent), storyEvent.Id, "cause event", id, events);
            foreach (var id in storyEvent.ConsequenceEventIds)
                Missing(nameof(StoryEvent), storyEvent.Id, "consequence event", id, events);
            foreach (var id in storyEvent.SourceIds)
                Missing(nameof(StoryEvent), storyEvent.Id, "source", id, sources);
        }

        foreach (var claim in workspace.HistoricalClaims)
        {
            foreach (var id in claim.SourceIds)
                Missing(nameof(HistoricalClaim), claim.Id, "source", id, sources);
            foreach (var id in claim.RelatedEntityIds)
                Missing(nameof(HistoricalClaim), claim.Id, "related record", id, knownRecords);
        }

        foreach (var edition in workspace.PublishedEditions)
        {
            Missing(nameof(PublishedBookEdition), edition.Id, "manuscript", edition.ManuscriptId, manuscripts);
            if (edition.PreviousEditionId is Guid previousId)
            {
                Missing(nameof(PublishedBookEdition), edition.Id, "previous publication edition", previousId, publishedEditions);
                var previous = workspace.PublishedEditions.FirstOrDefault(item => item.Id == previousId);
                if (previous is not null && previous.ManuscriptId != edition.ManuscriptId)
                    issues.Add(new WorkspaceIntegrityIssue(nameof(PublishedBookEdition), edition.Id, "publication lineage manuscript", previousId,
                        $"Published edition '{edition.Id}' links to an edition of a different manuscript."));
            }
            foreach (var sectionId in edition.SectionIds)
            {
                if (!workspace.Manuscripts.Any(item => item.Id == edition.ManuscriptId && item.Sections.Any(section => section.Id == sectionId)))
                    issues.Add(new WorkspaceIntegrityIssue(nameof(PublishedBookEdition), edition.Id, "published section", sectionId,
                        $"Published edition '{edition.Id}' references section '{sectionId}' that is not in its source manuscript."));
            }
            foreach (var sceneId in edition.SceneIds)
                Missing(nameof(PublishedBookEdition), edition.Id, "published scene", sceneId, scenes);
            foreach (var eventId in edition.EventIds)
                Missing(nameof(PublishedBookEdition), edition.Id, "published event", eventId, events);

            var expectedHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(edition.Markdown)));
            if (!string.Equals(expectedHash, edition.ContentSha256, StringComparison.OrdinalIgnoreCase))
                issues.Add(new WorkspaceIntegrityIssue(nameof(PublishedBookEdition), edition.Id, "content hash", edition.Id,
                    $"Published edition '{edition.Id}' does not match its stored SHA-256 content hash."));
        }

        foreach (var outlet in workspace.PublicationOutlets)
        {
            if (string.IsNullOrWhiteSpace(outlet.Name))
                issues.Add(new WorkspaceIntegrityIssue(nameof(PublicationOutlet), outlet.Id, "outlet name", outlet.Id,
                    $"Publication outlet '{outlet.Id}' must have a non-empty name."));
            if (string.IsNullOrWhiteSpace(outlet.ArtifactType))
                issues.Add(new WorkspaceIntegrityIssue(nameof(PublicationOutlet), outlet.Id, "artifact type", outlet.Id,
                    $"Publication outlet '{outlet.Id}' must have a non-empty artifact type."));
        }

        foreach (var edition in workspace.InWorldPublicationEditions)
        {
            Missing(nameof(InWorldPublicationEdition), edition.Id, "publication outlet", edition.OutletId, publicationOutlets);
            if (edition.EditionNumber < 1)
                issues.Add(new WorkspaceIntegrityIssue(nameof(InWorldPublicationEdition), edition.Id, "edition number", edition.Id,
                    $"Publication edition '{edition.Id}' must have a positive edition number."));
            if (string.IsNullOrWhiteSpace(edition.Title) || string.IsNullOrWhiteSpace(edition.Content) ||
                string.IsNullOrWhiteSpace(edition.ContentFormat) || string.IsNullOrWhiteSpace(edition.InWorldPublishedAt) ||
                string.IsNullOrWhiteSpace(edition.IntendedAudience) || string.IsNullOrWhiteSpace(edition.AccessScope))
                issues.Add(new WorkspaceIntegrityIssue(nameof(InWorldPublicationEdition), edition.Id, "required snapshot metadata", edition.Id,
                    $"Publication edition '{edition.Id}' is missing required snapshot metadata."));
            if (workspace.InWorldPublicationEditions.Count(item => item.OutletId == edition.OutletId && item.EditionNumber == edition.EditionNumber) > 1)
                issues.Add(new WorkspaceIntegrityIssue(nameof(InWorldPublicationEdition), edition.Id, "duplicate outlet edition number", edition.Id,
                    $"Publication outlet '{edition.OutletId}' has duplicate edition number {edition.EditionNumber}."));

            if (edition.SupersedesEditionId is Guid previousId)
            {
                Missing(nameof(InWorldPublicationEdition), edition.Id, "superseded publication edition", previousId, inWorldPublicationEditions);
                var previous = workspace.InWorldPublicationEditions.FirstOrDefault(item => item.Id == previousId);
                if (previous is not null)
                {
                    if (previous.OutletId != edition.OutletId)
                        issues.Add(new WorkspaceIntegrityIssue(nameof(InWorldPublicationEdition), edition.Id, "publication lineage outlet", previousId,
                            $"Publication edition '{edition.Id}' supersedes an edition from a different outlet."));
                    if (previous.EditionNumber >= edition.EditionNumber)
                        issues.Add(new WorkspaceIntegrityIssue(nameof(InWorldPublicationEdition), edition.Id, "publication lineage order", previousId,
                            $"Publication edition '{edition.Id}' must have a greater number than the edition it supersedes."));
                }
            }

            foreach (var id in edition.ClaimIds) Missing(nameof(InWorldPublicationEdition), edition.Id, "claim", id, claims);
            foreach (var id in edition.SourceIds) Missing(nameof(InWorldPublicationEdition), edition.Id, "source", id, sources);
            foreach (var id in edition.EventIds) Missing(nameof(InWorldPublicationEdition), edition.Id, "event", id, events);
            if (edition.ClaimIds.Distinct().Count() != edition.ClaimIds.Count ||
                edition.SourceIds.Distinct().Count() != edition.SourceIds.Count ||
                edition.EventIds.Distinct().Count() != edition.EventIds.Count)
                issues.Add(new WorkspaceIntegrityIssue(nameof(InWorldPublicationEdition), edition.Id, "duplicate provenance reference", edition.Id,
                    $"Publication edition '{edition.Id}' contains duplicate provenance references."));

            var expectedHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(edition.Content)));
            if (!string.Equals(expectedHash, edition.ContentSha256, StringComparison.OrdinalIgnoreCase))
                issues.Add(new WorkspaceIntegrityIssue(nameof(InWorldPublicationEdition), edition.Id, "content hash", edition.Id,
                    $"Publication edition '{edition.Id}' does not match its stored SHA-256 content hash."));
        }

        foreach (var manuscript in workspace.Manuscripts)
        foreach (var section in manuscript.Sections)
        {
            foreach (var id in section.SceneIds)
                Missing(nameof(ManuscriptSection), section.Id, "scene", id, scenes);
            foreach (var id in section.EventIds)
                Missing(nameof(ManuscriptSection), section.Id, "event", id, events);
        }

        foreach (var scene in workspace.Scenes)
        {
            if (scene.RevisionId == Guid.Empty || scene.RevisionNumber < 1)
                issues.Add(new WorkspaceIntegrityIssue(nameof(SceneRecord), scene.Id, "revision identity", scene.RevisionId,
                    $"Scene '{scene.Id}' must have a non-empty revision identity and positive revision number."));
            if (scene.SupersedesRevisionId == scene.RevisionId)
                issues.Add(new WorkspaceIntegrityIssue(nameof(SceneRecord), scene.Id, "revision lineage", scene.RevisionId,
                    $"Scene '{scene.Id}' cannot supersede its own current revision."));
            if (scene.RevisionNumber == 1 && scene.SupersedesRevisionId is not null)
                issues.Add(new WorkspaceIntegrityIssue(nameof(SceneRecord), scene.Id, "revision lineage", scene.SupersedesRevisionId.Value,
                    $"Initial scene revision '{scene.Id}' cannot supersede an earlier revision."));
            if (scene.RevisionNumber > 1 && scene.SupersedesRevisionId is null)
                issues.Add(new WorkspaceIntegrityIssue(nameof(SceneRecord), scene.Id, "revision lineage", scene.RevisionId,
                    $"Scene revision '{scene.RevisionId}' must identify the revision it supersedes."));
            if (scene.PlaceId is Guid placeId)
                Missing(nameof(SceneRecord), scene.Id, "place", placeId, places);

            foreach (var beat in scene.Beats)
            {
                if (beat.ActorId is Guid actorId)
                    Missing(nameof(SceneBeat), beat.Id, "actor character", actorId, characters);
                foreach (var id in beat.EventIds)
                    Missing(nameof(SceneBeat), beat.Id, "event", id, events);
                if (beat.Intent is not null && string.IsNullOrWhiteSpace(beat.Intent))
                    issues.Add(new WorkspaceIntegrityIssue(nameof(SceneBeat), beat.Id, "intent", beat.Id,
                        $"Scene beat '{beat.Id}' has an empty intent value."));
                if (beat.IntendedDurationMilliseconds is <= 0)
                    issues.Add(new WorkspaceIntegrityIssue(nameof(SceneBeat), beat.Id, "intended duration", beat.Id,
                        $"Scene beat '{beat.Id}' intended duration must be positive when supplied."));
                foreach (var alternative in beat.TextAlternatives)
                {
                    if (string.IsNullOrWhiteSpace(alternative.LanguageTag) ||
                        string.IsNullOrWhiteSpace(alternative.Text) ||
                        string.IsNullOrWhiteSpace(alternative.Attribution))
                        issues.Add(new WorkspaceIntegrityIssue(nameof(SceneBeatTextAlternative), alternative.Id, "text alternative",
                            alternative.Id, $"Scene beat text alternative '{alternative.Id}' requires language, text, and attribution."));
                    foreach (var sourceId in alternative.SourceIds)
                        Missing(nameof(SceneBeatTextAlternative), alternative.Id, "source", sourceId, sources);
                }
                foreach (var mediaReference in beat.MediaReferences)
                {
                    if (string.IsNullOrWhiteSpace(mediaReference.Role))
                        issues.Add(new WorkspaceIntegrityIssue(nameof(SceneBeatMediaReference), mediaReference.Id, "media role",
                            mediaReference.Id, $"Scene beat media reference '{mediaReference.Id}' must identify its role."));
                    Missing(nameof(SceneBeatMediaReference), mediaReference.Id, "visual asset", mediaReference.VisualAssetId, visualAssets);
                    var owner = workspace.VisualAssets.FirstOrDefault(item => item.Id == mediaReference.VisualAssetId);
                    if (owner is not null && !owner.Revisions.Any(item => item.Id == mediaReference.VisualAssetRevisionId))
                        issues.Add(new WorkspaceIntegrityIssue(nameof(SceneBeatMediaReference), mediaReference.Id, "visual asset revision ownership",
                            mediaReference.VisualAssetRevisionId,
                            $"Scene beat media reference '{mediaReference.Id}' selects a revision that does not belong to visual asset '{mediaReference.VisualAssetId}'."));
                }
            }
        }

        foreach (var asset in workspace.VisualAssets)
        {
            if (!Enum.IsDefined(asset.Kind))
                issues.Add(new WorkspaceIntegrityIssue(nameof(VisualAssetRecord), asset.Id, "asset kind", asset.Id,
                    $"Visual asset '{asset.Id}' has an undefined kind."));
            if (asset.CharacterId is Guid characterId) Missing(nameof(VisualAssetRecord), asset.Id, "character", characterId, characters);
            if (asset.SceneId is Guid sceneId) Missing(nameof(VisualAssetRecord), asset.Id, "scene", sceneId, scenes);
            if (asset.ManuscriptSectionId is Guid sectionId && !workspace.Manuscripts.Any(item => item.Sections.Any(section => section.Id == sectionId)))
                issues.Add(new WorkspaceIntegrityIssue(nameof(VisualAssetRecord), asset.Id, "manuscript section", sectionId,
                    $"Visual asset '{asset.Id}' references missing manuscript section '{sectionId}'."));
            foreach (var sourceId in asset.SourceIds) Missing(nameof(VisualAssetRecord), asset.Id, "source", sourceId, sources);
            var ordered = asset.Revisions.OrderBy(item => item.RevisionNumber).ToArray();
            for (var index = 0; index < ordered.Length; index++)
                if (ordered[index].RevisionNumber != index + 1)
                    issues.Add(new WorkspaceIntegrityIssue(nameof(VisualAssetRecord), asset.Id, "revision sequence", ordered[index].Id,
                        $"Visual asset '{asset.Id}' revisions must be sequential starting at 1."));
            foreach (var revision in asset.Revisions)
            {
                if (!Enum.IsDefined(revision.RightsStatus))
                    issues.Add(new WorkspaceIntegrityIssue(nameof(VisualAssetRevision), revision.Id, "rights status", revision.Id,
                        $"Visual revision '{revision.Id}' has an undefined rights status."));
                if (revision.ContentSha256 is not null && (revision.ContentSha256.Length != 64 || revision.ContentSha256.Any(character => !Uri.IsHexDigit(character))))
                    issues.Add(new WorkspaceIntegrityIssue(nameof(VisualAssetRevision), revision.Id, "content hash", revision.Id,
                        $"Visual revision '{revision.Id}' has an invalid SHA-256 hash."));
                if (revision.RightsEvidenceSourceId is Guid rightsSourceId)
                    Missing(nameof(VisualAssetRevision), revision.Id, "rights evidence source", rightsSourceId, sources);
                if (!string.IsNullOrWhiteSpace(revision.LicenseUri) &&
                    (!Uri.TryCreate(revision.LicenseUri, UriKind.Absolute, out var licenseUri) ||
                     licenseUri.Scheme != Uri.UriSchemeHttps))
                    issues.Add(new WorkspaceIntegrityIssue(nameof(VisualAssetRevision), revision.Id, "license URI", revision.Id,
                        $"Visual revision '{revision.Id}' license URI must be an absolute HTTPS URL."));
                var hasRightsEvidence = !string.IsNullOrWhiteSpace(revision.RightsStatement) ||
                    !string.IsNullOrWhiteSpace(revision.LicenseIdentifier) ||
                    !string.IsNullOrWhiteSpace(revision.LicenseUri) ||
                    revision.RightsEvidenceSourceId is not null;
                if ((revision.RightsStatus is MediaRightsStatus.DocumentedPermission or
                    MediaRightsStatus.Licensed or MediaRightsStatus.PublicDomainClaim) && !hasRightsEvidence)
                    issues.Add(new WorkspaceIntegrityIssue(nameof(VisualAssetRevision), revision.Id, "rights evidence", revision.Id,
                        $"Visual revision '{revision.Id}' declares a documented rights status without a rights statement, license reference, or evidence source."));
            }
        }

        foreach (var composition in workspace.PageCompositions)
        {
            if (!workspace.Manuscripts.Any(item => item.Sections.Any(section => section.Id == composition.ManuscriptSectionId)))
                issues.Add(new WorkspaceIntegrityIssue(nameof(PageComposition), composition.Id, "manuscript section", composition.ManuscriptSectionId,
                    $"Page composition '{composition.Id}' references missing manuscript section '{composition.ManuscriptSectionId}'."));
            if (composition.VisualAssetId is Guid assetId)
            {
                Missing(nameof(PageComposition), composition.Id, "visual asset", assetId, visualAssets);
                var asset = workspace.VisualAssets.FirstOrDefault(item => item.Id == assetId);
                if (composition.VisualAssetRevisionId is Guid revisionId &&
                    (asset is null || !asset.Revisions.Any(item => item.Id == revisionId)))
                    issues.Add(new WorkspaceIntegrityIssue(nameof(PageComposition), composition.Id, "visual asset revision", revisionId,
                        $"Page composition '{composition.Id}' selects a revision that does not belong to visual asset '{assetId}'."));
            }
            else if (composition.VisualAssetRevisionId is not null)
                issues.Add(new WorkspaceIntegrityIssue(nameof(PageComposition), composition.Id, "visual asset", composition.VisualAssetRevisionId.Value,
                    $"Page composition '{composition.Id}' selects a visual revision without selecting its visual asset."));

            if (!Enum.IsDefined(composition.Orientation))
                issues.Add(new WorkspaceIntegrityIssue(nameof(PageComposition), composition.Id, "orientation", composition.Id,
                    $"Page composition '{composition.Id}' has an undefined orientation."));
            if (!Enum.IsDefined(composition.ImageFit))
                issues.Add(new WorkspaceIntegrityIssue(nameof(PageComposition), composition.Id, "image fit", composition.Id,
                    $"Page composition '{composition.Id}' has an undefined image fit."));
            if (!IsNormalized(composition.TextRegion) || !IsNormalized(composition.ImageRegion) ||
                (composition.DiscoveryRegion is not null && !IsNormalized(composition.DiscoveryRegion)))
                issues.Add(new WorkspaceIntegrityIssue(nameof(PageComposition), composition.Id, "normalized regions", composition.Id,
                    $"Page composition '{composition.Id}' contains a region outside normalized page bounds (0..1)."));
            if (composition.DiscoveryHintDelaySeconds is < 0 or > 120)
                issues.Add(new WorkspaceIntegrityIssue(nameof(PageComposition), composition.Id, "discovery hint delay", composition.Id,
                    $"Page composition '{composition.Id}' discovery hint delay must be between 0 and 120 seconds."));
        }

        foreach (var review in workspace.VisualAssetReviews)
        {
            Missing(nameof(VisualAssetReview), review.Id, "visual asset", review.AssetId, visualAssets);
            Missing(nameof(VisualAssetReview), review.Id, "visual asset revision", review.RevisionId, visualAssetRevisions);
            var owner = workspace.VisualAssets.FirstOrDefault(item => item.Id == review.AssetId);
            if (owner is not null && !owner.Revisions.Any(item => item.Id == review.RevisionId))
                issues.Add(new WorkspaceIntegrityIssue(nameof(VisualAssetReview), review.Id, "revision ownership", review.RevisionId,
                    $"Visual review '{review.Id}' references a revision belonging to a different asset."));
            if (string.IsNullOrWhiteSpace(review.Reviewer))
                issues.Add(new WorkspaceIntegrityIssue(nameof(VisualAssetReview), review.Id, "reviewer attribution", review.Id,
                    $"Visual review '{review.Id}' must identify its reviewer."));
            if (!Enum.IsDefined(review.Decision))
                issues.Add(new WorkspaceIntegrityIssue(nameof(VisualAssetReview), review.Id, "review decision", review.Id,
                    $"Visual review '{review.Id}' has an undefined decision."));
        }

        foreach (var knowledge in workspace.ObserverKnowledge)
        {
            Missing(nameof(ObserverKnowledgeRecord), knowledge.Id, "event", knowledge.EventId, events);
            if (knowledge.AcquiredAtEventId is Guid acquiredAtId)
                Missing(nameof(ObserverKnowledgeRecord), knowledge.Id, "acquisition event", acquiredAtId, events);
            if (knowledge.SourceId is Guid sourceId)
                Missing(nameof(ObserverKnowledgeRecord), knowledge.Id, "source", sourceId, sources);
        }

        foreach (var campaign in workspace.Campaigns)
        {
            foreach (var id in campaign.ParticipantCharacterIds)
                Missing(nameof(CampaignRecord), campaign.Id, "participant character", id, characters);
            foreach (var id in campaign.SceneIds)
                Missing(nameof(CampaignRecord), campaign.Id, "scene", id, scenes);
            foreach (var id in campaign.EventIds)
                Missing(nameof(CampaignRecord), campaign.Id, "event", id, events);
        }

        foreach (var item in workspace.Adventures)
        {
            Missing(nameof(AdventureRecord), item.Id, "campaign", item.CampaignId, campaigns);
            if (item.Sequence < 1) issues.Add(new WorkspaceIntegrityIssue(nameof(AdventureRecord), item.Id, "sequence", item.Id, "Adventure sequence must be positive."));
        }
        foreach (var item in workspace.Quests)
        {
            Missing(nameof(QuestRecord), item.Id, "campaign", item.CampaignId, campaigns);
            if (item.AdventureId is Guid aid)
            {
                Missing(nameof(QuestRecord), item.Id, "adventure", aid, adventures);
                var owner = workspace.Adventures.FirstOrDefault(x => x.Id == aid);
                if (owner is not null && owner.CampaignId != item.CampaignId)
                    issues.Add(new WorkspaceIntegrityIssue(nameof(QuestRecord), item.Id, "adventure campaign ownership", aid, "Quest and adventure belong to different campaigns."));
            }
            if (item.Sequence < 1) issues.Add(new WorkspaceIntegrityIssue(nameof(QuestRecord), item.Id, "sequence", item.Id, "Quest sequence must be positive."));
        }
        foreach (var item in workspace.QuestObjectives)
        {
            Missing(nameof(QuestObjectiveRecord), item.Id, "campaign", item.CampaignId, campaigns);
            Missing(nameof(QuestObjectiveRecord), item.Id, "quest", item.QuestId, quests);
            var owner = workspace.Quests.FirstOrDefault(x => x.Id == item.QuestId);
            if (owner is not null && owner.CampaignId != item.CampaignId)
                issues.Add(new WorkspaceIntegrityIssue(nameof(QuestObjectiveRecord), item.Id, "quest campaign ownership", item.QuestId, "Objective and quest belong to different campaigns."));
            if (item.RelatedSceneId is Guid sid) Missing(nameof(QuestObjectiveRecord), item.Id, "scene", sid, scenes);
            if (item.TargetEventId is Guid eid) Missing(nameof(QuestObjectiveRecord), item.Id, "event", eid, events);
            if (item.Sequence < 1) issues.Add(new WorkspaceIntegrityIssue(nameof(QuestObjectiveRecord), item.Id, "sequence", item.Id, "Objective sequence must be positive."));
        }

        foreach (var item in workspace.CampaignSessions)
        {
            if (!Enum.IsDefined(item.Status))
                issues.Add(new WorkspaceIntegrityIssue(nameof(CampaignSessionRecord), item.Id, "session status", item.Id,
                    $"Campaign session '{item.Id}' has an undefined lifecycle status."));
            Missing(nameof(CampaignSessionRecord), item.Id, "campaign", item.CampaignId, campaigns);
            if (item.Sequence < 1)
                issues.Add(new WorkspaceIntegrityIssue(nameof(CampaignSessionRecord), item.Id, "sequence", item.Id, "Campaign session sequence must be positive."));
            if ((item.Status is CampaignSessionStatus.Planned or CampaignSessionStatus.Prepared) &&
                (item.StartedAtUtc is not null || item.EndedAtUtc is not null))
                issues.Add(new WorkspaceIntegrityIssue(nameof(CampaignSessionRecord), item.Id, "lifecycle timestamps", item.Id, "A planned or prepared session cannot have execution timestamps."));
            if ((item.Status is CampaignSessionStatus.InProgress or CampaignSessionStatus.Completed) && item.StartedAtUtc is null)
                issues.Add(new WorkspaceIntegrityIssue(nameof(CampaignSessionRecord), item.Id, "start timestamp", item.Id, "An in-progress or completed session must have a start timestamp."));
            if (item.Status == CampaignSessionStatus.InProgress && item.EndedAtUtc is not null)
                issues.Add(new WorkspaceIntegrityIssue(nameof(CampaignSessionRecord), item.Id, "end timestamp", item.Id, "An in-progress session cannot have an end timestamp."));
            if (item.Status == CampaignSessionStatus.Completed && item.EndedAtUtc is null)
                issues.Add(new WorkspaceIntegrityIssue(nameof(CampaignSessionRecord), item.Id, "end timestamp", item.Id, "A completed session must have an end timestamp."));
            if (item.EndedAtUtc is not null && (item.StartedAtUtc is null || item.EndedAtUtc < item.StartedAtUtc))
                issues.Add(new WorkspaceIntegrityIssue(nameof(CampaignSessionRecord), item.Id, "timestamp order", item.Id, "Session end timestamp must not precede its start timestamp."));
        }

        foreach (var action in workspace.ParticipantActions)
        {
            Missing(nameof(ParticipantAction), action.Id, "campaign", action.CampaignId, campaigns);
            if (action.CharacterId is Guid characterId)
                Missing(nameof(ParticipantAction), action.Id, "character", characterId, characters);
            if (action.ResultingEventId is Guid eventId)
                Missing(nameof(ParticipantAction), action.Id, "resulting event", eventId, events);
        }

        foreach (var issue in workspace.ContinuityIssues)
        foreach (var id in issue.RelatedRecordIds)
            Missing(nameof(ContinuityIssue), issue.Id, "related record", id, knownRecords);

        var artifactIds = workspace.SourceArtifacts.Select(item => item.Id).ToHashSet();
        var revisionIds = workspace.SourceArtifactRevisions.Select(item => item.Id).ToHashSet();
        var locatorIds = workspace.SourceLocators.Select(item => item.Id).ToHashSet();
        var assertionIds = workspace.SourceAssertions.Select(item => item.Id).ToHashSet();
        var reviewEntriesById = workspace.EvidenceReviewEntries.GroupBy(item => item.Id)
            .ToDictionary(group => group.Key, group => group.First());

        foreach (var artifact in workspace.SourceArtifacts)
        {
            if (!Enum.IsDefined(artifact.IntakeKind) || !Enum.IsDefined(artifact.ReviewState))
                issues.Add(new WorkspaceIntegrityIssue(nameof(SourceArtifactRecord), artifact.Id, "intake or review state", artifact.Id,
                    "A source artifact has an undefined intake kind or review state."));
            if (string.IsNullOrWhiteSpace(artifact.Title) || string.IsNullOrWhiteSpace(artifact.CanonicalUri) ||
                artifact.FirstRetrievedAtUtc == default || artifact.FirstRetrievedAtUtc.Offset != TimeSpan.Zero ||
                (artifact.PublishedAtUtc is DateTimeOffset published && published.Offset != TimeSpan.Zero))
                issues.Add(new WorkspaceIntegrityIssue(nameof(SourceArtifactRecord), artifact.Id, "artifact metadata", artifact.Id,
                    "A source artifact requires a title, canonical URI, and UTC retrieval/publication timestamps."));
        }

        foreach (var revision in workspace.SourceArtifactRevisions)
        {
            Missing(nameof(SourceArtifactRevision), revision.Id, "source artifact", revision.ArtifactId, artifactIds);
            if (revision.RevisionNumber < 1 || revision.ByteLength < 0 ||
                revision.Sha256.Length != 64 || revision.Sha256.Any(character => !Uri.IsHexDigit(character)) ||
                string.IsNullOrWhiteSpace(revision.MediaType) || revision.CapturedAtUtc == default ||
                revision.CapturedAtUtc.Offset != TimeSpan.Zero)
                issues.Add(new WorkspaceIntegrityIssue(nameof(SourceArtifactRevision), revision.Id, "revision metadata", revision.Id,
                    "A source revision requires a positive number, valid SHA-256 digest, media type, non-negative byte length, and UTC capture timestamp."));
            if (workspace.SourceArtifactRevisions.Count(item => item.ArtifactId == revision.ArtifactId &&
                item.RevisionNumber == revision.RevisionNumber) > 1)
                issues.Add(new WorkspaceIntegrityIssue(nameof(SourceArtifactRevision), revision.Id, "duplicate revision number", revision.Id,
                    "Revision numbers must be unique within a source artifact."));
        }

        foreach (var locator in workspace.SourceLocators)
        {
            Missing(nameof(SourceLocator), locator.Id, "artifact revision", locator.ArtifactRevisionId, revisionIds);
            if (!Enum.IsDefined(locator.Kind) || locator.PageNumber is < 1 || locator.StartLine is < 1 ||
                locator.EndLine is < 1 || (locator.StartLine is not null && locator.EndLine is not null && locator.EndLine < locator.StartLine) ||
                locator.StartMilliseconds is < 0 || locator.EndMilliseconds is < 0 ||
                (locator.StartMilliseconds is not null && locator.EndMilliseconds is not null && locator.EndMilliseconds < locator.StartMilliseconds) ||
                locator.StartByte is < 0 || locator.EndByteExclusive is < 0 ||
                (locator.StartByte is not null && locator.EndByteExclusive is not null && locator.EndByteExclusive < locator.StartByte))
                issues.Add(new WorkspaceIntegrityIssue(nameof(SourceLocator), locator.Id, "locator range", locator.Id,
                    "A source locator has an undefined kind or an invalid, negative, or reversed range."));
        }

        foreach (var redaction in workspace.SourceRedactions)
        {
            Missing(nameof(SourceRedactionAnnotation), redaction.Id, "source locator", redaction.SourceLocatorId, locatorIds);
            if (redaction.VisibleStartOffset < 0 || redaction.VisibleLength < 0 || string.IsNullOrWhiteSpace(redaction.VisibleMarker))
                issues.Add(new WorkspaceIntegrityIssue(nameof(SourceRedactionAnnotation), redaction.Id, "visible redaction span", redaction.Id,
                    "A redaction annotation must describe a non-negative visible span and visible marker only."));
        }

        foreach (var assertion in workspace.SourceAssertions)
        {
            Missing(nameof(SourceAssertion), assertion.Id, "artifact revision", assertion.ArtifactRevisionId, revisionIds);
            Missing(nameof(SourceAssertion), assertion.Id, "source locator", assertion.SourceLocatorId, locatorIds);
            var locator = workspace.SourceLocators.FirstOrDefault(item => item.Id == assertion.SourceLocatorId);
            if (locator is not null && locator.ArtifactRevisionId != assertion.ArtifactRevisionId)
                issues.Add(new WorkspaceIntegrityIssue(nameof(SourceAssertion), assertion.Id, "exact revision locator", assertion.SourceLocatorId,
                    "A source assertion must point to a locator belonging to its exact captured revision."));
            if (!Enum.IsDefined(assertion.Kind) || !Enum.IsDefined(assertion.ReviewState) ||
                string.IsNullOrWhiteSpace(assertion.AssertedBy) || string.IsNullOrWhiteSpace(assertion.Text))
                issues.Add(new WorkspaceIntegrityIssue(nameof(SourceAssertion), assertion.Id, "assertion metadata", assertion.Id,
                    "A source assertion requires a defined kind and review state, attribution, and text."));
        }

        foreach (var claim in workspace.InvestigativeClaims)
        {
            if (string.IsNullOrWhiteSpace(claim.Statement) || !Enum.IsDefined(claim.State) || claim.CreatedAtUtc == default)
                issues.Add(new WorkspaceIntegrityIssue(nameof(InvestigativeClaim), claim.Id, "claim metadata", claim.Id,
                    "An investigative claim requires a statement, defined state, and timestamp."));
            if (claim.SupportingAssertionIds is null || claim.ContradictingAssertionIds is null)
            {
                issues.Add(new WorkspaceIntegrityIssue(nameof(InvestigativeClaim), claim.Id, "assertion links", claim.Id,
                    "Investigative claim assertion-link collections must be present."));
                continue;
            }
            foreach (var assertionId in claim.SupportingAssertionIds)
                Missing(nameof(InvestigativeClaim), claim.Id, "supporting source assertion", assertionId,
                    workspace.SourceAssertions.Select(item => item.Id).ToHashSet());
            foreach (var assertionId in claim.ContradictingAssertionIds)
                Missing(nameof(InvestigativeClaim), claim.Id, "contradicting source assertion", assertionId,
                    workspace.SourceAssertions.Select(item => item.Id).ToHashSet());
            if (claim.SupportingAssertionIds.Intersect(claim.ContradictingAssertionIds).Any())
                issues.Add(new WorkspaceIntegrityIssue(nameof(InvestigativeClaim), claim.Id, "conflicting assertion role", claim.Id,
                    "A source assertion cannot be both supporting and contradicting the same claim."));
            if (claim.SupportingAssertionIds.Count != claim.SupportingAssertionIds.Distinct().Count() ||
                claim.ContradictingAssertionIds.Count != claim.ContradictingAssertionIds.Distinct().Count())
                issues.Add(new WorkspaceIntegrityIssue(nameof(InvestigativeClaim), claim.Id, "duplicate assertion link", claim.Id,
                    "Investigative claim assertion links must be unique within each role."));
        }

        foreach (var entity in workspace.InvestigativeEntities)
            if (!Enum.IsDefined(entity.Kind) || string.IsNullOrWhiteSpace(entity.DisplayName) || entity.CreatedAtUtc == default)
                issues.Add(new WorkspaceIntegrityIssue(nameof(InvestigativeEntity), entity.Id, "entity metadata", entity.Id,
                    "An investigative entity requires a defined kind, display name, and timestamp."));

        foreach (var alias in workspace.InvestigativeEntityAliases)
        {
            Missing(nameof(InvestigativeEntityAlias), alias.Id, "investigative entity", alias.EntityId,
                workspace.InvestigativeEntities.Select(item => item.Id).ToHashSet());
            Missing(nameof(InvestigativeEntityAlias), alias.Id, "source assertion", alias.SourceAssertionId,
                workspace.SourceAssertions.Select(item => item.Id).ToHashSet());
            if (string.IsNullOrWhiteSpace(alias.Value) || !Enum.IsDefined(alias.ReviewState) ||
                alias.RecordedAtUtc == default || alias.RecordedAtUtc.Offset != TimeSpan.Zero)
                issues.Add(new WorkspaceIntegrityIssue(nameof(InvestigativeEntityAlias), alias.Id, "alias metadata", alias.Id,
                    "An investigative alias requires a value, defined review state, and UTC timestamp."));
        }

        foreach (var review in workspace.EvidenceReviewEntries)
        {
            var subjectExists = review.SubjectRecordType switch
            {
                nameof(SourceArtifactRecord) => artifactIds.Contains(review.SubjectRecordId),
                nameof(SourceArtifactRevision) => revisionIds.Contains(review.SubjectRecordId),
                nameof(SourceLocator) => locatorIds.Contains(review.SubjectRecordId),
                nameof(SourceRedactionAnnotation) => workspace.SourceRedactions.Any(item => item.Id == review.SubjectRecordId),
                nameof(SourceAssertion) => assertionIds.Contains(review.SubjectRecordId),
                nameof(InvestigativeClaim) => workspace.InvestigativeClaims.Any(item => item.Id == review.SubjectRecordId),
                nameof(InvestigativeEntity) => workspace.InvestigativeEntities.Any(item => item.Id == review.SubjectRecordId),
                nameof(InvestigativeEntityAlias) => workspace.InvestigativeEntityAliases.Any(item => item.Id == review.SubjectRecordId),
                _ => false
            };
            if (!subjectExists)
                issues.Add(new WorkspaceIntegrityIssue(nameof(EvidenceReviewEntry), review.Id, "review subject", review.SubjectRecordId,
                    "An evidence review entry must identify an existing supported evidence record."));
            if (!Enum.IsDefined(review.Decision) || string.IsNullOrWhiteSpace(review.Reviewer) ||
                string.IsNullOrWhiteSpace(review.Rationale) || review.ReviewedAtUtc == default ||
                review.ReviewedAtUtc.Offset != TimeSpan.Zero)
                issues.Add(new WorkspaceIntegrityIssue(nameof(EvidenceReviewEntry), review.Id, "review metadata", review.Id,
                    "An evidence review entry requires a defined decision, reviewer, rationale, and UTC timestamp."));
            if (review.SupersedesReviewEntryId is Guid priorId)
            {
                if (!reviewEntriesById.TryGetValue(priorId, out var prior))
                    issues.Add(new WorkspaceIntegrityIssue(nameof(EvidenceReviewEntry), review.Id, "superseded review entry", priorId,
                        "The superseded review entry does not exist."));
                else if (prior.SubjectRecordId != review.SubjectRecordId || prior.SubjectRecordType != review.SubjectRecordType)
                    issues.Add(new WorkspaceIntegrityIssue(nameof(EvidenceReviewEntry), review.Id, "review supersession ownership", priorId,
                        "A review entry may supersede only an earlier entry for the same evidence subject."));
            }
        }

        foreach (var duplicateSuccessor in workspace.EvidenceReviewEntries
            .Where(item => item.SupersedesReviewEntryId is not null)
            .GroupBy(item => item.SupersedesReviewEntryId))
            if (duplicateSuccessor.Count() > 1)
                issues.Add(new WorkspaceIntegrityIssue(nameof(EvidenceReviewEntry), duplicateSuccessor.Key!.Value,
                    "multiple superseding reviews", duplicateSuccessor.Key.Value,
                    "A review entry cannot have more than one superseding successor."));

        // Experience composition participates in the same whole-workspace integrity pass.
        // The aggregate validator resolves typed content targets; graph issues are translated
        // into the established workspace issue contract without mutating authored records.
        foreach (var issue in workspace.ValidateExperienceContainers())
            issues.Add(new WorkspaceIntegrityIssue(nameof(ExperienceContainerRecord), issue.ExperienceId,
                issue.Relationship, Guid.Empty, issue.Message));

        return issues;
    }

    private static bool IsNormalized(PageCompositionRegion region) =>
        double.IsFinite(region.X) && double.IsFinite(region.Y) &&
        double.IsFinite(region.Width) && double.IsFinite(region.Height) &&
        region.X >= 0 && region.Y >= 0 && region.Width > 0 && region.Height > 0 &&
        region.X + region.Width <= 1 && region.Y + region.Height <= 1;
}

/// <summary>A single unresolved cross-record reference found by <see cref="StoryWorkspaceValidator"/>.</summary>
public sealed record WorkspaceIntegrityIssue(
    string OwnerType,
    Guid OwnerId,
    string Relationship,
    Guid MissingTargetId,
    string Message);
