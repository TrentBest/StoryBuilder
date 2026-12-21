# Player briefing host handoff

`PlayerBriefingSession` is the visit-local, host-neutral gate between an authored opening and the first meaningful exploration action.

Construct it from the exact `AuthoredSceneBeatManifest` selected for the visit. It pins the logical scene ID, revision ID, and title; it does not copy or mutate authored beats, claim that the scene is accepted canon, load media, or provide a renderer/player.

Host sequence:

1. Create a `PlayerBriefingSession` from the selected manifest.
2. Call `BeginPresentation()` and route presentation input/focus to the briefing.
3. Call `CompletePresentation()` when the opening finishes, or `SkipPresentation()` on the visitor's explicit skip action.
4. Permit the first meaningful exploration action only while `CanBeginExploration` is true.
5. Keep a synopsis/help surface available: `CanReopenBriefing` remains true after either completion or skip.
6. For replay, call `BeginPresentation()` again; exploration is gated while the replay is active and released by completion or skip.

This is deliberately not a playback scheduler. The browser/application host owns media loading, user-gesture audio permission, keyboard focus, pause/leave behavior, reduced-motion rendering, captions, and device-specific controls. The destination still supplies its factual synopsis and controls. The manifest remains authored content, not evidence that a runtime consumer or deployment exists.

`CanBeginExploration` is a visit-local handoff state, not authorization to publish or to treat proposed beats as verified capability.
