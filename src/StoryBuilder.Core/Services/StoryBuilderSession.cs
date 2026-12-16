using System.Security.Cryptography;
using System.Text;
using StoryBuilder.Core.Models;

namespace StoryBuilder.Core.Services;

/// <summary>
/// Coordinates common authoring operations so edits and the vocabulary index stay synchronized.
/// The session owns in-memory domain state; host adapters may persist it without coupling storage to the core.
/// </summary>
public sealed class StoryBuilderSession
{
    public StoryBuilderSession(string? workspaceName = null)
    {
        Workspace = new StoryWorkspace
        {
            Name = string.IsNullOrWhiteSpace(workspaceName) ? "StoryBuilder" : workspaceName.Trim()
        };
    }

    public StoryWorkspace Workspace { get; private set; }
    public CharacterBuilder CharacterBuilder { get; } = new();
    public SceneComposer SceneComposer { get; } = new();
    public VocabularyIndex Vocabulary { get; } = new();

    public event Action? Changed;

    /// <summary>Creates a canonical timeline definition, optionally branching from a timeline in this workspace.</summary>
    public TimelineDefinition CreateTimeline(string? name = null, string? description = null, Guid? parentTimelineId = null)
    {
        var timeline = new TimelineDefinition
        {
            Name = string.IsNullOrWhiteSpace(name) ? "Untitled timeline" : name.Trim(),
            Description = NormalizeOptional(description) ?? string.Empty,
            ParentTimelineId = parentTimelineId
        };
        Workspace.AddTimeline(timeline);
        NotifyChanged();
        return timeline;
    }

    /// <summary>Restores workspace records and explicit synonyms, rebuilding derived word occurrences.</summary>
    public void RestoreFrom(StoryWorkspace workspace, IEnumerable<VocabularyConcept>? concepts = null)
    {
        ArgumentNullException.ThrowIfNull(workspace);
        Workspace = workspace;
        Vocabulary.Clear();
        RebuildVocabularyIndex();
        Vocabulary.ImportConcepts(concepts ?? Array.Empty<VocabularyConcept>());
    }

    /// <summary>Replaces the StoryBuilder implementation definition through workspace authoring validation.</summary>
    public ExperienceDefinition UpdateExperienceDefinition(ExperienceDefinition experience)
    {
        Workspace.ReplaceExperienceDefinition(experience);
        NotifyChanged();
        return Workspace.Experience;
    }

    /// <summary>Attaches an immutable, exact sourcebook edition to a campaign.</summary>
    public SourcebookAttachment AttachSourcebook(SourcebookAttachment attachment)
    {
        ArgumentNullException.ThrowIfNull(attachment);
        Workspace.AddSourcebookAttachment(attachment);
        NotifyChanged();
        return attachment;
    }

    public VocabularyConcept AddSynonym(string canonicalTerm, string synonym, VocabularyCategory category = VocabularyCategory.Adjective)
    {
        var concept = Vocabulary.AddSynonym(canonicalTerm, synonym, category);
        NotifyChanged();
        return concept;
    }

    /// <summary>Creates an intentionally incomplete planning point on an existing timeline.</summary>
    public TimelinePlanningPoint CreatePlanningPoint(
        Guid timelineId,
        string? label = null,
        string? approximatePlacement = null,
        string? intent = null)
    {
        if (!Workspace.Timelines.Any(timeline => timeline.Id == timelineId))
            throw new KeyNotFoundException($"Timeline '{timelineId}' does not exist in this workspace.");
        var point = new TimelinePlanningPoint
        {
            TimelineId = timelineId,
            Label = string.IsNullOrWhiteSpace(label) ? "Plot Twist" : label.Trim(),
            ApproximatePlacement = NormalizeOptional(approximatePlacement) ?? string.Empty,
            Intent = NormalizeOptional(intent) ?? string.Empty,
            PlacementKind = string.IsNullOrWhiteSpace(approximatePlacement)
                ? TimelinePlacementKind.Unresolved
                : TimelinePlacementKind.Approximate
        };
        Workspace.AddPlanningPoint(point);
        NotifyChanged();
        return point;
    }

    public TimelinePlanningPoint UpdatePlanningPoint(TimelinePlanningPoint point)
    {
        ArgumentNullException.ThrowIfNull(point);
        var updated = point with
        {
            Label = string.IsNullOrWhiteSpace(point.Label) ? "Untitled planning point" : point.Label.Trim(),
            UpdatedAtUtc = DateTimeOffset.UtcNow
        };
        Workspace.ReplacePlanningPoint(updated);
        NotifyChanged();
        return updated;
    }

    /// <summary>Explicitly promotes a provisional planning point into a proposed canonical event.</summary>
    /// <remarks>The new event remains Proposed; promotion does not silently accept story canon.</remarks>
    public StoryEvent PromotePlanningPointToEvent(Guid planningPointId, string? title = null, string? summary = null)
    {
        var point = Workspace.PlanningPoints.FirstOrDefault(item => item.Id == planningPointId)
            ?? throw new KeyNotFoundException($"Planning point '{planningPointId}' does not exist in this workspace.");
        if (point.PromotedEventId is Guid existingId)
            return Workspace.Events.FirstOrDefault(item => item.Id == existingId)
                ?? throw new InvalidOperationException($"Planning point '{planningPointId}' references missing promoted event '{existingId}'.");
        if (!Workspace.Timelines.Any(item => item.Id == point.TimelineId))
            throw new KeyNotFoundException($"Timeline '{point.TimelineId}' does not exist in this workspace.");

        var storyEvent = new StoryEvent
        {
            TimelineId = point.TimelineId,
            Title = string.IsNullOrWhiteSpace(title) ? point.Label : title.Trim(),
            Summary = string.IsNullOrWhiteSpace(summary) ? point.Intent : summary.Trim(),
            InWorldDateOrPeriod = NormalizeOptional(point.ApproximatePlacement),
            PlacementKind = point.PlacementKind,
            Status = CanonStatus.Proposed
        };
        AddEvent(storyEvent);
        Workspace.ReplacePlanningPoint(point with
        {
            Status = TimelinePlanningStatus.Superseded,
            PromotedEventId = storyEvent.Id,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        });
        NotifyChanged();
        return storyEvent;
    }

    /// <summary>Replaces a planning point's alternative outcomes while preserving their author-entered order.</summary>
    public TimelinePlanningPoint SetPlanningPointAlternatives(Guid planningPointId, IEnumerable<string> alternatives)
    {
        ArgumentNullException.ThrowIfNull(alternatives);
        var point = Workspace.PlanningPoints.FirstOrDefault(item => item.Id == planningPointId)
            ?? throw new KeyNotFoundException($"Planning point '{planningPointId}' does not exist in this workspace.");
        var normalized = alternatives.Where(item => !string.IsNullOrWhiteSpace(item))
            .Select(item => item.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var updated = point with
        {
            Alternatives = normalized,
            Status = normalized.Count > 0 && point.Status == TimelinePlanningStatus.Placeholder
                ? TimelinePlanningStatus.Brainstorming
                : point.Status,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        };
        Workspace.ReplacePlanningPoint(updated);
        NotifyChanged();
        return updated;
    }

    /// <summary>Links or unlinks a scene affected by a provisional planning point.</summary>
    public TimelinePlanningPoint LinkPlanningPointToScene(Guid planningPointId, Guid sceneId, bool linked = true)
    {
        if (!Workspace.Scenes.Any(item => item.Id == sceneId))
            throw new KeyNotFoundException($"Scene '{sceneId}' does not exist in this workspace.");
        var point = Workspace.PlanningPoints.FirstOrDefault(item => item.Id == planningPointId)
            ?? throw new KeyNotFoundException($"Planning point '{planningPointId}' does not exist in this workspace.");
        var ids = point.RelatedSceneIds.ToList();
        if (linked && !ids.Contains(sceneId)) ids.Add(sceneId);
        else if (!linked) ids.Remove(sceneId);
        var updated = point with { RelatedSceneIds = ids, UpdatedAtUtc = DateTimeOffset.UtcNow };
        Workspace.ReplacePlanningPoint(updated);
        NotifyChanged();
        return updated;
    }

    /// <summary>Links or unlinks an existing event affected by a provisional planning point.</summary>
    public TimelinePlanningPoint LinkPlanningPointToEvent(Guid planningPointId, Guid eventId, bool linked = true)
    {
        if (!Workspace.Events.Any(item => item.Id == eventId))
            throw new KeyNotFoundException($"Event '{eventId}' does not exist in this workspace.");
        var point = Workspace.PlanningPoints.FirstOrDefault(item => item.Id == planningPointId)
            ?? throw new KeyNotFoundException($"Planning point '{planningPointId}' does not exist in this workspace.");
        var ids = point.RelatedEventIds.ToList();
        if (linked && !ids.Contains(eventId)) ids.Add(eventId);
        else if (!linked) ids.Remove(eventId);
        var updated = point with { RelatedEventIds = ids, UpdatedAtUtc = DateTimeOffset.UtcNow };
        Workspace.ReplacePlanningPoint(updated);
        NotifyChanged();
        return updated;
    }

    /// <summary>Creates an editable manuscript product whose sections can be composed incrementally.</summary>
    public ManuscriptEdition CreateManuscript(string? title = null, string? subtitle = null, string? author = null)
    {
        var manuscript = new ManuscriptEdition
        {
            Title = string.IsNullOrWhiteSpace(title) ? "Untitled book" : title.Trim(),
            Subtitle = NormalizeOptional(subtitle) ?? string.Empty,
            Author = NormalizeOptional(author) ?? string.Empty
        };
        Workspace.AddManuscript(manuscript);
        NotifyChanged();
        return manuscript;
    }

    public ManuscriptEdition UpdateManuscript(ManuscriptEdition manuscript)
    {
        ArgumentNullException.ThrowIfNull(manuscript);
        var updated = manuscript with { UpdatedAtUtc = DateTimeOffset.UtcNow };
        Workspace.ReplaceManuscript(updated);
        NotifyChanged();
        return updated;
    }

    public ManuscriptEdition AddManuscriptSection(Guid manuscriptId, ManuscriptSectionKind kind, string? title = null)
    {
        var manuscript = Workspace.Manuscripts.FirstOrDefault(item => item.Id == manuscriptId)
            ?? throw new KeyNotFoundException($"No manuscript with ID '{manuscriptId}' exists in this workspace.");
        var section = new ManuscriptSection
        {
            Kind = kind,
            Title = string.IsNullOrWhiteSpace(title) ? DefaultSectionTitle(kind, manuscript.Sections.Count + 1) : title.Trim(),
            Sequence = manuscript.Sections.Count == 0 ? 1 : manuscript.Sections.Max(item => item.Sequence) + 1
        };
        return UpdateManuscript(manuscript.AddSection(section));
    }

    public ManuscriptEdition UpdateManuscriptSection(Guid manuscriptId, Guid sectionId, string title, string body)
    {
        var manuscript = Workspace.Manuscripts.FirstOrDefault(item => item.Id == manuscriptId)
            ?? throw new KeyNotFoundException($"No manuscript with ID '{manuscriptId}' exists in this workspace.");
        var section = manuscript.Sections.FirstOrDefault(item => item.Id == sectionId)
            ?? throw new KeyNotFoundException($"No section with ID '{sectionId}' exists in this manuscript.");
        return UpdateManuscript(manuscript.ReplaceSection(section with
        {
            Title = string.IsNullOrWhiteSpace(title) ? "Untitled section" : title.Trim(),
            Body = body ?? string.Empty
        }));
    }

    /// <summary>Applies authored draft text and its event provenance in one manuscript replacement.</summary>
    /// <remarks>All referenced records are validated before the workspace is mutated.</remarks>
    public ManuscriptEdition SaveManuscriptDraft(
        Guid manuscriptId,
        Guid sectionId,
        string title,
        string body,
        IEnumerable<Guid> assertedEventIds)
    {
        ArgumentNullException.ThrowIfNull(assertedEventIds);
        var eventIds = assertedEventIds.Distinct().ToList();
        var manuscript = Workspace.Manuscripts.FirstOrDefault(item => item.Id == manuscriptId)
            ?? throw new KeyNotFoundException($"No manuscript with ID '{manuscriptId}' exists in this workspace.");
        var section = manuscript.Sections.FirstOrDefault(item => item.Id == sectionId)
            ?? throw new KeyNotFoundException($"No section with ID '{sectionId}' exists in this manuscript.");

        var missingEventIds = eventIds.Where(eventId =>
            !Workspace.Events.Any(storyEvent => storyEvent.Id == eventId)).ToArray();
        if (missingEventIds.Length > 0)
            throw new KeyNotFoundException($"Event '{missingEventIds[0]}' does not exist in this workspace.");

        var linkedEventIds = section.EventIds.ToList();
        foreach (var eventId in eventIds)
        {
            if (!linkedEventIds.Contains(eventId))
                linkedEventIds.Add(eventId);
        }

        var updatedSection = section with
        {
            Title = string.IsNullOrWhiteSpace(title) ? "Untitled section" : title.Trim(),
            Body = body ?? string.Empty,
            EventIds = linkedEventIds
        };

        // A single workspace replacement is the commit point for text and provenance.
        return UpdateManuscript(manuscript.ReplaceSection(updatedSection));
    }

    /// <summary>Accepts a validated provider proposal and appends its immutable provenance snapshot.</summary>
    /// <remarks>
    /// Acceptance is an explicit author action. The exact scene beat snapshot must still match the workspace;
    /// stale proposals are rejected rather than silently attributed to changed source material.
    /// </remarks>
    public ManuscriptEdition AcceptNarrationDraft(
        NarrationDraftRequest request,
        NarrationDraftProposal proposal,
        string author)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(proposal);
        ArgumentException.ThrowIfNullOrWhiteSpace(author);
        NarrationDraftProposalValidator.Validate(request, proposal);

        var manuscript = Workspace.Manuscripts.FirstOrDefault(item => item.Id == request.ManuscriptId)
            ?? throw new KeyNotFoundException($"No manuscript with ID '{request.ManuscriptId}' exists in this workspace.");
        var section = manuscript.Sections.FirstOrDefault(item => item.Id == request.SectionId)
            ?? throw new KeyNotFoundException($"No section with ID '{request.SectionId}' exists in this manuscript.");
        if (!Workspace.Scenes.Any(item => item.Id == request.SceneId))
            throw new KeyNotFoundException($"Scene '{request.SceneId}' does not exist in this workspace.");

        var scene = Workspace.Scenes.Single(item => item.Id == request.SceneId);
        var currentBeats = scene.Beats.ToDictionary(item => item.Id);
        foreach (var source in request.SourceBeats)
        {
            if (!currentBeats.TryGetValue(source.BeatId, out var current) ||
                current.Sequence != source.Sequence ||
                current.Kind != source.Kind ||
                current.ActorId != source.ActorId ||
                !string.Equals(current.ActorLabel, source.ActorLabel, StringComparison.Ordinal) ||
                !string.Equals(current.Action, source.Action, StringComparison.Ordinal) ||
                !string.Equals(current.Reaction, source.Reaction, StringComparison.Ordinal) ||
                !string.Equals(current.Dialogue, source.Dialogue, StringComparison.Ordinal) ||
                !string.Equals(current.PoseOrPosition, source.PoseOrPosition, StringComparison.Ordinal) ||
                !string.Equals(current.EmotionalTone, source.EmotionalTone, StringComparison.Ordinal) ||
                !string.Equals(current.CaptureNote, source.CaptureNote, StringComparison.Ordinal) ||
                !string.Equals(current.Attribution, source.Attribution, StringComparison.Ordinal) ||
                !current.EventIds.Order().SequenceEqual(source.EventIds.Order()))
                throw new InvalidOperationException("The proposal is stale because one or more source beats changed after drafting.");
        }

        var referencedEventIds = proposal.Segments.SelectMany(item => item.EventIds)
            .Concat(proposal.Claims.Select(item => item.EventId))
            .Distinct()
            .ToArray();
        var missingEventId = referencedEventIds.FirstOrDefault(id =>
            !Workspace.Events.Any(storyEvent => storyEvent.Id == id));
        if (missingEventId != Guid.Empty)
            throw new KeyNotFoundException($"Event '{missingEventId}' does not exist in this workspace.");

        var acceptance = new NarrationAcceptanceRecord
        {
            RequestId = request.RequestId,
            SceneId = request.SceneId,
            AcceptedText = proposal.Text,
            Author = author.Trim(),
            ProviderId = proposal.ProviderId,
            ModelId = proposal.ModelId,
            AcceptedAtUtc = DateTimeOffset.UtcNow,
            Segments = Array.AsReadOnly(proposal.Segments.Select(segment => segment with
            {
                SourceBeatIds = Array.AsReadOnly(segment.SourceBeatIds.ToArray()),
                EventIds = Array.AsReadOnly(segment.EventIds.ToArray())
            }).ToArray()),
            Claims = Array.AsReadOnly(proposal.Claims.ToArray())
        };

        var linkedEventIds = section.EventIds.ToList();
        foreach (var eventId in referencedEventIds)
            if (!linkedEventIds.Contains(eventId))
                linkedEventIds.Add(eventId);

        var linkedSceneIds = section.SceneIds.ToList();
        if (!linkedSceneIds.Contains(scene.Id))
            linkedSceneIds.Add(scene.Id);

        var updatedSection = section with
        {
            Body = proposal.Text,
            SceneIds = linkedSceneIds,
            EventIds = linkedEventIds,
            NarrationAcceptances = [.. section.NarrationAcceptances, acceptance]
        };

        // Text, event links, and the immutable provenance snapshot share one workspace replacement.
        return UpdateManuscript(manuscript.ReplaceSection(updatedSection));
    }

    /// <summary>Creates a visual asset linked to the story records it illustrates.</summary>
    public VisualAssetRecord CreateVisualAsset(
        string title,
        VisualAssetKind kind,
        Guid? characterId = null,
        Guid? sceneId = null,
        Guid? manuscriptSectionId = null,
        IEnumerable<Guid>? sourceIds = null)
    {
        var asset = new VisualAssetRecord
        {
            Title = string.IsNullOrWhiteSpace(title) ? "Untitled visual asset" : title.Trim(),
            Kind = kind,
            CharacterId = characterId,
            SceneId = sceneId,
            ManuscriptSectionId = manuscriptSectionId,
            SourceIds = sourceIds?.Distinct().ToList() ?? []
        };
        Workspace.AddVisualAsset(asset);
        NotifyChanged();
        return asset;
    }

    /// <summary>Updates a page layout while preserving its stable identity and linked story records.</summary>
    public PageComposition UpdatePageComposition(PageComposition composition)
    {
        ArgumentNullException.ThrowIfNull(composition);
        Workspace.ReplacePageComposition(composition);
        NotifyChanged();
        return composition;
    }

    /// <summary>Appends a new immutable revision to an existing visual asset.</summary>
    public VisualAssetRevision AddVisualAssetRevision(Guid assetId, VisualAssetRevision revision)
    {
        Workspace.AddVisualAssetRevision(assetId, revision);
        NotifyChanged();
        return revision;
    }

    /// <summary>Records an append-only review decision for one exact visual asset revision.</summary>
    public VisualAssetReview ReviewVisualAssetRevision(
        Guid assetId,
        Guid revisionId,
        VisualAssetReviewDecision decision,
        string reviewer,
        string? notes = null,
        DateTimeOffset? reviewedAtUtc = null)
    {
        var review = new VisualAssetReview
        {
            AssetId = assetId,
            RevisionId = revisionId,
            Decision = decision,
            Reviewer = string.IsNullOrWhiteSpace(reviewer) ? throw new ArgumentException("A reviewer is required.", nameof(reviewer)) : reviewer.Trim(),
            ReviewedAtUtc = reviewedAtUtc ?? DateTimeOffset.UtcNow,
            Notes = NormalizeOptional(notes)
        };
        Workspace.AddVisualAssetReview(review);
        NotifyChanged();
        return review;
    }

    /// <summary>Freezes the current manuscript as a content-hashed publication snapshot.</summary>
    /// <remarks>Publishing a changed draft creates a new edition linked to the previous publication; existing snapshots are never modified.</remarks>
    public PublishedBookEdition PublishManuscript(Guid manuscriptId, string? correctionNotes = null)
    {
        var manuscript = Workspace.Manuscripts.FirstOrDefault(item => item.Id == manuscriptId)
            ?? throw new KeyNotFoundException($"No manuscript with ID '{manuscriptId}' exists in this workspace.");
        var artifact = new BookProductRenderer().Render(Workspace, manuscriptId);
        var previous = Workspace.PublishedEditions.LastOrDefault(item => item.ManuscriptId == manuscriptId);
        var edition = new PublishedBookEdition
        {
            ManuscriptId = manuscript.Id,
            Title = artifact.Title,
            Subtitle = artifact.Subtitle,
            Author = artifact.Author,
            Markdown = artifact.Markdown,
            ContentSha256 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(artifact.Markdown))),
            PublishedAtUtc = DateTimeOffset.UtcNow,
            SourceUpdatedAtUtc = manuscript.UpdatedAtUtc,
            PreviousEditionId = previous?.Id,
            CorrectionNotes = string.IsNullOrWhiteSpace(correctionNotes) ? null : correctionNotes.Trim(),
            SectionIds = Array.AsReadOnly(manuscript.Sections.OrderBy(section => section.Sequence).Select(section => section.Id).ToArray()),
            SceneIds = Array.AsReadOnly(manuscript.Sections.SelectMany(section => section.SceneIds).Distinct().ToArray()),
            EventIds = Array.AsReadOnly(artifact.ReferencedEventIds.ToArray())
        };
        Workspace.AddPublishedEdition(edition);
        NotifyChanged();
        return edition;
    }

    private static string DefaultSectionTitle(ManuscriptSectionKind kind, int sequence) => kind switch
    {
        ManuscriptSectionKind.FrontMatter => "Front Matter",
        ManuscriptSectionKind.Chapter => $"Chapter {sequence}",
        ManuscriptSectionKind.Scene => $"Scene {sequence}",
        ManuscriptSectionKind.Passage => $"Passage {sequence}",
        ManuscriptSectionKind.BackMatter => "Back Matter",
        _ => $"Section {sequence}"
    };

    /// <summary>Creates an editable premise proposal from the creator's initial idea.</summary>
    public StoryPremise CreatePremise(
        string vision,
        string? title = null,
        string? scale = null,
        string? genre = null,
        string? creationApproach = null,
        string? primaryTarget = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(vision);
        var normalizedVision = vision.Trim();
        var premise = new StoryPremise
        {
            Title = string.IsNullOrWhiteSpace(title) ? SuggestPremiseTitle(normalizedVision) : title.Trim(),
            Vision = normalizedVision,
            Scale = NormalizeOptional(scale),
            Genre = NormalizeOptional(genre),
            CreationApproach = NormalizeOptional(creationApproach),
            PrimaryTarget = NormalizeOptional(primaryTarget),
            Status = CanonStatus.Proposed
        };
        Workspace.AddPremise(premise);
        IndexPremise(premise);
        NotifyChanged();
        return premise;
    }

    /// <summary>Revises a premise and replaces its vocabulary occurrences.</summary>
    public StoryPremise UpdatePremise(StoryPremise premise)
    {
        ArgumentNullException.ThrowIfNull(premise);
        Workspace.ReplacePremise(premise with { UpdatedAtUtc = DateTimeOffset.UtcNow });
        Vocabulary.RemoveTarget(premise.Id);
        var updated = Workspace.Premises.Single(item => item.Id == premise.Id);
        IndexPremise(updated);
        NotifyChanged();
        return updated;
    }

    /// <summary>Creates and indexes a new character draft immediately.</summary>
    public CharacterProfile CreateCharacter(string? name = null, string? templateName = null)
    {
        var character = CharacterBuilder.Create(name, templateName);
        Workspace.AddCharacter(character);
        IndexCharacter(character);
        NotifyChanged();
        return character;
    }

    /// <summary>Replaces a character draft and rebuilds its word occurrences after edits.</summary>
    public CharacterProfile UpdateCharacter(CharacterProfile character)
    {
        ArgumentNullException.ThrowIfNull(character);
        Workspace.ReplaceCharacter(character);
        Vocabulary.RemoveTarget(character.Id);
        IndexCharacter(character);
        NotifyChanged();
        return character;
    }

    /// <summary>Creates a draft organization and indexes its descriptive vocabulary.</summary>
    public OrganizationRecord CreateOrganization(string? name = null, string? kind = null, string? description = null)
    {
        var organization = new OrganizationRecord
        {
            Name = string.IsNullOrWhiteSpace(name) ? "Unnamed organization" : name.Trim(),
            Kind = string.IsNullOrWhiteSpace(kind) ? "Organization" : kind.Trim(),
            Description = NormalizeOptional(description) ?? string.Empty,
            Status = CanonStatus.Draft
        };
        Workspace.AddOrganization(organization);
        IndexOrganization(organization);
        NotifyChanged();
        return organization;
    }

    public OrganizationRecord UpdateOrganization(OrganizationRecord organization)
    {
        ArgumentNullException.ThrowIfNull(organization);
        var updated = organization with
        {
            Name = string.IsNullOrWhiteSpace(organization.Name) ? "Unnamed organization" : organization.Name.Trim(),
            Kind = string.IsNullOrWhiteSpace(organization.Kind) ? "Organization" : organization.Kind.Trim(),
            Description = organization.Description?.Trim() ?? string.Empty,
            FoundingPeriod = organization.FoundingPeriod?.Trim() ?? string.Empty,
            ActivePeriod = organization.ActivePeriod?.Trim() ?? string.Empty,
            SourceIds = organization.SourceIds.Distinct().ToList(),
            UpdatedAtUtc = DateTimeOffset.UtcNow
        };
        Workspace.ReplaceOrganization(updated);
        Vocabulary.RemoveTarget(updated.Id);
        IndexOrganization(updated);
        NotifyChanged();
        return updated;
    }

    /// <summary>Creates an attributed, reviewable relationship between two existing organizations.</summary>
    public OrganizationRelationshipRecord CreateOrganizationRelationship(
        Guid sourceOrganizationId,
        Guid targetOrganizationId,
        OrganizationRelationshipKind kind,
        string? attribution = null,
        string? notes = null,
        IEnumerable<Guid>? sourceIds = null)
    {
        var relationship = new OrganizationRelationshipRecord
        {
            SourceOrganizationId = sourceOrganizationId,
            TargetOrganizationId = targetOrganizationId,
            Kind = kind,
            Attribution = NormalizeOptional(attribution) ?? "Author",
            Notes = NormalizeOptional(notes) ?? string.Empty,
            SourceIds = sourceIds?.Distinct().ToList() ?? [],
            Status = CanonStatus.Proposed
        };
        Workspace.AddOrganizationRelationship(relationship);
        NotifyChanged();
        return relationship;
    }

    public OrganizationRelationshipRecord UpdateOrganizationRelationship(OrganizationRelationshipRecord relationship)
    {
        ArgumentNullException.ThrowIfNull(relationship);
        var updated = relationship with
        {
            Attribution = NormalizeOptional(relationship.Attribution) ?? "Author",
            Notes = NormalizeOptional(relationship.Notes) ?? string.Empty,
            SourceIds = relationship.SourceIds.Distinct().ToList(),
            UpdatedAtUtc = DateTimeOffset.UtcNow
        };
        Workspace.ReplaceOrganizationRelationship(updated);
        NotifyChanged();
        return updated;
    }

    public PlaceRecord CreatePlace(string? name = null, string? description = null, string? kind = null, Guid? parentPlaceId = null)
    {
        var place = new PlaceRecord
        {
            Name = string.IsNullOrWhiteSpace(name) ? "Unnamed place" : name.Trim(),
            Description = NormalizeOptional(description) ?? string.Empty,
            Kind = string.IsNullOrWhiteSpace(kind) ? "Place" : kind.Trim(),
            ParentPlaceId = parentPlaceId,
            Status = CanonStatus.Draft
        };
        Workspace.AddPlace(place);
        IndexPlace(place);
        NotifyChanged();
        return place;
    }

    public PlaceRecord UpdatePlace(PlaceRecord place)
    {
        ArgumentNullException.ThrowIfNull(place);
        var updated = place with
        {
            Name = string.IsNullOrWhiteSpace(place.Name) ? "Unnamed place" : place.Name.Trim(),
            Description = place.Description?.Trim() ?? string.Empty,
            Kind = string.IsNullOrWhiteSpace(place.Kind) ? "Place" : place.Kind.Trim(),
            UpdatedAtUtc = DateTimeOffset.UtcNow
        };
        Workspace.ReplacePlace(updated);
        Vocabulary.RemoveTarget(updated.Id);
        IndexPlace(updated);
        NotifyChanged();
        return updated;
    }

    public SceneRecord AssignSceneToPlace(Guid sceneId, Guid? placeId)
    {
        if (placeId is Guid targetId && !Workspace.Places.Any(place => place.Id == targetId))
            throw new KeyNotFoundException($"Place '{targetId}' does not exist in this workspace.");
        var scene = Workspace.Scenes.FirstOrDefault(item => item.Id == sceneId)
            ?? throw new KeyNotFoundException($"Scene '{sceneId}' does not exist in this workspace.");
        return UpdateScene(scene with { PlaceId = placeId });
    }

    public SceneRecord CreateScene(string? title = null, string? location = null, SceneCaptureMode mode = SceneCaptureMode.Freeform)
    {
        var scene = SceneComposer.Create(title, location, mode);
        Workspace.AddScene(scene);
        IndexScene(scene);
        NotifyChanged();
        return scene;
    }

    /// <summary>Replaces a scene and refreshes its indexed words after beat edits.</summary>
    public SceneRecord UpdateScene(SceneRecord scene)
    {
        ArgumentNullException.ThrowIfNull(scene);
        var current = Workspace.Scenes.FirstOrDefault(item => item.Id == scene.Id);
        if (current is not null)
        {
            // UpdateScene is the authoritative replacement boundary. Even a caller holding
            // an older scene snapshot produces a new revision that supersedes the current one.
            var nextRevision = current.CreateRevision();
            scene = scene with
            {
                RevisionId = nextRevision.RevisionId,
                RevisionNumber = nextRevision.RevisionNumber,
                SupersedesRevisionId = nextRevision.SupersedesRevisionId,
                UpdatedAtUtc = nextRevision.UpdatedAtUtc
            };
        }

        Workspace.ReplaceScene(scene);
        Vocabulary.RemoveTarget(scene.Id);
        IndexScene(scene);
        NotifyChanged();
        return scene;
    }

    /// <summary>Links a canonical world event to a scene beat without duplicating the event as new world truth.</summary>
    public SceneRecord LinkEventToSceneBeat(Guid sceneId, Guid beatId, Guid eventId, bool linked = true)
    {
        if (!Workspace.Events.Any(item => item.Id == eventId))
            throw new KeyNotFoundException($"World event '{eventId}' does not exist in this workspace.");
        var scene = Workspace.Scenes.FirstOrDefault(item => item.Id == sceneId)
            ?? throw new KeyNotFoundException($"Scene '{sceneId}' does not exist in this workspace.");
        var beat = scene.Beats.FirstOrDefault(item => item.Id == beatId)
            ?? throw new KeyNotFoundException($"Scene beat '{beatId}' does not exist in scene '{sceneId}'.");
        var eventIds = linked
            ? beat.EventIds.Append(eventId).Distinct().ToList()
            : beat.EventIds.Where(id => id != eventId).ToList();
        var updated = scene with
        {
            Beats = scene.Beats.Select(item => item.Id == beatId ? item with { EventIds = eventIds } : item).ToList(),
            UpdatedAtUtc = DateTimeOffset.UtcNow
        };
        return UpdateScene(updated);
    }

    public HistoricalClaim AddHistoricalClaim(HistoricalClaim claim)
    {
        ArgumentNullException.ThrowIfNull(claim);
        Workspace.AddClaim(claim);
        var sourceId = claim.SourceIds.FirstOrDefault();
        Vocabulary.RecordText(claim.Statement, VocabularyCategory.Other, claim.Id, "Historical claim",
            nameof(HistoricalClaim.Statement), context: claim.Statement, attribution: claim.Attribution,
            sourceId: sourceId == Guid.Empty ? null : sourceId.ToString("D"),
            status: claim.Status);
        NotifyChanged();
        return claim;
    }

    public ObserverKnowledgeRecord UpdateObserverKnowledge(ObserverKnowledgeRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);
        Workspace.ReplaceObserverKnowledge(record);
        NotifyChanged();
        return record;
    }

    public ObserverKnowledgeRecord AddObserverKnowledge(ObserverKnowledgeRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);
        Workspace.AddObserverKnowledge(record);
        NotifyChanged();
        return record;
    }

    public StoryEvent CreateTimelineEvent(Guid timelineId, string? title = null, string? summary = null, string? approximatePlacement = null)
    {
        if (!Workspace.Timelines.Any(timeline => timeline.Id == timelineId))
            throw new KeyNotFoundException($"Timeline '{timelineId}' does not exist in this workspace.");
        return AddEvent(new StoryEvent
        {
            TimelineId = timelineId,
            Title = string.IsNullOrWhiteSpace(title) ? "Untitled event" : title.Trim(),
            Summary = NormalizeOptional(summary) ?? string.Empty,
            InWorldDateOrPeriod = NormalizeOptional(approximatePlacement),
            PlacementKind = string.IsNullOrWhiteSpace(approximatePlacement)
                ? TimelinePlacementKind.Unresolved
                : TimelinePlacementKind.Approximate
        });
    }

    /// <summary>Updates an existing canonical event while keeping the vocabulary index synchronized.</summary>
    public StoryEvent UpdateTimelineEvent(StoryEvent storyEvent)
    {
        ArgumentNullException.ThrowIfNull(storyEvent);
        var updated = storyEvent with
        {
            Title = string.IsNullOrWhiteSpace(storyEvent.Title) ? "Untitled event" : storyEvent.Title.Trim(),
            Summary = NormalizeOptional(storyEvent.Summary) ?? string.Empty
        };
        Workspace.ReplaceEvent(updated);
        Vocabulary.RemoveTarget(updated.Id);
        Vocabulary.RecordText(updated.Title, VocabularyCategory.Other, updated.Id, updated.Title,
            nameof(StoryEvent.Title), context: updated.Summary, status: updated.Status);
        Vocabulary.RecordText(updated.Summary, VocabularyCategory.Other, updated.Id, updated.Title,
            nameof(StoryEvent.Summary), context: updated.Summary, status: updated.Status);
        NotifyChanged();
        return updated;
    }

    /// <summary>Creates or removes a reciprocal cause-to-consequence edge between two distinct events.</summary>
    public void LinkEventCausality(Guid causeEventId, Guid consequenceEventId, bool linked = true)
    {
        if (causeEventId == consequenceEventId)
            throw new InvalidOperationException("An event cannot be its own cause or consequence.");
        var cause = Workspace.Events.FirstOrDefault(item => item.Id == causeEventId)
            ?? throw new KeyNotFoundException($"Cause event '{causeEventId}' does not exist in this workspace.");
        var consequence = Workspace.Events.FirstOrDefault(item => item.Id == consequenceEventId)
            ?? throw new KeyNotFoundException($"Consequence event '{consequenceEventId}' does not exist in this workspace.");

        var causeConsequences = cause.ConsequenceEventIds.Where(id => id != consequenceEventId).ToList();
        var consequenceCauses = consequence.CauseEventIds.Where(id => id != causeEventId).ToList();
        if (linked)
        {
            causeConsequences.Add(consequenceEventId);
            consequenceCauses.Add(causeEventId);
        }

        Workspace.ReplaceEvent(cause with { ConsequenceEventIds = causeConsequences });
        Workspace.ReplaceEvent(consequence with { CauseEventIds = consequenceCauses });
        NotifyChanged();
    }

    /// <summary>Links or unlinks a canonical scene from a manuscript section without copying scene data into prose.</summary>
    public ManuscriptEdition LinkSceneToManuscriptSection(Guid manuscriptId, Guid sectionId, Guid sceneId, bool linked = true)
    {
        if (!Workspace.Scenes.Any(item => item.Id == sceneId))
            throw new KeyNotFoundException($"Scene '{sceneId}' does not exist in this workspace.");
        var manuscript = Workspace.Manuscripts.FirstOrDefault(item => item.Id == manuscriptId)
            ?? throw new KeyNotFoundException($"No manuscript with ID '{manuscriptId}' exists in this workspace.");
        var section = manuscript.Sections.FirstOrDefault(item => item.Id == sectionId)
            ?? throw new KeyNotFoundException($"No section with ID '{sectionId}' exists in this manuscript.");
        var sceneIds = section.SceneIds.ToList();
        if (linked && !sceneIds.Contains(sceneId)) sceneIds.Add(sceneId);
        else if (!linked) sceneIds.Remove(sceneId);
        return UpdateManuscript(manuscript.ReplaceSection(section with { SceneIds = sceneIds }));
    }

    public ManuscriptEdition LinkEventToManuscriptSection(Guid manuscriptId, Guid sectionId, Guid eventId, bool linked = true)
    {
        if (!Workspace.Events.Any(item => item.Id == eventId))
            throw new KeyNotFoundException($"Event '{eventId}' does not exist in this workspace.");
        var manuscript = Workspace.Manuscripts.FirstOrDefault(item => item.Id == manuscriptId)
            ?? throw new KeyNotFoundException($"No manuscript with ID '{manuscriptId}' exists in this workspace.");
        var section = manuscript.Sections.FirstOrDefault(item => item.Id == sectionId)
            ?? throw new KeyNotFoundException($"No section with ID '{sectionId}' exists in this manuscript.");
        var eventIds = section.EventIds.ToList();
        if (linked && !eventIds.Contains(eventId))
            eventIds.Add(eventId);
        else if (!linked)
            eventIds.Remove(eventId);
        return UpdateManuscript(manuscript.ReplaceSection(section with { EventIds = eventIds }));
    }

    public StoryEvent AddEvent(StoryEvent storyEvent)
    {
        ArgumentNullException.ThrowIfNull(storyEvent);
        Workspace.AddEvent(storyEvent);
        Vocabulary.RecordText(storyEvent.Title, VocabularyCategory.Other, storyEvent.Id, storyEvent.Title,
            nameof(StoryEvent.Title), context: storyEvent.Summary, status: storyEvent.Status);
        Vocabulary.RecordText(storyEvent.Summary, VocabularyCategory.Other, storyEvent.Id, storyEvent.Title,
            nameof(StoryEvent.Summary), context: storyEvent.Summary, status: storyEvent.Status);
        NotifyChanged();
        return storyEvent;
    }

    public SourceRecord AddSource(SourceRecord source)
    {
        ArgumentNullException.ThrowIfNull(source);
        Workspace.AddSource(source);
        Vocabulary.RecordText(source.Title, VocabularyCategory.Other, source.Id, source.Title,
            nameof(SourceRecord.Title), context: source.Perspective, attribution: "Source");
        Vocabulary.RecordText(source.Perspective, VocabularyCategory.Other, source.Id, source.Title,
            nameof(SourceRecord.Perspective), context: source.ReliabilityNote, attribution: "Source");
        Vocabulary.RecordText(source.ReliabilityNote, VocabularyCategory.Other, source.Id, source.Title,
            nameof(SourceRecord.ReliabilityNote), context: source.ReliabilityNote, attribution: "Author");
        NotifyChanged();
        return source;
    }

    public ContinuityIssue AddContinuityIssue(ContinuityIssue issue)
    {
        ArgumentNullException.ThrowIfNull(issue);
        Workspace.AddContinuityIssue(issue);
        Vocabulary.RecordText(issue.Description, VocabularyCategory.Other, issue.Id, "Continuity issue",
            nameof(ContinuityIssue.Description), context: issue.Description, status: issue.Status);
        Vocabulary.RecordText(issue.ResolutionNotes, VocabularyCategory.Other, issue.Id, "Continuity issue",
            nameof(ContinuityIssue.ResolutionNotes), context: issue.ResolutionNotes, status: issue.Status);
        NotifyChanged();
        return issue;
    }

    public CampaignRecord AddCampaign(CampaignRecord campaign)
    {
        ArgumentNullException.ThrowIfNull(campaign);
        Workspace.AddCampaign(campaign);
        Vocabulary.RecordText(campaign.Name, VocabularyCategory.Other, campaign.Id, campaign.Name,
            nameof(CampaignRecord.Name), context: campaign.Description, status: campaign.Status);
        Vocabulary.RecordText(campaign.Description, VocabularyCategory.Other, campaign.Id, campaign.Name,
            nameof(CampaignRecord.Description), context: campaign.Description, status: campaign.Status);
        NotifyChanged();
        return campaign;
    }

    /// <summary>Revises campaign canon and refreshes its workspace-wide vocabulary occurrences.</summary>
    public CampaignRecord UpdateCampaign(CampaignRecord campaign)
    {
        ArgumentNullException.ThrowIfNull(campaign);
        Workspace.ReplaceCampaign(campaign);
        var updated = Workspace.Campaigns.First(item => item.Id == campaign.Id);
        Vocabulary.RemoveTarget(updated.Id);
        Vocabulary.RecordText(updated.Name, VocabularyCategory.Other, updated.Id, updated.Name,
            nameof(CampaignRecord.Name), context: updated.Description, status: updated.Status);
        Vocabulary.RecordText(updated.Description, VocabularyCategory.Other, updated.Id, updated.Name,
            nameof(CampaignRecord.Description), context: updated.Description, status: updated.Status);
        NotifyChanged();
        return updated;
    }

    public CampaignSessionRecord CreateCampaignSession(Guid campaignId, string? title = null)
    {
        var campaign = Workspace.Campaigns.FirstOrDefault(x => x.Id == campaignId)
            ?? throw new KeyNotFoundException($"Campaign '{campaignId}' does not exist.");
        var item = new CampaignSessionRecord
        {
            CampaignId = campaignId,
            Sequence = Workspace.CampaignSessions.Count(x => x.CampaignId == campaignId) + 1,
            Title = NormalizeOptional(title) ?? $"Session {Workspace.CampaignSessions.Count(x => x.CampaignId == campaignId) + 1}"
        };
        Workspace.AddCampaignSession(item);
        IndexCampaignSession(item, campaign.Name);
        NotifyChanged();
        return item;
    }

    public CampaignSessionRecord TransitionCampaignSession(Guid sessionId, CampaignSessionStatus requestedStatus)
    {
        var current = Workspace.CampaignSessions.FirstOrDefault(x => x.Id == sessionId)
            ?? throw new KeyNotFoundException($"Campaign session '{sessionId}' does not exist.");
        var allowed = current.Status switch
        {
            CampaignSessionStatus.Planned => requestedStatus is CampaignSessionStatus.Prepared or CampaignSessionStatus.Cancelled,
            CampaignSessionStatus.Prepared => requestedStatus is CampaignSessionStatus.InProgress or CampaignSessionStatus.Cancelled,
            CampaignSessionStatus.InProgress => requestedStatus is CampaignSessionStatus.Completed or CampaignSessionStatus.Cancelled,
            _ => false
        };
        if (!allowed)
            throw new InvalidOperationException($"Campaign session cannot transition from {current.Status} to {requestedStatus}.");

        var now = DateTimeOffset.UtcNow;
        var updated = current with
        {
            Status = requestedStatus,
            StartedAtUtc = requestedStatus == CampaignSessionStatus.InProgress ? now : current.StartedAtUtc,
            EndedAtUtc = (requestedStatus is CampaignSessionStatus.Completed or CampaignSessionStatus.Cancelled) && current.StartedAtUtc is not null
                ? now
                : current.EndedAtUtc,
            UpdatedAtUtc = now
        };
        Workspace.ReplaceCampaignSession(updated);
        Vocabulary.RemoveTarget(updated.Id);
        IndexCampaignSession(updated, Workspace.Campaigns.First(x => x.Id == updated.CampaignId).Name);
        NotifyChanged();
        return updated;
    }

    public CampaignSessionRecord UpdateCampaignSession(CampaignSessionRecord item)
    {
        ArgumentNullException.ThrowIfNull(item);
        Workspace.ReplaceCampaignSession(item with { UpdatedAtUtc = DateTimeOffset.UtcNow });
        var updated = Workspace.CampaignSessions.First(x => x.Id == item.Id);
        Vocabulary.RemoveTarget(updated.Id);
        IndexCampaignSession(updated, Workspace.Campaigns.First(x => x.Id == updated.CampaignId).Name);
        NotifyChanged();
        return updated;
    }

    /// <summary>Appends an attributed actual-play entry without promoting it to canonical world history.</summary>
    public CampaignSessionJournalEntry AppendCampaignSessionJournalEntry(
        Guid sessionId,
        CampaignJournalEntryKind kind,
        string actor,
        string narrative,
        DateTimeOffset? recordedAtUtc = null)
    {
        var session = Workspace.CampaignSessions.FirstOrDefault(item => item.Id == sessionId)
            ?? throw new KeyNotFoundException($"Campaign session '{sessionId}' does not exist.");
        var entry = new CampaignSessionJournalEntry
        {
            CampaignId = session.CampaignId,
            SessionId = session.Id,
            Sequence = Workspace.CampaignSessionJournal.Count(item => item.SessionId == sessionId) + 1,
            Kind = kind,
            Actor = NormalizeOptional(actor) ?? throw new ArgumentException("An actor is required.", nameof(actor)),
            Narrative = NormalizeOptional(narrative) ?? throw new ArgumentException("A journal narrative is required.", nameof(narrative)),
            RecordedAtUtc = recordedAtUtc ?? DateTimeOffset.UtcNow
        };
        Workspace.AppendCampaignSessionJournalEntry(entry);
        NotifyChanged();
        return entry;
    }

    public AdventureRecord CreateAdventure(Guid campaignId, string? title = null, string? summary = null, int sequence = 1)
    {
        var campaign = Workspace.Campaigns.FirstOrDefault(x => x.Id == campaignId) ?? throw new KeyNotFoundException($"Campaign '{campaignId}' does not exist.");
        var item = new AdventureRecord { CampaignId = campaignId, Title = NormalizeOptional(title) ?? $"Adventure {sequence}", Summary = NormalizeOptional(summary) ?? string.Empty, Sequence = sequence };
        Workspace.AddAdventure(item); IndexAdventure(item, campaign.Name); NotifyChanged(); return item;
    }

    public QuestRecord CreateQuest(Guid campaignId, Guid? adventureId = null, string? title = null, string? summary = null, int sequence = 1)
    {
        var campaign = Workspace.Campaigns.FirstOrDefault(x => x.Id == campaignId) ?? throw new KeyNotFoundException($"Campaign '{campaignId}' does not exist.");
        var item = new QuestRecord { CampaignId = campaignId, AdventureId = adventureId, Title = NormalizeOptional(title) ?? $"Quest {sequence}", Summary = NormalizeOptional(summary) ?? string.Empty, Sequence = sequence };
        Workspace.AddQuest(item); IndexQuest(item, campaign.Name); NotifyChanged(); return item;
    }

    public QuestObjectiveRecord CreateQuestObjective(Guid questId, string? title = null, string? description = null, int sequence = 1)
    {
        var quest = Workspace.Quests.FirstOrDefault(x => x.Id == questId) ?? throw new KeyNotFoundException($"Quest '{questId}' does not exist.");
        var item = new QuestObjectiveRecord { CampaignId = quest.CampaignId, QuestId = questId, Title = NormalizeOptional(title) ?? $"Objective {sequence}", Description = NormalizeOptional(description) ?? string.Empty, Sequence = sequence };
        Workspace.AddQuestObjective(item); IndexQuestObjective(item, quest.Title); NotifyChanged(); return item;
    }

    public AdventureRecord UpdateAdventure(AdventureRecord item)
    {
        ArgumentNullException.ThrowIfNull(item); Workspace.ReplaceAdventure(item); Vocabulary.RemoveTarget(item.Id);
        IndexAdventure(item, Workspace.Campaigns.First(x => x.Id == item.CampaignId).Name); NotifyChanged(); return item;
    }

    public QuestRecord UpdateQuest(QuestRecord item)
    {
        ArgumentNullException.ThrowIfNull(item); Workspace.ReplaceQuest(item); Vocabulary.RemoveTarget(item.Id);
        IndexQuest(item, Workspace.Campaigns.First(x => x.Id == item.CampaignId).Name); NotifyChanged(); return item;
    }

    public QuestObjectiveRecord UpdateQuestObjective(QuestObjectiveRecord item)
    {
        ArgumentNullException.ThrowIfNull(item); Workspace.ReplaceQuestObjective(item); Vocabulary.RemoveTarget(item.Id);
        IndexQuestObjective(item, Workspace.Quests.First(x => x.Id == item.QuestId).Title); NotifyChanged(); return item;
    }

    public ParticipantAction UpdateParticipantAction(ParticipantAction action)
    {
        ArgumentNullException.ThrowIfNull(action);
        Workspace.ReplaceParticipantAction(action);
        Vocabulary.RemoveTarget(action.Id);
        var campaignName = Workspace.Campaigns.FirstOrDefault(c => c.Id == action.CampaignId)?.Name ?? "Campaign action";
        Vocabulary.RecordText(action.Description, VocabularyCategory.Other, action.Id, campaignName,
            nameof(ParticipantAction.Description), context: action.Description, attribution: action.Attribution,
            sourceId: action.Id.ToString("D"), status: action.Status);
        NotifyChanged();
        return action;
    }

    public ParticipantAction AddParticipantAction(ParticipantAction action)
    {
        ArgumentNullException.ThrowIfNull(action);
        Workspace.AddParticipantAction(action);
        var campaignName = Workspace.Campaigns.FirstOrDefault(c => c.Id == action.CampaignId)?.Name ?? "Campaign action";
        Vocabulary.RecordText(action.Description, VocabularyCategory.Other, action.Id, campaignName,
            nameof(ParticipantAction.Description), context: action.Description, attribution: action.Attribution,
            sourceId: action.Id.ToString("D"), status: action.Status);
        NotifyChanged();
        return action;
    }

    /// <summary>Appends an attributed GM adjudication without rewriting the participant's original action.</summary>
    public ParticipantActionAdjudication AddParticipantActionAdjudication(ParticipantActionAdjudication adjudication)
    {
        ArgumentNullException.ThrowIfNull(adjudication);
        Workspace.AddParticipantActionAdjudication(adjudication);
        NotifyChanged();
        return adjudication;
    }

    /// <summary>Appends a GM-initiated intervention with separate private and participant-facing text.</summary>
    public GameMasterInterventionRecord AddGameMasterIntervention(GameMasterInterventionRecord intervention)
    {
        ArgumentNullException.ThrowIfNull(intervention);
        Workspace.AddGameMasterIntervention(intervention);
        NotifyChanged();
        return intervention;
    }

    private void RebuildVocabularyIndex()
    {
        foreach (var premise in Workspace.Premises) IndexPremise(premise);
        foreach (var character in Workspace.Characters) IndexCharacter(character);
        foreach (var organization in Workspace.Organizations) IndexOrganization(organization);
        foreach (var place in Workspace.Places) IndexPlace(place);
        foreach (var scene in Workspace.Scenes) IndexScene(scene);
        foreach (var claim in Workspace.HistoricalClaims)
        {
            var sourceId = claim.SourceIds.FirstOrDefault();
            Vocabulary.RecordText(claim.Statement, VocabularyCategory.Other, claim.Id, "Historical claim",
                nameof(HistoricalClaim.Statement), context: claim.Statement, attribution: claim.Attribution,
                sourceId: sourceId == Guid.Empty ? null : sourceId.ToString("D"), status: claim.Status);
        }
        foreach (var storyEvent in Workspace.Events)
        {
            Vocabulary.RecordText(storyEvent.Title, VocabularyCategory.Other, storyEvent.Id, storyEvent.Title,
                nameof(StoryEvent.Title), context: storyEvent.Summary, status: storyEvent.Status);
            Vocabulary.RecordText(storyEvent.Summary, VocabularyCategory.Other, storyEvent.Id, storyEvent.Title,
                nameof(StoryEvent.Summary), context: storyEvent.Summary, status: storyEvent.Status);
        }
        foreach (var source in Workspace.Sources)
        {
            Vocabulary.RecordText(source.Title, VocabularyCategory.Other, source.Id, source.Title,
                nameof(SourceRecord.Title), context: source.Perspective, attribution: "Source");
            Vocabulary.RecordText(source.Perspective, VocabularyCategory.Other, source.Id, source.Title,
                nameof(SourceRecord.Perspective), context: source.ReliabilityNote, attribution: "Source");
            Vocabulary.RecordText(source.ReliabilityNote, VocabularyCategory.Other, source.Id, source.Title,
                nameof(SourceRecord.ReliabilityNote), context: source.ReliabilityNote, attribution: "Author");
        }
        foreach (var issue in Workspace.ContinuityIssues)
        {
            Vocabulary.RecordText(issue.Description, VocabularyCategory.Other, issue.Id, "Continuity issue",
                nameof(ContinuityIssue.Description), context: issue.Description, status: issue.Status);
            Vocabulary.RecordText(issue.ResolutionNotes, VocabularyCategory.Other, issue.Id, "Continuity issue",
                nameof(ContinuityIssue.ResolutionNotes), context: issue.ResolutionNotes, status: issue.Status);
        }
        foreach (var campaign in Workspace.Campaigns)
        {
            Vocabulary.RecordText(campaign.Name, VocabularyCategory.Other, campaign.Id, campaign.Name,
                nameof(CampaignRecord.Name), context: campaign.Description, status: campaign.Status);
            Vocabulary.RecordText(campaign.Description, VocabularyCategory.Other, campaign.Id, campaign.Name,
                nameof(CampaignRecord.Description), context: campaign.Description, status: campaign.Status);
        }
        foreach (var item in Workspace.Adventures) IndexAdventure(item, Workspace.Campaigns.FirstOrDefault(x => x.Id == item.CampaignId)?.Name ?? "Adventure");
        foreach (var item in Workspace.Quests) IndexQuest(item, Workspace.Campaigns.FirstOrDefault(x => x.Id == item.CampaignId)?.Name ?? "Quest");
        foreach (var item in Workspace.QuestObjectives) IndexQuestObjective(item, Workspace.Quests.FirstOrDefault(x => x.Id == item.QuestId)?.Title ?? "Quest");
        foreach (var item in Workspace.CampaignSessions) IndexCampaignSession(item, Workspace.Campaigns.FirstOrDefault(x => x.Id == item.CampaignId)?.Name ?? "Campaign");
        foreach (var action in Workspace.ParticipantActions)
        {
            var campaignName = Workspace.Campaigns.FirstOrDefault(c => c.Id == action.CampaignId)?.Name ?? "Campaign action";
            Vocabulary.RecordText(action.Description, VocabularyCategory.Other, action.Id, campaignName,
                nameof(ParticipantAction.Description), context: action.Description, attribution: action.Attribution,
                sourceId: action.Id.ToString("D"), status: action.Status);
        }
    }

    private void NotifyChanged() => Changed?.Invoke();

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string SuggestPremiseTitle(string vision)
    {
        var firstSentence = vision.Split(new[] { '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries)
            .FirstOrDefault()?.Trim() ?? vision.Trim();
        var words = firstSentence.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return words.Length <= 8 ? string.Join(' ', words) : string.Join(' ', words.Take(8)) + "…";
    }

    private void IndexCampaignSession(CampaignSessionRecord item, string campaignName)
    {
        Vocabulary.RecordText(item.Title, VocabularyCategory.Other, item.Id, item.Title, nameof(CampaignSessionRecord.Title), context: item.Summary, attribution: campaignName, status: item.Status == CampaignSessionStatus.Completed ? CanonStatus.Accepted : CanonStatus.Draft);
        Vocabulary.RecordText(item.Summary, VocabularyCategory.Other, item.Id, item.Title, nameof(CampaignSessionRecord.Summary), context: item.GameMasterNotes, attribution: "Game Master", status: item.Status == CampaignSessionStatus.Completed ? CanonStatus.Accepted : CanonStatus.Draft);
        Vocabulary.RecordText(item.GameMasterNotes, VocabularyCategory.Other, item.Id, item.Title, nameof(CampaignSessionRecord.GameMasterNotes), context: item.Summary, attribution: "Game Master", status: item.Status == CampaignSessionStatus.Completed ? CanonStatus.Accepted : CanonStatus.Draft);
    }

    private void IndexAdventure(AdventureRecord item, string campaignName)
    {
        Vocabulary.RecordText(item.Title, VocabularyCategory.Other, item.Id, item.Title, nameof(AdventureRecord.Title), context: item.Summary, attribution: campaignName, status: item.Status);
        Vocabulary.RecordText(item.Summary, VocabularyCategory.Other, item.Id, item.Title, nameof(AdventureRecord.Summary), context: item.Summary, attribution: campaignName, status: item.Status);
    }
    private void IndexQuest(QuestRecord item, string campaignName)
    {
        Vocabulary.RecordText(item.Title, VocabularyCategory.Other, item.Id, item.Title, nameof(QuestRecord.Title), context: item.Summary, attribution: campaignName, status: item.Status);
        Vocabulary.RecordText(item.Summary, VocabularyCategory.Other, item.Id, item.Title, nameof(QuestRecord.Summary), context: item.Summary, attribution: campaignName, status: item.Status);
    }
    private void IndexQuestObjective(QuestObjectiveRecord item, string questName)
    {
        Vocabulary.RecordText(item.Title, VocabularyCategory.Other, item.Id, questName, nameof(QuestObjectiveRecord.Title), context: item.Description, status: item.Status);
        Vocabulary.RecordText(item.Description, VocabularyCategory.Other, item.Id, questName, nameof(QuestObjectiveRecord.Description), context: item.Description, status: item.Status);
    }

    private void IndexPremise(StoryPremise premise)
    {
        Vocabulary.RecordText(premise.Title, VocabularyCategory.Other, premise.Id, premise.Title,
            nameof(StoryPremise.Title), context: premise.Vision, status: premise.Status);
        Vocabulary.RecordText(premise.Vision, VocabularyCategory.Other, premise.Id, premise.Title,
            nameof(StoryPremise.Vision), context: premise.Vision, status: premise.Status);
        Vocabulary.RecordText(premise.Scale, VocabularyCategory.Other, premise.Id, premise.Title,
            nameof(StoryPremise.Scale), context: premise.Vision, status: premise.Status);
        Vocabulary.RecordText(premise.Genre, VocabularyCategory.Other, premise.Id, premise.Title,
            nameof(StoryPremise.Genre), context: premise.Vision, status: premise.Status);
        Vocabulary.RecordText(premise.CreationApproach, VocabularyCategory.Other, premise.Id, premise.Title,
            nameof(StoryPremise.CreationApproach), context: premise.Vision, status: premise.Status);
        Vocabulary.RecordText(premise.PrimaryTarget, VocabularyCategory.Other, premise.Id, premise.Title,
            nameof(StoryPremise.PrimaryTarget), context: premise.Vision, status: premise.Status);
    }

    private void IndexOrganization(OrganizationRecord organization)
    {
        Vocabulary.RecordText(organization.Name, VocabularyCategory.Other, organization.Id, organization.Name,
            nameof(OrganizationRecord.Name), context: organization.Description, attribution: "Author", status: organization.Status);
        Vocabulary.RecordText(organization.Kind, VocabularyCategory.Other, organization.Id, organization.Name,
            nameof(OrganizationRecord.Kind), context: organization.Description, attribution: "Author", status: organization.Status);
        Vocabulary.RecordText(organization.Description, VocabularyCategory.Other, organization.Id, organization.Name,
            nameof(OrganizationRecord.Description), context: organization.Description, attribution: "Author", status: organization.Status);
    }

    private void IndexPlace(PlaceRecord place)
    {
        Vocabulary.RecordText(place.Name, VocabularyCategory.Other, place.Id, place.Name,
            nameof(PlaceRecord.Name), context: place.Description, attribution: "Author", status: place.Status);
        Vocabulary.RecordText(place.Description, VocabularyCategory.Other, place.Id, place.Name,
            nameof(PlaceRecord.Description), context: place.Description, attribution: "Author", status: place.Status);
        Vocabulary.RecordText(place.Kind, VocabularyCategory.Other, place.Id, place.Name,
            nameof(PlaceRecord.Kind), context: place.Description, attribution: "Author", status: place.Status);
    }

    private void IndexCharacter(CharacterProfile character)
    {
        Vocabulary.RecordText(character.Name, VocabularyCategory.Other, character.Id, character.Name,
            nameof(CharacterProfile.Name), context: character.Name, attribution: "Author", status: character.Status);
        Vocabulary.RecordText(character.Role, VocabularyCategory.Other, character.Id, character.Name,
            nameof(CharacterProfile.Role), context: character.Role, attribution: "Author", status: character.Status);
        Vocabulary.RecordText(character.NarrativeRole.ToString(), VocabularyCategory.Other, character.Id, character.Name,
            nameof(CharacterProfile.NarrativeRole), context: character.Role, attribution: "Author", status: character.Status);
        Vocabulary.RecordText(character.Description, VocabularyCategory.Other, character.Id, character.Name,
            nameof(CharacterProfile.Description), context: character.Description, attribution: "Author",
            status: character.Status);
        Vocabulary.RecordText(character.Pronouns, VocabularyCategory.Other, character.Id, character.Name,
            nameof(CharacterProfile.Pronouns), context: character.Pronouns, attribution: "Author", status: character.Status);
        Vocabulary.RecordText(character.Species, VocabularyCategory.Other, character.Id, character.Name,
            nameof(CharacterProfile.Species), context: character.Species, attribution: "Author", status: character.Status);

        foreach (var note in character.Notes)
        {
            Vocabulary.RecordText(note.Key, VocabularyCategory.Other, character.Id, character.Name,
                $"Notes.{note.Key}.Key", context: note.Value, attribution: "Author", status: character.Status);
            Vocabulary.RecordText(note.Value, VocabularyCategory.Other, character.Id, character.Name,
                $"Notes.{note.Key}", context: note.Value, attribution: "Author", status: character.Status);
        }

        foreach (var relationship in character.Relationships)
        {
            Vocabulary.RecordText(relationship.Label, VocabularyCategory.Other, character.Id, character.Name,
                nameof(CharacterProfile.Relationships), context: relationship.Notes, attribution: "Author",
                status: relationship.Status);
            Vocabulary.RecordText(relationship.Notes, VocabularyCategory.Other, character.Id, character.Name,
                nameof(CharacterProfile.Relationships), context: relationship.Label, attribution: "Author",
                status: relationship.Status);
        }

        foreach (var trait in character.Traits)
        {
            Vocabulary.RecordText(trait.Term, VocabularyCategory.Adjective, character.Id, character.Name,
                nameof(CharacterProfile.Traits), context: trait.Notes ?? trait.Term, attribution: trait.Attribution,
                status: trait.Status);
            Vocabulary.RecordText(trait.Notes, VocabularyCategory.Other, character.Id, character.Name,
                nameof(CharacterProfile.Traits), context: trait.Term, attribution: trait.Attribution,
                status: trait.Status);
        }
    }

    private void IndexScene(SceneRecord scene)
    {
        Vocabulary.RecordText(scene.Title, VocabularyCategory.Other, scene.Id, scene.Title,
            nameof(SceneRecord.Title), context: scene.Purpose, status: CanonStatus.Draft);
        Vocabulary.RecordText(scene.Location, VocabularyCategory.Other, scene.Id, scene.Title,
            nameof(SceneRecord.Location), context: scene.Location, status: CanonStatus.Draft);
        Vocabulary.RecordText(scene.Purpose, VocabularyCategory.Other, scene.Id, scene.Title,
            nameof(SceneRecord.Purpose), context: scene.Purpose, status: CanonStatus.Draft);

        foreach (var beat in scene.Beats.OrderBy(b => b.Sequence))
        {
            IndexBeatText(scene, beat, beat.ActorLabel, nameof(SceneBeat.ActorLabel), VocabularyCategory.Other);
            IndexBeatText(scene, beat, beat.Action, nameof(SceneBeat.Action), VocabularyCategory.Other);
            IndexBeatText(scene, beat, beat.Reaction, nameof(SceneBeat.Reaction), VocabularyCategory.Other);
            IndexBeatText(scene, beat, beat.Dialogue, nameof(SceneBeat.Dialogue), VocabularyCategory.Other);
            IndexBeatText(scene, beat, beat.PoseOrPosition, nameof(SceneBeat.PoseOrPosition), VocabularyCategory.Other);
            IndexBeatText(scene, beat, beat.EmotionalTone, nameof(SceneBeat.EmotionalTone), VocabularyCategory.Adjective);
            IndexBeatText(scene, beat, beat.CaptureNote, nameof(SceneBeat.CaptureNote), VocabularyCategory.Other);
        }
    }

    private void IndexBeatText(SceneRecord scene, SceneBeat beat, string? text, string field, VocabularyCategory category)
    {
        Vocabulary.RecordText(text, category, scene.Id, scene.Title, field,
            context: text, attribution: beat.Attribution, sourceId: beat.Id.ToString("D"), status: beat.Status);
    }
}
