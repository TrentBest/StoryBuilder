using StoryBuilder.Core.Models;
using StoryBuilder.Core.Services;
using StoryBuilder.MicroBundle;
using TheSingularityWorkshop.Workshop.Gui;
using Xunit;

namespace StoryBuilder.Core.Tests;

public sealed class StoryBuilderAuthoringSurfaceTests
{
    [Fact]
    public void RootUsesStableNodeIdsAndExplicitCommandIds()
    {
        var surface = new StoryBuilderAuthoringSurface(new StoryBuilderSession("Surface test"));

        var root = surface.Root;

        Assert.Equal("storybuilder-root", root.Id);
        Assert.Equal("Column", root.Kind);
        Assert.Equal(
            StoryBuilderAuthoringCommands.CreateTimeline,
            Assert.IsType<GuiNode>(root.Children.Single(node => node.Id == "storybuilder-create-timeline"))
                .Properties["onClickCommand"]);
        Assert.Equal(
            StoryBuilderAuthoringCommands.CreateCharacter,
            root.Children.Single(node => node.Id == "storybuilder-create-character").Properties["onClickCommand"]);
        Assert.Equal(
            StoryBuilderAuthoringCommands.CreateScene,
            root.Children.Single(node => node.Id == "storybuilder-create-scene").Properties["onClickCommand"]);
        Assert.Equal(
            StoryBuilderAuthoringCommands.CreateManuscript,
            root.Children.Single(node => node.Id == "storybuilder-create-manuscript").Properties["onClickCommand"]);
        var nameInput = root.Children.Single(node => node.Id == "storybuilder-name-draft");
        Assert.IsType<TextInputDefinition>(nameInput.Control);
        Assert.Equal(StoryBuilderAuthoringCommands.SetDraftName, nameInput.Control.ChangeCommandId);
    }

    [Fact]
    public void EditingNameDraftAndCreatingRecordUsesTheDraftAndRefreshesProjection()
    {
        var surface = new StoryBuilderAuthoringSurface(new StoryBuilderSession("Draft test"));

        var draftResult = surface.Execute(StoryBuilderAuthoringCommands.SetDraftName, "Branch history");
        Assert.True(draftResult.Succeeded);
        Assert.Equal("Branch history", Assert.IsType<TextInputDefinition>(
            surface.Root.Children.Single(node => node.Id == "storybuilder-name-draft").Control).Value);

        var createResult = surface.Execute(StoryBuilderAuthoringCommands.CreateTimeline);
        Assert.True(createResult.Succeeded);
        Assert.Equal("Branch history", surface.Session.Workspace.Timelines.Single().Name);
        Assert.Contains("Timelines: 1", surface.Root.Children.Single(node => node.Id == "storybuilder-counts").Text ?? string.Empty);
    }

    [Fact]
    public void PublicationCommandsRefreshTheSemanticProjection()
    {
        var surface = new StoryBuilderAuthoringSurface(new StoryBuilderSession("Publication surface"));

        var outletResult = surface.Execute(StoryBuilderAuthoringCommands.CreatePublicationOutlet, "Station Bulletin");
        Assert.True(outletResult.Succeeded);
        var editionResult = surface.IssuePublicationEdition(new StoryBuilderPublicationEditionDraft(
            outletResult.RecordId!.Value,
            1,
            "Preliminary bulletin",
            "An anomalous signal has been detected.",
            "Station shift 41",
            "Station residents",
            "Public"));

        Assert.True(editionResult.Succeeded);
        var root = surface.Root;
        Assert.Contains("Publication outlets: 1", root.Children.Single(node => node.Id == "storybuilder-counts").Text ?? string.Empty);
        Assert.Contains(root.Children, node => node.Id == $"storybuilder-publication-outlet-{outletResult.RecordId!.Value:N}");
        Assert.Contains(root.Children, node => node.Id == $"storybuilder-publication-edition-{editionResult.RecordId!.Value:N}");
    }

    [Fact]
    public void RootExposesPublicationOutletCommand()
    {
        var surface = new StoryBuilderAuthoringSurface(new StoryBuilderSession("Publication outlet surface"));

        var outletButton = surface.Root.Children.Single(node => node.Id == "storybuilder-create-publication-outlet");

        Assert.Equal("Button", outletButton.Kind);
        Assert.Equal(
            StoryBuilderAuthoringCommands.CreatePublicationOutlet,
            outletButton.Properties["onClickCommand"]);
    }

    [Fact]
    public void UnsupportedCommandLeavesProjectionUnchanged()
    {
        var surface = new StoryBuilderAuthoringSurface(new StoryBuilderSession("Safe surface"));
        var before = surface.Root.Children.Single(node => node.Id == "storybuilder-counts").Text;

        var result = surface.Execute("storybuilder.workspace.delete");

        Assert.False(result.Succeeded);
        Assert.Equal(before, surface.Root.Children.Single(node => node.Id == "storybuilder-counts").Text);
    }

    [Fact]
    public void RootExposesSelectedManuscriptAndMultilinePassageEditor()
    {
        var session = new StoryBuilderSession("Surface editor");
        var manuscript = session.CreateManuscript("Field Notes");
        session.AddManuscriptSection(manuscript.Id, ManuscriptSectionKind.Passage, "First Contact");
        var surface = new StoryBuilderAuthoringSurface(session);

        var root = surface.Root;
        var nodes = Flatten(root).ToArray();

        Assert.Contains(nodes, node => node.Id == "storybuilder-manuscript-select" && node.Control is SelectDefinition);
        Assert.Contains(nodes, node => node.Id == "storybuilder-passage-select" && node.Control is SelectDefinition);
        Assert.Contains(nodes, node => node.Id == "storybuilder-passage-title" && node.Control is TextInputDefinition);
        var body = Assert.Single(nodes, node => node.Id == "storybuilder-passage-body");
        Assert.IsType<TextInputDefinition>(body.Control);
        Assert.True(((TextInputDefinition)body.Control!).IsMultiline);
        Assert.Contains(nodes, node => node.Id == "storybuilder-passage-save");
    }

    [Fact]
    public void RootExposesSceneToPassageNarrationWorkflow()
    {
        var session = new StoryBuilderSession("Scene composition surface");
        session.CreateScene("The North Gate");
        var manuscript = session.CreateManuscript("The Atlas");
        session.AddManuscriptSection(manuscript.Id, ManuscriptSectionKind.Passage, "Arrival");
        var surface = new StoryBuilderAuthoringSurface(session);

        var nodes = Flatten(surface.Root).ToArray();

        Assert.Contains(nodes, node => node.Id == "storybuilder-scene-select" && node.Control is SelectDefinition);
        Assert.Equal(
            StoryBuilderAuthoringCommands.ComposeSceneNarration,
            nodes.Single(node => node.Id == "storybuilder-scene-narration-compose").Properties["onClickCommand"]);
        var selected = surface.Execute(StoryBuilderAuthoringCommands.SelectScene, session.Workspace.Scenes.Single().Id.ToString("D"));
        Assert.True(selected.Succeeded);
        Assert.Contains(Flatten(surface.Root), node => node.Id == "storybuilder-scene-beat-summary");
    }

    private static IEnumerable<GuiNode> Flatten(GuiNode root)
    {
        yield return root;
        foreach (var child in root.Children)
            foreach (var descendant in Flatten(child))
                yield return descendant;
    }

}
