# StoryBuilderPersistenceCoordinator

![The Singularity Workshop moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

## Purpose

The scoped coordinator restores and autosaves the canonical StoryBuilder workspace and independent Story Forge temporal archive through `LocalStoryWorkspaceRepository`. It writes one atomically replaced `.sbwa` authoring snapshot containing `SBW1` plus `SFG1`, with the source identity map bound to the exact workspace bytes. The default WebDemo location is `App_Data/workspaces`; `StoryBuilder:Workspaces:StoragePath` can override it.

## Lifecycle

The layout loads the aggregate authoring snapshot when the interactive session starts. Workspace edits and Story Forge archive changes trigger serialized aggregate saves. If only a legacy workspace-only `.sbws` file exists, the coordinator loads its verified `.sbmap` sidecar when present and upgrades the working copy to `.sbwa`. If no host snapshot exists, it checks for a legacy browser-local `SBW1` snapshot, imports it with an empty Story Forge archive, writes the aggregate host copy, and clears the browser copy only after that write succeeds. An unreadable aggregate, legacy host, or browser snapshot is preserved and reported rather than silently overwritten; the user must explicitly choose to discard it and start fresh. A corrupt preferred `.sbwa` snapshot never falls back to an older `.sbws` copy. If the host save succeeds but browser-local cleanup is denied, the coordinator reports that distinction: the durable host save succeeded, while the obsolete browser copy could not be cleared.

## Boundary

The coordinator uses `SaveAuthoringAsync`/`LoadAuthoringAsync` for the aggregate `SBA1` `.sbwa` format. The canonical workspace and Story Forge archive are restored and saved together; the source identity map is embedded and hash-bound. The opt-in native AnyApp host uses the same repository API through `StoryBuilderDesktopPersistenceStore`; its preferred save is a bundle-specific `.sbwa` file under `%LOCALAPPDATA%/TheSingularityWorkshop/AnyApp`. The legacy `StoryBuilder.workspace.bin` is read through the existing `SBW1` reader and renamed `.migrated` only after the aggregate write succeeds.

The `/story-forge` workbench authors timelines, temporal events, and time-bounded entity-state facts in the separate Story Forge archive; its browser acceptance test verifies query results after browser reload and a separate host-process restart. AnyApp's native two-process probe independently verifies a timeline, provenance-bearing event, time-bounded entity-state fact, stable identity, certainty, provenance, and query restoration after restart. Exact AnyApp development head `b353d5df04915b09bd4785e433e9178de1e10cc6` passed [.NET workflow #48885046921](https://github.com/TrentBest/AnyApp/actions/runs/48885046921), 151 tests total. The native UI remains a bounded authoring surface, not the full Story Forge workbench.\n\nThis is host-local persistence, not cloud synchronization, account isolation, backup, or multi-user collaboration. The demo currently uses one authoring slot, so it is intended for a single-author host. Configure a durable host volume and back up both workspace and visual-asset directories.
