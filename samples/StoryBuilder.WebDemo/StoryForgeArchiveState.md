# StoryForgeArchiveState

`StoryForgeArchiveState` is a scoped WebDemo host service for the independent Story Forge temporal archive. It owns the current immutable `StoryForgeArchive` snapshot and exposes explicit add operations for timelines, markers, events, state facts, and published editions.

Each operation builds a replacement archive through the `StoryForgeArchive` constructor. The archive validates stable identifiers and every timeline reference before the replacement becomes visible. A successful replacement raises `Changed`; the WebDemo persistence coordinator observes that notification and saves the current workspace and archive together.

## Authoring surface

The `/story-forge` page provides a focused temporal workbench:

- Create named story-time timelines with declared units and tick intervals.
- Record events at exact decimal coordinates, with participants, certainty, descriptions, and optional provenance.
- Record time-bounded entity-state assertions with explicit certainty.
- Query one timeline coordinate, optionally focused on an entity and with a choice to include proposed assertions.
- Inspect the archive's events and state facts without conflating them with manuscript order or canonical workspace events.

The page edits the independent Story Forge archive. It does not mutate `StoryBuilderSession.Workspace.Events`. The canonical workspace projection remains a read-only adapter and still requires an explicit host coordinate resolver.

## Persistence

`StoryBuilderPersistenceCoordinator` restores the workspace and archive through `LocalStoryWorkspaceRepository.LoadAuthoringAsync` and saves them through `SaveAuthoringAsync`. Both are captured in one atomic `.sbwa` file using the `SBA1` aggregate envelope. Source identity metadata remains hash-bound to the nested `SBW1` bytes.

Legacy workspace-only files are upgraded only after the aggregate save succeeds. A corrupt preferred aggregate is preserved and reported; the coordinator does not silently fall back to a stale workspace copy.

## Verification and limits

The WebDemo browser acceptance test authors a timeline, event, and state fact, queries them, then verifies restoration after browser reload and a separate host-process restart. Repository tests independently cover the aggregate codec, legacy source-map migration, and fail-closed behavior.

This proves the WebDemo host path. The native AnyApp host still uses its existing workspace-only persistence path and must adopt `SBA1` before Story Forge archive persistence is claimed as cross-host integration; see [AnyApp #69](https://github.com/TrentBest/AnyApp/issues/69).
