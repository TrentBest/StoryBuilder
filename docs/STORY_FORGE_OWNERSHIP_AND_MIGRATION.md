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
5. [ ] Integrate the temporal archive with canonical workspace persistence so temporal records, manuscript order, and provenance are saved and restored as one coherent authoring workspace. The codec and repository foundations are implemented: `StoryBuilderAuthoringBinaryDocument` (`SBA1`) composes `SBW1` and `SFG1` as bounded nested documents, and `LocalStoryWorkspaceRepository` can save/load the aggregate through one atomic `.sbwa` file. The source identity map is embedded and hash-bound; legacy `.sbws` plus `.sbmap` can be loaded and explicitly upgraded. The WebDemo coordinator now uses the aggregate path; the `/story-forge` workbench authors temporal events/state facts and its browser test verifies restoration after browser reload and host-process restart. Native AnyApp still uses workspace-only persistence, so cross-host adoption and native restart proof remain open.
6. [ ] Integrate the `SBA1` aggregate with the native AnyApp host save/load path, then demonstrate temporal archive create → link → save → restart → query verification end to end. The bounded host-neutral event/passage command vocabulary and native AnyApp workspace authoring path already exist; the recorded AnyApp process-restart probe verifies an event-to-passage link and edited passage body across two processes. That does not yet prove the separate Story Forge archive is saved or restored by AnyApp.
7. [x] Remove the old Story Forge project/test ownership from Experiences and update its solution, docs, and CI.

## Current readiness

- **Story Forge relocation:** 100% — source, tests, project/solution/CI ownership are moved and both repositories' relevant CI has passed. This percentage covers the relocation, not the product workflow.
- **Native workspace authoring:** implemented as a bounded host-neutral command surface and integrated by AnyApp; the documented process-restart probe verifies an event-to-passage link and edited passage content across two processes. This is workspace authoring evidence, not Story Forge archive integration.\n- **Story Forge temporal workflow:** WebDemo integration is now implemented and tested — the UI authors timelines, events, and state facts; the coordinator persists the aggregate; browser reload and host-process restart restore queryable archive records. Native AnyApp still has not adopted `SBA1`, so cross-host temporal persistence remains open.

## Migration safety

- Do not delete the existing implementation before the StoryBuilder-owned replacement and tests are green.
- Keep the change on `development`; do not create branches.
- Do not merge, publish, release, deploy, or delete branches without the owner's explicit authorization.
- Distinguish repository relocation from runtime integration: moving the code does not, by itself, prove that AnyApp can author, save, reopen, or run an Experience.

## First runnable acceptance slice

In AnyApp, create a character, scene, event, timeline placement, and manuscript passage; connect them by stable identity; query the event through Story Forge; save and reopen the workspace; and verify all links, chronology, provenance, and manuscript order survive. Then capture and run the Experience through the existing manifest/composition contracts. Report each proven step separately.
