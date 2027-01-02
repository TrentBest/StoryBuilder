using StoryBuilder.Persistence;
using TheSingularityWorkshop.FSM_Serialization;
using Xunit;

namespace StoryBuilder.Core.Tests;

public sealed class WorkspaceFormatCompatibilityTests
{
    [Fact]
    public void FormatTwelveFixtureRemainsReadableAfterFormatFourteen()
    {
        var fixtureDirectory = Path.Combine(AppContext.BaseDirectory, "Fixtures");
        var formatTwelveBase64Path = Path.Combine(fixtureDirectory, "story-workspace-format-12.sbw.b64");
        var payload = Convert.FromBase64String(File.ReadAllText(formatTwelveBase64Path).Trim());

        Assert.Equal(12, payload[4]);

        using var input = new MemoryBinaryStream(payload);
        var document = new StoryWorkspaceBinaryDocument();
        document.Unpack(input);

        Assert.Equal("Independent format-11 compatibility baseline", document.Workspace.Name);
        Assert.Empty(document.Workspace.ExperienceContainers);
        Assert.Empty(document.Workspace.SourceArtifacts);
        Assert.Empty(document.Workspace.SourceArtifactRevisions);
        Assert.Empty(document.Workspace.SourceLocators);
        Assert.Empty(document.Workspace.SourceRedactions);
        Assert.Empty(document.Workspace.SourceAssertions);
        Assert.Empty(document.Workspace.EvidenceReviewEntries);
        Assert.Empty(document.Workspace.InvestigativeClaims);
    }
}
