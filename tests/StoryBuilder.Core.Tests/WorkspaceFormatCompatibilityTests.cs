using StoryBuilder.Persistence;
using TheSingularityWorkshop.FSM_Serialization;
using Xunit;

namespace StoryBuilder.Core.Tests;

public sealed class WorkspaceFormatCompatibilityTests
{
    [Fact]
    public void FormatTwelveFixtureIsExactCurrentWriterOutputAndRestoresTheFormatElevenBaseline()
    {
        var fixtureDirectory = Path.Combine(AppContext.BaseDirectory, "Fixtures");
        var formatElevenPath = Path.Combine(fixtureDirectory, "story-workspace-format-11.sbw");
        var formatTwelveBase64Path = Path.Combine(fixtureDirectory, "story-workspace-format-12.sbw.b64");

        var formatElevenPayload = File.ReadAllBytes(formatElevenPath);
        Assert.Equal(11, formatElevenPayload[4]);

        using var legacyInput = new MemoryBinaryStream(formatElevenPayload);
        var legacyDocument = new StoryWorkspaceBinaryDocument();
        legacyDocument.Unpack(legacyInput);

        Assert.Equal("Independent format-11 compatibility baseline", legacyDocument.Workspace.Name);

        // Freeze the exact format-12 writer output before the next schema increment.
        // The v12-only ExperienceContainers collection is empty in this compatibility baseline.
        using var currentWriter = new MemoryBinaryStream();
        new StoryWorkspaceBinaryDocument(legacyDocument.Workspace, legacyDocument.Synonyms).Pack(currentWriter);
        var actualFormatTwelvePayload = currentWriter.ToArray();

        var expectedFormatTwelvePayload = Convert.FromBase64String(File.ReadAllText(formatTwelveBase64Path).Trim());
        Assert.Equal(12, expectedFormatTwelvePayload[4]);
        Assert.Equal(expectedFormatTwelvePayload, actualFormatTwelvePayload);

        using var formatTwelveInput = new MemoryBinaryStream(expectedFormatTwelvePayload);
        var formatTwelveDocument = new StoryWorkspaceBinaryDocument();
        formatTwelveDocument.Unpack(formatTwelveInput);

        Assert.Equal(legacyDocument.Workspace.Id, formatTwelveDocument.Workspace.Id);
        Assert.Equal(legacyDocument.Workspace.Name, formatTwelveDocument.Workspace.Name);
        Assert.Equal(legacyDocument.Workspace.Experience.Id, formatTwelveDocument.Workspace.Experience.Id);
        Assert.Equal(legacyDocument.Workspace.Experience.Name, formatTwelveDocument.Workspace.Experience.Name);
        Assert.Equal(legacyDocument.Workspace.Experience.Purpose, formatTwelveDocument.Workspace.Experience.Purpose);
        Assert.Equal(legacyDocument.Workspace.Experience.Audience, formatTwelveDocument.Workspace.Experience.Audience);
        Assert.Equal(legacyDocument.Workspace.Experience.Capabilities, formatTwelveDocument.Workspace.Experience.Capabilities);
        Assert.Equal(legacyDocument.Workspace.Experience.Constraints, formatTwelveDocument.Workspace.Experience.Constraints);
        Assert.Empty(formatTwelveDocument.Workspace.ExperienceContainers);
        Assert.Equal(legacyDocument.Synonyms, formatTwelveDocument.Synonyms);
    }
}
