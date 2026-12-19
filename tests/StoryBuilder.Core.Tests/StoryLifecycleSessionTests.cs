using StoryBuilder.Core.Models;
using StoryBuilder.FSM;
using Xunit;

namespace StoryBuilder.Core.Tests;

public sealed class StoryLifecycleSessionTests
{
    [Fact]
    public void ConcurrentSessionsAdvanceOnlyWhenTheirOwnSessionIsRequested()
    {
        using var first = new StoryLifecycleSession("First record");
        using var second = new StoryLifecycleSession("Second record");

        Assert.Equal(CanonStatus.Draft, first.CurrentStatus);
        Assert.Equal(CanonStatus.Draft, second.CurrentStatus);
        Assert.Equal(CanonStatus.Proposed, first.Request(CanonStatus.Proposed));
        Assert.Equal(CanonStatus.Draft, second.CurrentStatus);
        Assert.Equal(CanonStatus.Proposed, second.Request(CanonStatus.Proposed));
        Assert.Equal(CanonStatus.Proposed, first.CurrentStatus);
        Assert.Equal(CanonStatus.Proposed, second.CurrentStatus);
    }

    [Fact]
    public void DisposingOneSessionDoesNotInvalidateAnotherSession()
    {
        var first = new StoryLifecycleSession("Retired record");
        using var second = new StoryLifecycleSession("Surviving record");

        first.Dispose();
        first.Dispose();

        Assert.Throws<ObjectDisposedException>(() => first.Request(CanonStatus.Proposed));
        Assert.Equal(CanonStatus.Draft, second.CurrentStatus);
        Assert.Equal(CanonStatus.Proposed, second.Request(CanonStatus.Proposed));
    }

    [Fact]
    public void LifecycleSessionPreservesAllowedAndDisallowedTransitions()
    {
        using var session = new StoryLifecycleSession();

        Assert.Equal(CanonStatus.Draft, session.Request(CanonStatus.Accepted));
        Assert.Equal(CanonStatus.Proposed, session.Request(CanonStatus.Proposed));
        Assert.Equal(CanonStatus.Accepted, session.Request(CanonStatus.Accepted));
        Assert.Equal(CanonStatus.Deprecated, session.Request(CanonStatus.Deprecated));
        Assert.Equal(CanonStatus.Deprecated, session.Request(CanonStatus.Draft));
    }
}
