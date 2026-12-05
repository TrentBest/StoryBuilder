using StoryBuilder.Core.Services;
using TheSingularityWorkshop.Workshop.Gui;

namespace StoryBuilder.MicroBundle;

/// <summary>
/// Projects one StoryBuilder session into the shared, host-neutral semantic GUI tree and
/// executes only the explicit authoring command vocabulary. A host re-reads Root after
/// Execute to render the updated session projection.
/// </summary>
public sealed class StoryBuilderAuthoringSurface
{
    private readonly StoryBuilderAuthoringController _controller;

    public StoryBuilderAuthoringSurface(StoryBuilderSession session)
    {
        Session = session ?? throw new ArgumentNullException(nameof(session));
        _controller = new StoryBuilderAuthoringController(session);
    }

    /// <summary>The domain session projected by this surface.</summary>
    public StoryBuilderSession Session { get; }

    /// <summary>Builds a fresh GUI snapshot from the current workspace records.</summary>
    public GuiNode Root
    {
        get
        {
            var workspace = Session.Workspace;
            var sectionCount = workspace.Manuscripts.Sum(item => item.Sections.Count);
            var root = GuiBuilders.Column("storybuilder-root")
                .Property("padding", "24")
                .Property("margin", "12")
                .Child(GuiBuilders.Text("storybuilder-title", "STORYBUILDER").Property("fontSize", "28"))
                .Child(GuiBuilders.Text("storybuilder-subtitle", "Create the cast, timeline events, and manuscript passages that make a story."))
                .Child(GuiBuilders.Text("storybuilder-workspace", $"Workspace: {workspace.Name}"))
                .Child(GuiBuilders.Text(
                    "storybuilder-counts",
                    $"Timelines: {workspace.Timelines.Count}  |  Characters: {workspace.Characters.Count}  |  Scenes: {workspace.Scenes.Count}  |  Events: {workspace.Events.Count}  |  Manuscripts: {workspace.Manuscripts.Count}  |  Passages: {sectionCount}  |  Publication outlets: {workspace.PublicationOutlets.Count}  |  In-world editions: {workspace.InWorldPublicationEditions.Count}"))
                .Child(GuiBuilders.TextInput(
                    "storybuilder-name-draft",
                    new TextInputDefinition(
                        _controller.DraftName,
                        StoryBuilderAuthoringCommands.SetDraftName,
                        placeholder: "Name the next item")))
                .Child(GuiBuilders.Button("storybuilder-create-timeline", "＋ Create timeline")
                    .Property("onClickCommand", StoryBuilderAuthoringCommands.CreateTimeline))
                .Child(GuiBuilders.Button("storybuilder-create-character", "＋ Create character")
                    .Property("onClickCommand", StoryBuilderAuthoringCommands.CreateCharacter))
                .Child(GuiBuilders.Button("storybuilder-create-scene", "＋ Create scene")
                    .Property("onClickCommand", StoryBuilderAuthoringCommands.CreateScene))
                .Child(GuiBuilders.Button("storybuilder-create-manuscript", "＋ Create manuscript")
                    .Property("onClickCommand", StoryBuilderAuthoringCommands.CreateManuscript))
                .Child(GuiBuilders.Button("storybuilder-create-event", "＋ Create timeline event")
                    .Property("onClickCommand", StoryBuilderAuthoringCommands.CreateEvent))
                .Child(GuiBuilders.Button("storybuilder-create-passage", "＋ Create manuscript passage")
                    .Property("onClickCommand", StoryBuilderAuthoringCommands.CreateManuscriptSection))
                .Child(GuiBuilders.Button("storybuilder-link-event-passage", "Link latest event to latest passage")
                    .Property("onClickCommand", StoryBuilderAuthoringCommands.LinkLatestEventToLatestSection))
                .Child(GuiBuilders.Button("storybuilder-create-publication-outlet", "＋ Create publication outlet")
                    .Property("onClickCommand", StoryBuilderAuthoringCommands.CreatePublicationOutlet));

            if (workspace.Manuscripts.Count > 0)
            {
                var selectedManuscript = workspace.Manuscripts.FirstOrDefault(item => item.Id == _controller.SelectedManuscriptId)
                    ?? workspace.Manuscripts[0];
                root.Child(GuiBuilders.Text("storybuilder-manuscript-editor-heading", "MANUSCRIPT WORKSPACE"));
                root.Child(GuiBuilders.Select(
                    "storybuilder-manuscript-select",
                    new SelectDefinition(
                        workspace.Manuscripts.Select(item => new GuiSelectOption(item.Id.ToString("D"), item.Title)),
                        selectedManuscript.Id.ToString("D"),
                        StoryBuilderAuthoringCommands.SelectManuscript)));
                if (selectedManuscript.Sections.Count > 0)
                {
                    var selectedPassage = selectedManuscript.Sections.FirstOrDefault(item => item.Id == _controller.SelectedPassageId)
                        ?? selectedManuscript.Sections.OrderBy(item => item.Sequence).First();
                    root.Child(GuiBuilders.Select(
                        "storybuilder-passage-select",
                        new SelectDefinition(
                            selectedManuscript.Sections.OrderBy(item => item.Sequence)
                                .Select(item => new GuiSelectOption(item.Id.ToString("D"), $"{item.Sequence}. {item.Title}")),
                            selectedPassage.Id.ToString("D"),
                            StoryBuilderAuthoringCommands.SelectPassage)));
                    root.Child(GuiBuilders.TextInput(
                        "storybuilder-passage-title",
                        new TextInputDefinition(
                            _controller.DraftPassageTitle,
                            StoryBuilderAuthoringCommands.SetPassageTitleDraft,
                            placeholder: "Passage title")));
                    root.Child(GuiBuilders.TextInput(
                        "storybuilder-passage-body",
                        new TextInputDefinition(
                            _controller.DraftPassageBody,
                            StoryBuilderAuthoringCommands.SetPassageBodyDraft,
                            placeholder: "Write the passage…",
                            isMultiline: true)));
                    root.Child(GuiBuilders.Button("storybuilder-passage-save", "Save passage")
                        .Property("onClickCommand", StoryBuilderAuthoringCommands.SavePassage));
                }
                else
                {
                    root.Child(GuiBuilders.Text("storybuilder-passage-empty", "This manuscript has no passages yet. Create one to begin writing."));
                }
            }

            if (workspace.Scenes.Count > 0)
            {
                root.Child(GuiBuilders.Text("storybuilder-scene-composer-heading", "SCENE → MANUSCRIPT"));
                root.Child(GuiBuilders.Select(
                    "storybuilder-scene-select",
                    new SelectDefinition(
                        workspace.Scenes.Select(item => new GuiSelectOption(item.Id.ToString("D"), item.Title)),
                        (_controller.SelectedSceneId ?? workspace.Scenes[0].Id).ToString("D"),
                        StoryBuilderAuthoringCommands.SelectScene)));
                var selectedScene = workspace.Scenes.FirstOrDefault(item => item.Id == _controller.SelectedSceneId)
                    ?? workspace.Scenes[0];
                root.Child(GuiBuilders.Text(
                    "storybuilder-scene-beat-summary",
                    $"{selectedScene.Title}: {selectedScene.Beats.OrderBy(item => item.Sequence).Count()} recorded beats · {selectedScene.Beats.Sum(item => item.EventIds.Count)} linked event references"));
                root.Child(GuiBuilders.Button("storybuilder-scene-narration-compose", "Compose narration preview")
                    .Property("onClickCommand", StoryBuilderAuthoringCommands.ComposeSceneNarration));
                if (!string.IsNullOrWhiteSpace(_controller.NarrationPreview))
                {
                    root.Child(GuiBuilders.Text("storybuilder-scene-narration-preview-label", "PREVIEW · NOT YET SAVED"));
                    root.Child(GuiBuilders.Text("storybuilder-scene-narration-preview", _controller.NarrationPreview));
                    root.Child(GuiBuilders.TextInput(
                        "storybuilder-scene-narration-author",
                        new TextInputDefinition(
                            string.Empty,
                            StoryBuilderAuthoringCommands.SetNarrationAuthorDraft,
                            placeholder: "Author identity required to accept")));
                    root.Child(GuiBuilders.Button("storybuilder-scene-narration-accept", "Accept into selected passage")
                        .Property("onClickCommand", StoryBuilderAuthoringCommands.AcceptSceneNarration));
                }
            }

            foreach (var outlet in workspace.PublicationOutlets)
                root.Child(GuiBuilders.Text(
                    $"storybuilder-publication-outlet-{outlet.Id:N}",
                    $"Outlet: {outlet.Name} ({outlet.ArtifactType})"));

            foreach (var edition in workspace.InWorldPublicationEditions)
                root.Child(GuiBuilders.Text(
                    $"storybuilder-publication-edition-{edition.Id:N}",
                    $"Issued: {edition.Title} · {edition.InWorldPublishedAt}"));

            return root.Build();
        }
    }

    /// <summary>Dispatches a stable StoryBuilder command ID; unknown IDs are rejected without mutation.</summary>
    public StoryBuilderCommandResult Execute(string commandId, string? value = null) =>
        _controller.Execute(commandId, value);

    /// <summary>Issues an immutable in-world publication edition through the same authoring boundary.</summary>
    public StoryBuilderCommandResult IssuePublicationEdition(StoryBuilderPublicationEditionDraft draft) =>
        _controller.IssuePublicationEdition(draft);
}
