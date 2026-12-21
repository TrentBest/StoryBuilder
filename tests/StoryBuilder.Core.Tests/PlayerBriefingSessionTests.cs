using StoryBuilder.Core.Models;
using Xunit;

namespace StoryBuilder.Core.Tests;

public sealed class PlayerBriefingSessionTests
{
    [Fact]
    public void ExplorationIsBlockedUntilOpeningIsCompletedOrSkipped()
    {
        var session = CreateSession();

        Assert.False(session.CanBeginExploration);
        Assert.True(session.CanReopenBriefing);

        session.BeginPresentation();
        Assert.True(session.IsPresenting);
        Assert.False(session.CanBeginExploration);

        session.CompletePresentation();

        Assert.True(session.HasBeenDismissed);
        Assert.False(session.IsPresenting);
        Assert.True(session.CanBeginExploration);
        Assert.True(session.CanReopenBriefing);
    }

    [Fact]
    public void SkipReleasesExplorationWithoutRemovingAccessibleSynopsis()
    {
        var session = CreateSession();
        session.BeginPresentation();
        session.SkipPresentation();

        Assert.True(session.CanBeginExploration);
        Assert.True(session.CanReopenBriefing);
    }

    [Fact]
    public void ReplayTemporarilyRoutesInputBackToBriefing()
    {
        var session = CreateSession();
        session.BeginPresentation();
        session.CompletePresentation();

        session.BeginPresentation();

        Assert.True(session.HasBeenDismissed);
        Assert.True(session.IsPresenting);
        Assert.False(session.CanBeginExploration);

        session.SkipPresentation();
        Assert.True(session.CanBeginExploration);
    }

    [Fact]
    public void CannotDismissABriefingThatIsNotPresenting()
    {
        var session = CreateSession();

        Assert.Throws<InvalidOperationException>(session.CompletePresentation);
        Assert.Throws<InvalidOperationException>(session.SkipPresentation);
    }

    [Fact]
    public void VisitPinsTheExactAuthoredSceneRevision()
    {
        var manifest = CreateManifest();
        var session = new PlayerBriefingSession(manifest);

        Assert.Equal(manifest.SceneId, session.SceneId);
        Assert.Equal(manifest.SceneRevisionId, session.SceneRevisionId);
        Assert.Equal(manifest.Title, session.SceneTitle);
    }

    [Fact]
    public void RejectsUnsupportedManifestSchema()
    {
        var manifest = CreateManifest() with { Schema = "storybuilder.authored-scene-beat.v2" };

        Assert.Throws<ArgumentException>(() => new PlayerBriefingSession(manifest));
    }

    private static PlayerBriefingSession CreateSession() => new(CreateManifest());

    private static AuthoredSceneBeatManifest CreateManifest() => new()
    {
        WorkspaceId = Guid.NewGuid(),
        SceneId = Guid.NewGuid(),
        SceneRevisionId = Guid.NewGuid(),
        SceneRevisionNumber = 1,
        Title = "The Observatory Threshold"
    };
}
