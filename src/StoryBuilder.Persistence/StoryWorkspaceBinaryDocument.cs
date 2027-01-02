using System.Text;
using StoryBuilder.Core.Models;
using StoryBuilder.Core.Services;
using TheSingularityWorkshop.FSM_Serialization;

namespace StoryBuilder.Persistence;

/// <summary>
/// Versioned, domain-specific binary document for a StoryWorkspace and its explicit synonym mappings.
/// It uses FSM_Serialization's byte boundary; this is not a general-purpose object graph serializer.
/// </summary>
public sealed class StoryWorkspaceBinaryDocument : IBinarySerializable
{
    private const int FormatVersion = 15;
    private static readonly byte[] Magic = Encoding.ASCII.GetBytes("SBW1");

    public StoryWorkspaceBinaryDocument()
    {
    }

    public StoryWorkspaceBinaryDocument(StoryWorkspace workspace, IEnumerable<VocabularyConcept>? synonyms = null)
    {
        Workspace = workspace ?? throw new ArgumentNullException(nameof(workspace));
        Synonyms = synonyms?.ToList() ?? [];
    }

    public StoryWorkspace Workspace { get; private set; } = new();
    public List<VocabularyConcept> Synonyms { get; private set; } = [];

    public static StoryWorkspaceBinaryDocument FromSession(StoryBuilderSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return new StoryWorkspaceBinaryDocument(session.Workspace, session.Vocabulary.ExportConcepts());
    }

    public void RestoreInto(StoryBuilderSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        session.RestoreFrom(Workspace, Synonyms);
    }

    public void Pack(IBinaryStream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);
        if (!stream.CanWrite)
            throw new ArgumentException("The binary stream is not writable.", nameof(stream));

        EnsureWorkspaceIntegrity(Workspace);
        stream.Write(Magic);
        BinaryCodec.WriteInt32(stream, FormatVersion);
        WriteWorkspace(stream, Workspace);
        BinaryCodec.WriteList(stream, Synonyms, WriteVocabularyConcept);
    }

    public void Unpack(IBinaryStream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);
        if (!stream.CanRead)
            throw new ArgumentException("The binary stream is not readable.", nameof(stream));

        Span<byte> magic = stackalloc byte[4];
        BinaryCodec.ReadExactly(stream, magic);
        if (!magic.SequenceEqual(Magic))
            throw new InvalidDataException("The payload is not a StoryBuilder workspace document.");

        var version = BinaryCodec.ReadInt32(stream);
        if (version is not (4 or 5 or 6 or 7 or 8 or 9 or 10 or 11 or 12 or 13 or 14 or FormatVersion))
            throw new InvalidDataException($"Unsupported StoryBuilder workspace format version: {version}.");

        Workspace = ReadWorkspace(stream, version);
        Synonyms = BinaryCodec.ReadList(stream, ReadVocabularyConcept);
        EnsureWorkspaceIntegrity(Workspace);

        if (stream.Position != stream.Length)
            throw new InvalidDataException("The workspace payload contains trailing bytes.");
    }

    private static void EnsureWorkspaceIntegrity(StoryWorkspace workspace)
    {
        var issues = StoryWorkspaceValidator.Validate(workspace);
        if (issues.Count == 0)
            return;

        var preview = string.Join(Environment.NewLine, issues.Take(5).Select(issue => issue.Message));
        var remainder = issues.Count > 5
            ? $"{Environment.NewLine}...and {issues.Count - 5} more broken reference(s)."
            : string.Empty;
        throw new InvalidDataException(
            $"The StoryBuilder workspace contains {issues.Count} broken reference(s) and cannot be persisted or restored.{Environment.NewLine}{preview}{remainder}");
    }

    private static void AddPlacesInParentOrder(StoryWorkspace workspace, IReadOnlyCollection<PlaceRecord> places)
    {
        var pending = places.ToList();
        while (pending.Count > 0)
        {
            var ready = pending.Where(place =>
                place.ParentPlaceId is null ||
                workspace.Places.Any(existing => existing.Id == place.ParentPlaceId.Value)).ToList();

            if (ready.Count == 0)
            {
                var knownIds = pending.Select(place => place.Id).ToHashSet();
                var invalidParent = pending.FirstOrDefault(place =>
                    place.ParentPlaceId is Guid parentId && !knownIds.Contains(parentId));
                if (invalidParent is not null)
                    throw new InvalidDataException(
                        $"Place '{invalidParent.Id}' references missing parent '{invalidParent.ParentPlaceId}'.");

                throw new InvalidDataException(
                    "The workspace place hierarchy contains a containment cycle and cannot be restored.");
            }

            foreach (var place in ready)
            {
                workspace.AddPlace(place);
                pending.Remove(place);
            }
        }
    }

    private static void WriteWorkspace(IBinaryStream stream, StoryWorkspace workspace)
    {
        BinaryCodec.WriteGuid(stream, workspace.Id);
        BinaryCodec.WriteString(stream, workspace.Name);
        WriteExperience(stream, workspace.Experience);
        BinaryCodec.WriteList(stream, workspace.Timelines, WriteTimeline);
        BinaryCodec.WriteList(stream, workspace.PlanningPoints, WritePlanningPoint);
        BinaryCodec.WriteList(stream, workspace.Manuscripts, WriteManuscript);
        BinaryCodec.WriteList(stream, workspace.Premises, WritePremise);
        BinaryCodec.WriteList(stream, workspace.Characters, WriteCharacter);
        BinaryCodec.WriteList(stream, workspace.Places, WritePlace);
        BinaryCodec.WriteList(stream, workspace.Scenes, WriteScene);
        BinaryCodec.WriteList(stream, workspace.HistoricalClaims, WriteHistoricalClaim);
        BinaryCodec.WriteList(stream, workspace.Events, WriteStoryEvent);
        BinaryCodec.WriteList(stream, workspace.ObserverKnowledge, WriteObserverKnowledge);
        BinaryCodec.WriteList(stream, workspace.Campaigns, WriteCampaign);
        BinaryCodec.WriteList(stream, workspace.ParticipantActions, WriteParticipantAction);
        BinaryCodec.WriteList(stream, workspace.Sources, WriteSource);
        BinaryCodec.WriteList(stream, workspace.ContinuityIssues, WriteContinuityIssue);
        BinaryCodec.WriteString(stream, workspace.LegacyProjectSourceJson);
        BinaryCodec.WriteList(stream, workspace.PublishedEditions, WritePublishedEdition);
        BinaryCodec.WriteList(stream, workspace.VisualAssets, WriteVisualAsset);
        BinaryCodec.WriteList(stream, workspace.VisualAssetReviews, WriteVisualAssetReview);
        BinaryCodec.WriteList(stream, workspace.PageCompositions, WritePageComposition);
        BinaryCodec.WriteList(stream, workspace.Organizations, WriteOrganization);
        BinaryCodec.WriteList(stream, workspace.PublicationOutlets, WritePublicationOutlet);
        BinaryCodec.WriteList(stream, workspace.InWorldPublicationEditions, WriteInWorldPublicationEdition);
        BinaryCodec.WriteList(stream, workspace.SourcebookAttachments, WriteSourcebookAttachment);
        BinaryCodec.WriteList(stream, workspace.Adventures, WriteAdventure);
        BinaryCodec.WriteList(stream, workspace.Quests, WriteQuest);
        BinaryCodec.WriteList(stream, workspace.QuestObjectives, WriteQuestObjective);
        BinaryCodec.WriteList(stream, workspace.CampaignSessions, WriteCampaignSession);
        BinaryCodec.WriteList(stream, workspace.PublicationApprovalAttestations, WritePublicationApprovalAttestation);
        BinaryCodec.WriteList(stream, workspace.CompositionManifestProvenance, WriteCompositionManifestProvenance);
        BinaryCodec.WriteList(stream, workspace.OrganizationRelationships, WriteOrganizationRelationship);
        BinaryCodec.WriteList(stream, workspace.CampaignSessionJournal, WriteCampaignSessionJournalEntry);
        BinaryCodec.WriteList(stream, workspace.ParticipantActionAdjudications, WriteParticipantActionAdjudication);
        BinaryCodec.WriteList(stream, workspace.GameMasterInterventions, WriteGameMasterIntervention);
        BinaryCodec.WriteList(stream, workspace.ExperienceContainers, WriteExperienceContainer);
        BinaryCodec.WriteList(stream, workspace.SourceArtifacts, WriteSourceArtifact);
        BinaryCodec.WriteList(stream, workspace.SourceArtifactRevisions, WriteSourceArtifactRevision);
        BinaryCodec.WriteList(stream, workspace.SourceLocators, WriteSourceLocator);
        BinaryCodec.WriteList(stream, workspace.SourceRedactions, WriteSourceRedaction);
        BinaryCodec.WriteList(stream, workspace.SourceAssertions, WriteSourceAssertion);
        BinaryCodec.WriteList(stream, workspace.EvidenceReviewEntries, WriteEvidenceReviewEntry);
        BinaryCodec.WriteList(stream, workspace.InvestigativeClaims, WriteInvestigativeClaim);
        BinaryCodec.WriteList(stream, workspace.InvestigativeEntities, WriteInvestigativeEntity);
        BinaryCodec.WriteList(stream, workspace.InvestigativeEntityAliases, WriteInvestigativeEntityAlias);
    }

    private static StoryWorkspace ReadWorkspace(IBinaryStream stream, int formatVersion)
    {
        var id = BinaryCodec.ReadGuid(stream);
        var name = BinaryCodec.ReadRequiredString(stream, nameof(StoryWorkspace.Name));
        var experience = ReadExperience(stream);
        var timelines = BinaryCodec.ReadList(stream, ReadTimeline);
        var planningPoints = BinaryCodec.ReadList(stream, ReadPlanningPoint);
        var manuscripts = BinaryCodec.ReadList(stream, item => ReadManuscript(item, formatVersion));
        var premises = BinaryCodec.ReadList(stream, ReadPremise);
        var characters = BinaryCodec.ReadList(stream, ReadCharacter);
        var places = BinaryCodec.ReadList(stream, ReadPlace);
        var scenes = BinaryCodec.ReadList(stream, item => ReadScene(item, formatVersion));
        var claims = BinaryCodec.ReadList(stream, ReadHistoricalClaim);
        var events = BinaryCodec.ReadList(stream, ReadStoryEvent);
        var observerKnowledge = BinaryCodec.ReadList(stream, ReadObserverKnowledge);
        var campaigns = BinaryCodec.ReadList(stream, ReadCampaign);
        var actions = BinaryCodec.ReadList(stream, ReadParticipantAction);
        var sources = BinaryCodec.ReadList(stream, ReadSource);
        var issues = BinaryCodec.ReadList(stream, ReadContinuityIssue);
        var legacyProjectSourceJson = BinaryCodec.ReadString(stream);
        var publishedEditions = BinaryCodec.ReadList(stream, ReadPublishedEdition);
        var visualAssets = BinaryCodec.ReadList(stream, item => ReadVisualAsset(item, formatVersion));
        var visualAssetReviews = BinaryCodec.ReadList(stream, ReadVisualAssetReview);
        var pageCompositions = BinaryCodec.ReadList(stream, ReadPageComposition);
        var organizations = BinaryCodec.ReadList(stream, item => ReadOrganization(item, formatVersion));
        var publicationOutlets = BinaryCodec.ReadList(stream, ReadPublicationOutlet);
        var inWorldPublicationEditions = BinaryCodec.ReadList(stream, ReadInWorldPublicationEdition);
        var sourcebookAttachments = BinaryCodec.ReadList(stream, ReadSourcebookAttachment);
        var adventures = BinaryCodec.ReadList(stream, ReadAdventure);
        var quests = BinaryCodec.ReadList(stream, ReadQuest);
        var questObjectives = BinaryCodec.ReadList(stream, ReadQuestObjective);
        var campaignSessions = BinaryCodec.ReadList(stream, ReadCampaignSession);
        var publicationApprovals = formatVersion >= 6
            ? BinaryCodec.ReadList(stream, ReadPublicationApprovalAttestation)
            : [];
        var compositionManifestProvenance = formatVersion >= 7
            ? BinaryCodec.ReadList(stream, ReadCompositionManifestProvenance)
            : [];
        var organizationRelationships = formatVersion >= 8
            ? BinaryCodec.ReadList(stream, ReadOrganizationRelationship)
            : [];
        var campaignSessionJournal = formatVersion >= 10
            ? BinaryCodec.ReadList(stream, ReadCampaignSessionJournalEntry)
            : [];
        var participantActionAdjudications = formatVersion >= 11
            ? BinaryCodec.ReadList(stream, ReadParticipantActionAdjudication)
            : [];
        var gameMasterInterventions = formatVersion >= 11
            ? BinaryCodec.ReadList(stream, ReadGameMasterIntervention)
            : [];
        var experienceContainers = formatVersion >= 12
            ? BinaryCodec.ReadList(stream, ReadExperienceContainer)
            : [];
        var sourceArtifacts = formatVersion >= 13 ? BinaryCodec.ReadList(stream, ReadSourceArtifact) : [];
        var sourceArtifactRevisions = formatVersion >= 13 ? BinaryCodec.ReadList(stream, ReadSourceArtifactRevision) : [];
        var sourceLocators = formatVersion >= 13 ? BinaryCodec.ReadList(stream, ReadSourceLocator) : [];
        var sourceRedactions = formatVersion >= 13 ? BinaryCodec.ReadList(stream, ReadSourceRedaction) : [];
        var sourceAssertions = formatVersion >= 13 ? BinaryCodec.ReadList(stream, ReadSourceAssertion) : [];
        var evidenceReviewEntries = formatVersion >= 13 ? BinaryCodec.ReadList(stream, ReadEvidenceReviewEntry) : [];
        var investigativeClaims = formatVersion >= 14 ? BinaryCodec.ReadList(stream, ReadInvestigativeClaim) : [];
        var investigativeEntities = formatVersion >= 15 ? BinaryCodec.ReadList(stream, ReadInvestigativeEntity) : [];
        var investigativeEntityAliases = formatVersion >= 15 ? BinaryCodec.ReadList(stream, ReadInvestigativeEntityAlias) : [];

        var workspace = new StoryWorkspace { Id = id, Name = name, Experience = experience, LegacyProjectSourceJson = legacyProjectSourceJson };
        foreach (var item in timelines) workspace.AddTimeline(item);
        foreach (var item in planningPoints) workspace.AddPlanningPoint(item);
        foreach (var item in manuscripts) workspace.AddManuscript(item);
        // Persisted order preserves correction lineage: an earlier edition is added before its correction.
        foreach (var item in publishedEditions) workspace.AddPublishedEdition(item);
        foreach (var item in premises) workspace.AddPremise(item);
        foreach (var item in characters) workspace.AddCharacter(item);
        AddPlacesInParentOrder(workspace, places);
        foreach (var item in scenes) workspace.AddScene(item);
        foreach (var item in claims) workspace.AddClaim(item);
        foreach (var item in events) workspace.AddEvent(item);
        foreach (var item in observerKnowledge) workspace.AddObserverKnowledge(item);
        foreach (var item in campaigns) workspace.AddCampaign(item);
        foreach (var item in actions) workspace.AddParticipantAction(item);
        foreach (var item in sources) workspace.AddSource(item);
        foreach (var item in issues) workspace.AddContinuityIssue(item);
        foreach (var item in visualAssets) workspace.AddVisualAsset(item);
        foreach (var item in visualAssetReviews) workspace.AddVisualAssetReview(item);
        foreach (var item in pageCompositions) workspace.AddPageComposition(item);
        foreach (var item in organizations) workspace.AddOrganization(item);
        foreach (var item in organizationRelationships) workspace.AddOrganizationRelationship(item);
        foreach (var item in publicationOutlets) workspace.AddPublicationOutlet(item);
        foreach (var item in inWorldPublicationEditions) workspace.AddInWorldPublicationEdition(item);
        foreach (var item in sourcebookAttachments) workspace.AddSourcebookAttachment(item);
        foreach (var item in adventures) workspace.AddAdventure(item);
        foreach (var item in quests) workspace.AddQuest(item);
        foreach (var item in questObjectives) workspace.AddQuestObjective(item);
        foreach (var item in campaignSessions) workspace.AddCampaignSession(item);
        foreach (var item in campaignSessionJournal) workspace.AppendCampaignSessionJournalEntry(item);
        foreach (var item in participantActionAdjudications) workspace.AddParticipantActionAdjudication(item);
        foreach (var item in gameMasterInterventions) workspace.AddGameMasterIntervention(item);
        // Experience containers are restored only after every typed target collection is available.
        foreach (var item in experienceContainers) workspace.AddExperienceContainer(item);
        foreach (var item in sourceArtifacts) workspace.AddSourceArtifact(item);
        foreach (var item in sourceArtifactRevisions) workspace.AddSourceArtifactRevision(item);
        foreach (var item in sourceLocators) workspace.AddSourceLocator(item);
        foreach (var item in sourceRedactions) workspace.AddSourceRedaction(item);
        foreach (var item in sourceAssertions) workspace.AddSourceAssertion(item);
        foreach (var item in evidenceReviewEntries) workspace.AppendEvidenceReviewEntry(item);
        foreach (var item in investigativeClaims) workspace.AddInvestigativeClaim(item);
        foreach (var item in investigativeEntities) workspace.AddInvestigativeEntity(item);
        foreach (var item in investigativeEntityAliases) workspace.AddInvestigativeEntityAlias(item);
        foreach (var item in publicationApprovals) workspace.AddPublicationApprovalAttestation(item);
        foreach (var item in compositionManifestProvenance) workspace.AddCompositionManifestProvenance(item);
        return workspace;
    }


    private static void WriteInvestigativeEntity(IBinaryStream stream, InvestigativeEntity value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteEnum(stream, value.Kind);
        BinaryCodec.WriteString(stream, value.DisplayName);
        BinaryCodec.WriteString(stream, value.Description);
        BinaryCodec.WriteDateTimeOffset(stream, value.CreatedAtUtc);
    }

    private static InvestigativeEntity ReadInvestigativeEntity(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        Kind = BinaryCodec.ReadEnum<InvestigativeEntityKind>(stream),
        DisplayName = BinaryCodec.ReadRequiredString(stream, nameof(InvestigativeEntity.DisplayName)),
        Description = BinaryCodec.ReadRequiredString(stream, nameof(InvestigativeEntity.Description)),
        CreatedAtUtc = BinaryCodec.ReadDateTimeOffset(stream)
    };

    private static void WriteInvestigativeEntityAlias(IBinaryStream stream, InvestigativeEntityAlias value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteGuid(stream, value.EntityId);
        BinaryCodec.WriteGuid(stream, value.SourceAssertionId);
        BinaryCodec.WriteString(stream, value.Value);
        BinaryCodec.WriteEnum(stream, value.ReviewState);
        BinaryCodec.WriteDateTimeOffset(stream, value.RecordedAtUtc);
    }

    private static InvestigativeEntityAlias ReadInvestigativeEntityAlias(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        EntityId = BinaryCodec.ReadGuid(stream),
        SourceAssertionId = BinaryCodec.ReadGuid(stream),
        Value = BinaryCodec.ReadRequiredString(stream, nameof(InvestigativeEntityAlias.Value)),
        ReviewState = BinaryCodec.ReadEnum<EvidenceReviewState>(stream),
        RecordedAtUtc = BinaryCodec.ReadDateTimeOffset(stream)
    };

    private static void WriteInvestigativeClaim(IBinaryStream stream, InvestigativeClaim value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteString(stream, value.Statement);
        BinaryCodec.WriteEnum(stream, value.State);
        BinaryCodec.WriteGuidList(stream, value.SupportingAssertionIds);
        BinaryCodec.WriteGuidList(stream, value.ContradictingAssertionIds);
        BinaryCodec.WriteDateTimeOffset(stream, value.CreatedAtUtc);
    }

    private static InvestigativeClaim ReadInvestigativeClaim(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        Statement = BinaryCodec.ReadRequiredString(stream, nameof(InvestigativeClaim.Statement)),
        State = BinaryCodec.ReadEnum<InvestigativeClaimState>(stream),
        SupportingAssertionIds = BinaryCodec.ReadGuidList(stream),
        ContradictingAssertionIds = BinaryCodec.ReadGuidList(stream),
        CreatedAtUtc = BinaryCodec.ReadDateTimeOffset(stream)
    };

    private static void WriteSourceArtifact(IBinaryStream stream, SourceArtifactRecord value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteString(stream, value.Title);
        BinaryCodec.WriteEnum(stream, value.IntakeKind);
        BinaryCodec.WriteString(stream, value.IssuingAuthority);
        BinaryCodec.WriteString(stream, value.CanonicalUri);
        BinaryCodec.WriteBoolean(stream, value.PublishedAtUtc.HasValue);
        if (value.PublishedAtUtc.HasValue) BinaryCodec.WriteDateTimeOffset(stream, value.PublishedAtUtc.Value);
        BinaryCodec.WriteDateTimeOffset(stream, value.FirstRetrievedAtUtc);
        BinaryCodec.WriteEnum(stream, value.ReviewState);
        BinaryCodec.WriteString(stream, value.Attribution);
    }

    private static SourceArtifactRecord ReadSourceArtifact(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        Title = BinaryCodec.ReadRequiredString(stream, nameof(SourceArtifactRecord.Title)),
        IntakeKind = BinaryCodec.ReadEnum<EvidenceIntakeKind>(stream),
        IssuingAuthority = BinaryCodec.ReadRequiredString(stream, nameof(SourceArtifactRecord.IssuingAuthority)),
        CanonicalUri = BinaryCodec.ReadRequiredString(stream, nameof(SourceArtifactRecord.CanonicalUri)),
        PublishedAtUtc = BinaryCodec.ReadBoolean(stream) ? BinaryCodec.ReadDateTimeOffset(stream) : null,
        FirstRetrievedAtUtc = BinaryCodec.ReadDateTimeOffset(stream),
        ReviewState = BinaryCodec.ReadEnum<EvidenceReviewState>(stream),
        Attribution = BinaryCodec.ReadRequiredString(stream, nameof(SourceArtifactRecord.Attribution))
    };

    private static void WriteSourceArtifactRevision(IBinaryStream stream, SourceArtifactRevision value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteGuid(stream, value.ArtifactId);
        BinaryCodec.WriteInt32(stream, value.RevisionNumber);
        BinaryCodec.WriteString(stream, value.Sha256);
        BinaryCodec.WriteString(stream, value.MediaType);
        BinaryCodec.WriteInt64(stream, value.ByteLength);
        BinaryCodec.WriteDateTimeOffset(stream, value.CapturedAtUtc);
        BinaryCodec.WriteString(stream, value.OriginalFileName);
    }

    private static SourceArtifactRevision ReadSourceArtifactRevision(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        ArtifactId = BinaryCodec.ReadGuid(stream),
        RevisionNumber = BinaryCodec.ReadInt32(stream),
        Sha256 = BinaryCodec.ReadRequiredString(stream, nameof(SourceArtifactRevision.Sha256)),
        MediaType = BinaryCodec.ReadRequiredString(stream, nameof(SourceArtifactRevision.MediaType)),
        ByteLength = BinaryCodec.ReadInt64(stream),
        CapturedAtUtc = BinaryCodec.ReadDateTimeOffset(stream),
        OriginalFileName = BinaryCodec.ReadString(stream)
    };

    private static void WriteSourceLocator(IBinaryStream stream, SourceLocator value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteGuid(stream, value.ArtifactRevisionId);
        BinaryCodec.WriteEnum(stream, value.Kind);
        WriteNullableInt32(stream, value.PageNumber);
        WriteNullableInt32(stream, value.StartLine);
        WriteNullableInt32(stream, value.EndLine);
        BinaryCodec.WriteString(stream, value.ParagraphReference);
        WriteNullableInt64(stream, value.StartMilliseconds);
        WriteNullableInt64(stream, value.EndMilliseconds);
        WriteNullableInt64(stream, value.StartByte);
        WriteNullableInt64(stream, value.EndByteExclusive);
        BinaryCodec.WriteString(stream, value.LocatorNote);
    }

    private static SourceLocator ReadSourceLocator(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        ArtifactRevisionId = BinaryCodec.ReadGuid(stream),
        Kind = BinaryCodec.ReadEnum<SourceLocatorKind>(stream),
        PageNumber = ReadNullableInt32(stream),
        StartLine = ReadNullableInt32(stream),
        EndLine = ReadNullableInt32(stream),
        ParagraphReference = BinaryCodec.ReadString(stream),
        StartMilliseconds = ReadNullableInt64(stream),
        EndMilliseconds = ReadNullableInt64(stream),
        StartByte = ReadNullableInt64(stream),
        EndByteExclusive = ReadNullableInt64(stream),
        LocatorNote = BinaryCodec.ReadString(stream)
    };

    private static void WriteSourceRedaction(IBinaryStream stream, SourceRedactionAnnotation value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteGuid(stream, value.SourceLocatorId);
        BinaryCodec.WriteInt32(stream, value.VisibleStartOffset);
        BinaryCodec.WriteInt32(stream, value.VisibleLength);
        BinaryCodec.WriteString(stream, value.VisibleMarker);
        BinaryCodec.WriteString(stream, value.AnnotationNote);
    }

    private static SourceRedactionAnnotation ReadSourceRedaction(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        SourceLocatorId = BinaryCodec.ReadGuid(stream),
        VisibleStartOffset = BinaryCodec.ReadInt32(stream),
        VisibleLength = BinaryCodec.ReadInt32(stream),
        VisibleMarker = BinaryCodec.ReadRequiredString(stream, nameof(SourceRedactionAnnotation.VisibleMarker)),
        AnnotationNote = BinaryCodec.ReadString(stream)
    };

    private static void WriteSourceAssertion(IBinaryStream stream, SourceAssertion value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteGuid(stream, value.ArtifactRevisionId);
        BinaryCodec.WriteGuid(stream, value.SourceLocatorId);
        BinaryCodec.WriteEnum(stream, value.Kind);
        BinaryCodec.WriteString(stream, value.AssertedBy);
        BinaryCodec.WriteString(stream, value.Text);
        BinaryCodec.WriteEnum(stream, value.ReviewState);
    }

    private static SourceAssertion ReadSourceAssertion(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        ArtifactRevisionId = BinaryCodec.ReadGuid(stream),
        SourceLocatorId = BinaryCodec.ReadGuid(stream),
        Kind = BinaryCodec.ReadEnum<SourceAssertionKind>(stream),
        AssertedBy = BinaryCodec.ReadRequiredString(stream, nameof(SourceAssertion.AssertedBy)),
        Text = BinaryCodec.ReadRequiredString(stream, nameof(SourceAssertion.Text)),
        ReviewState = BinaryCodec.ReadEnum<EvidenceReviewState>(stream)
    };

    private static void WriteEvidenceReviewEntry(IBinaryStream stream, EvidenceReviewEntry value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteGuid(stream, value.SubjectRecordId);
        BinaryCodec.WriteString(stream, value.SubjectRecordType);
        BinaryCodec.WriteEnum(stream, value.Decision);
        BinaryCodec.WriteString(stream, value.Reviewer);
        BinaryCodec.WriteDateTimeOffset(stream, value.ReviewedAtUtc);
        BinaryCodec.WriteString(stream, value.Rationale);
        BinaryCodec.WriteNullableGuid(stream, value.SupersedesReviewEntryId);
    }

    private static EvidenceReviewEntry ReadEvidenceReviewEntry(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        SubjectRecordId = BinaryCodec.ReadGuid(stream),
        SubjectRecordType = BinaryCodec.ReadRequiredString(stream, nameof(EvidenceReviewEntry.SubjectRecordType)),
        Decision = BinaryCodec.ReadEnum<EvidenceReviewDecision>(stream),
        Reviewer = BinaryCodec.ReadRequiredString(stream, nameof(EvidenceReviewEntry.Reviewer)),
        ReviewedAtUtc = BinaryCodec.ReadDateTimeOffset(stream),
        Rationale = BinaryCodec.ReadRequiredString(stream, nameof(EvidenceReviewEntry.Rationale)),
        SupersedesReviewEntryId = BinaryCodec.ReadNullableGuid(stream)
    };

    private static void WriteNullableInt32(IBinaryStream stream, int? value)
    {
        BinaryCodec.WriteBoolean(stream, value.HasValue);
        if (value.HasValue) BinaryCodec.WriteInt32(stream, value.Value);
    }

    private static int? ReadNullableInt32(IBinaryStream stream) =>
        BinaryCodec.ReadBoolean(stream) ? BinaryCodec.ReadInt32(stream) : null;

    private static void WriteNullableInt64(IBinaryStream stream, long? value)
    {
        BinaryCodec.WriteBoolean(stream, value.HasValue);
        if (value.HasValue) BinaryCodec.WriteInt64(stream, value.Value);
    }

    private static long? ReadNullableInt64(IBinaryStream stream) =>
        BinaryCodec.ReadBoolean(stream) ? BinaryCodec.ReadInt64(stream) : null;

    private static void WriteExperienceContainer(IBinaryStream stream, ExperienceContainerRecord value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteString(stream, value.Name);
        BinaryCodec.WriteString(stream, value.Purpose);
        BinaryCodec.WriteNullableGuid(stream, value.ParentExperienceId);
        BinaryCodec.WriteInt32(stream, value.Sequence);
        BinaryCodec.WriteGuid(stream, value.RevisionId);
        BinaryCodec.WriteInt32(stream, value.RevisionNumber);
        BinaryCodec.WriteNullableGuid(stream, value.SupersedesRevisionId);
        BinaryCodec.WriteString(stream, value.Attribution);
        BinaryCodec.WriteList(stream, value.ContentReferences, WriteExperienceContentReference);
    }

    private static ExperienceContainerRecord ReadExperienceContainer(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        Name = BinaryCodec.ReadRequiredString(stream, nameof(ExperienceContainerRecord.Name)),
        Purpose = BinaryCodec.ReadRequiredString(stream, nameof(ExperienceContainerRecord.Purpose)),
        ParentExperienceId = BinaryCodec.ReadNullableGuid(stream),
        Sequence = BinaryCodec.ReadInt32(stream),
        RevisionId = BinaryCodec.ReadGuid(stream),
        RevisionNumber = BinaryCodec.ReadInt32(stream),
        SupersedesRevisionId = BinaryCodec.ReadNullableGuid(stream),
        Attribution = BinaryCodec.ReadRequiredString(stream, nameof(ExperienceContainerRecord.Attribution)),
        ContentReferences = BinaryCodec.ReadList(stream, ReadExperienceContentReference)
    };

    private static void WriteExperienceContentReference(IBinaryStream stream, ExperienceContentReference value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteEnum(stream, value.Kind);
        BinaryCodec.WriteGuid(stream, value.TargetId);
        BinaryCodec.WriteNullableGuid(stream, value.TargetRevisionId);
        BinaryCodec.WriteInt32(stream, value.Sequence);
        BinaryCodec.WriteString(stream, value.Attribution);
    }

    private static ExperienceContentReference ReadExperienceContentReference(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        Kind = BinaryCodec.ReadEnum<ExperienceContentReferenceKind>(stream),
        TargetId = BinaryCodec.ReadGuid(stream),
        TargetRevisionId = BinaryCodec.ReadNullableGuid(stream),
        Sequence = BinaryCodec.ReadInt32(stream),
        Attribution = BinaryCodec.ReadRequiredString(stream, nameof(ExperienceContentReference.Attribution))
    };

    private static void WriteExperience(IBinaryStream stream, ExperienceDefinition value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteString(stream, value.Name);
        BinaryCodec.WriteString(stream, value.Purpose);
        BinaryCodec.WriteString(stream, value.Audience);
        BinaryCodec.WriteStringList(stream, value.Capabilities);
        BinaryCodec.WriteStringList(stream, value.Constraints);
        BinaryCodec.WriteList(stream, value.Decisions, WriteDesignDecision);
    }

    private static ExperienceDefinition ReadExperience(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        Name = BinaryCodec.ReadRequiredString(stream, nameof(ExperienceDefinition.Name)),
        Purpose = BinaryCodec.ReadRequiredString(stream, nameof(ExperienceDefinition.Purpose)),
        Audience = BinaryCodec.ReadRequiredString(stream, nameof(ExperienceDefinition.Audience)),
        Capabilities = BinaryCodec.ReadStringList(stream),
        Constraints = BinaryCodec.ReadStringList(stream),
        Decisions = BinaryCodec.ReadList(stream, ReadDesignDecision)
    };

    private static void WriteDesignDecision(IBinaryStream stream, DesignDecision value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteString(stream, value.Decision);
        BinaryCodec.WriteString(stream, value.Rationale);
        BinaryCodec.WriteEnum(stream, value.Status);
        BinaryCodec.WriteString(stream, value.EvidenceReference);
    }

    private static DesignDecision ReadDesignDecision(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        Decision = BinaryCodec.ReadRequiredString(stream, nameof(DesignDecision.Decision)),
        Rationale = BinaryCodec.ReadRequiredString(stream, nameof(DesignDecision.Rationale)),
        Status = BinaryCodec.ReadEnum<CanonStatus>(stream),
        EvidenceReference = BinaryCodec.ReadString(stream)
    };

    private static void WriteTimeline(IBinaryStream stream, TimelineDefinition value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteString(stream, value.Name);
        BinaryCodec.WriteString(stream, value.Description);
        BinaryCodec.WriteNullableGuid(stream, value.ParentTimelineId);
        BinaryCodec.WriteDateTimeOffset(stream, value.CreatedAtUtc);
    }

    private static TimelineDefinition ReadTimeline(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        Name = BinaryCodec.ReadRequiredString(stream, nameof(TimelineDefinition.Name)),
        Description = BinaryCodec.ReadRequiredString(stream, nameof(TimelineDefinition.Description)),
        ParentTimelineId = BinaryCodec.ReadNullableGuid(stream),
        CreatedAtUtc = BinaryCodec.ReadDateTimeOffset(stream)
    };

    private static void WritePlanningPoint(IBinaryStream stream, TimelinePlanningPoint value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteGuid(stream, value.TimelineId);
        BinaryCodec.WriteString(stream, value.Label);
        BinaryCodec.WriteString(stream, value.Intent);
        BinaryCodec.WriteString(stream, value.ApproximatePlacement);
        BinaryCodec.WriteEnum(stream, value.PlacementKind);
        BinaryCodec.WriteEnum(stream, value.Status);
        BinaryCodec.WriteStringList(stream, value.Alternatives);
        BinaryCodec.WriteGuidList(stream, value.RelatedSceneIds);
        BinaryCodec.WriteGuidList(stream, value.RelatedEventIds);
        BinaryCodec.WriteNullableGuid(stream, value.PromotedEventId);
        BinaryCodec.WriteDateTimeOffset(stream, value.CreatedAtUtc);
        BinaryCodec.WriteDateTimeOffset(stream, value.UpdatedAtUtc);
    }

    private static TimelinePlanningPoint ReadPlanningPoint(IBinaryStream stream)
    {
        var id = BinaryCodec.ReadGuid(stream);
        var timelineId = BinaryCodec.ReadGuid(stream);
        var label = BinaryCodec.ReadRequiredString(stream, nameof(TimelinePlanningPoint.Label));
        var intent = BinaryCodec.ReadRequiredString(stream, nameof(TimelinePlanningPoint.Intent));
        var approximatePlacement = BinaryCodec.ReadRequiredString(stream, nameof(TimelinePlanningPoint.ApproximatePlacement));
        var placementKind = BinaryCodec.ReadEnum<TimelinePlacementKind>(stream);
        var status = BinaryCodec.ReadEnum<TimelinePlanningStatus>(stream);
        var alternatives = BinaryCodec.ReadStringList(stream);
        var relatedSceneIds = BinaryCodec.ReadGuidList(stream);
        var relatedEventIds = BinaryCodec.ReadGuidList(stream);
        var promotedEventId = BinaryCodec.ReadNullableGuid(stream);
        return new TimelinePlanningPoint
        {
            Id = id,
            TimelineId = timelineId,
            Label = label,
            Intent = intent,
            ApproximatePlacement = approximatePlacement,
            PlacementKind = placementKind,
            Status = status,
            Alternatives = alternatives,
            RelatedSceneIds = relatedSceneIds,
            RelatedEventIds = relatedEventIds,
            PromotedEventId = promotedEventId,
            CreatedAtUtc = BinaryCodec.ReadDateTimeOffset(stream),
            UpdatedAtUtc = BinaryCodec.ReadDateTimeOffset(stream)
        };
    }

    private static void WriteManuscript(IBinaryStream stream, ManuscriptEdition value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteString(stream, value.Title);
        BinaryCodec.WriteString(stream, value.Subtitle);
        BinaryCodec.WriteString(stream, value.Author);
        BinaryCodec.WriteEnum(stream, value.Status);
        BinaryCodec.WriteList(stream, value.Sections, WriteManuscriptSection);
        BinaryCodec.WriteDateTimeOffset(stream, value.CreatedAtUtc);
        BinaryCodec.WriteDateTimeOffset(stream, value.UpdatedAtUtc);
    }

    private static ManuscriptEdition ReadManuscript(IBinaryStream stream, int formatVersion) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        Title = BinaryCodec.ReadRequiredString(stream, nameof(ManuscriptEdition.Title)),
        Subtitle = BinaryCodec.ReadRequiredString(stream, nameof(ManuscriptEdition.Subtitle)),
        Author = BinaryCodec.ReadRequiredString(stream, nameof(ManuscriptEdition.Author)),
        Status = BinaryCodec.ReadEnum<CanonStatus>(stream),
        Sections = BinaryCodec.ReadList(stream, item => ReadManuscriptSection(item, formatVersion)),
        CreatedAtUtc = BinaryCodec.ReadDateTimeOffset(stream),
        UpdatedAtUtc = BinaryCodec.ReadDateTimeOffset(stream)
    };

    private static void WriteManuscriptSection(IBinaryStream stream, ManuscriptSection value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteInt32(stream, value.Sequence);
        BinaryCodec.WriteEnum(stream, value.Kind);
        BinaryCodec.WriteString(stream, value.Title);
        BinaryCodec.WriteString(stream, value.Body);
        BinaryCodec.WriteGuidList(stream, value.SceneIds);
        BinaryCodec.WriteGuidList(stream, value.EventIds);
        BinaryCodec.WriteList(stream, value.NarrationAcceptances, WriteNarrationAcceptance);
    }

    private static ManuscriptSection ReadManuscriptSection(IBinaryStream stream, int formatVersion)
    {
        var section = new ManuscriptSection
        {
            Id = BinaryCodec.ReadGuid(stream),
            Sequence = BinaryCodec.ReadInt32(stream),
            Kind = BinaryCodec.ReadEnum<ManuscriptSectionKind>(stream),
            Title = BinaryCodec.ReadRequiredString(stream, nameof(ManuscriptSection.Title)),
            Body = BinaryCodec.ReadRequiredString(stream, nameof(ManuscriptSection.Body)),
            SceneIds = BinaryCodec.ReadGuidList(stream),
            EventIds = BinaryCodec.ReadGuidList(stream)
        };
        return formatVersion >= 5
            ? section with { NarrationAcceptances = BinaryCodec.ReadList(stream, ReadNarrationAcceptance) }
            : section;
    }

    private static void WriteNarrationAcceptance(IBinaryStream stream, NarrationAcceptanceRecord value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteGuid(stream, value.RequestId);
        BinaryCodec.WriteGuid(stream, value.SceneId);
        BinaryCodec.WriteString(stream, value.AcceptedText);
        BinaryCodec.WriteString(stream, value.Author);
        BinaryCodec.WriteString(stream, value.ProviderId);
        BinaryCodec.WriteString(stream, value.ModelId);
        BinaryCodec.WriteDateTimeOffset(stream, value.AcceptedAtUtc);
        BinaryCodec.WriteList(stream, value.Segments, WriteNarrationDraftSegment);
        BinaryCodec.WriteList(stream, value.Claims, WriteNarrationEventClaim);
    }

    private static NarrationAcceptanceRecord ReadNarrationAcceptance(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        RequestId = BinaryCodec.ReadGuid(stream),
        SceneId = BinaryCodec.ReadGuid(stream),
        AcceptedText = BinaryCodec.ReadRequiredString(stream, nameof(NarrationAcceptanceRecord.AcceptedText)),
        Author = BinaryCodec.ReadRequiredString(stream, nameof(NarrationAcceptanceRecord.Author)),
        ProviderId = BinaryCodec.ReadString(stream),
        ModelId = BinaryCodec.ReadString(stream),
        AcceptedAtUtc = BinaryCodec.ReadDateTimeOffset(stream),
        Segments = Array.AsReadOnly(BinaryCodec.ReadList(stream, ReadNarrationDraftSegment).ToArray()),
        Claims = Array.AsReadOnly(BinaryCodec.ReadList(stream, ReadNarrationEventClaim).ToArray())
    };

    private static void WriteNarrationDraftSegment(IBinaryStream stream, NarrationDraftSegment value)
    {
        BinaryCodec.WriteInt32(stream, value.Start);
        BinaryCodec.WriteInt32(stream, value.Length);
        BinaryCodec.WriteGuidList(stream, value.SourceBeatIds);
        BinaryCodec.WriteGuidList(stream, value.EventIds);
    }

    private static NarrationDraftSegment ReadNarrationDraftSegment(IBinaryStream stream) => new(
        BinaryCodec.ReadInt32(stream),
        BinaryCodec.ReadInt32(stream),
        Array.AsReadOnly(BinaryCodec.ReadGuidList(stream).ToArray()),
        Array.AsReadOnly(BinaryCodec.ReadGuidList(stream).ToArray()));

    private static void WriteNarrationEventClaim(IBinaryStream stream, NarrationEventClaim value)
    {
        BinaryCodec.WriteGuid(stream, value.EventId);
        BinaryCodec.WriteEnum(stream, value.Mode);
    }

    private static NarrationEventClaim ReadNarrationEventClaim(IBinaryStream stream) => new(
        BinaryCodec.ReadGuid(stream),
        BinaryCodec.ReadEnum<NarrationClaimMode>(stream));

    private static void WritePublishedEdition(IBinaryStream stream, PublishedBookEdition value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteGuid(stream, value.ManuscriptId);
        BinaryCodec.WriteString(stream, value.Title);
        BinaryCodec.WriteString(stream, value.Subtitle);
        BinaryCodec.WriteString(stream, value.Author);
        BinaryCodec.WriteString(stream, value.Markdown);
        BinaryCodec.WriteString(stream, value.ContentSha256);
        BinaryCodec.WriteDateTimeOffset(stream, value.PublishedAtUtc);
        BinaryCodec.WriteDateTimeOffset(stream, value.SourceUpdatedAtUtc);
        BinaryCodec.WriteNullableGuid(stream, value.PreviousEditionId);
        BinaryCodec.WriteString(stream, value.CorrectionNotes);
        BinaryCodec.WriteList(stream, value.SectionIds, (target, id) => BinaryCodec.WriteGuid(target, id));
        BinaryCodec.WriteList(stream, value.SceneIds, (target, id) => BinaryCodec.WriteGuid(target, id));
        BinaryCodec.WriteList(stream, value.EventIds, (target, id) => BinaryCodec.WriteGuid(target, id));
    }

    private static PublishedBookEdition ReadPublishedEdition(IBinaryStream stream)
    {
        var id = BinaryCodec.ReadGuid(stream);
        var manuscriptId = BinaryCodec.ReadGuid(stream);
        var title = BinaryCodec.ReadRequiredString(stream, nameof(PublishedBookEdition.Title));
        var subtitle = BinaryCodec.ReadRequiredString(stream, nameof(PublishedBookEdition.Subtitle));
        var author = BinaryCodec.ReadRequiredString(stream, nameof(PublishedBookEdition.Author));
        var markdown = BinaryCodec.ReadRequiredString(stream, nameof(PublishedBookEdition.Markdown));
        var contentSha256 = BinaryCodec.ReadRequiredString(stream, nameof(PublishedBookEdition.ContentSha256));
        var publishedAtUtc = BinaryCodec.ReadDateTimeOffset(stream);
        var sourceUpdatedAtUtc = BinaryCodec.ReadDateTimeOffset(stream);
        var previousEditionId = BinaryCodec.ReadNullableGuid(stream);
        var correctionNotes = BinaryCodec.ReadString(stream);
        var sectionIds = Array.AsReadOnly(BinaryCodec.ReadGuidList(stream).ToArray());
        IReadOnlyList<Guid> sceneIds = Array.AsReadOnly(BinaryCodec.ReadGuidList(stream).ToArray());
        var eventIds = Array.AsReadOnly(BinaryCodec.ReadGuidList(stream).ToArray());
        return new PublishedBookEdition
        {
            Id = id,
            ManuscriptId = manuscriptId,
            Title = title,
            Subtitle = subtitle,
            Author = author,
            Markdown = markdown,
            ContentSha256 = contentSha256,
            PublishedAtUtc = publishedAtUtc,
            SourceUpdatedAtUtc = sourceUpdatedAtUtc,
            PreviousEditionId = previousEditionId,
            CorrectionNotes = correctionNotes,
            SectionIds = sectionIds,
            SceneIds = sceneIds,
            EventIds = eventIds
        };
    }

    private static void WritePremise(IBinaryStream stream, StoryPremise value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteString(stream, value.Title);
        BinaryCodec.WriteString(stream, value.Vision);
        BinaryCodec.WriteString(stream, value.Scale);
        BinaryCodec.WriteString(stream, value.Genre);
        BinaryCodec.WriteString(stream, value.CreationApproach);
        BinaryCodec.WriteString(stream, value.PrimaryTarget);
        BinaryCodec.WriteEnum(stream, value.Status);
        BinaryCodec.WriteDateTimeOffset(stream, value.CreatedAtUtc);
        BinaryCodec.WriteDateTimeOffset(stream, value.UpdatedAtUtc);
    }

    private static StoryPremise ReadPremise(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        Title = BinaryCodec.ReadRequiredString(stream, nameof(StoryPremise.Title)),
        Vision = BinaryCodec.ReadRequiredString(stream, nameof(StoryPremise.Vision)),
        Scale = BinaryCodec.ReadString(stream),
        Genre = BinaryCodec.ReadString(stream),
        CreationApproach = BinaryCodec.ReadString(stream),
        PrimaryTarget = BinaryCodec.ReadString(stream),
        Status = BinaryCodec.ReadEnum<CanonStatus>(stream),
        CreatedAtUtc = BinaryCodec.ReadDateTimeOffset(stream),
        UpdatedAtUtc = BinaryCodec.ReadDateTimeOffset(stream)
    };

    private static void WriteCharacter(IBinaryStream stream, CharacterProfile value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteString(stream, value.Name);
        BinaryCodec.WriteString(stream, value.Role);
        BinaryCodec.WriteString(stream, value.Description);
        BinaryCodec.WriteString(stream, value.Pronouns);
        BinaryCodec.WriteString(stream, value.Species);
        BinaryCodec.WriteEnum(stream, value.NarrativeRole);
        BinaryCodec.WriteEnum(stream, value.Status);
        BinaryCodec.WriteList(stream, value.Traits, WriteCharacterTrait);
        BinaryCodec.WriteList(stream, value.Relationships, WriteCharacterRelationship);
        BinaryCodec.WriteCount(stream, value.Notes.Count);
        foreach (var note in value.Notes.OrderBy(pair => pair.Key, StringComparer.OrdinalIgnoreCase))
        {
            BinaryCodec.WriteString(stream, note.Key);
            BinaryCodec.WriteString(stream, note.Value);
        }
        BinaryCodec.WriteDateTimeOffset(stream, value.CreatedAtUtc);
        BinaryCodec.WriteDateTimeOffset(stream, value.UpdatedAtUtc);
    }

    private static CharacterProfile ReadCharacter(IBinaryStream stream)
    {
        var id = BinaryCodec.ReadGuid(stream);
        var name = BinaryCodec.ReadRequiredString(stream, nameof(CharacterProfile.Name));
        var role = BinaryCodec.ReadRequiredString(stream, nameof(CharacterProfile.Role));
        var description = BinaryCodec.ReadRequiredString(stream, nameof(CharacterProfile.Description));
        var pronouns = BinaryCodec.ReadString(stream);
        var species = BinaryCodec.ReadString(stream);
        var narrativeRole = BinaryCodec.ReadEnum<CharacterNarrativeRole>(stream);
        var status = BinaryCodec.ReadEnum<CanonStatus>(stream);
        var traits = BinaryCodec.ReadList(stream, ReadCharacterTrait);
        var relationships = BinaryCodec.ReadList(stream, ReadCharacterRelationship);
        var notes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var noteCount = BinaryCodec.ReadCount(stream);
        for (var i = 0; i < noteCount; i++)
            notes.Add(BinaryCodec.ReadRequiredString(stream, "note key"), BinaryCodec.ReadRequiredString(stream, "note value"));

        return new CharacterProfile
        {
            Id = id,
            Name = name,
            Role = role,
            Description = description,
            Pronouns = pronouns,
            Species = species,
            NarrativeRole = narrativeRole,
            Status = status,
            Traits = traits,
            Relationships = relationships,
            Notes = notes,
            CreatedAtUtc = BinaryCodec.ReadDateTimeOffset(stream),
            UpdatedAtUtc = BinaryCodec.ReadDateTimeOffset(stream)
        };
    }

    private static void WriteCharacterTrait(IBinaryStream stream, CharacterTrait value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteString(stream, value.Term);
        BinaryCodec.WriteString(stream, value.Category);
        BinaryCodec.WriteDouble(stream, value.Intensity);
        BinaryCodec.WriteString(stream, value.Notes);
        BinaryCodec.WriteString(stream, value.Attribution);
        BinaryCodec.WriteEnum(stream, value.Status);
    }

    private static CharacterTrait ReadCharacterTrait(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        Term = BinaryCodec.ReadRequiredString(stream, nameof(CharacterTrait.Term)),
        Category = BinaryCodec.ReadRequiredString(stream, nameof(CharacterTrait.Category)),
        Intensity = BinaryCodec.ReadDouble(stream),
        Notes = BinaryCodec.ReadString(stream),
        Attribution = BinaryCodec.ReadRequiredString(stream, nameof(CharacterTrait.Attribution)),
        Status = BinaryCodec.ReadEnum<CanonStatus>(stream)
    };

    private static void WriteCharacterRelationship(IBinaryStream stream, CharacterRelationship value)
    {
        BinaryCodec.WriteGuid(stream, value.TargetCharacterId);
        BinaryCodec.WriteString(stream, value.Label);
        BinaryCodec.WriteString(stream, value.Notes);
        BinaryCodec.WriteEnum(stream, value.Status);
    }

    private static CharacterRelationship ReadCharacterRelationship(IBinaryStream stream) => new()
    {
        TargetCharacterId = BinaryCodec.ReadGuid(stream),
        Label = BinaryCodec.ReadRequiredString(stream, nameof(CharacterRelationship.Label)),
        Notes = BinaryCodec.ReadString(stream),
        Status = BinaryCodec.ReadEnum<CanonStatus>(stream)
    };

    private static void WritePlace(IBinaryStream stream, PlaceRecord value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteString(stream, value.Name);
        BinaryCodec.WriteString(stream, value.Description);
        BinaryCodec.WriteString(stream, value.Kind);
        BinaryCodec.WriteNullableGuid(stream, value.ParentPlaceId);
        BinaryCodec.WriteEnum(stream, value.Status);
        BinaryCodec.WriteDateTimeOffset(stream, value.CreatedAtUtc);
        BinaryCodec.WriteDateTimeOffset(stream, value.UpdatedAtUtc);
    }

    private static PlaceRecord ReadPlace(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        Name = BinaryCodec.ReadRequiredString(stream, nameof(PlaceRecord.Name)),
        Description = BinaryCodec.ReadRequiredString(stream, nameof(PlaceRecord.Description)),
        Kind = BinaryCodec.ReadRequiredString(stream, nameof(PlaceRecord.Kind)),
        ParentPlaceId = BinaryCodec.ReadNullableGuid(stream),
        Status = BinaryCodec.ReadEnum<CanonStatus>(stream),
        CreatedAtUtc = BinaryCodec.ReadDateTimeOffset(stream),
        UpdatedAtUtc = BinaryCodec.ReadDateTimeOffset(stream)
    };

    private static void WriteOrganization(IBinaryStream stream, OrganizationRecord value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteString(stream, value.Name);
        BinaryCodec.WriteString(stream, value.Kind);
        BinaryCodec.WriteString(stream, value.Description);
        BinaryCodec.WriteEnum(stream, value.Status);
        BinaryCodec.WriteDateTimeOffset(stream, value.CreatedAtUtc);
        BinaryCodec.WriteDateTimeOffset(stream, value.UpdatedAtUtc);
        BinaryCodec.WriteString(stream, value.FoundingPeriod);
        BinaryCodec.WriteString(stream, value.ActivePeriod);
        BinaryCodec.WriteList(stream, value.SourceIds, static (output, id) => BinaryCodec.WriteGuid(output, id));
    }

    private static OrganizationRecord ReadOrganization(IBinaryStream stream, int formatVersion)
    {
        var organization = new OrganizationRecord
        {
            Id = BinaryCodec.ReadGuid(stream),
            Name = BinaryCodec.ReadRequiredString(stream, nameof(OrganizationRecord.Name)),
            Kind = BinaryCodec.ReadRequiredString(stream, nameof(OrganizationRecord.Kind)),
            Description = BinaryCodec.ReadRequiredString(stream, nameof(OrganizationRecord.Description)),
            Status = BinaryCodec.ReadEnum<CanonStatus>(stream),
            CreatedAtUtc = BinaryCodec.ReadDateTimeOffset(stream),
            UpdatedAtUtc = BinaryCodec.ReadDateTimeOffset(stream)
        };
        return formatVersion >= 8
            ? organization with
            {
                FoundingPeriod = BinaryCodec.ReadRequiredString(stream, nameof(OrganizationRecord.FoundingPeriod)),
                ActivePeriod = BinaryCodec.ReadRequiredString(stream, nameof(OrganizationRecord.ActivePeriod)),
                SourceIds = BinaryCodec.ReadList(stream, BinaryCodec.ReadGuid)
            }
            : organization;
    }

    private static void WriteOrganizationRelationship(IBinaryStream stream, OrganizationRelationshipRecord value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteGuid(stream, value.SourceOrganizationId);
        BinaryCodec.WriteGuid(stream, value.TargetOrganizationId);
        BinaryCodec.WriteEnum(stream, value.Kind);
        BinaryCodec.WriteString(stream, value.Attribution);
        BinaryCodec.WriteString(stream, value.Notes);
        BinaryCodec.WriteEnum(stream, value.Status);
        BinaryCodec.WriteList(stream, value.SourceIds, static (output, id) => BinaryCodec.WriteGuid(output, id));
        BinaryCodec.WriteDateTimeOffset(stream, value.CreatedAtUtc);
        BinaryCodec.WriteDateTimeOffset(stream, value.UpdatedAtUtc);
    }

    private static OrganizationRelationshipRecord ReadOrganizationRelationship(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        SourceOrganizationId = BinaryCodec.ReadGuid(stream),
        TargetOrganizationId = BinaryCodec.ReadGuid(stream),
        Kind = BinaryCodec.ReadEnum<OrganizationRelationshipKind>(stream),
        Attribution = BinaryCodec.ReadRequiredString(stream, nameof(OrganizationRelationshipRecord.Attribution)),
        Notes = BinaryCodec.ReadRequiredString(stream, nameof(OrganizationRelationshipRecord.Notes)),
        Status = BinaryCodec.ReadEnum<CanonStatus>(stream),
        SourceIds = BinaryCodec.ReadList(stream, BinaryCodec.ReadGuid),
        CreatedAtUtc = BinaryCodec.ReadDateTimeOffset(stream),
        UpdatedAtUtc = BinaryCodec.ReadDateTimeOffset(stream)
    };

    private static void WriteScene(IBinaryStream stream, SceneRecord value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteString(stream, value.Title);
        BinaryCodec.WriteString(stream, value.Location);
        BinaryCodec.WriteNullableGuid(stream, value.PlaceId);
        BinaryCodec.WriteString(stream, value.Purpose);
        BinaryCodec.WriteEnum(stream, value.CaptureMode);
        BinaryCodec.WriteEnum(stream, value.Status);
        BinaryCodec.WriteList(stream, value.Beats, WriteSceneBeat);
        BinaryCodec.WriteDateTimeOffset(stream, value.CreatedAtUtc);
        BinaryCodec.WriteDateTimeOffset(stream, value.UpdatedAtUtc);
        BinaryCodec.WriteGuid(stream, value.RevisionId);
        BinaryCodec.WriteInt32(stream, value.RevisionNumber);
        BinaryCodec.WriteNullableGuid(stream, value.SupersedesRevisionId);
    }

    private static SceneRecord ReadScene(IBinaryStream stream, int formatVersion)
    {
        var id = BinaryCodec.ReadGuid(stream);
        var scene = new SceneRecord
        {
            Id = id,
            Title = BinaryCodec.ReadRequiredString(stream, nameof(SceneRecord.Title)),
            Location = BinaryCodec.ReadString(stream),
            PlaceId = BinaryCodec.ReadNullableGuid(stream),
            Purpose = BinaryCodec.ReadString(stream),
            CaptureMode = BinaryCodec.ReadEnum<SceneCaptureMode>(stream),
            Status = BinaryCodec.ReadEnum<SceneStatus>(stream),
            Beats = BinaryCodec.ReadList(stream, item => ReadSceneBeat(item, formatVersion)),
            CreatedAtUtc = BinaryCodec.ReadDateTimeOffset(stream),
            UpdatedAtUtc = BinaryCodec.ReadDateTimeOffset(stream)
        };
        if (formatVersion < 9)
            return scene with { RevisionId = id, RevisionNumber = 1, SupersedesRevisionId = null };
        return scene with
        {
            RevisionId = BinaryCodec.ReadGuid(stream),
            RevisionNumber = BinaryCodec.ReadInt32(stream),
            SupersedesRevisionId = BinaryCodec.ReadNullableGuid(stream)
        };
    }

    private static void WriteSceneBeat(IBinaryStream stream, SceneBeat value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteInt32(stream, value.Sequence);
        BinaryCodec.WriteEnum(stream, value.Kind);
        BinaryCodec.WriteNullableGuid(stream, value.ActorId);
        BinaryCodec.WriteString(stream, value.ActorLabel);
        BinaryCodec.WriteString(stream, value.Action);
        BinaryCodec.WriteString(stream, value.Reaction);
        BinaryCodec.WriteString(stream, value.Dialogue);
        BinaryCodec.WriteString(stream, value.PoseOrPosition);
        BinaryCodec.WriteString(stream, value.EmotionalTone);
        BinaryCodec.WriteString(stream, value.CaptureNote);
        BinaryCodec.WriteString(stream, value.Attribution);
        BinaryCodec.WriteEnum(stream, value.Status);
        BinaryCodec.WriteList(stream, value.EventIds, BinaryCodec.WriteGuid);
        BinaryCodec.WriteString(stream, value.Intent);
        BinaryCodec.WriteBoolean(stream, value.IntendedDurationMilliseconds.HasValue);
        if (value.IntendedDurationMilliseconds.HasValue)
            BinaryCodec.WriteInt32(stream, value.IntendedDurationMilliseconds.Value);
        BinaryCodec.WriteList(stream, value.TextAlternatives, WriteSceneBeatTextAlternative);
        BinaryCodec.WriteList(stream, value.MediaReferences, WriteSceneBeatMediaReference);
    }

    private static SceneBeat ReadSceneBeat(IBinaryStream stream, int formatVersion)
    {
        var beat = new SceneBeat
        {
            Id = BinaryCodec.ReadGuid(stream),
            Sequence = BinaryCodec.ReadInt32(stream),
            Kind = BinaryCodec.ReadEnum<SceneBeatKind>(stream),
            ActorId = BinaryCodec.ReadNullableGuid(stream),
            ActorLabel = BinaryCodec.ReadString(stream),
            Action = BinaryCodec.ReadString(stream),
            Reaction = BinaryCodec.ReadString(stream),
            Dialogue = BinaryCodec.ReadString(stream),
            PoseOrPosition = BinaryCodec.ReadString(stream),
            EmotionalTone = BinaryCodec.ReadString(stream),
            CaptureNote = BinaryCodec.ReadString(stream),
            Attribution = BinaryCodec.ReadRequiredString(stream, nameof(SceneBeat.Attribution)),
            Status = BinaryCodec.ReadEnum<CanonStatus>(stream)
        };
        var eventIds = BinaryCodec.ReadList(stream, BinaryCodec.ReadGuid);
        if (formatVersion < 9)
            return beat with { EventIds = eventIds };
        var intent = BinaryCodec.ReadString(stream);
        int? duration = BinaryCodec.ReadBoolean(stream) ? BinaryCodec.ReadInt32(stream) : null;
        return beat with
        {
            EventIds = eventIds,
            Intent = intent,
            IntendedDurationMilliseconds = duration,
            TextAlternatives = BinaryCodec.ReadList(stream, ReadSceneBeatTextAlternative),
            MediaReferences = BinaryCodec.ReadList(stream, ReadSceneBeatMediaReference)
        };
    }

    private static void WriteSceneBeatTextAlternative(IBinaryStream stream, SceneBeatTextAlternative value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteEnum(stream, value.Kind);
        BinaryCodec.WriteString(stream, value.LanguageTag);
        BinaryCodec.WriteString(stream, value.Text);
        BinaryCodec.WriteString(stream, value.Attribution);
        BinaryCodec.WriteGuidList(stream, value.SourceIds);
    }

    private static SceneBeatTextAlternative ReadSceneBeatTextAlternative(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        Kind = BinaryCodec.ReadEnum<SceneBeatTextKind>(stream),
        LanguageTag = BinaryCodec.ReadRequiredString(stream, nameof(SceneBeatTextAlternative.LanguageTag)),
        Text = BinaryCodec.ReadRequiredString(stream, nameof(SceneBeatTextAlternative.Text)),
        Attribution = BinaryCodec.ReadRequiredString(stream, nameof(SceneBeatTextAlternative.Attribution)),
        SourceIds = BinaryCodec.ReadGuidList(stream)
    };

    private static void WriteSceneBeatMediaReference(IBinaryStream stream, SceneBeatMediaReference value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteGuid(stream, value.VisualAssetId);
        BinaryCodec.WriteGuid(stream, value.VisualAssetRevisionId);
        BinaryCodec.WriteString(stream, value.Role);
        BinaryCodec.WriteString(stream, value.UsageNote);
    }

    private static SceneBeatMediaReference ReadSceneBeatMediaReference(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        VisualAssetId = BinaryCodec.ReadGuid(stream),
        VisualAssetRevisionId = BinaryCodec.ReadGuid(stream),
        Role = BinaryCodec.ReadRequiredString(stream, nameof(SceneBeatMediaReference.Role)),
        UsageNote = BinaryCodec.ReadString(stream)
    };

    private static void WriteHistoricalClaim(IBinaryStream stream, HistoricalClaim value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteString(stream, value.Statement);
        BinaryCodec.WriteString(stream, value.InWorldDateOrPeriod);
        BinaryCodec.WriteString(stream, value.Attribution);
        BinaryCodec.WriteBoolean(stream, value.Confidence.HasValue);
        if (value.Confidence.HasValue) BinaryCodec.WriteDouble(stream, value.Confidence.Value);
        BinaryCodec.WriteEnum(stream, value.Status);
        BinaryCodec.WriteGuidList(stream, value.SourceIds);
        BinaryCodec.WriteGuidList(stream, value.RelatedEntityIds);
    }

    private static HistoricalClaim ReadHistoricalClaim(IBinaryStream stream)
    {
        var id = BinaryCodec.ReadGuid(stream);
        var statement = BinaryCodec.ReadRequiredString(stream, nameof(HistoricalClaim.Statement));
        var period = BinaryCodec.ReadString(stream);
        var attribution = BinaryCodec.ReadRequiredString(stream, nameof(HistoricalClaim.Attribution));
        double? confidence = BinaryCodec.ReadBoolean(stream) ? BinaryCodec.ReadDouble(stream) : null;
        return new HistoricalClaim
        {
            Id = id,
            Statement = statement,
            InWorldDateOrPeriod = period,
            Attribution = attribution,
            Confidence = confidence,
            Status = BinaryCodec.ReadEnum<CanonStatus>(stream),
            SourceIds = BinaryCodec.ReadGuidList(stream),
            RelatedEntityIds = BinaryCodec.ReadGuidList(stream)
        };
    }

    private static void WriteStoryEvent(IBinaryStream stream, StoryEvent value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteString(stream, value.Title);
        BinaryCodec.WriteString(stream, value.Summary);
        BinaryCodec.WriteString(stream, value.InWorldDateOrPeriod);
        BinaryCodec.WriteNullableGuid(stream, value.TimelineId);
        BinaryCodec.WriteEnum(stream, value.PlacementKind);
        BinaryCodec.WriteGuidList(stream, value.ParticipantIds);
        BinaryCodec.WriteGuidList(stream, value.CauseEventIds);
        BinaryCodec.WriteGuidList(stream, value.ConsequenceEventIds);
        BinaryCodec.WriteGuidList(stream, value.SourceIds);
        BinaryCodec.WriteEnum(stream, value.Status);
        BinaryCodec.WriteGuidList(stream, value.OrganizationParticipantIds);
    }

    private static StoryEvent ReadStoryEvent(IBinaryStream stream)
    {
        var id = BinaryCodec.ReadGuid(stream);
        var title = BinaryCodec.ReadRequiredString(stream, nameof(StoryEvent.Title));
        var summary = BinaryCodec.ReadRequiredString(stream, nameof(StoryEvent.Summary));
        var period = BinaryCodec.ReadString(stream);
        var timelineId = BinaryCodec.ReadNullableGuid(stream);
        var placementKind = BinaryCodec.ReadEnum<TimelinePlacementKind>(stream);
        return new StoryEvent
        {
            Id = id,
            Title = title,
            Summary = summary,
            InWorldDateOrPeriod = period,
            TimelineId = timelineId,
            PlacementKind = placementKind,
            ParticipantIds = BinaryCodec.ReadGuidList(stream),
            CauseEventIds = BinaryCodec.ReadGuidList(stream),
            ConsequenceEventIds = BinaryCodec.ReadGuidList(stream),
            SourceIds = BinaryCodec.ReadGuidList(stream),
            Status = BinaryCodec.ReadEnum<CanonStatus>(stream),
            OrganizationParticipantIds = BinaryCodec.ReadGuidList(stream)
        };
    }

    private static void WriteObserverKnowledge(IBinaryStream stream, ObserverKnowledgeRecord value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteGuid(stream, value.ObserverId);
        BinaryCodec.WriteGuid(stream, value.EventId);
        BinaryCodec.WriteEnum(stream, value.Kind);
        BinaryCodec.WriteNullableGuid(stream, value.AcquiredAtEventId);
        BinaryCodec.WriteNullableGuid(stream, value.SourceId);
        BinaryCodec.WriteString(stream, value.Attribution);
        BinaryCodec.WriteString(stream, value.Note);
        BinaryCodec.WriteBoolean(stream, value.Confidence.HasValue);
        if (value.Confidence.HasValue) BinaryCodec.WriteDouble(stream, value.Confidence.Value);
        BinaryCodec.WriteEnum(stream, value.Status);
        BinaryCodec.WriteDateTimeOffset(stream, value.CreatedAtUtc);
    }

    private static ObserverKnowledgeRecord ReadObserverKnowledge(IBinaryStream stream)
    {
        var id = BinaryCodec.ReadGuid(stream);
        var observerId = BinaryCodec.ReadGuid(stream);
        var eventId = BinaryCodec.ReadGuid(stream);
        var kind = BinaryCodec.ReadEnum<ObserverKnowledgeKind>(stream);
        var acquiredAtEventId = BinaryCodec.ReadNullableGuid(stream);
        var sourceId = BinaryCodec.ReadNullableGuid(stream);
        var attribution = BinaryCodec.ReadRequiredString(stream, nameof(ObserverKnowledgeRecord.Attribution));
        var note = BinaryCodec.ReadRequiredString(stream, nameof(ObserverKnowledgeRecord.Note));
        double? confidence = BinaryCodec.ReadBoolean(stream) ? BinaryCodec.ReadDouble(stream) : null;
        return new ObserverKnowledgeRecord
        {
            Id = id,
            ObserverId = observerId,
            EventId = eventId,
            Kind = kind,
            AcquiredAtEventId = acquiredAtEventId,
            SourceId = sourceId,
            Attribution = attribution,
            Note = note,
            Confidence = confidence,
            Status = BinaryCodec.ReadEnum<CanonStatus>(stream),
            CreatedAtUtc = BinaryCodec.ReadDateTimeOffset(stream)
        };
    }

    private static void WriteCampaign(IBinaryStream stream, CampaignRecord value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteString(stream, value.Name);
        BinaryCodec.WriteString(stream, value.Description);
        BinaryCodec.WriteGuidList(stream, value.ParticipantCharacterIds);
        BinaryCodec.WriteGuidList(stream, value.SceneIds);
        BinaryCodec.WriteGuidList(stream, value.EventIds);
        BinaryCodec.WriteEnum(stream, value.Status);
    }

    private static CampaignRecord ReadCampaign(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        Name = BinaryCodec.ReadRequiredString(stream, nameof(CampaignRecord.Name)),
        Description = BinaryCodec.ReadRequiredString(stream, nameof(CampaignRecord.Description)),
        ParticipantCharacterIds = BinaryCodec.ReadGuidList(stream),
        SceneIds = BinaryCodec.ReadGuidList(stream),
        EventIds = BinaryCodec.ReadGuidList(stream),
        Status = BinaryCodec.ReadEnum<CanonStatus>(stream)
    };

    private static void WriteParticipantAction(IBinaryStream stream, ParticipantAction value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteGuid(stream, value.CampaignId);
        BinaryCodec.WriteNullableGuid(stream, value.CharacterId);
        BinaryCodec.WriteString(stream, value.Description);
        BinaryCodec.WriteString(stream, value.Attribution);
        BinaryCodec.WriteNullableGuid(stream, value.ResultingEventId);
        BinaryCodec.WriteEnum(stream, value.Status);
    }

    private static ParticipantAction ReadParticipantAction(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        CampaignId = BinaryCodec.ReadGuid(stream),
        CharacterId = BinaryCodec.ReadNullableGuid(stream),
        Description = BinaryCodec.ReadRequiredString(stream, nameof(ParticipantAction.Description)),
        Attribution = BinaryCodec.ReadRequiredString(stream, nameof(ParticipantAction.Attribution)),
        ResultingEventId = BinaryCodec.ReadNullableGuid(stream),
        Status = BinaryCodec.ReadEnum<CanonStatus>(stream)
    };

    private static void WriteSource(IBinaryStream stream, SourceRecord value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteString(stream, value.Title);
        BinaryCodec.WriteString(stream, value.SourceType);
        BinaryCodec.WriteString(stream, value.LocationOrUri);
        BinaryCodec.WriteString(stream, value.Perspective);
        BinaryCodec.WriteString(stream, value.ReliabilityNote);
    }

    private static SourceRecord ReadSource(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        Title = BinaryCodec.ReadRequiredString(stream, nameof(SourceRecord.Title)),
        SourceType = BinaryCodec.ReadRequiredString(stream, nameof(SourceRecord.SourceType)),
        LocationOrUri = BinaryCodec.ReadString(stream),
        Perspective = BinaryCodec.ReadString(stream),
        ReliabilityNote = BinaryCodec.ReadString(stream)
    };

    private static void WriteContinuityIssue(IBinaryStream stream, ContinuityIssue value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteString(stream, value.Description);
        BinaryCodec.WriteGuidList(stream, value.RelatedRecordIds);
        BinaryCodec.WriteString(stream, value.ResolutionNotes);
        BinaryCodec.WriteEnum(stream, value.Status);
    }

    private static ContinuityIssue ReadContinuityIssue(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        Description = BinaryCodec.ReadRequiredString(stream, nameof(ContinuityIssue.Description)),
        RelatedRecordIds = BinaryCodec.ReadGuidList(stream),
        ResolutionNotes = BinaryCodec.ReadString(stream),
        Status = BinaryCodec.ReadEnum<CanonStatus>(stream)
    };

    private static void WriteVisualAsset(IBinaryStream stream, VisualAssetRecord value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteString(stream, value.Title);
        BinaryCodec.WriteEnum(stream, value.Kind);
        BinaryCodec.WriteNullableGuid(stream, value.CharacterId);
        BinaryCodec.WriteNullableGuid(stream, value.SceneId);
        BinaryCodec.WriteNullableGuid(stream, value.ManuscriptSectionId);
        BinaryCodec.WriteGuidList(stream, value.SourceIds);
        BinaryCodec.WriteList(stream, value.Revisions, WriteVisualAssetRevision);
    }

    private static VisualAssetRecord ReadVisualAsset(IBinaryStream stream, int formatVersion) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        Title = BinaryCodec.ReadRequiredString(stream, nameof(VisualAssetRecord.Title)),
        Kind = BinaryCodec.ReadEnum<VisualAssetKind>(stream),
        CharacterId = BinaryCodec.ReadNullableGuid(stream),
        SceneId = BinaryCodec.ReadNullableGuid(stream),
        ManuscriptSectionId = BinaryCodec.ReadNullableGuid(stream),
        SourceIds = BinaryCodec.ReadGuidList(stream),
        Revisions = BinaryCodec.ReadList(stream, item => ReadVisualAssetRevision(item, formatVersion))
    };

    private static void WriteVisualAssetRevision(IBinaryStream stream, VisualAssetRevision value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteInt32(stream, value.RevisionNumber);
        BinaryCodec.WriteString(stream, value.AssetLocation);
        BinaryCodec.WriteString(stream, value.MediaType);
        BinaryCodec.WriteString(stream, value.ContentSha256);
        BinaryCodec.WriteString(stream, value.CreationPrompt);
        BinaryCodec.WriteString(stream, value.ProductionNotes);
        BinaryCodec.WriteEnum(stream, value.RightsStatus);
        BinaryCodec.WriteString(stream, value.RightsHolder);
        BinaryCodec.WriteString(stream, value.AttributionText);
        BinaryCodec.WriteString(stream, value.RightsStatement);
        BinaryCodec.WriteString(stream, value.LicenseIdentifier);
        BinaryCodec.WriteString(stream, value.LicenseUri);
        BinaryCodec.WriteNullableGuid(stream, value.RightsEvidenceSourceId);
    }

    private static VisualAssetRevision ReadVisualAssetRevision(IBinaryStream stream, int formatVersion)
    {
        var revision = new VisualAssetRevision
        {
            Id = BinaryCodec.ReadGuid(stream),
            RevisionNumber = BinaryCodec.ReadInt32(stream),
            AssetLocation = BinaryCodec.ReadRequiredString(stream, nameof(VisualAssetRevision.AssetLocation)),
            MediaType = BinaryCodec.ReadRequiredString(stream, nameof(VisualAssetRevision.MediaType)),
            ContentSha256 = BinaryCodec.ReadString(stream),
            CreationPrompt = BinaryCodec.ReadString(stream),
            ProductionNotes = BinaryCodec.ReadString(stream)
        };
        if (formatVersion < 9)
            return revision;
        return revision with
        {
            RightsStatus = BinaryCodec.ReadEnum<MediaRightsStatus>(stream),
            RightsHolder = BinaryCodec.ReadString(stream),
            AttributionText = BinaryCodec.ReadString(stream),
            RightsStatement = BinaryCodec.ReadString(stream),
            LicenseIdentifier = BinaryCodec.ReadString(stream),
            LicenseUri = BinaryCodec.ReadString(stream),
            RightsEvidenceSourceId = BinaryCodec.ReadNullableGuid(stream)
        };
    }

    private static void WriteVisualAssetReview(IBinaryStream stream, VisualAssetReview value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteGuid(stream, value.AssetId);
        BinaryCodec.WriteGuid(stream, value.RevisionId);
        BinaryCodec.WriteEnum(stream, value.Decision);
        BinaryCodec.WriteString(stream, value.Reviewer);
        BinaryCodec.WriteDateTimeOffset(stream, value.ReviewedAtUtc);
        BinaryCodec.WriteString(stream, value.Notes);
    }

    private static VisualAssetReview ReadVisualAssetReview(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        AssetId = BinaryCodec.ReadGuid(stream),
        RevisionId = BinaryCodec.ReadGuid(stream),
        Decision = BinaryCodec.ReadEnum<VisualAssetReviewDecision>(stream),
        Reviewer = BinaryCodec.ReadRequiredString(stream, nameof(VisualAssetReview.Reviewer)),
        ReviewedAtUtc = BinaryCodec.ReadDateTimeOffset(stream),
        Notes = BinaryCodec.ReadString(stream)
    };

    private static void WritePageComposition(IBinaryStream stream, PageComposition value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteGuid(stream, value.ManuscriptSectionId);
        BinaryCodec.WriteNullableGuid(stream, value.VisualAssetId);
        BinaryCodec.WriteString(stream, value.Name);
        BinaryCodec.WriteEnum(stream, value.Orientation);
        BinaryCodec.WriteEnum(stream, value.ImageFit);
        WritePageCompositionRegion(stream, value.TextRegion);
        WritePageCompositionRegion(stream, value.ImageRegion);
        BinaryCodec.WriteString(stream, value.FocalPoint);
        BinaryCodec.WriteInt32(stream, value.LayerOrder);
        BinaryCodec.WriteBoolean(stream, value.DiscoveryRegion is not null);
        if (value.DiscoveryRegion is not null) WritePageCompositionRegion(stream, value.DiscoveryRegion);
        BinaryCodec.WriteString(stream, value.DiscoveryPrompt);
        BinaryCodec.WriteInt32(stream, value.DiscoveryHintDelaySeconds);
        BinaryCodec.WriteNullableGuid(stream, value.VisualAssetRevisionId);
    }

    private static PageComposition ReadPageComposition(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        ManuscriptSectionId = BinaryCodec.ReadGuid(stream),
        VisualAssetId = BinaryCodec.ReadNullableGuid(stream),
        Name = BinaryCodec.ReadRequiredString(stream, nameof(PageComposition.Name)),
        Orientation = BinaryCodec.ReadEnum<PageCompositionOrientation>(stream),
        ImageFit = BinaryCodec.ReadEnum<PageCompositionFit>(stream),
        TextRegion = ReadPageCompositionRegion(stream),
        ImageRegion = ReadPageCompositionRegion(stream),
        FocalPoint = BinaryCodec.ReadString(stream),
        LayerOrder = BinaryCodec.ReadInt32(stream),
        DiscoveryRegion = BinaryCodec.ReadBoolean(stream) ? ReadPageCompositionRegion(stream) : null,
        DiscoveryPrompt = BinaryCodec.ReadString(stream),
        DiscoveryHintDelaySeconds = BinaryCodec.ReadInt32(stream),
        VisualAssetRevisionId = BinaryCodec.ReadNullableGuid(stream)
    };

    private static void WritePageCompositionRegion(IBinaryStream stream, PageCompositionRegion value)
    {
        BinaryCodec.WriteDouble(stream, value.X);
        BinaryCodec.WriteDouble(stream, value.Y);
        BinaryCodec.WriteDouble(stream, value.Width);
        BinaryCodec.WriteDouble(stream, value.Height);
    }

    private static PageCompositionRegion ReadPageCompositionRegion(IBinaryStream stream) => new()
    {
        X = BinaryCodec.ReadDouble(stream),
        Y = BinaryCodec.ReadDouble(stream),
        Width = BinaryCodec.ReadDouble(stream),
        Height = BinaryCodec.ReadDouble(stream)
    };

    private static void WritePublicationOutlet(IBinaryStream stream, PublicationOutlet value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteString(stream, value.Name);
        BinaryCodec.WriteString(stream, value.ArtifactType);
        BinaryCodec.WriteString(stream, value.Description);
        BinaryCodec.WriteDateTimeOffset(stream, value.CreatedAtUtc);
    }

    private static PublicationOutlet ReadPublicationOutlet(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        Name = BinaryCodec.ReadRequiredString(stream, nameof(PublicationOutlet.Name)),
        ArtifactType = BinaryCodec.ReadRequiredString(stream, nameof(PublicationOutlet.ArtifactType)),
        Description = BinaryCodec.ReadString(stream) ?? string.Empty,
        CreatedAtUtc = BinaryCodec.ReadDateTimeOffset(stream)
    };

    private static void WriteInWorldPublicationEdition(IBinaryStream stream, InWorldPublicationEdition value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteGuid(stream, value.OutletId);
        BinaryCodec.WriteInt32(stream, value.EditionNumber);
        BinaryCodec.WriteString(stream, value.Title);
        BinaryCodec.WriteString(stream, value.Content);
        BinaryCodec.WriteString(stream, value.ContentFormat);
        BinaryCodec.WriteString(stream, value.ContentSha256);
        BinaryCodec.WriteString(stream, value.InWorldPublishedAt);
        BinaryCodec.WriteDateTimeOffset(stream, value.CreatedAtUtc);
        BinaryCodec.WriteString(stream, value.IntendedAudience);
        BinaryCodec.WriteString(stream, value.AccessScope);
        BinaryCodec.WriteGuidList(stream, value.ClaimIds);
        BinaryCodec.WriteGuidList(stream, value.SourceIds);
        BinaryCodec.WriteGuidList(stream, value.EventIds);
        BinaryCodec.WriteNullableGuid(stream, value.SupersedesEditionId);
        BinaryCodec.WriteString(stream, value.CorrectionNotes);
    }

    private static InWorldPublicationEdition ReadInWorldPublicationEdition(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        OutletId = BinaryCodec.ReadGuid(stream),
        EditionNumber = BinaryCodec.ReadInt32(stream),
        Title = BinaryCodec.ReadRequiredString(stream, nameof(InWorldPublicationEdition.Title)),
        Content = BinaryCodec.ReadRequiredString(stream, nameof(InWorldPublicationEdition.Content)),
        ContentFormat = BinaryCodec.ReadRequiredString(stream, nameof(InWorldPublicationEdition.ContentFormat)),
        ContentSha256 = BinaryCodec.ReadRequiredString(stream, nameof(InWorldPublicationEdition.ContentSha256)),
        InWorldPublishedAt = BinaryCodec.ReadRequiredString(stream, nameof(InWorldPublicationEdition.InWorldPublishedAt)),
        CreatedAtUtc = BinaryCodec.ReadDateTimeOffset(stream),
        IntendedAudience = BinaryCodec.ReadRequiredString(stream, nameof(InWorldPublicationEdition.IntendedAudience)),
        AccessScope = BinaryCodec.ReadRequiredString(stream, nameof(InWorldPublicationEdition.AccessScope)),
        ClaimIds = BinaryCodec.ReadGuidList(stream),
        SourceIds = BinaryCodec.ReadGuidList(stream),
        EventIds = BinaryCodec.ReadGuidList(stream),
        SupersedesEditionId = BinaryCodec.ReadNullableGuid(stream),
        CorrectionNotes = BinaryCodec.ReadString(stream)
    };

    private static void WriteCampaignSession(IBinaryStream stream, CampaignSessionRecord item)
    {
        BinaryCodec.WriteGuid(stream, item.Id);
        BinaryCodec.WriteGuid(stream, item.CampaignId);
        BinaryCodec.WriteInt32(stream, item.Sequence);
        BinaryCodec.WriteString(stream, item.Title);
        BinaryCodec.WriteEnum(stream, item.Status);
        BinaryCodec.WriteBoolean(stream, item.StartedAtUtc.HasValue);
        if (item.StartedAtUtc is DateTimeOffset startedAt) BinaryCodec.WriteDateTimeOffset(stream, startedAt);
        BinaryCodec.WriteBoolean(stream, item.EndedAtUtc.HasValue);
        if (item.EndedAtUtc is DateTimeOffset endedAt) BinaryCodec.WriteDateTimeOffset(stream, endedAt);
        BinaryCodec.WriteString(stream, item.Summary);
        BinaryCodec.WriteString(stream, item.GameMasterNotes);
        BinaryCodec.WriteDateTimeOffset(stream, item.CreatedAtUtc);
        BinaryCodec.WriteDateTimeOffset(stream, item.UpdatedAtUtc);
    }

    private static CampaignSessionRecord ReadCampaignSession(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        CampaignId = BinaryCodec.ReadGuid(stream),
        Sequence = BinaryCodec.ReadInt32(stream),
        Title = BinaryCodec.ReadRequiredString(stream, nameof(CampaignSessionRecord.Title)),
        Status = BinaryCodec.ReadEnum<CampaignSessionStatus>(stream),
        StartedAtUtc = BinaryCodec.ReadBoolean(stream) ? BinaryCodec.ReadDateTimeOffset(stream) : null,
        EndedAtUtc = BinaryCodec.ReadBoolean(stream) ? BinaryCodec.ReadDateTimeOffset(stream) : null,
        Summary = BinaryCodec.ReadRequiredString(stream, nameof(CampaignSessionRecord.Summary)),
        GameMasterNotes = BinaryCodec.ReadRequiredString(stream, nameof(CampaignSessionRecord.GameMasterNotes)),
        CreatedAtUtc = BinaryCodec.ReadDateTimeOffset(stream),
        UpdatedAtUtc = BinaryCodec.ReadDateTimeOffset(stream)
    };

    private static void WritePublicationApprovalAttestation(IBinaryStream stream, PublicationApprovalAttestation item)
    {
        BinaryCodec.WriteInt32(stream, item.SchemaVersion);
        BinaryCodec.WriteGuid(stream, item.Id);
        BinaryCodec.WriteGuid(stream, item.PublishedEditionId);
        BinaryCodec.WriteString(stream, item.PublishedEditionContentSha256);
        BinaryCodec.WriteGuid(stream, item.PublicationSnapshotId);
        BinaryCodec.WriteString(stream, item.PublicationSnapshotContentSha256);
        BinaryCodec.WriteString(stream, item.Approver);
        BinaryCodec.WriteDateTimeOffset(stream, item.DecidedAtUtc);
        BinaryCodec.WriteEnum(stream, item.Decision);
        BinaryCodec.WriteString(stream, item.Notes);
    }

    private static PublicationApprovalAttestation ReadPublicationApprovalAttestation(IBinaryStream stream) => new()
    {
        SchemaVersion = BinaryCodec.ReadInt32(stream),
        Id = BinaryCodec.ReadGuid(stream),
        PublishedEditionId = BinaryCodec.ReadGuid(stream),
        PublishedEditionContentSha256 = BinaryCodec.ReadRequiredString(stream, nameof(PublicationApprovalAttestation.PublishedEditionContentSha256)),
        PublicationSnapshotId = BinaryCodec.ReadGuid(stream),
        PublicationSnapshotContentSha256 = BinaryCodec.ReadRequiredString(stream, nameof(PublicationApprovalAttestation.PublicationSnapshotContentSha256)),
        Approver = BinaryCodec.ReadRequiredString(stream, nameof(PublicationApprovalAttestation.Approver)),
        DecidedAtUtc = BinaryCodec.ReadDateTimeOffset(stream),
        Decision = BinaryCodec.ReadEnum<PublicationApprovalDecision>(stream),
        Notes = BinaryCodec.ReadString(stream)
    };

    private static void WriteCompositionManifestProvenance(IBinaryStream stream, CompositionManifestProvenance item)
    {
        BinaryCodec.WriteInt32(stream, item.SchemaVersion);
        BinaryCodec.WriteGuid(stream, item.Id);
        BinaryCodec.WriteGuid(stream, item.ManuscriptId);
        BinaryCodec.WriteString(stream, item.SourcePath);
        BinaryCodec.WriteString(stream, item.SourceBlobSha);
        var entries = item.SourceSectionIds.OrderBy(pair => pair.Key, StringComparer.Ordinal).ToArray();
        BinaryCodec.WriteInt32(stream, entries.Length);
        foreach (var entry in entries)
        {
            BinaryCodec.WriteString(stream, entry.Key);
            BinaryCodec.WriteGuid(stream, entry.Value);
        }
    }

    private static CompositionManifestProvenance ReadCompositionManifestProvenance(IBinaryStream stream)
    {
        var schemaVersion = BinaryCodec.ReadInt32(stream);
        var id = BinaryCodec.ReadGuid(stream);
        var manuscriptId = BinaryCodec.ReadGuid(stream);
        var sourcePath = BinaryCodec.ReadRequiredString(stream, nameof(CompositionManifestProvenance.SourcePath));
        var sourceBlobSha = BinaryCodec.ReadRequiredString(stream, nameof(CompositionManifestProvenance.SourceBlobSha));
        var count = BinaryCodec.ReadInt32(stream);
        if (count < 0 || count > 100000)
            throw new InvalidDataException("The composition-manifest source identity count is invalid.");
        var sourceSectionIds = new Dictionary<string, Guid>(StringComparer.Ordinal);
        for (var index = 0; index < count; index++)
        {
            var sourceId = BinaryCodec.ReadRequiredString(stream, "SourceSectionId");
            var sectionId = BinaryCodec.ReadGuid(stream);
            if (!sourceSectionIds.TryAdd(sourceId, sectionId))
                throw new InvalidDataException($"Duplicate composition-manifest source identity '{sourceId}'.");
        }

        return new CompositionManifestProvenance
        {
            SchemaVersion = schemaVersion,
            Id = id,
            ManuscriptId = manuscriptId,
            SourcePath = sourcePath,
            SourceBlobSha = sourceBlobSha,
            SourceSectionIds = sourceSectionIds
        };
    }

    private static void WriteAdventure(IBinaryStream stream, AdventureRecord item)
    {
        BinaryCodec.WriteGuid(stream,item.Id); BinaryCodec.WriteGuid(stream,item.CampaignId); BinaryCodec.WriteString(stream,item.Title);
        BinaryCodec.WriteString(stream,item.Summary); BinaryCodec.WriteInt32(stream,item.Sequence); BinaryCodec.WriteEnum(stream,item.Status);
        BinaryCodec.WriteDateTimeOffset(stream,item.CreatedAtUtc); BinaryCodec.WriteDateTimeOffset(stream,item.UpdatedAtUtc);
    }
    private static AdventureRecord ReadAdventure(IBinaryStream stream) => new()
    {
        Id=BinaryCodec.ReadGuid(stream), CampaignId=BinaryCodec.ReadGuid(stream), Title=BinaryCodec.ReadRequiredString(stream,nameof(AdventureRecord.Title)),
        Summary=BinaryCodec.ReadRequiredString(stream,nameof(AdventureRecord.Summary)), Sequence=BinaryCodec.ReadInt32(stream),
        Status=BinaryCodec.ReadEnum<CanonStatus>(stream), CreatedAtUtc=BinaryCodec.ReadDateTimeOffset(stream), UpdatedAtUtc=BinaryCodec.ReadDateTimeOffset(stream)
    };
    private static void WriteQuest(IBinaryStream stream, QuestRecord item)
    {
        BinaryCodec.WriteGuid(stream,item.Id); BinaryCodec.WriteGuid(stream,item.CampaignId); BinaryCodec.WriteNullableGuid(stream,item.AdventureId);
        BinaryCodec.WriteString(stream,item.Title); BinaryCodec.WriteString(stream,item.Summary); BinaryCodec.WriteInt32(stream,item.Sequence);
        BinaryCodec.WriteEnum(stream,item.Status); BinaryCodec.WriteDateTimeOffset(stream,item.CreatedAtUtc); BinaryCodec.WriteDateTimeOffset(stream,item.UpdatedAtUtc);
    }
    private static QuestRecord ReadQuest(IBinaryStream stream) => new()
    {
        Id=BinaryCodec.ReadGuid(stream), CampaignId=BinaryCodec.ReadGuid(stream), AdventureId=BinaryCodec.ReadNullableGuid(stream),
        Title=BinaryCodec.ReadRequiredString(stream,nameof(QuestRecord.Title)), Summary=BinaryCodec.ReadRequiredString(stream,nameof(QuestRecord.Summary)),
        Sequence=BinaryCodec.ReadInt32(stream), Status=BinaryCodec.ReadEnum<CanonStatus>(stream), CreatedAtUtc=BinaryCodec.ReadDateTimeOffset(stream), UpdatedAtUtc=BinaryCodec.ReadDateTimeOffset(stream)
    };
    private static void WriteQuestObjective(IBinaryStream stream, QuestObjectiveRecord item)
    {
        BinaryCodec.WriteGuid(stream,item.Id); BinaryCodec.WriteGuid(stream,item.CampaignId); BinaryCodec.WriteGuid(stream,item.QuestId);
        BinaryCodec.WriteString(stream,item.Title); BinaryCodec.WriteString(stream,item.Description); BinaryCodec.WriteInt32(stream,item.Sequence);
        BinaryCodec.WriteEnum(stream,item.Status); BinaryCodec.WriteNullableGuid(stream,item.RelatedSceneId); BinaryCodec.WriteNullableGuid(stream,item.TargetEventId);
    }
    private static QuestObjectiveRecord ReadQuestObjective(IBinaryStream stream) => new()
    {
        Id=BinaryCodec.ReadGuid(stream), CampaignId=BinaryCodec.ReadGuid(stream), QuestId=BinaryCodec.ReadGuid(stream),
        Title=BinaryCodec.ReadRequiredString(stream,nameof(QuestObjectiveRecord.Title)), Description=BinaryCodec.ReadRequiredString(stream,nameof(QuestObjectiveRecord.Description)),
        Sequence=BinaryCodec.ReadInt32(stream), Status=BinaryCodec.ReadEnum<CanonStatus>(stream),
        RelatedSceneId=BinaryCodec.ReadNullableGuid(stream), TargetEventId=BinaryCodec.ReadNullableGuid(stream)
    };

    private static void WriteSourcebookAttachment(IBinaryStream stream, SourcebookAttachment value)
    {
        BinaryCodec.WriteGuid(stream, value.Id);
        BinaryCodec.WriteGuid(stream, value.CampaignId);
        BinaryCodec.WriteString(stream, value.SourcebookId);
        BinaryCodec.WriteString(stream, value.Title);
        BinaryCodec.WriteString(stream, value.Edition);
        BinaryCodec.WriteString(stream, value.ContentSha256);
        BinaryCodec.WriteString(stream, value.SourceUri);
        BinaryCodec.WriteStringList(stream, value.EntryIds);
        BinaryCodec.WriteDateTimeOffset(stream, value.AttachedAtUtc);
    }

    private static SourcebookAttachment ReadSourcebookAttachment(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        CampaignId = BinaryCodec.ReadGuid(stream),
        SourcebookId = BinaryCodec.ReadRequiredString(stream, nameof(SourcebookAttachment.SourcebookId)),
        Title = BinaryCodec.ReadRequiredString(stream, nameof(SourcebookAttachment.Title)),
        Edition = BinaryCodec.ReadRequiredString(stream, nameof(SourcebookAttachment.Edition)),
        ContentSha256 = BinaryCodec.ReadRequiredString(stream, nameof(SourcebookAttachment.ContentSha256)),
        SourceUri = BinaryCodec.ReadRequiredString(stream, nameof(SourcebookAttachment.SourceUri)),
        EntryIds = BinaryCodec.ReadStringList(stream),
        AttachedAtUtc = BinaryCodec.ReadDateTimeOffset(stream)
    };

    private static void WriteVocabularyConcept(IBinaryStream stream, VocabularyConcept value)
    {
        BinaryCodec.WriteString(stream, value.CanonicalTerm);
        BinaryCodec.WriteEnum(stream, value.Category);
        BinaryCodec.WriteStringList(stream, value.Synonyms);
    }

    private static VocabularyConcept ReadVocabularyConcept(IBinaryStream stream) => new()
    {
        CanonicalTerm = BinaryCodec.ReadRequiredString(stream, nameof(VocabularyConcept.CanonicalTerm)),
        Category = BinaryCodec.ReadEnum<VocabularyCategory>(stream),
        Synonyms = BinaryCodec.ReadStringList(stream)
    };

    private static void WriteCampaignSessionJournalEntry(IBinaryStream stream, CampaignSessionJournalEntry item)
    {
        BinaryCodec.WriteGuid(stream, item.Id);
        BinaryCodec.WriteGuid(stream, item.CampaignId);
        BinaryCodec.WriteGuid(stream, item.SessionId);
        BinaryCodec.WriteInt32(stream, item.Sequence);
        BinaryCodec.WriteEnum(stream, item.Kind);
        BinaryCodec.WriteString(stream, item.Actor);
        BinaryCodec.WriteString(stream, item.Narrative);
        BinaryCodec.WriteDateTimeOffset(stream, item.RecordedAtUtc);
    }

    private static CampaignSessionJournalEntry ReadCampaignSessionJournalEntry(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        CampaignId = BinaryCodec.ReadGuid(stream),
        SessionId = BinaryCodec.ReadGuid(stream),
        Sequence = BinaryCodec.ReadInt32(stream),
        Kind = BinaryCodec.ReadEnum<CampaignJournalEntryKind>(stream),
        Actor = BinaryCodec.ReadRequiredString(stream, nameof(CampaignSessionJournalEntry.Actor)),
        Narrative = BinaryCodec.ReadRequiredString(stream, nameof(CampaignSessionJournalEntry.Narrative)),
        RecordedAtUtc = BinaryCodec.ReadDateTimeOffset(stream)
    };

    private static void WriteAffectedRecordReference(IBinaryStream stream, CampaignAffectedRecordReference item)
    {
        BinaryCodec.WriteEnum(stream, item.Kind);
        BinaryCodec.WriteGuid(stream, item.RecordId);
    }

    private static CampaignAffectedRecordReference ReadAffectedRecordReference(IBinaryStream stream) => new()
    {
        Kind = BinaryCodec.ReadEnum<CampaignAffectedRecordKind>(stream),
        RecordId = BinaryCodec.ReadGuid(stream)
    };

    private static void WriteParticipantActionAdjudication(IBinaryStream stream, ParticipantActionAdjudication item)
    {
        BinaryCodec.WriteGuid(stream, item.Id);
        BinaryCodec.WriteGuid(stream, item.CampaignId);
        BinaryCodec.WriteGuid(stream, item.ParticipantActionId);
        BinaryCodec.WriteNullableGuid(stream, item.CampaignSessionId);
        BinaryCodec.WriteEnum(stream, item.Decision);
        BinaryCodec.WriteString(stream, item.GameMaster);
        BinaryCodec.WriteString(stream, item.Rationale);
        BinaryCodec.WriteString(stream, item.ParticipantSummary);
        BinaryCodec.WriteBoolean(stream, item.ParticipantSummaryVisible);
        BinaryCodec.WriteDateTimeOffset(stream, item.RecordedAtUtc);
        BinaryCodec.WriteList(stream, item.AffectedRecords, WriteAffectedRecordReference);
        BinaryCodec.WriteNullableGuid(stream, item.CanonicalStoryEventId);
        BinaryCodec.WriteNullableGuid(stream, item.SupersedesAdjudicationId);
    }

    private static ParticipantActionAdjudication ReadParticipantActionAdjudication(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        CampaignId = BinaryCodec.ReadGuid(stream),
        ParticipantActionId = BinaryCodec.ReadGuid(stream),
        CampaignSessionId = BinaryCodec.ReadNullableGuid(stream),
        Decision = BinaryCodec.ReadEnum<ParticipantActionDecisionKind>(stream),
        GameMaster = BinaryCodec.ReadRequiredString(stream, nameof(ParticipantActionAdjudication.GameMaster)),
        Rationale = BinaryCodec.ReadRequiredString(stream, nameof(ParticipantActionAdjudication.Rationale)),
        ParticipantSummary = BinaryCodec.ReadString(stream) ?? string.Empty,
        ParticipantSummaryVisible = BinaryCodec.ReadBoolean(stream),
        RecordedAtUtc = BinaryCodec.ReadDateTimeOffset(stream),
        AffectedRecords = BinaryCodec.ReadList(stream, ReadAffectedRecordReference),
        CanonicalStoryEventId = BinaryCodec.ReadNullableGuid(stream),
        SupersedesAdjudicationId = BinaryCodec.ReadNullableGuid(stream)
    };

    private static void WriteGameMasterIntervention(IBinaryStream stream, GameMasterInterventionRecord item)
    {
        BinaryCodec.WriteGuid(stream, item.Id);
        BinaryCodec.WriteGuid(stream, item.CampaignId);
        BinaryCodec.WriteNullableGuid(stream, item.CampaignSessionId);
        BinaryCodec.WriteEnum(stream, item.Kind);
        BinaryCodec.WriteString(stream, item.GameMaster);
        BinaryCodec.WriteString(stream, item.PrivateRationale);
        BinaryCodec.WriteString(stream, item.ParticipantSummary);
        BinaryCodec.WriteBoolean(stream, item.ParticipantSummaryVisible);
        BinaryCodec.WriteDateTimeOffset(stream, item.RecordedAtUtc);
        BinaryCodec.WriteList(stream, item.AffectedRecords, WriteAffectedRecordReference);
        BinaryCodec.WriteGuidList(stream, item.ResultingCanonicalEventIds);
        BinaryCodec.WriteNullableGuid(stream, item.SupersedesInterventionId);
    }

    private static GameMasterInterventionRecord ReadGameMasterIntervention(IBinaryStream stream) => new()
    {
        Id = BinaryCodec.ReadGuid(stream),
        CampaignId = BinaryCodec.ReadGuid(stream),
        CampaignSessionId = BinaryCodec.ReadNullableGuid(stream),
        Kind = BinaryCodec.ReadEnum<GameMasterInterventionKind>(stream),
        GameMaster = BinaryCodec.ReadRequiredString(stream, nameof(GameMasterInterventionRecord.GameMaster)),
        PrivateRationale = BinaryCodec.ReadRequiredString(stream, nameof(GameMasterInterventionRecord.PrivateRationale)),
        ParticipantSummary = BinaryCodec.ReadString(stream) ?? string.Empty,
        ParticipantSummaryVisible = BinaryCodec.ReadBoolean(stream),
        RecordedAtUtc = BinaryCodec.ReadDateTimeOffset(stream),
        AffectedRecords = BinaryCodec.ReadList(stream, ReadAffectedRecordReference),
        ResultingCanonicalEventIds = BinaryCodec.ReadGuidList(stream),
        SupersedesInterventionId = BinaryCodec.ReadNullableGuid(stream)
    };


}
