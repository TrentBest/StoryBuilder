using System.Text.Json;
using System.Text.Json.Serialization;
using StoryBuilder.Core.Models;
using Xunit;

namespace StoryBuilder.Core.Tests;

public sealed class AssemblyHallAuthoredSceneManifestTests
{
    [Fact]
    public void AssemblyHallProposalPreservesItsAuthoredIdentityOrderAndTruthBoundaries()
    {
        var path = Path.Combine(
            AppContext.BaseDirectory,
            "Fixtures",
            "assembly-hall.v1.json");
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));

        var manifest = JsonSerializer.Deserialize<AuthoredSceneBeatManifest>(
            File.ReadAllText(path),
            options) ?? throw new InvalidDataException("The Assembly Hall manifest could not be deserialized.");
        Assert.Equal(AuthoredSceneBeatManifest.CurrentSchema, manifest.Schema);
        Assert.Equal(Guid.Parse("10000000-0000-4000-8000-000000000001"), manifest.WorkspaceId);
        Assert.Equal(Guid.Parse("10000000-0000-4000-8000-000000000002"), manifest.SceneId);
        Assert.Equal(Guid.Parse("10000000-0000-4000-8000-000000000003"), manifest.SceneRevisionId);
        Assert.Equal(1, manifest.SceneRevisionNumber);
        Assert.Null(manifest.SupersedesRevisionId);
        Assert.Equal(SceneStatus.ReadyForReview, manifest.Status);
        Assert.Equal(SceneCaptureMode.BeatByBeat, manifest.CaptureMode);

        Assert.Collection(
            manifest.Beats,
            beat => AssertBeat(beat, 1, "threshold"),
            beat => AssertBeat(beat, 2, "Host Intake"),
            beat => AssertBeat(beat, 3, "Dependency Atrium"),
            beat => AssertBeat(beat, 4, "Validation Gate"),
            beat => AssertBeat(beat, 5, "Load Sequence"),
            beat => AssertBeat(beat, 6, "Arbitration Core"),
            beat => AssertBeat(beat, 7, "Assembly Handoff"),
            beat => AssertBeat(beat, 8, "Experience Registry Gallery"),
            beat => AssertBeat(beat, 9, "inspection catwalk"));

        Assert.Contains("return route", manifest.Beats[^1].PoseOrPosition ?? string.Empty, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(29000, manifest.Beats.Sum(beat => beat.IntendedDurationMilliseconds ?? 0));
    }

    private static void AssertBeat(AuthoredSceneBeatManifestBeat beat, int sequence, string expectedLabel)
    {
        Assert.Equal(sequence, beat.Sequence);
        var authoredDescription = $"{beat.Action} {beat.PoseOrPosition}";
        Assert.Contains(expectedLabel, authoredDescription, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(CanonStatus.Proposed, beat.Status);
        Assert.Empty(beat.EventIds);
        Assert.Empty(beat.MediaReferences);
        Assert.Equal(2, beat.TextAlternatives.Count);
        Assert.Contains(beat.TextAlternatives, item => item.Kind == SceneBeatTextKind.Caption);
        Assert.Contains(beat.TextAlternatives, item => item.Kind == SceneBeatTextKind.AccessibilityDescription);
        Assert.All(beat.TextAlternatives, item => Assert.Equal("en-US", item.LanguageTag));
        Assert.True(beat.IntendedDurationMilliseconds > 0);
    }
}
