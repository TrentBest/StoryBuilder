using StoryBuilder.Core.Services;
using StoryBuilder.Persistence;
using StoryBuilder.StoryForge;
using TheSingularityWorkshop.FSM_Serialization;
using Xunit;

namespace StoryBuilder.Core.Tests;

public sealed class LocalStoryWorkspaceRepositoryTests
{
    [Fact]
    public async Task Save_and_load_round_trips_workspace_through_fsm_serialization()
    {
        var root = Path.Combine(Path.GetTempPath(), "StoryBuilder", Guid.NewGuid().ToString("N"));
        var repository = new LocalStoryWorkspaceRepository(root);
        var source = new StoryBuilderSession("city: Tacoma");

        try
        {
            await repository.SaveAsync(0x5441434F4D41UL, source);

            var restored = await repository.LoadAsync(0x5441434F4D41UL);

            Assert.NotNull(restored);
            Assert.Equal(source.Workspace.Id, restored!.Workspace.Id);
            Assert.Equal("city: Tacoma", restored.Workspace.Name);
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task Save_and_load_round_trips_verified_source_identity_map()
    {
        var root = Path.Combine(Path.GetTempPath(), "StoryBuilder", Guid.NewGuid().ToString("N"));
        var repository = new LocalStoryWorkspaceRepository(root);
        var source = new StoryBuilderSession("Lenny");
        var manuscript = source.CreateManuscript("Lenny");
        manuscript = source.AddManuscriptSection(
            manuscript.Id,
            StoryBuilder.Core.Models.ManuscriptSectionKind.Scene,
            "Page 01");
        var sectionId = manuscript.Sections[^1].Id;
        var import = new CompositionManifestImportResult(
            source,
            "experiences/Lenny/SourceManuscript.md",
            "685d275782b76a4c5bdd30d6ae69baeaea919993",
            new Dictionary<string, Guid>(StringComparer.Ordinal) { ["lenny-page-01"] = sectionId });

        try
        {
            await repository.SaveAsync(0x4C454E4E59UL, import);

            var restored = await repository.LoadWithIdentityMapAsync(0x4C454E4E59UL);

            Assert.NotNull(restored);
            Assert.Equal(source.Workspace.Id, restored!.Session.Workspace.Id);
            Assert.Equal(import.SourcePath, restored.SourcePath);
            Assert.Equal(import.SourceBlobSha, restored.SourceBlobSha);
            Assert.Equal(sectionId, restored.SourceSectionIds["lenny-page-01"]);
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task Map_aware_load_fails_closed_when_workspace_changes_after_map_was_saved()
    {
        var root = Path.Combine(Path.GetTempPath(), "StoryBuilder", Guid.NewGuid().ToString("N"));
        var repository = new LocalStoryWorkspaceRepository(root);
        var source = new StoryBuilderSession("Lenny");
        var manuscript = source.CreateManuscript("Lenny");
        manuscript = source.AddManuscriptSection(
            manuscript.Id,
            StoryBuilder.Core.Models.ManuscriptSectionKind.Scene,
            "Page 01");
        var import = new CompositionManifestImportResult(
            source,
            "experiences/Lenny/SourceManuscript.md",
            "685d275782b76a4c5bdd30d6ae69baeaea919993",
            new Dictionary<string, Guid>(StringComparer.Ordinal) { ["lenny-page-01"] = manuscript.Sections[^1].Id });

        try
        {
            await repository.SaveAsync(0x4C454E4E59UL, import);
            await repository.SaveAsync(0x4C454E4E59UL, new StoryBuilderSession("Changed workspace"));

            await Assert.ThrowsAsync<InvalidDataException>(
                () => repository.LoadWithIdentityMapAsync(0x4C454E4E59UL));
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task Load_explains_how_to_recover_from_retired_development_workspace_files()
    {
        var root = Path.Combine(Path.GetTempPath(), "StoryBuilder", Guid.NewGuid().ToString("N"));
        const ulong bundleId = 0x5441434F4D41UL;
        var repository = new LocalStoryWorkspaceRepository(root);
        var session = new StoryBuilderSession("Old local workspace");
        using var output = new MemoryBinaryStream();
        StoryWorkspaceBinaryDocument.FromSession(session).Pack(output);
        var payload = output.ToArray();
        System.Text.Encoding.ASCII.GetBytes("SBWS").CopyTo(payload, 0);
        Directory.CreateDirectory(root);
        await File.WriteAllBytesAsync(Path.Combine(root, $"bundle-{bundleId:X16}.sbws"), payload);

        try
        {
            var exception = await Assert.ThrowsAsync<InvalidDataException>(
                () => repository.LoadAsync(bundleId));

            Assert.Contains("retired SBWS development signature", exception.Message, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("Start a fresh workspace", exception.Message, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task Aggregate_repository_round_trips_workspace_temporal_archive_and_source_identity()
    {
        var root = Path.Combine(Path.GetTempPath(), "StoryBuilder", Guid.NewGuid().ToString("N"));
        var repository = new LocalStoryWorkspaceRepository(root);
        var session = new StoryBuilderSession("Lenny aggregate");
        var manuscript = session.CreateManuscript("Lenny");
        manuscript = session.AddManuscriptSection(
            manuscript.Id,
            StoryBuilder.Core.Models.ManuscriptSectionKind.Scene,
            "Page 01");
        var sectionId = manuscript.Sections[^1].Id;
        var import = new CompositionManifestImportResult(
            session,
            "experiences/Lenny/SourceManuscript.md",
            "685d275782b76a4c5bdd30d6ae69baeaea919993",
            new Dictionary<string, Guid>(StringComparer.Ordinal) { ["lenny-page-01"] = sectionId });
        var timeline = new StoryTimeline("world", "World", "year", 1m);
        var archive = new StoryForgeArchive(
            timelines: [timeline],
            events: [new StoryEvent("event-1", "First signal", timeline.At(42m), ["lenny"])]);
        const ulong bundleId = 0x4C454E4E59UL;

        try
        {
            await repository.SaveAuthoringAsync(bundleId, import, archive);

            var aggregatePath = Path.Combine(root, $"bundle-{bundleId:X16}.sbwa");
            Assert.True(File.Exists(aggregatePath));
            Assert.False(File.Exists(Path.Combine(root, $"bundle-{bundleId:X16}.sbws")));
            Assert.False(File.Exists(Path.Combine(root, $"bundle-{bundleId:X16}.sbmap")));

            var restored = await repository.LoadAuthoringAsync(bundleId);

            Assert.NotNull(restored);
            Assert.False(restored!.IsLegacyWorkspaceOnly);
            Assert.Equal("Lenny aggregate", restored.Session.Workspace.Name);
            Assert.Equal(sectionId, restored.SourceIdentityMap!.SourceSectionIds["lenny-page-01"]);
            Assert.Equal(import.SourceBlobSha, restored.SourceIdentityMap.SourceBlobSha);
            var query = restored.StoryForge.CreateQueryEngine().QueryAt(new TemporalQuery(timeline.At(42m), "lenny"));
            Assert.Equal("First signal", Assert.Single(query.Events).Title);
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task Aggregate_repository_upgrades_legacy_workspace_and_verified_identity_sidecar()
    {
        var root = Path.Combine(Path.GetTempPath(), "StoryBuilder", Guid.NewGuid().ToString("N"));
        var repository = new LocalStoryWorkspaceRepository(root);
        var session = new StoryBuilderSession("Legacy import");
        var manuscript = session.CreateManuscript("Legacy import");
        manuscript = session.AddManuscriptSection(
            manuscript.Id,
            StoryBuilder.Core.Models.ManuscriptSectionKind.Scene,
            "Page 01");
        var import = new CompositionManifestImportResult(
            session,
            "source/legacy.md",
            "685d275782b76a4c5bdd30d6ae69baeaea919993",
            new Dictionary<string, Guid>(StringComparer.Ordinal) { ["page-01"] = manuscript.Sections[^1].Id });
        const ulong bundleId = 0x4C4547414359UL;

        try
        {
            await repository.SaveAsync(bundleId, import);
            var legacy = await repository.LoadAuthoringAsync(bundleId);

            Assert.NotNull(legacy);
            Assert.True(legacy!.IsLegacyWorkspaceOnly);
            Assert.Equal(import.SourceBlobSha, legacy.SourceIdentityMap!.SourceBlobSha);

            await repository.SaveAuthoringAsync(
                bundleId,
                legacy.Session,
                legacy.StoryForge,
                legacy.SourceIdentityMap);
            var upgraded = await repository.LoadAuthoringAsync(bundleId);

            Assert.NotNull(upgraded);
            Assert.False(upgraded!.IsLegacyWorkspaceOnly);
            Assert.Equal(import.SourcePath, upgraded.SourceIdentityMap!.SourcePath);
            Assert.Equal(import.SourceSectionIds["page-01"], upgraded.SourceIdentityMap.SourceSectionIds["page-01"]);
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task Aggregate_repository_fails_closed_on_corrupt_preferred_snapshot_instead_of_falling_back()
    {
        var root = Path.Combine(Path.GetTempPath(), "StoryBuilder", Guid.NewGuid().ToString("N"));
        var repository = new LocalStoryWorkspaceRepository(root);
        const ulong bundleId = 0x4641494CUL;

        try
        {
            await repository.SaveAsync(bundleId, new StoryBuilderSession("Preserved legacy workspace"));
            Directory.CreateDirectory(root);
            await File.WriteAllBytesAsync(
                Path.Combine(root, $"bundle-{bundleId:X16}.sbwa"),
                System.Text.Encoding.ASCII.GetBytes("NOPE"));

            await Assert.ThrowsAsync<InvalidDataException>(() => repository.LoadAuthoringAsync(bundleId));
            var legacy = await repository.LoadAsync(bundleId);
            Assert.Equal("Preserved legacy workspace", legacy!.Workspace.Name);
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task Load_returns_null_when_no_local_working_copy_exists()
    {
        var root = Path.Combine(Path.GetTempPath(), "StoryBuilder", Guid.NewGuid().ToString("N"));
        var repository = new LocalStoryWorkspaceRepository(root);

        try
        {
            Assert.Null(await repository.LoadAsync(0x5441434F4D41UL));
            Assert.Null(await repository.LoadWithIdentityMapAsync(0x5441434F4D41UL));
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, recursive: true);
        }
    }
}
