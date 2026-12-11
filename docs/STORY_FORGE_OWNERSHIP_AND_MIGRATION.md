# Story Forge ownership and migration

## Decision

Story Forge is a StoryBuilder domain capability. The existing implementation was originally placed in the Experiences repository, before the Workshop ecosystem grew to its current multi-repository shape. That placement is historical, not the intended long-term boundary.

**Target ownership:**
- **StoryBuilder** owns story-domain semantics and tooling: events, named timelines and ranges, entity-state facts, provenance, temporal queries, publication coverage, immutable edition snapshots, manuscript relationships, and observer-constrained views.
- **Experiences** owns Experience and MicroBundle lifecycle/CRUD: definitions, identity, registration, discovery, versioning, manifests, and reusable bundle artifacts. It must remain independent of StoryBuilder.
- **FSM_COS** owns composition and arbitration, not story-domain semantics.
- **AnyApp** hosts the working authoring and runtime experience; it must consume StoryBuilder through stable contracts.
- **FSM_Serialization** remains the preferred existing serialization capability where its contract fits; do not invent a parallel serialization system.

## Migration approach

The implementation and tests have been relocated into `src/StoryBuilder.StoryForge` and `tests/StoryBuilder.StoryForge.Tests` on `development`. StoryBuilder CI has passed for the relocated project, including temporal model, query-engine, and canonical-workspace projection tests. Experiences no longer builds or tests Story Forge, and its former implementation/test files have been removed; `src/StoryForge/README.md` remains only as a migration pointer. The Experiences solution/CI decoupling runs passed.

1. [x] Preserve and relocate the temporal model, query engine, publication coverage, tests, and relevant documentation/assets.
2. [x] Establish StoryBuilder-owned project names, namespaces, solution/test integration, and package metadata. Experiences remains independent of StoryBuilder.
3. [x] Add an explicit projection from canonical StoryBuilder workspace events into the temporal query index, preserving stable IDs and source provenance without duplicating canonical records.
4. [x] Add a versioned `StoryForgeBinaryDocument` archive using the existing `FSM_Serialization` byte-stream boundary, with round-trip coverage for timelines, markers, events, state facts, provenance, publication coverage, and immutable edition snapshots.
5. [x] Integrate the temporal archive with canonical workspace persistence for the WebDemo host. `StoryBuilderAuthoringBinaryDocument` (`SBA1`) composes `SBW1` and `SFG1` as bounded nested documents, and `LocalStoryWorkspaceRepository` saves/loads the aggregate through one atomic `.sbwa` file. The source identity map is embedded and hash-bound; legacy `.sbws` plus `.sbmap` can be loaded and explicitly upgraded. The WebDemo coordinator uses the aggregate path; the `/story-forge` workbench authors temporal events/state facts and browser acceptance verifies restoration after browser reload and host-process restart.
6. [x] Integrate the `SBA1` aggregate with the native AnyApp host save/load path. `StoryBuilderDesktopPersistenceStore` delegates to StoryBuilder's `LocalStoryWorkspaceRepository`; it reads legacy `StoryBuilder.workspace.bin` through the existing `SBW1` reader, writes the aggregate before renaming the legacy file to `.migrated`, preserves the returned source identity map, and fails closed if the preferred aggregate is corrupt. The two-process probe creates a timeline, provenance-bearing temporal event, and time-bounded entity-state fact, then verifies stable IDs, certainty, provenance, and query results after restart. AnyApp issue #69 is closed. AnyApp development head `b353d5df04915b09bd4785e433e9178de1e10cc6` passed [.NET workflow #48885046921](https://github.com/TrentBest/AnyApp/actions/runs/48885046921) with 151 tests, including the two-process native temporal-archive restore probe. Its [Pages workflow #48885047481](https://github.com/TrentBest/AnyApp/actions/runs/48885047481) passed artifact build and CiAi contract validation; deployment was skipped. The separate [CiAi evidence run #48885047070](https://github.com/TrentBest/AnyApp/actions/runs/48885047070) passed. This proves source-mode persistence, not complete native temporal-authoring UI coverage or ordinary package-mode integration.
7. [x] Remove the old Story Forge project/test ownership from Experiences and update its solution, docs, and CI.

## Current readiness

- **Story Forge relocation:** 100% — source, tests, project/solution/CI ownership are moved and both repositories' relevant CI has passed. This percentage covers the relocation, not the product workflow.
- **Native workspace authoring:** implemented as a bounded host-neutral command surface and integrated by AnyApp; the native UI supports timeline, character, scene, manuscript, event, passage, publication-outlet, and event-to-passage authoring, with explicit passage draft/save behavior. The native UI does not expose every Story Forge temporal operation.\n- **Story Forge temporal workflow:** WebDemo and opt-in native AnyApp both persist the `SBA1` aggregate. WebDemo browser acceptance verifies archive queries after browser reload and host restart; AnyApp's separate-process probe verifies timeline, temporal event, entity-state fact, certainty, provenance, stable identity, and query restoration. Cross-host persistence is implemented; complete native authoring UI and package-launch integration remain open.

## Migration safety

- Do not delete the existing implementation before the StoryBuilder-owned replacement and tests are green.
- Keep the change on `development`; do not create branches.
- Do not merge, publish, release, deploy, or delete branches without the owner's explicit authorization.
- Distinguish repository relocation from runtime integration: moving the code does not, by itself, prove that AnyApp can author, save, reopen, or run an Experience.

## First runnable acceptance slice

The aggregate persistence slice is complete: AnyApp's two-process probe creates a timeline, provenance-bearing temporal event, and time-bounded entity-state fact, then reopens the `SBA1` snapshot in a separate process and verifies stable IDs, certainty, provenance, and query results. The next end-to-end acceptance increment is broader native authoring: create and link a character, scene, event, timeline placement, and manuscript passage; verify chronology, provenance, and manuscript order; then capture and run an Experience through the existing manifest/composition contracts. Report those remaining steps separately.
