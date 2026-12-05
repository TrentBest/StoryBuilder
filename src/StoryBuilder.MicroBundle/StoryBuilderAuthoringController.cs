using System.Security.Cryptography;
using System.Text;
using StoryBuilder.Core.Models;
using StoryBuilder.Core.Services;

namespace StoryBuilder.MicroBundle;

/// <summary>
/// Defines the small, explicit command vocabulary that desktop and other hosts may bind to controls.
/// </summary>
/// <remarks>
/// Command identifiers are stable integration contracts. This controller deliberately does not
/// interpret arbitrary method names or invoke members through reflection.
/// </remarks>
public static class StoryBuilderAuthoringCommands
{
    public const string SetDraftName = "storybuilder.draft.name.set";
    public const string SelectManuscript = "storybuilder.manuscript.select";
    public const string SelectPassage = "storybuilder.manuscript.passage.select";
    public const string SetPassageTitleDraft = "storybuilder.manuscript.passage.title.set";
    public const string SetPassageBodyDraft = "storybuilder.manuscript.passage.body.set";
    public const string SavePassage = "storybuilder.manuscript.passage.save";
    public const string CreateTimeline = "storybuilder.timeline.create";
    public const string CreateCharacter = "storybuilder.character.create";
    public const string CreateScene = "storybuilder.scene.create";
    public const string CreateManuscript = "storybuilder.manuscript.create";
    public const string CreateEvent = "storybuilder.event.create";
    public const string CreateManuscriptSection = "storybuilder.manuscript.section.create";
    public const string LinkLatestEventToLatestSection = "storybuilder.manuscript.section.link-latest-event";
    public const string CreatePublicationOutlet = "storybuilder.publication.outlet.create";
    public const string IssuePublicationEdition = "storybuilder.publication.edition.issue";
    public const string SelectScene = "storybuilder.scene.select";
    public const string ComposeSceneNarration = "storybuilder.scene.narration.compose";
    public const string AcceptSceneNarration = "storybuilder.scene.narration.accept";
    public const string SetNarrationAuthorDraft = "storybuilder.scene.narration.author.set";
}

/// <summary>Reports the outcome of an explicit StoryBuilder authoring command.</summary>
public sealed record StoryBuilderCommandResult(
    bool Succeeded,
    string CommandId,
    string Message,
    Guid? RecordId = null);

/// <summary>Explicit, provider-neutral input for issuing one immutable in-world publication artifact.</summary>
public sealed record StoryBuilderPublicationEditionDraft(
    Guid OutletId,
    int EditionNumber,
    string Title,
    string Content,
    string InWorldPublishedAt,
    string IntendedAudience,
    string AccessScope,
    string ContentFormat = "text/plain",
    IReadOnlyList<Guid>? ClaimIds = null,
    IReadOnlyList<Guid>? SourceIds = null,
    IReadOnlyList<Guid>? EventIds = null,
    Guid? SupersedesEditionId = null,
    string? CorrectionNotes = null);

/// <summary>Applies a bounded set of host-originated commands to one isolated authoring session.</summary>
public sealed class StoryBuilderAuthoringController
{
    private string? _draftName;
    private Guid? _selectedManuscriptId;
    private Guid? _selectedPassageId;
    private string _draftPassageTitle = string.Empty;
    private string _draftPassageBody = string.Empty;
    private Guid? _selectedSceneId;
    private NarrationDraftRequest? _narrationRequest;
    private NarrationDraftProposal? _narrationProposal;
    private string _narrationPreview = string.Empty;
    private string _narrationAuthorDraft = string.Empty;

    public StoryBuilderAuthoringController(StoryBuilderSession session)
    {
        Session = session ?? throw new ArgumentNullException(nameof(session));
        SelectFirstAvailablePassage();
    }

    /// <summary>The session owned by this controller.</summary>
    public StoryBuilderSession Session { get; }

    /// <summary>The current name draft shared by the semantic authoring surface.</summary>
    public string DraftName => _draftName ?? string.Empty;

    public Guid? SelectedManuscriptId => _selectedManuscriptId;
    public Guid? SelectedPassageId => _selectedPassageId;
    public string DraftPassageTitle => _draftPassageTitle;
    public string DraftPassageBody => _draftPassageBody;
    public Guid? SelectedSceneId => _selectedSceneId;
    public string NarrationPreview => _narrationPreview;

    /// <summary>
    /// Executes a supported command. The optional value supplies a record name or updates the
    /// current name draft. Unknown commands are rejected without mutating the workspace.
    /// </summary>
    public StoryBuilderCommandResult Execute(string commandId, string? value = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(commandId);
        var name = string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        return commandId switch
        {
            StoryBuilderAuthoringCommands.SetDraftName => SetDraftName(value),
            StoryBuilderAuthoringCommands.SelectManuscript => SelectManuscript(value),
            StoryBuilderAuthoringCommands.SelectPassage => SelectPassage(value),
            StoryBuilderAuthoringCommands.SetPassageTitleDraft => SetPassageTitleDraft(value),
            StoryBuilderAuthoringCommands.SetPassageBodyDraft => SetPassageBodyDraft(value),
            StoryBuilderAuthoringCommands.SavePassage => SavePassage(),
            StoryBuilderAuthoringCommands.SelectScene => SelectScene(value),
            StoryBuilderAuthoringCommands.ComposeSceneNarration => ComposeSceneNarration(),
            StoryBuilderAuthoringCommands.AcceptSceneNarration => AcceptSceneNarration(_narrationAuthorDraft),
            StoryBuilderAuthoringCommands.SetNarrationAuthorDraft => SetNarrationAuthorDraft(value),
            StoryBuilderAuthoringCommands.CreateTimeline => CreateTimeline(name ?? DraftNameOrDefault($"Timeline {Session.Workspace.Timelines.Count + 1}")),
            StoryBuilderAuthoringCommands.CreateCharacter => CreateCharacter(name ?? DraftNameOrDefault($"Character {Session.Workspace.Characters.Count + 1}")),
            StoryBuilderAuthoringCommands.CreateScene => CreateScene(name ?? DraftNameOrDefault($"Scene {Session.Workspace.Scenes.Count + 1}")),
            StoryBuilderAuthoringCommands.CreateManuscript => CreateManuscript(name ?? DraftNameOrDefault($"Book {Session.Workspace.Manuscripts.Count + 1}")),
            StoryBuilderAuthoringCommands.CreateEvent => CreateEvent(name ?? DraftNameOrDefault($"Event {Session.Workspace.Events.Count + 1}")),
            StoryBuilderAuthoringCommands.CreateManuscriptSection => CreateManuscriptSection(name ?? DraftNameOrDefault($"Passage {Session.Workspace.Manuscripts.FirstOrDefault()?.Sections.Count + 1 ?? 1}")),
            StoryBuilderAuthoringCommands.LinkLatestEventToLatestSection => LinkLatestEventToLatestSection(),
            StoryBuilderAuthoringCommands.CreatePublicationOutlet => CreatePublicationOutlet(name ?? DraftNameOrDefault($"Publication Outlet {Session.Workspace.PublicationOutlets.Count + 1}")),
            _ => new StoryBuilderCommandResult(
                false, commandId,
                $"Unsupported StoryBuilder command '{commandId}'. No changes were made.")
        };
    }

    private StoryBuilderCommandResult SetDraftName(string? value)
    {
        _draftName = value?.Trim() ?? string.Empty;
        return new(true, StoryBuilderAuthoringCommands.SetDraftName, "Updated the authoring name draft.");
    }

    private string DraftNameOrDefault(string fallback) =>
        string.IsNullOrWhiteSpace(_draftName) ? fallback : _draftName;

    /// <summary>Creates a stable issuing identity for later in-world publication editions.</summary>
    public StoryBuilderCommandResult CreatePublicationOutlet(
        string? name,
        string artifactType = "Publication",
        string? description = null)
    {
        var outlet = new PublicationOutlet
        {
            Name = string.IsNullOrWhiteSpace(name)
                ? $"Publication Outlet {Session.Workspace.PublicationOutlets.Count + 1}"
                : name.Trim(),
            ArtifactType = string.IsNullOrWhiteSpace(artifactType) ? "Publication" : artifactType.Trim(),
            Description = description?.Trim() ?? string.Empty
        };
        Session.Workspace.AddPublicationOutlet(outlet);
        return new(true, StoryBuilderAuthoringCommands.CreatePublicationOutlet,
            $"Created publication outlet '{outlet.Name}'.", outlet.Id);
    }

    /// <summary>
    /// Issues an immutable snapshot through the domain workspace. The controller computes the
    /// content hash; it never infers observer knowledge or delivery from issuance.
    /// </summary>
    public StoryBuilderCommandResult IssuePublicationEdition(StoryBuilderPublicationEditionDraft draft)
    {
        ArgumentNullException.ThrowIfNull(draft);
        ArgumentException.ThrowIfNullOrWhiteSpace(draft.Title);
        ArgumentException.ThrowIfNullOrWhiteSpace(draft.Content);
        ArgumentException.ThrowIfNullOrWhiteSpace(draft.InWorldPublishedAt);
        ArgumentException.ThrowIfNullOrWhiteSpace(draft.IntendedAudience);
        ArgumentException.ThrowIfNullOrWhiteSpace(draft.AccessScope);
        ArgumentException.ThrowIfNullOrWhiteSpace(draft.ContentFormat);
        if (draft.EditionNumber < 1)
            throw new ArgumentOutOfRangeException(nameof(draft), "Publication edition numbers must be positive.");

        var edition = new InWorldPublicationEdition
        {
            OutletId = draft.OutletId,
            EditionNumber = draft.EditionNumber,
            Title = draft.Title.Trim(),
            Content = draft.Content,
            ContentFormat = draft.ContentFormat.Trim(),
            ContentSha256 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(draft.Content))),
            InWorldPublishedAt = draft.InWorldPublishedAt.Trim(),
            IntendedAudience = draft.IntendedAudience.Trim(),
            AccessScope = draft.AccessScope.Trim(),
            ClaimIds = draft.ClaimIds?.ToArray() ?? [],
            SourceIds = draft.SourceIds?.ToArray() ?? [],
            EventIds = draft.EventIds?.ToArray() ?? [],
            SupersedesEditionId = draft.SupersedesEditionId,
            CorrectionNotes = draft.CorrectionNotes?.Trim()
        };
        Session.Workspace.AddInWorldPublicationEdition(edition);
        return new(true, StoryBuilderAuthoringCommands.IssuePublicationEdition,
            $"Issued edition {edition.EditionNumber}: '{edition.Title}'.", edition.Id);
    }

    private StoryBuilderCommandResult CreateTimeline(string name)
    {
        var timeline = Session.CreateTimeline(name);
        return new(true, StoryBuilderAuthoringCommands.CreateTimeline,
            $"Created timeline '{timeline.Name}'.", timeline.Id);
    }

    private StoryBuilderCommandResult CreateCharacter(string name)
    {
        var character = Session.CreateCharacter(name);
        return new(true, StoryBuilderAuthoringCommands.CreateCharacter,
            $"Created character '{character.Name}'.", character.Id);
    }

    private StoryBuilderCommandResult CreateScene(string name)
    {
        var scene = Session.CreateScene(name);
        return new(true, StoryBuilderAuthoringCommands.CreateScene,
            $"Created scene '{scene.Title}'.", scene.Id);
    }

    private StoryBuilderCommandResult CreateManuscript(string name)
    {
        var manuscript = Session.CreateManuscript(name);
        InvalidateNarrationPreview();
        _selectedManuscriptId = manuscript.Id;
        _selectedPassageId = null;
        _draftPassageTitle = string.Empty;
        _draftPassageBody = string.Empty;
        return new(true, StoryBuilderAuthoringCommands.CreateManuscript,
            $"Created manuscript '{manuscript.Title}'.", manuscript.Id);
    }

    private StoryBuilderCommandResult CreateEvent(string name)
    {
        var timeline = Session.Workspace.Timelines.FirstOrDefault()
            ?? Session.CreateTimeline("Main Timeline");
        var storyEvent = Session.CreateTimelineEvent(timeline.Id, name);
        return new(true, StoryBuilderAuthoringCommands.CreateEvent,
            $"Created event '{storyEvent.Title}' on timeline '{timeline.Name}'.", storyEvent.Id);
    }

    private StoryBuilderCommandResult CreateManuscriptSection(string name)
    {
        var manuscript = Session.Workspace.Manuscripts.FirstOrDefault(item => item.Id == _selectedManuscriptId)
            ?? Session.Workspace.Manuscripts.FirstOrDefault()
            ?? Session.CreateManuscript("Untitled Book");
        InvalidateNarrationPreview();
        var updated = Session.AddManuscriptSection(manuscript.Id, ManuscriptSectionKind.Passage, name);
        var section = updated.Sections.OrderByDescending(item => item.Sequence).First();
        _selectedManuscriptId = updated.Id;
        LoadPassageDraft(section);
        return new(true, StoryBuilderAuthoringCommands.CreateManuscriptSection,
            $"Created passage '{section.Title}' in '{updated.Title}'.", section.Id);
    }

    private StoryBuilderCommandResult SelectManuscript(string? value)
    {
        if (!Guid.TryParse(value, out var manuscriptId))
            return new(false, StoryBuilderAuthoringCommands.SelectManuscript, "A valid manuscript ID is required.");
        var manuscript = Session.Workspace.Manuscripts.FirstOrDefault(item => item.Id == manuscriptId);
        if (manuscript is null)
            return new(false, StoryBuilderAuthoringCommands.SelectManuscript, "The selected manuscript does not exist.");
        InvalidateNarrationPreview();
        _selectedManuscriptId = manuscript.Id;
        var passage = manuscript.Sections.OrderBy(item => item.Sequence).FirstOrDefault();
        if (passage is null)
        {
            _selectedPassageId = null;
            _draftPassageTitle = string.Empty;
            _draftPassageBody = string.Empty;
        }
        else LoadPassageDraft(passage);
        return new(true, StoryBuilderAuthoringCommands.SelectManuscript, $"Selected manuscript '{manuscript.Title}'.", manuscript.Id);
    }

    private StoryBuilderCommandResult SelectPassage(string? value)
    {
        if (!Guid.TryParse(value, out var passageId) || _selectedManuscriptId is not Guid manuscriptId)
            return new(false, StoryBuilderAuthoringCommands.SelectPassage, "Select a manuscript and a valid passage ID first.");
        var passage = Session.Workspace.Manuscripts.FirstOrDefault(item => item.Id == manuscriptId)?
            .Sections.FirstOrDefault(item => item.Id == passageId);
        if (passage is null)
            return new(false, StoryBuilderAuthoringCommands.SelectPassage, "The selected passage does not belong to the selected manuscript.");
        InvalidateNarrationPreview();
        LoadPassageDraft(passage);
        return new(true, StoryBuilderAuthoringCommands.SelectPassage, $"Selected passage '{passage.Title}'.", passage.Id);
    }

    private StoryBuilderCommandResult SetPassageTitleDraft(string? value)
    {
        InvalidateNarrationPreview();
        _draftPassageTitle = value ?? string.Empty;
        return new(true, StoryBuilderAuthoringCommands.SetPassageTitleDraft, "Updated passage title draft.", _selectedPassageId);
    }

    private StoryBuilderCommandResult SetPassageBodyDraft(string? value)
    {
        InvalidateNarrationPreview();
        _draftPassageBody = value ?? string.Empty;
        return new(true, StoryBuilderAuthoringCommands.SetPassageBodyDraft, "Updated passage body draft.", _selectedPassageId);
    }

    private StoryBuilderCommandResult SelectScene(string? value)
    {
        if (!Guid.TryParse(value, out var sceneId))
            return new(false, StoryBuilderAuthoringCommands.SelectScene, "A valid scene ID is required.");
        var scene = Session.Workspace.Scenes.FirstOrDefault(item => item.Id == sceneId);
        if (scene is null)
            return new(false, StoryBuilderAuthoringCommands.SelectScene, "The selected scene does not exist.");
        _selectedSceneId = scene.Id;
        _narrationRequest = null;
        _narrationProposal = null;
        _narrationPreview = string.Empty;
        return new(true, StoryBuilderAuthoringCommands.SelectScene, $"Selected scene '{scene.Title}'.", scene.Id);
    }

    private StoryBuilderCommandResult ComposeSceneNarration()
    {
        if (_selectedSceneId is not Guid sceneId)
            return new(false, StoryBuilderAuthoringCommands.ComposeSceneNarration, "Select a scene before composing narration.");
        if (_selectedManuscriptId is not Guid manuscriptId || _selectedPassageId is not Guid sectionId)
            return new(false, StoryBuilderAuthoringCommands.ComposeSceneNarration, "Select a manuscript passage before composing narration.");
        var scene = Session.Workspace.Scenes.FirstOrDefault(item => item.Id == sceneId);
        if (scene is null)
            return new(false, StoryBuilderAuthoringCommands.ComposeSceneNarration, "The selected scene no longer exists.");
        var selectedBeats = scene.Beats.OrderBy(item => item.Sequence).ToArray();
        if (selectedBeats.Length == 0)
            return new(false, StoryBuilderAuthoringCommands.ComposeSceneNarration, "The selected scene has no beats to compose.");
        try
        {
            var request = new NarrationDraftRequestBuilder().Build(
                Session, sceneId, selectedBeats.Select(item => item.Id), manuscriptId, sectionId);
            var composer = new SceneComposer();
            var chunks = selectedBeats.Select(beat => composer.ComposeNarrationBeat(beat))
                .Where(line => !string.IsNullOrWhiteSpace(line)).ToArray();
            if (chunks.Length == 0)
                return new(false, StoryBuilderAuthoringCommands.ComposeSceneNarration, "The selected beats contain no narratable recorded fields.");
            var text = string.Join(Environment.NewLine + Environment.NewLine, chunks);
            var segments = new List<NarrationDraftSegment>();
            var cursor = 0;
            foreach (var beat in selectedBeats)
            {
                var line = composer.ComposeNarrationBeat(beat);
                if (string.IsNullOrWhiteSpace(line)) continue;
                segments.Add(new NarrationDraftSegment(cursor, line.Length, [beat.Id], beat.EventIds.ToArray()));
                cursor += line.Length + Environment.NewLine.Length * 2;
            }
            _narrationRequest = request;
            _narrationProposal = new NarrationDraftProposal
            {
                RequestId = request.RequestId,
                Text = text,
                ProviderId = "storybuilder.scene-composer",
                ModelId = "deterministic-recorded-beat-composer",
                Segments = segments
            };
            NarrationDraftProposalValidator.Validate(request, _narrationProposal);
            _narrationPreview = text;
            return new(true, StoryBuilderAuthoringCommands.ComposeSceneNarration,
                $"Composed a preview from {segments.Count} recorded scene beats. Nothing has been saved.", sceneId);
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException or KeyNotFoundException)
        {
            _narrationRequest = null;
            _narrationProposal = null;
            _narrationPreview = string.Empty;
            return new(false, StoryBuilderAuthoringCommands.ComposeSceneNarration, exception.Message);
        }
    }

    private StoryBuilderCommandResult SetNarrationAuthorDraft(string? value)
    {
        _narrationAuthorDraft = value?.Trim() ?? string.Empty;
        return new(true, StoryBuilderAuthoringCommands.SetNarrationAuthorDraft, "Updated narration author draft.");
    }

    private StoryBuilderCommandResult AcceptSceneNarration(string? author)
    {
        if (_narrationRequest is null || _narrationProposal is null)
            return new(false, StoryBuilderAuthoringCommands.AcceptSceneNarration, "Compose and review a narration preview before accepting it.");
        if (_selectedManuscriptId != _narrationRequest.ManuscriptId ||
            _selectedPassageId != _narrationRequest.SectionId ||
            !string.Equals(_draftPassageBody, _narrationRequest.ExistingSectionText, StringComparison.Ordinal))
        {
            InvalidateNarrationPreview();
            return new(false, StoryBuilderAuthoringCommands.AcceptSceneNarration,
                "The selected passage or its unsaved text changed after composition. Compose a fresh preview.");
        }
        if (string.IsNullOrWhiteSpace(author))
            return new(false, StoryBuilderAuthoringCommands.AcceptSceneNarration, "An author identity is required to accept narration.");
        try
        {
            var acceptedRequest = _narrationRequest;
            var acceptedProposal = _narrationProposal;
            Session.AcceptNarrationDraft(acceptedRequest, acceptedProposal, author);
            var section = Session.Workspace.Manuscripts.Single(item => item.Id == acceptedRequest.ManuscriptId)
                .Sections.Single(item => item.Id == acceptedRequest.SectionId);
            LoadPassageDraft(section);
            var acceptedId = acceptedRequest.SceneId;
            InvalidateNarrationPreview();
            return new(true, StoryBuilderAuthoringCommands.AcceptSceneNarration,
                $"Accepted narration into '{section.Title}' with immutable scene-beat provenance.", acceptedId);
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException or KeyNotFoundException)
        {
            return new(false, StoryBuilderAuthoringCommands.AcceptSceneNarration, exception.Message);
        }
    }

    private StoryBuilderCommandResult SavePassage()
    {
        if (_selectedManuscriptId is not Guid manuscriptId || _selectedPassageId is not Guid passageId)
            return new(false, StoryBuilderAuthoringCommands.SavePassage, "Select a manuscript passage before saving.");
        var updated = Session.UpdateManuscriptSection(manuscriptId, passageId, _draftPassageTitle, _draftPassageBody);
        var passage = updated.Sections.Single(item => item.Id == passageId);
        LoadPassageDraft(passage);
        return new(true, StoryBuilderAuthoringCommands.SavePassage, $"Saved passage '{passage.Title}'.", passage.Id);
    }

    private void SelectFirstAvailablePassage()
    {
        var manuscript = Session.Workspace.Manuscripts.FirstOrDefault();
        if (manuscript is null) return;
        _selectedManuscriptId = manuscript.Id;
        var passage = manuscript.Sections.OrderBy(item => item.Sequence).FirstOrDefault();
        if (passage is not null) LoadPassageDraft(passage);
    }

    private void InvalidateNarrationPreview()
    {
        _narrationRequest = null;
        _narrationProposal = null;
        _narrationPreview = string.Empty;
    }

    private void LoadPassageDraft(ManuscriptSection passage)
    {
        _selectedPassageId = passage.Id;
        _draftPassageTitle = passage.Title;
        _draftPassageBody = passage.Body;
    }

    private StoryBuilderCommandResult LinkLatestEventToLatestSection()
    {
        var storyEvent = Session.Workspace.Events.LastOrDefault();
        var manuscript = Session.Workspace.Manuscripts.LastOrDefault();
        var section = manuscript?.Sections.OrderBy(item => item.Sequence).LastOrDefault();

        if (storyEvent is null || manuscript is null || section is null)
        {
            return new(false, StoryBuilderAuthoringCommands.LinkLatestEventToLatestSection,
                "Create an event and a manuscript passage before linking them. No changes were made.");
        }

        Session.LinkEventToManuscriptSection(manuscript.Id, section.Id, storyEvent.Id);
        return new(true, StoryBuilderAuthoringCommands.LinkLatestEventToLatestSection,
            $"Linked event '{storyEvent.Title}' to passage '{section.Title}'.", section.Id);
    }
}
