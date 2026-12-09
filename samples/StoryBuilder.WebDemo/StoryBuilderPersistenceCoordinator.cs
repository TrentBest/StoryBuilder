using Microsoft.JSInterop;
using StoryBuilder.Core.Models;
using StoryBuilder.Core.Services;
using StoryBuilder.Persistence;
using StoryBuilder.StoryForge;

namespace StoryBuilder.WebDemo;

/// <summary>
/// Host-persistent authoring coordinator. Workspace and Story Forge archive snapshots are
/// saved together through the aggregate repository path; legacy browser and SBW1 copies
/// are upgraded only after the aggregate host save succeeds.
/// </summary>
public sealed class StoryBuilderPersistenceCoordinator : IDisposable
{
    private const ulong WorkspaceId = 1;
    private readonly StoryBuilderSession _session;
    private readonly StoryForgeArchiveState _storyForge;
    private readonly LocalStoryWorkspaceRepository _repository;
    private readonly IJSRuntime _javascript;
    private readonly SemaphoreSlim _saveGate = new(1, 1);
    private Task? _loadTask;
    private bool _disposed;
    private bool _removeLegacySnapshotAfterSave;
    private bool _upgradeLegacyWorkspaceAfterLoad;
    private bool _suppressChangeSave;
    private StoryBuilderSourceIdentityMap? _sourceIdentityMap;

    public StoryBuilderPersistenceCoordinator(
        StoryBuilderSession session,
        StoryForgeArchiveState storyForge,
        LocalStoryWorkspaceRepository repository,
        IJSRuntime javascript)
    {
        _session = session ?? throw new ArgumentNullException(nameof(session));
        _storyForge = storyForge ?? throw new ArgumentNullException(nameof(storyForge));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _javascript = javascript ?? throw new ArgumentNullException(nameof(javascript));
        _session.Changed += OnSessionChanged;
        _storyForge.Changed += OnStoryForgeChanged;
    }

    public bool IsLoaded { get; private set; }
    public string? LoadError { get; private set; }
    public string? SaveError { get; private set; }
    public DateTimeOffset? LastSavedAtUtc { get; private set; }
    public event Action? StateChanged;

    public Task EnsureLoadedAsync() => _loadTask ??= LoadCoreAsync();

    public async Task SaveAsync()
    {
        if (_disposed || !IsLoaded || LoadError is not null)
            return;

        await _saveGate.WaitAsync();
        try
        {
            await _repository.SaveAuthoringAsync(
                WorkspaceId,
                _session,
                _storyForge.Current,
                _sourceIdentityMap);
            LastSavedAtUtc = DateTimeOffset.UtcNow;
            SaveError = null;
            _upgradeLegacyWorkspaceAfterLoad = false;

            if (_removeLegacySnapshotAfterSave)
            {
                try
                {
                    await _javascript.InvokeVoidAsync("storyBuilderStorage.clear");
                    _removeLegacySnapshotAfterSave = false;
                }
                catch (Exception ex) when (IsExpectedPersistenceFailure(ex))
                {
                    // The aggregate host copy is already durable. Report cleanup separately
                    // and retain the retry flag rather than implying that the host save failed.
                    SaveError = $"Workspace and Story Forge archive saved to host storage, but the legacy browser snapshot could not be cleared: {ex.Message}";
                }
            }
        }
        catch (Exception ex) when (IsExpectedPersistenceFailure(ex))
        {
            SaveError = $"Could not save this authoring snapshot to host storage: {ex.Message}";
        }
        finally
        {
            _saveGate.Release();
            NotifyStateChanged();
        }
    }

    /// <summary>Explicitly replaces the current workspace and temporal archive with fresh empty state.</summary>
    public async Task ClearAndStartFreshAsync()
    {
        if (_disposed)
            return;

        _suppressChangeSave = true;
        try
        {
            _session.RestoreFrom(new StoryWorkspace { Name = "StoryBuilder Web Demo" }, Array.Empty<VocabularyConcept>());
            _storyForge.Restore(new StoryForgeArchive());
            _sourceIdentityMap = null;
            LoadError = null;
            SaveError = null;
            LastSavedAtUtc = null;
            IsLoaded = true;
            _removeLegacySnapshotAfterSave = true;
            _upgradeLegacyWorkspaceAfterLoad = false;
        }
        finally
        {
            _suppressChangeSave = false;
        }

        NotifyStateChanged();
        await SaveAsync();
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        _session.Changed -= OnSessionChanged;
        _storyForge.Changed -= OnStoryForgeChanged;
        // A save may already be running from a change notification. Do not dispose
        // the semaphore while that asynchronous operation may still need to release it.
    }

    private async Task LoadCoreAsync()
    {
        try
        {
            var saved = await _repository.LoadAuthoringAsync(WorkspaceId);
            if (saved is not null)
            {
                _session.RestoreFrom(saved.Session.Workspace, saved.Session.Vocabulary.ExportConcepts());
                _storyForge.Restore(saved.StoryForge);
                _sourceIdentityMap = saved.SourceIdentityMap;
                _upgradeLegacyWorkspaceAfterLoad = saved.IsLegacyWorkspaceOnly;
            }
            else
            {
                // Backward-compatible import for workspaces saved by older browser-only builds.
                var encoded = await _javascript.InvokeAsync<string?>("storyBuilderStorage.get");
                if (!string.IsNullOrWhiteSpace(encoded))
                {
                    var bytes = Convert.FromBase64String(encoded);
                    var document = new StoryWorkspaceBinaryDocument();
                    document.Unpack(new TheSingularityWorkshop.FSM_Serialization.MemoryBinaryStream(bytes));
                    document.RestoreInto(_session);
                    _storyForge.Restore(new StoryForgeArchive());
                    _sourceIdentityMap = null;
                    _removeLegacySnapshotAfterSave = true;
                }
            }
        }
        catch (Exception ex) when (IsExpectedPersistenceFailure(ex))
        {
            // Do not overwrite an unreadable aggregate, legacy host copy, or browser snapshot automatically.
            LoadError = $"The saved authoring snapshot could not be loaded and has been left untouched: {ex.Message}";
        }
        finally
        {
            IsLoaded = true;
            NotifyStateChanged();
        }

        if ((_removeLegacySnapshotAfterSave || _upgradeLegacyWorkspaceAfterLoad) && LoadError is null)
            await SaveAsync();
    }

    private void OnSessionChanged()
    {
        if (IsLoaded && LoadError is null && !_disposed && !_suppressChangeSave)
            _ = SaveAsync();
    }

    private void OnStoryForgeChanged()
    {
        if (IsLoaded && LoadError is null && !_disposed && !_suppressChangeSave)
            _ = SaveAsync();
    }

    private void NotifyStateChanged() => StateChanged?.Invoke();

    private static bool IsExpectedPersistenceFailure(Exception exception) =>
        exception is JSException
            or IOException
            or InvalidDataException
            or ArgumentException
            or FormatException
            or InvalidOperationException
            or UnauthorizedAccessException;
}
