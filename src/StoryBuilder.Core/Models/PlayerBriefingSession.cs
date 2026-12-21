namespace StoryBuilder.Core.Models;

/// <summary>
/// Tracks the host handoff from a pinned authored opening to the first meaningful exploration action.
/// The authored manifest remains the source of narrative content; this object owns only visit-local playback state.
/// </summary>
public sealed class PlayerBriefingSession
{
    private bool _hasBeenDismissed;
    private bool _isPresenting;

    public PlayerBriefingSession(AuthoredSceneBeatManifest manifest)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        if (!string.Equals(manifest.Schema, AuthoredSceneBeatManifest.CurrentSchema, StringComparison.Ordinal))
            throw new ArgumentException("The player briefing requires a supported authored scene manifest.", nameof(manifest));
        if (manifest.SceneId == Guid.Empty || manifest.SceneRevisionId == Guid.Empty)
            throw new ArgumentException("The player briefing must be pinned to a scene and revision identity.", nameof(manifest));

        SceneId = manifest.SceneId;
        SceneRevisionId = manifest.SceneRevisionId;
        SceneTitle = manifest.Title;
    }

    /// <summary>The logical authored scene identity presented by this visit.</summary>
    public Guid SceneId { get; }

    /// <summary>The exact authored scene revision presented by this visit.</summary>
    public Guid SceneRevisionId { get; }

    /// <summary>The authored title captured when this visit was created.</summary>
    public string SceneTitle { get; }

    /// <summary>True while the host should route input to the briefing rather than exploration.</summary>
    public bool IsPresenting => _isPresenting;

    /// <summary>True after the visitor has completed or explicitly skipped the opening at least once.</summary>
    public bool HasBeenDismissed => _hasBeenDismissed;

    /// <summary>Exploration is permitted only after an explicit completion or skip and while the briefing is not replaying.</summary>
    public bool CanBeginExploration => _hasBeenDismissed && !_isPresenting;

    /// <summary>The synopsis remains available to reopen after dismissal, including after a skip.</summary>
    public bool CanReopenBriefing => true;

    /// <summary>Starts or replays the briefing. The host should direct presentation input to the briefing until it is dismissed.</summary>
    public void BeginPresentation() => _isPresenting = true;

    /// <summary>Completes the authored opening and releases the host to exploration.</summary>
    public void CompletePresentation() => Dismiss();

    /// <summary>Skips the moving presentation but retains the synopsis for later access.</summary>
    public void SkipPresentation() => Dismiss();

    private void Dismiss()
    {
        if (!_isPresenting)
            throw new InvalidOperationException("A briefing must be presenting before it can be dismissed.");

        _isPresenting = false;
        _hasBeenDismissed = true;
    }
}
