using StoryBuilder.Core.Models;
using StoryBuilder.Persistence;
using TheSingularityWorkshop.FSM_Serialization;
using Xunit;

namespace StoryBuilder.Core.Tests;

/// <summary>
/// Exports the exact format-11 writer output while the format-11 serializer is still unchanged.
/// CI uploads this artifact so it can be checked in as an immutable historical compatibility fixture
/// before the serializer advances to format 12.
/// </summary>
public sealed class StoryWorkspaceFormat11FixtureExportTests
{
    [Fact]
    public void ExportFormatElevenFixtureForHistoricalBaseline()
    {
        var fixtureDirectory = Path.Combine(AppContext.BaseDirectory, "Fixtures");
        Directory.CreateDirectory(fixtureDirectory);
        var fixturePath = Path.Combine(fixtureDirectory, "story-workspace-format-11.sbw");

        var workspace = new StoryWorkspace
        {
            Name = "Independent format-11 compatibility baseline"
        };
        using var output = new MemoryBinaryStream();
        new StoryWorkspaceBinaryDocument(workspace).Pack(output);

        var payload = output.ToArray();
        Assert.Equal(11, payload[4]);
        File.WriteAllBytes(fixturePath, payload);
    }
}
