using StoryBuilder.Core.Models;
using StoryBuilder.Core.Services;
using StoryBuilder.MicroBundle;
using StoryBuilder.Persistence;
using TheSingularityWorkshop.FSM_Serialization;
using Xunit;

namespace StoryBuilder.Core.Tests;

public sealed class StoryBuilderAuthoringControllerTests
{
    [Theory]
    [InlineData(StoryBuilderAuthoringCommands.CreateTimeline, "Branch history")]
    [InlineData(StoryBuilderAuthoringCommands.CreateCharacter, "Mara")]
    [InlineData(StoryBuilderAuthoringCommands.CreateScene, "The North Gate")]
    [InlineData(StoryBuilderAuthoringCommands.CreateManuscript, "The Lost Cartographer")]
    [InlineData(StoryBuilderAuthoringCommands.CreateEvent, "The beacon is lit")]
    [InlineData(StoryBuilderAuthoringCommands.CreateManuscriptSection, "A strange signal")]
    public void SupportedCommandCreatesRecordInSession(string commandId, string name)
    {
        var session = new StoryBuilder.Core.Services.StoryBuilderSession("Command test");
        var controller = new StoryBuilderAuthoringController(session);

        var result = controller.Execute(commandId, name);

        Assert.True(result.Succeeded);
        Assert.Equal(commandId, result.CommandId);
        Assert.NotNull(result.RecordId);
        Assert.Contains(name, result.Message);
        var recordExists = commandId switch
        {
            StoryBuilderAuthoringCommands.CreateTimeline => session.Workspace.Timelines.Any(item => item.Id == result.RecordId),
            StoryBuilderAuthoringCommands.CreateCharacter => session.Workspace.Characters.Any(item => item.Id == result.RecordId),
            StoryBuilderAuthoringCommands.CreateScene => session.Workspace.Scenes.Any(item => item.Id == result.RecordId),
            StoryBuilderAuthoringCommands.CreateManuscript => session.Workspace.Manuscripts.Any(item => item.Id == result.RecordId),
            StoryBuilderAuthoringCommands.CreateEvent => session.Workspace.Events.Any(item => item.Id == result.RecordId),
            StoryBuilderAuthoringCommands.CreateManuscriptSection => session.Workspace.Manuscripts
                .SelectMany(item => item.Sections).Any(item => item.Id == result.RecordId),
            _ => false
        };
        Assert.True(recordExists);
    }

    [Fact]
    public void EventAndPassageCommandsCreateStableLink()
    {
        var session = new StoryBuilder.Core.Services.StoryBuilderSession("Book workflow");
        var controller = new StoryBuilderAuthoringController(session);

        var eventResult = controller.Execute(StoryBuilderAuthoringCommands.CreateEvent, "The door opens");
        var passageResult = controller.Execute(StoryBuilderAuthoringCommands.CreateManuscriptSection, "The discovery");
        var linkResult = controller.Execute(StoryBuilderAuthoringCommands.LinkLatestEventToLatestSection);

        Assert.True(eventResult.Succeeded);
        Assert.True(passageResult.Succeeded);
        Assert.True(linkResult.Succeeded);
        var manuscript = Assert.Single(session.Workspace.Manuscripts);
        var passage = Assert.Single(manuscript.Sections);
        Assert.Equal(passageResult.RecordId, passage.Id);
        Assert.Contains(eventResult.RecordId!.Value, passage.EventIds);
        Assert.Equal("Main Timeline", Assert.Single(session.Workspace.Timelines).Name);
    }

    [Fact]
    public void EventAndPassageCommandWorkflowSurvivesBinarySaveAndReopen()
    {
        var session = new StoryBuilder.Core.Services.StoryBuilderSession("Book workflow");
        var controller = new StoryBuilderAuthoringController(session);

        var eventResult = controller.Execute(StoryBuilderAuthoringCommands.CreateEvent, "The door opens");
        var passageResult = controller.Execute(StoryBuilderAuthoringCommands.CreateManuscriptSection, "The discovery");
        var linkResult = controller.Execute(StoryBuilderAuthoringCommands.LinkLatestEventToLatestSection);

        Assert.True(eventResult.Succeeded);
        Assert.True(passageResult.Succeeded);
        Assert.True(linkResult.Succeeded);

        using var output = new MemoryBinaryStream();
        StoryWorkspaceBinaryDocument.FromSession(session).Pack(output);
        using var input = new MemoryBinaryStream(output.ToArray());
        var restoredDocument = new StoryWorkspaceBinaryDocument();
        restoredDocument.Unpack(input);
        var reopened = new StoryBuilder.Core.Services.StoryBuilderSession("temporary");
        restoredDocument.RestoreInto(reopened);

        var restoredEvent = Assert.Single(reopened.Workspace.Events);
        var restoredManuscript = Assert.Single(reopened.Workspace.Manuscripts);
        var restoredPassage = Assert.Single(restoredManuscript.Sections);
        Assert.Equal(eventResult.RecordId, restoredEvent.Id);
        Assert.Equal(passageResult.RecordId, restoredPassage.Id);
        Assert.Contains(restoredEvent.Id, restoredPassage.EventIds);
    }

    [Fact]
    public void LinkCommandFailsClosedWhenPrerequisitesAreMissing()
    {
        var session = new StoryBuilder.Core.Services.StoryBuilderSession("Book workflow");
        var controller = new StoryBuilderAuthoringController(session);

        var result = controller.Execute(StoryBuilderAuthoringCommands.LinkLatestEventToLatestSection);

        Assert.False(result.Succeeded);
        Assert.Null(result.RecordId);
        Assert.Empty(session.Workspace.Events);
        Assert.Empty(session.Workspace.Manuscripts);
    }

    [Fact]
    public void UnsupportedCommandIsRejectedWithoutMutation()
    {
        var session = new StoryBuilder.Core.Services.StoryBuilderSession("Command test");
        var controller = new StoryBuilderAuthoringController(session);

        var result = controller.Execute("storybuilder.workspace.delete", "Everything");

        Assert.False(result.Succeeded);
        Assert.Null(result.RecordId);
        Assert.Contains("Unsupported", result.Message);
        Assert.Empty(session.Workspace.Timelines);
        Assert.Empty(session.Workspace.Characters);
        Assert.Empty(session.Workspace.Scenes);
        Assert.Empty(session.Workspace.Manuscripts);
        Assert.Empty(session.Workspace.Events);
    }

    [Fact]
    public void PublicationCommandsCreateOutletAndIssueHashedImmutableEdition()
    {
        var session = new StoryBuilder.Core.Services.StoryBuilderSession("Publication authoring");
        var controller = new StoryBuilderAuthoringController(session);

        var outletResult = controller.Execute(StoryBuilderAuthoringCommands.CreatePublicationOutlet, "Station Bulletin");
        Assert.True(outletResult.Succeeded);
        var outlet = Assert.Single(session.Workspace.PublicationOutlets);
        Assert.Equal(outlet.Id, outletResult.RecordId);
        Assert.Equal("Station Bulletin", outlet.Name);

        var draft = new StoryBuilderPublicationEditionDraft(
            outlet.Id,
            1,
            "Preliminary signal bulletin",
            "Station instruments report an anomalous signal.",
            "Station shift 41, 00:14",
            "Station residents",
            "Publicly issued within the station");
        var editionResult = controller.IssuePublicationEdition(draft);

        Assert.True(editionResult.Succeeded);
        var edition = Assert.Single(session.Workspace.InWorldPublicationEditions);
        Assert.Equal(edition.Id, editionResult.RecordId);
        Assert.Equal(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
            System.Text.Encoding.UTF8.GetBytes(edition.Content))), edition.ContentSha256);
        Assert.Empty(session.Workspace.ObserverKnowledge);
        Assert.Empty(StoryWorkspaceValidator.Validate(session.Workspace));
    }

    [Fact]
    public void PublicationEditionCommandRejectsInvalidCorrectionWithoutMutatingWorkspace()
    {
        var session = new StoryBuilder.Core.Services.StoryBuilderSession("Publication correction");
        var controller = new StoryBuilderAuthoringController(session);
        var outlet = controller.CreatePublicationOutlet("Station Bulletin");
        var original = controller.IssuePublicationEdition(new StoryBuilderPublicationEditionDraft(
            outlet.RecordId!.Value, 1, "Original", "Original content", "Shift 1",
            "Residents", "Public"));
        Assert.True(original.Succeeded);

        var exception = Assert.Throws<InvalidOperationException>(() => controller.IssuePublicationEdition(
            new StoryBuilderPublicationEditionDraft(
                outlet.RecordId!.Value, 1, "Duplicate number", "Correction content", "Shift 2",
                "Residents", "Public")));

        Assert.Contains("already has edition number", exception.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Single(session.Workspace.InWorldPublicationEditions);
        Assert.Equal("Original", Assert.Single(session.Workspace.InWorldPublicationEditions).Title);
    }

    [Fact]
    public void BlankNameUsesPredictableDefault()
    {
        var session = new StoryBuilder.Core.Services.StoryBuilderSession("Command test");
        var controller = new StoryBuilderAuthoringController(session);

        var result = controller.Execute(StoryBuilderAuthoringCommands.CreateTimeline, "   ");

        Assert.True(result.Succeeded);
        Assert.Equal("Timeline 1", Assert.Single(session.Workspace.Timelines).Name);
    }

    [Fact]
    public void PassageEditorSelectsDraftsAndSavesThroughSessionProjection()
    {
        var session = new StoryBuilderSession("Passage editor");
        var manuscript = session.CreateManuscript("The Atlas");
        var first = session.AddManuscriptSection(manuscript.Id, ManuscriptSectionKind.Passage, "Opening");
        session.UpdateManuscriptSection(manuscript.Id, first.Sections.Single().Id, "Opening", "The old text.");
        var second = session.AddManuscriptSection(manuscript.Id, ManuscriptSectionKind.Passage, "The Crossing");
        var controller = new StoryBuilderAuthoringController(session);

        var selectManuscript = controller.Execute(StoryBuilderAuthoringCommands.SelectManuscript, manuscript.Id.ToString("D"));
        var selectPassage = controller.Execute(StoryBuilderAuthoringCommands.SelectPassage, second.Sections.Last().Id.ToString("D"));
        var titleDraft = controller.Execute(StoryBuilderAuthoringCommands.SetPassageTitleDraft, "Across the River");
        var bodyDraft = controller.Execute(StoryBuilderAuthoringCommands.SetPassageBodyDraft, "Rain filled the crossing.");

        Assert.True(selectManuscript.Succeeded);
        Assert.True(selectPassage.Succeeded);
        Assert.True(titleDraft.Succeeded);
        Assert.True(bodyDraft.Succeeded);
        Assert.Equal("The Crossing", session.Workspace.Manuscripts.Single().Sections.Last().Title);
        Assert.Equal(string.Empty, session.Workspace.Manuscripts.Single().Sections.Last().Body);

        var save = controller.Execute(StoryBuilderAuthoringCommands.SavePassage);

        Assert.True(save.Succeeded);
        var saved = session.Workspace.Manuscripts.Single().Sections.Last();
        Assert.Equal("Across the River", saved.Title);
        Assert.Equal("Rain filled the crossing.", saved.Body);
        Assert.Equal(saved.Id, controller.SelectedPassageId);
        Assert.Equal(saved.Title, controller.DraftPassageTitle);
        Assert.Equal(saved.Body, controller.DraftPassageBody);
    }

    [Fact]
    public void SceneNarrationPreviewRequiresExplicitAcceptanceAndPersistsProvenance()
    {
        var session = new StoryBuilderSession("Scene composition");
        var timeline = session.CreateTimeline("North Gate Timeline");
        var storyEvent = session.CreateTimelineEvent(timeline.Id, "The gate opens");
        var scene = session.CreateScene("The North Gate", "North Gate");
        session.UpdateScene(scene.AddBeat(new SceneBeat
        {
            Kind = SceneBeatKind.Action,
            ActorLabel = "Mara",
            Action = "raises the lantern",
            EventIds = [storyEvent.Id]
        }));
        var manuscript = session.CreateManuscript("The Atlas");
        var section = session.AddManuscriptSection(manuscript.Id, ManuscriptSectionKind.Passage, "Arrival");
        var controller = new StoryBuilderAuthoringController(session);

        Assert.True(controller.Execute(StoryBuilderAuthoringCommands.SelectManuscript, manuscript.Id.ToString("D")).Succeeded);
        Assert.True(controller.Execute(StoryBuilderAuthoringCommands.SelectPassage, section.Sections.Single().Id.ToString("D")).Succeeded);
        Assert.True(controller.Execute(StoryBuilderAuthoringCommands.SelectScene, scene.Id.ToString("D")).Succeeded);
        var preview = controller.Execute(StoryBuilderAuthoringCommands.ComposeSceneNarration);

        Assert.True(preview.Succeeded);
        Assert.Contains("Mara raises the lantern.", controller.NarrationPreview);
        var unchanged = session.Workspace.Manuscripts.Single().Sections.Single();
        Assert.Empty(unchanged.Body);
        Assert.Empty(unchanged.SceneIds);
        Assert.Empty(unchanged.NarrationAcceptances);

        Assert.True(controller.Execute(StoryBuilderAuthoringCommands.SetNarrationAuthorDraft, "Author").Succeeded);
        var accepted = controller.Execute(StoryBuilderAuthoringCommands.AcceptSceneNarration);

        Assert.True(accepted.Succeeded);
        var saved = session.Workspace.Manuscripts.Single().Sections.Single();
        Assert.Equal("Mara raises the lantern.", saved.Body);
        Assert.Contains(scene.Id, saved.SceneIds);
        Assert.Contains(storyEvent.Id, saved.EventIds);
        var provenance = Assert.Single(saved.NarrationAcceptances);
        Assert.Equal(scene.Id, provenance.SceneId);
        Assert.Equal("Author", provenance.Author);
        Assert.Equal("storybuilder.scene-composer", provenance.ProviderId);
        Assert.Single(provenance.Segments);
        Assert.Equal(session.Workspace.Scenes.Single().Beats.Single().Id, Assert.Single(provenance.Segments.Single().SourceBeatIds));
    }

    [Fact]
    public void AcceptedSceneNarrationProvenanceSurvivesBinarySaveAndReopen()
    {
        var session = new StoryBuilderSession("Scene provenance persistence");
        var scene = session.CreateScene("The North Gate");
        var captured = scene.AddBeat(new SceneBeat
        {
            Kind = SceneBeatKind.Dialogue,
            ActorLabel = "Mara",
            Dialogue = "The gate is open"
        });
        session.UpdateScene(captured);
        var manuscript = session.CreateManuscript("The Atlas");
        var section = session.AddManuscriptSection(manuscript.Id, ManuscriptSectionKind.Passage, "Arrival");
        var controller = new StoryBuilderAuthoringController(session);
        controller.Execute(StoryBuilderAuthoringCommands.SelectManuscript, manuscript.Id.ToString("D"));
        controller.Execute(StoryBuilderAuthoringCommands.SelectPassage, section.Sections.Single().Id.ToString("D"));
        controller.Execute(StoryBuilderAuthoringCommands.SelectScene, scene.Id.ToString("D"));
        Assert.True(controller.Execute(StoryBuilderAuthoringCommands.ComposeSceneNarration).Succeeded);
        controller.Execute(StoryBuilderAuthoringCommands.SetNarrationAuthorDraft, "Author");
        Assert.True(controller.Execute(StoryBuilderAuthoringCommands.AcceptSceneNarration).Succeeded);

        using var output = new MemoryBinaryStream();
        StoryWorkspaceBinaryDocument.FromSession(session).Pack(output);
        using var input = new MemoryBinaryStream(output.ToArray());
        var restoredDocument = new StoryWorkspaceBinaryDocument();
        restoredDocument.Unpack(input);
        var reopened = new StoryBuilderSession("temporary");
        restoredDocument.RestoreInto(reopened);

        var restoredScene = Assert.Single(reopened.Workspace.Scenes);
        var restoredSection = Assert.Single(Assert.Single(reopened.Workspace.Manuscripts).Sections);
        var acceptance = Assert.Single(restoredSection.NarrationAcceptances);
        Assert.Contains(restoredScene.Id, restoredSection.SceneIds);
        Assert.Equal(restoredScene.Id, acceptance.SceneId);
        Assert.Equal(captured.Beats.Single().Id, Assert.Single(acceptance.Segments.Single().SourceBeatIds));
        Assert.Equal(acceptance.AcceptedText, restoredSection.Body);
    }

    [Fact]
    public void SceneNarrationAcceptanceRejectsStaleBeatSnapshot()
    {
        var session = new StoryBuilderSession("Stale scene composition");
        var scene = session.CreateScene("The North Gate");
        var withBeat = scene.AddBeat(new SceneBeat { ActorLabel = "Mara", Action = "waits" });
        session.UpdateScene(withBeat);
        var manuscript = session.CreateManuscript("The Atlas");
        var section = session.AddManuscriptSection(manuscript.Id, ManuscriptSectionKind.Passage, "Arrival");
        var controller = new StoryBuilderAuthoringController(session);
        controller.Execute(StoryBuilderAuthoringCommands.SelectManuscript, manuscript.Id.ToString("D"));
        controller.Execute(StoryBuilderAuthoringCommands.SelectPassage, section.Sections.Single().Id.ToString("D"));
        controller.Execute(StoryBuilderAuthoringCommands.SelectScene, scene.Id.ToString("D"));
        Assert.True(controller.Execute(StoryBuilderAuthoringCommands.ComposeSceneNarration).Succeeded);
        controller.Execute(StoryBuilderAuthoringCommands.SetNarrationAuthorDraft, "Author");

        session.UpdateScene(withBeat with
        {
            Beats = withBeat.Beats.Select(beat => beat with { Action = "runs" }).ToList()
        });
        var accepted = controller.Execute(StoryBuilderAuthoringCommands.AcceptSceneNarration);

        Assert.False(accepted.Succeeded);
        Assert.Contains("stale", accepted.Message, StringComparison.OrdinalIgnoreCase);
        var unchanged = session.Workspace.Manuscripts.Single().Sections.Single();
        Assert.Empty(unchanged.Body);
        Assert.Empty(unchanged.NarrationAcceptances);
    }

    [Fact]
    public void SceneNarrationPreviewIsInvalidatedWhenPassageDraftChanges()
    {
        var session = new StoryBuilderSession("Passage draft invalidation");
        var scene = session.CreateScene("The North Gate");
        session.UpdateScene(scene.AddBeat(new SceneBeat { ActorLabel = "Mara", Action = "waits" }));
        var manuscript = session.CreateManuscript("The Atlas");
        var section = session.AddManuscriptSection(manuscript.Id, ManuscriptSectionKind.Passage, "Arrival");
        var controller = new StoryBuilderAuthoringController(session);
        controller.Execute(StoryBuilderAuthoringCommands.SelectManuscript, manuscript.Id.ToString("D"));
        controller.Execute(StoryBuilderAuthoringCommands.SelectPassage, section.Sections.Single().Id.ToString("D"));
        controller.Execute(StoryBuilderAuthoringCommands.SelectScene, scene.Id.ToString("D"));
        Assert.True(controller.Execute(StoryBuilderAuthoringCommands.ComposeSceneNarration).Succeeded);

        controller.Execute(StoryBuilderAuthoringCommands.SetPassageBodyDraft, "Author's separate draft");
        controller.Execute(StoryBuilderAuthoringCommands.SetNarrationAuthorDraft, "Author");
        var accepted = controller.Execute(StoryBuilderAuthoringCommands.AcceptSceneNarration);

        Assert.False(accepted.Succeeded);
        Assert.Contains("changed after composition", accepted.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Empty(session.Workspace.Manuscripts.Single().Sections.Single().NarrationAcceptances);
        Assert.Empty(session.Workspace.Manuscripts.Single().Sections.Single().Body);
        Assert.Equal("Author's separate draft", controller.DraftPassageBody);
    }

    [Fact]
    public void PassageEditorRejectsPassageFromAnotherManuscript()
    {
        var session = new StoryBuilderSession("Passage editor");
        var firstManuscript = session.CreateManuscript("First");
        var secondManuscript = session.CreateManuscript("Second");
        var foreignPassage = session.AddManuscriptSection(secondManuscript.Id, ManuscriptSectionKind.Passage, "Foreign");
        var controller = new StoryBuilderAuthoringController(session);

        var result = controller.Execute(StoryBuilderAuthoringCommands.SelectPassage,
            foreignPassage.Sections.Single().Id.ToString("D"));

        Assert.False(result.Succeeded);
        Assert.Contains("does not belong", result.Message);
        Assert.Empty(session.Workspace.Manuscripts.Single(item => item.Id == firstManuscript.Id).Sections);
    }


    [Fact]
    public void CreatingPassageTargetsTheSelectedManuscript()
    {
        var session = new StoryBuilderSession("Selected manuscript");
        var first = session.CreateManuscript("First book");
        var second = session.CreateManuscript("Second book");
        var controller = new StoryBuilderAuthoringController(session);

        var selected = controller.Execute(StoryBuilderAuthoringCommands.SelectManuscript, second.Id.ToString("D"));
        var created = controller.Execute(StoryBuilderAuthoringCommands.CreateManuscriptSection, "Second book passage");

        Assert.True(selected.Succeeded);
        Assert.True(created.Succeeded);
        Assert.Empty(session.Workspace.Manuscripts.Single(item => item.Id == first.Id).Sections);
        var passage = Assert.Single(session.Workspace.Manuscripts.Single(item => item.Id == second.Id).Sections);
        Assert.Equal(created.RecordId, passage.Id);
        Assert.Equal(passage.Id, controller.SelectedPassageId);
    }

}
