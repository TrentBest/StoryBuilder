using StoryBuilder.Persistence;
using TheSingularityWorkshop.FSM_Serialization;
using Xunit;

namespace StoryBuilder.Core.Tests;

/// <summary>
/// Locks the authentic format-11 payload captured from the unmodified format-11 writer.
/// Keep this fixture immutable: it is the compatibility baseline for later format migrations.
/// </summary>
public sealed class StoryWorkspaceFormat11FixtureTests
{
    [Fact]
    public void UnmodifiedFormatElevenFixtureRestoresAndRePacksByteForByte()
    {
        var fixturePath = Path.Combine(
            AppContext.BaseDirectory,
            "Fixtures",
            "story-workspace-format-11.sbw");
        var payload = File.ReadAllBytes(fixturePath);

        Assert.True(payload.Length >= 8);
        Assert.Equal("SBW1", System.Text.Encoding.ASCII.GetString(payload, 0, 4));
        Assert.Equal(11, BitConverter.ToInt32(payload, 4));

        using var input = new MemoryBinaryStream(payload);
        var document = new StoryWorkspaceBinaryDocument();
        document.Unpack(input);

        Assert.Equal("Independent format-11 compatibility baseline", document.Workspace.Name);
        Assert.Empty(document.Workspace.ExperienceContainers);

        using var output = new MemoryBinaryStream();
        document.Pack(output);
        Assert.Equal(payload, output.ToArray());
    }
}
