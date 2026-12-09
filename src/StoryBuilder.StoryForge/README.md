# Story Forge — StoryBuilder temporal domain

Story Forge is the temporal domain engine owned by StoryBuilder. It models a story as connected, queryable records rather than making manuscript prose the only representation of canon.

## Responsibilities

- Named timelines and typed story-time coordinates/ranges.
- Events, participants, certainty, and provenance.
- Time-bounded entity-state assertions and temporal queries.
- Conflict reporting and optional proposal filtering.
- Publication coverage and immutable edition snapshots.

Story time is distinct from wall-clock time and publication order. A later-discovered event can occur earlier in the fictional world without silently mutating an already published edition.

## Boundaries

StoryBuilder owns story semantics and authoring. Experiences owns reusable Experience definitions, MicroBundle CRUD/lifecycle, manifests, and artifacts. FSM_COS composes capabilities at the host boundary; AnyApp presents them. Story Forge must not depend on Experiences, FSM_COS, GUI, or a host.

## Verification

The implementation and tests have been relocated to `src/StoryBuilder.StoryForge` and `tests/StoryBuilder.StoryForge.Tests`. The former Experiences project and tests have been removed from its solution and CI; `src/StoryForge/README.md` in Experiences is only a migration pointer. The ownership migration is complete, but the end-to-end product integration is not. See [Story Forge ownership and migration](../../docs/STORY_FORGE_OWNERSHIP_AND_MIGRATION.md) for the remaining acceptance gates.

## Canonical workspace integration

StoryBuilder.Core remains the canonical owner of event, timeline, manuscript, character, scene, and source records. `StoryWorkspaceTemporalProjection` builds a read-only query index from canonical workspace events using an explicit coordinate resolver; it does not persist a second event graph. Unresolved and approximate textual dates are not guessed. The projection currently covers canonical workspace events only; standalone Story Forge `EntityStateFact` and `PublishedEdition` records are not yet part of the workspace persistence model. Workspace persistence remains in StoryBuilder.Persistence using FSM_Serialization.

## Current integration boundary

- The temporal model and query engine are StoryBuilder-owned and tested as a separate net10.0 project.
- The canonical workspace projection is read-only and requires the host to supply a reliable numeric coordinate mapping.
- Story Forge's standalone temporal records and publication-coverage snapshots round-trip through `StoryForgeBinaryDocument` (`SFG1`). A new `StoryBuilderAuthoringBinaryDocument` (`SBA1`) codec composes that archive with the canonical `StoryWorkspaceBinaryDocument` (`SBW1`) while preserving both nested formats and their independent validation. `LocalStoryWorkspaceRepository` now exposes an atomic `.sbwa` aggregate save/load path with legacy `.sbws` and `.sbmap` migration support. The WebDemo persistence coordinator now saves/restores the aggregate, and its `/story-forge` workbench authors and queries temporal events and state facts across browser reload and host restart. The native AnyApp host still uses its existing workspace-only save/load path and has not yet adopted the aggregate API.
- The native AnyApp dispatcher is not yet wired to the expanded event/passage command IDs, and the temporal archive is not yet composed into the canonical workspace save/load transaction; complete create → link → save → restart → query verification remains an open integration gate.
- Do not describe repository relocation, a query index, or a passing package test as a complete AnyApp runtime workflow.

See [StoryWorkspaceTemporalProjection](StoryWorkspaceTemporalProjection.md) and its tests.
