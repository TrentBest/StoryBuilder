# First-Class Experience Container — Domain Audit

**Status:** Core model, whole-workspace validation, format-12 persistence, and v1 projection artifact export implemented; runtime activation and cross-host consumption remain unproven  
**Source branch:** `development`  
**Scope:** StoryBuilder issue [#63](https://github.com/TrentBest/StoryBuilder/issues/63)

## Executive finding

StoryBuilder already has an `ExperienceDefinition`, but it is not the first-class, nestable Experience container described by issue #63. It is a singleton design brief attached to a `StoryWorkspace`: name, purpose, audience, capabilities, constraints, and design decisions. The workspace is the persistence/authoring boundary and contains the canonical story records.

The distinction is real and should be modeled explicitly:

- **Experience container** — a medium-neutral, composable context in which one or more stories, scenes, interactions, and child Experiences are encountered.
- **Story** — authored narrative content and canon; it may be portrayed in more than one medium.
- **Scene / beat** — authored narrative units, already represented by `SceneRecord` and the authored-scene-beat manifest contract.
- **Place** — spatial/world geography. `PlaceRecord.ParentPlaceId` is spatial containment and must not be reused for Experience nesting.
- **Campaign** — a continuing participant-choice context that can reference scenes and events; it is not a general-purpose Experience container.
- **Published edition** — a versioned output/snapshot of authored content, not the container in which that content is experienced.

The Core slice adds a separate ExperienceContainerRecord and StoryWorkspace.ExperienceContainers collection. The collection is persisted by SBW1 format 12, with formats 4–11 retaining their historical read layouts and restoring an empty collection. The immutable format-11 fixture remains a compatibility gate. Save/reopen durability and a neutral medium/host projection exporter are implemented; runtime activation and native-host consumption remain unproven.

## Existing implementation inventory

| Area | Verified current shape | Implication |
|---|---|---|
| `ExperienceDefinition` | One `StoryWorkspace.Experience` property; implementation/design brief for an Experience or Tool being built | Retained as the design brief; it is not the container collection |
| `StoryWorkspace` | Owns canonical story collections and exposes a format-12-persisted `ExperienceContainers` collection with add/replace operations | Existing authoring records remain authoritative; Experience containers hold typed references only |
| `SceneRecord` | Scene identity/revision and a `PlaceId` relationship; beats are part of the authored scene | Experiences should reference scene identities/revisions, not copy scene content |
| `PlaceRecord` | `ParentPlaceId` models spatial hierarchy | Do not overload this with narrative/operational nesting |
| `CampaignRecord` | References participant characters, scenes, and events | Campaigns remain a domain-specific story/play structure |
| Authored scene/beat export | `AuthoredSceneBeatManifestExporter` exports a validated snapshot for one scene revision | A neutral Experience manifest can reference this contract without owning rendering or input behavior |
| Persistence | `StoryWorkspaceBinaryDocument` emits SBW1 format 12 and serializes Experience containers after the format-11 intervention collections; formats 4–11 restore an empty collection | The format-11 immutable fixture and format-12 round-trip tests protect compatibility |

Source files: [StoryWorkspace](../src/StoryBuilder.Core/Models/StoryWorkspace.cs), [PlaceRecord](../src/StoryBuilder.Core/Models/PlaceRecord.cs), [SceneRecord](../src/StoryBuilder.Core/Models/SceneRecord.cs), [binary document](../src/StoryBuilder.Persistence/StoryWorkspaceBinaryDocument.cs), [scene/beat schema](../contracts/authored-scene-beat.v1.schema.json).

## Proposed neutral model

The first implementation is present in [ExperienceContainerRecord](../src/StoryBuilder.Core/Models/ExperienceContainerRecord.cs), [ExperienceContainerWorkspace](../src/StoryBuilder.Core/Models/ExperienceContainerWorkspace.cs), and [ExperienceContainerGraphValidator](../src/StoryBuilder.Core/Services/ExperienceContainerGraphValidator.cs). It is a collection member of the authoring aggregate, not a replacement for `StoryWorkspace` or `ExperienceDefinition`.

Minimum proposed fields:

- `Id`: stable GUID identity.
- `Name`, `Purpose`: medium-neutral descriptive metadata. Lifecycle/status is intentionally not introduced until its transition semantics are defined.
- `ParentExperienceId`: optional parent container; null denotes a root within the declared composition.
- `Sequence`: positive authored sibling order, independent of spatial coordinates.
- `RevisionId`, `RevisionNumber`, `SupersedesRevisionId`: immutable revision lineage for a container's composition.
- `Attribution` and source/provenance references: who authored the declaration and why it exists.
- Ordered typed references to owned or included records: scene identity/revision, story identity, child Experience identity/revision, campaign identity, and publication-edition identity. References must remain typed; do not turn them into unvalidated arbitrary strings.

The initial contract should be declarative. It describes what is composed and in what order, not how a host activates it or how Renderer/Visualize/FSM_UserIO presents it. A child Experience is referenced, not copied into its parent. Scene/beat, character, place, event, visual asset, and publication records retain their existing ownership and provenance.

### Graph invariants

1. Every Experience ID is unique within its aggregate.
2. A parent must exist in the same aggregate; self-parenting is invalid.
3. The parent relation must be acyclic. The explicit graph validator and whole-workspace integrity pass validate the entire graph; add/replace currently enforce container identity only and do not silently auto-repair invalid graphs.
4. Sibling ordering is deterministic; duplicate sequence values are rejected by the Core graph validator.
5. Workspace-level validation resolves Story references to `StoryPremise`, Scene references to `SceneRecord`, Campaign references to `CampaignRecord`, and PublicationEdition references to either published-book or in-world publication editions. Scene revision pins must match the current scene revision. Historical revision resolution for other content kinds is not yet modeled.
6. A container cannot include itself transitively through child references. If composition references permit cycles beyond parent-child edges, validate the full Experience composition graph.
7. A story can be referenced by multiple Experiences or medium projections without duplicating canon.
8. Removing or revising a target must not silently rewrite historical references; dangling references are validation failures and require an explicit author decision.

## Implemented Core slice

- `ExperienceContainerRecord` and `ExperienceContentReference` provide stable identity, parent containment, ordered typed references, attribution, and revision lineage.
- `StoryWorkspace.AddExperienceContainer` and `ReplaceExperienceContainer` manage the persisted collection. `ValidateExperienceContainers` combines graph validation with canonical target resolution.
- Graph validation rejects duplicate container/revision/reference identities, missing or self parents, parent cycles, invalid revision metadata, invalid/ambiguous sibling sequence, and incomplete reference metadata.
- `StoryWorkspaceValidator.Validate` now includes Experience graph and typed-target findings in its standard whole-workspace integrity report, translating them into `WorkspaceIntegrityIssue` without mutating authored records.
- Experience container and content-reference identities participate in workspace-wide identity checks.
- Focused tests cover valid nested containers, parent errors/cycles, duplicate identities, revision lineage, sibling ordering, target resolution, dangling references, replacement, deterministic issue ordering, and the whole-workspace validation entry point.

This domain slice is persisted by `StoryWorkspaceBinaryDocument` format 12. Formats 4–11 remain readable and restore an empty Experience collection. The standard whole-workspace validator checks the restored collection. No host activation, Renderer/Visualize integration, or cross-host manifest loader is claimed.
## Persistence and compatibility gate

**Current implementation (development):** SBW1 format 12 is active. The format-12 writer appends the ordered Experience-container collection after the format-11 Game Master intervention collection and before the unchanged synonym list. Formats 4–11 retain their prior read layouts and default Experience containers to empty. Restore rebuilds all canonical target collections before adding Experience containers, then runs the standard workspace integrity validator.

The checked-in format-11 fixture was captured from the unmodified format-11 writer before the format-12 serializer change. Its test verifies legacy restoration and the empty-container default. Format-12 tests now cover nested container identity, revision lineage, authored order, all typed reference kinds (Story, Scene, Campaign, published-book edition, and in-world publication edition), exact scene revision pins, and truncated-payload rejection.

The serializer explicitly persists container identity, name, purpose, parent, sequence, revision lineage, attribution, and each typed reference's identity, kind, target, optional target revision, order, and attribution. It does not persist host/runtime handles.

Historical notes below document the decision sequence and should not be read as the current implementation status. No NuGet package is published and `master` remains unchanged.

## Consumer boundaries

- StoryBuilder.Core owns Experience identity, hierarchy, ordered composition, revision/provenance, and validation.
- StoryBuilder.Persistence owns deterministic storage and migration.
- Renderer and Visualize consume presentation resources they own; StoryBuilder exports references and narrative intent, not renderer-specific scene graphs.
- FSM_UserIO owns semantic input intents and accessibility-equivalent interactions.
- GUI and host applications own their own activation/presentation lifecycle.
- `ExperienceProjectionExporter` emits a medium/host-neutral projection containing the exact Experience revision, ordered canonical content references, and ordered direct-child Experience identity/revision links. AnyApp, WebApp, MyVR, ServerApp, ConsoleApp, and external consumers can adapt this declaration; none is hard-coded into the Core model.

## Suggested implementation sequence

1. **Audit (this document):** establish the semantic gap and guardrails.
2. **Core model (implemented):** add the container record, ordered typed reference model, in-memory aggregate operations, graph validator, and workspace-level reference resolution without changing persistence.
3. **Tests (whole-workspace coverage implemented):** deterministic identity/order/revision and graph-integrity coverage, including the standard whole-workspace validation entry point; add restore-path checks alongside the persistence migration.
4. **Persistence:** only after authentic fixtures and an explicit format migration are committed.
5. **Neutral export (initial slice implemented):** `ExperienceProjectionExporter` emits the exact container revision, medium/host/output-profile declaration, ordered typed content references, and ordered direct-child identity/revision links. It does not copy canon or carry runtime handles.
6. **Consumer proof (next):** load the nested projection through a real host adapter and demonstrate one StoryBuilder-backed operation against the existing workspace records. The host must own activation, authorization, lifecycle, and presentation.

## Explicit non-claims

This audit does not claim that nested Experiences, a 3D Archive runtime, a Renderer → Visualize bridge, or cross-host activation are implemented. It does not change the workspace binary format, NuGet packages, `master`, or branch topology.


## Format-11 persistence reconnaissance (2026-12-20)

The current serializer was inspected before any byte-layout changes. The verified contract is:

- `StoryWorkspaceBinaryDocument` writes `SBW1` plus format version **11** and accepts formats **4–11**.
- `WriteWorkspace` emits a fixed ordered sequence. Format 11 ends the workspace payload with campaign-session journal entries, participant-action adjudications, and GM interventions. The explicit vocabulary synonym list follows the workspace payload.
- `ReadWorkspace` applies cumulative version gates: format 10 adds the session journal; format 11 adds adjudications and GM interventions. Older versions default those collections to empty.
- Restore reconstructs canonical records through ordered `StoryWorkspace.Add…` methods, then validates the completed workspace. Experience containers must therefore be restored only after all typed target collections (premises, scenes, campaigns, published editions, and in-world publication editions) have been reconstructed.
- Existing persistence tests include a compatibility test that derives formats 4–10 by removing the later appended collection counts from a format-11 writer output. This is useful structural regression coverage, but it is **not** an independent historical byte fixture. The repository tree contains no checked-in `.sbw`/binary fixture for the current format or earlier formats.

### Migration design candidate — not yet implemented

The least disruptive extension is a new **format 12**:

1. Keep every format-4-through-11 byte layout unchanged.
2. Append exactly one ordered Experience-container collection to the end of the format-11 workspace member sequence, after GM interventions and before the existing synonym list.
3. Read that collection only when `formatVersion >= 12`; formats 4–11 restore an empty `ExperienceContainers` collection.
4. Restore the collection after all canonical target records have been added to the workspace, then run the existing whole-workspace integrity validation. Preserve authored container order and each container's ordered content references; do not silently sort or repair authored data during restore.
5. Serialize all container and content-reference identity, parent, revision lineage, typed target/revision, sequence, and attribution fields explicitly. Do not serialize runtime handles or host-specific state.
6. Add tests for format-11-to-12 defaulting, nested composition round-trip, exact stable IDs/order/revision/provenance, typed target resolution, invalid graph rejection, deterministic repeated packing, and restore into a session.
7. Preserve the current format-4-through-10 compatibility regression and add an independently captured format-11 payload fixture before changing the writer. A fixture must be produced by the unmodified format-11 implementation and retained as immutable test data; do not manufacture it by stripping fields from a format-12 writer.

This is a design candidate, not authorization to alter the stream yet. The current in-memory collection remains intentionally non-durable until the fixture and migration tests are in place. No serializer, binary fixture, or format version was changed during this reconnaissance.


## Immutable format-11 compatibility fixture captured (2026-12-20)

The format-11 capture gate completed before any serializer modification. GitHub Actions run [50666823820](https://github.com/TrentBest/StoryBuilder/actions/runs/50666823820) executed the unmodified format-11 writer and uploaded the resulting 267-byte payload. The artifact was retrieved and checked in as [story-workspace-format-11.sbw](../tests/StoryBuilder.Core.Tests/Fixtures/story-workspace-format-11.sbw) in commit `73b3f031f60c59da92e61d86607a3c91adde1a44` on `development`.

- Payload header: `SBW1`, little-endian format version **11**.
- SHA-256: `1e6ecaf8ca165f98132ecd55793614d36a54d1a69f56a344b192160fd27a87d6`.
- The fixture records the writer-produced baseline workspace named “Independent format-11 compatibility baseline”.
- The temporary CI export/upload steps have been replaced with an immutable-fixture test. The test restores the checked-in bytes, verifies the version/name, and re-packs byte-for-byte.
- The capture run's .NET and Sith Policy checks passed; its Pages deployment also completed successfully. The next validation run must verify the fixture-reader test and Pages after the temporary capture pipeline is removed.

This is an authentic format-11 fixture, not a synthetic format generated by a newer serializer. It is now the required compatibility gate before a format-12 migration. No NuGet release or `master` change is involved.


## Format-12 Experience container persistence implemented (2026-12-20)

The first persistence slice is now implemented on `development`:

- The current writer emits format 12. Format 12 appends the ordered Experience container collection after the format-11 Game Master intervention collection and before the unchanged trailing synonym collection.
- Each container persists its identity, name, purpose, parent, sequence, revision identity/number, superseded revision identity, attribution, and ordered typed content references.
- Each typed reference persists its identity, kind, target identity, optional target revision, sequence, and attribution.
- Formats 4–11 retain their prior read layouts. Format 11 and earlier restore an empty Experience container collection.
- Restore adds Experience containers only after all canonical typed target collections have been restored, then the existing whole-workspace integrity validation checks the resulting graph and typed references.
- The independently captured immutable format-11 fixture remains a read-compatibility gate. Its test now verifies that the old payload restores with no Experience containers; it intentionally does not demand that a format-12 writer reproduce format-11 bytes.
- Persistence tests now assert format-12 emission, nested container identity/parent/revision/order round-trip, and compatibility down through formats 4–11.

This is the initial persistence implementation, not a claim that every typed-reference kind has a dedicated round-trip test yet. The next hardening pass should add valid-target coverage for Story, Scene (including revision pin), Campaign, and both publication edition owners, plus malformed/truncated format-12 payload cases. No NuGet package was published and `master` was not changed.


## Medium-neutral projection export implemented (2026-12-21)

The first export slice is now implemented in [ExperienceProjection](../src/StoryBuilder.Core/Models/ExperienceProjection.cs) and [ExperienceProjectionExporter](../src/StoryBuilder.Core/Services/ExperienceProjectionExporter.cs).

- A projection identifies the source workspace, Experience identity, and exact Experience revision.
- Medium, host, and output profile are declaration values, not runtime commands or proof that a host supports them.
- Canonical content is exported as ordered typed references with stable reference identity, target identity, optional target revision, and attribution. Story canon is not copied.
- Direct child Experiences are exported as ordered links with their own stable identity and revision. Parent/child records retain ownership in the workspace.
- Export fails closed if whole-workspace Experience graph or typed-target validation reports an issue, or if the requested Experience does not exist.
- Tests project the same StoryPremise into both a text/ReaderApp and interactive-game/AnyApp declaration and assert that both projections retain the same canonical target and reference identity. They also verify child Experience identity/revision links and fail-closed validation.

This is a neutral domain export primitive, not yet a versioned transport schema, package compiler integration, manifest loader, or native AnyApp/WebApp/MyVR/ServerApp/ConsoleApp activation path. Those remain separate consumer work. No host-specific dependency was added to StoryBuilder.Core.


## Versioned Experience projection artifact implemented (2026-12-21)

The medium-neutral export now has a versioned JSON transport envelope:

- [Experience projection v1 schema](../contracts/experience-projection.v1.schema.json) defines the stable `storybuilder.experience-projection.v1` envelope, exact required fields, UUID identities, ordered content references, child links, and the supported typed-reference kinds.
- [ExperienceProjectionArtifact](../src/StoryBuilder.Core/Models/ExperienceProjectionArtifact.cs) wraps the projection with its explicit schema identifier.
- `ExperienceProjectionExporter.ExportArtifact` performs the same whole-workspace validation and emits the versioned envelope. `SerializeArtifact` produces indented camel-case JSON and string-valued typed-reference kinds; it rejects unknown schema identifiers.
- Tests assert schema identity, serialized field names, canonical target identity, absence of copied story content, and rejection of an unsupported schema identifier.
- The Pages workflow now publishes the v1 JSON Schema as `experience-projection.v1.schema.json` and validates that the published file is parseable JSON.

This is a versioned projection contract, not yet a recursive package compiler or host manifest loader. Child Experiences remain explicit identity/revision links for consumers to resolve; this artifact does not inline or duplicate their content. The schema is published as a contract artifact; full JSON Schema semantic validation is not yet wired into CI. Native AnyApp/WebApp/MyVR/ServerApp/ConsoleApp loading and activation remain the next integration proof. No NuGet release, `master` write, or branch-topology change is part of this work.


## AnyApp integration reconnaissance — existing manifest boundary (2026-12-21)

A source audit of AnyApp's current `development` branch establishes the real consumer boundary:

- AnyApp already owns a serialized host-neutral `ExperienceManifest`, host-side file/resource loading, startup selection, and conversion into FSM_COS runtime composition.
- The active development runtime also has a portable composition path using Experiences-owned `ExperienceManifest` / `PortableExperienceManifest` contracts, digest-pinned portable MicroBundle roots, Repository retrieval/materialization, and FSM_COS platform-to-Domain bindings. This work is tracked in [AnyApp #65](https://github.com/TrentBest/AnyApp/issues/65).
- AnyApp's manifest is a runtime composition request. StoryBuilder's `storybuilder.experience-projection.v1` is an authored-content projection: workspace/Experience revision identity, medium/host/output-profile declarations, canonical typed content references, and child Experience links. They are not interchangeable formats.
- Therefore a StoryBuilder projection must **not** be passed directly to `ExperienceManifest.Parse`, treated as a MicroBundle root list, or used to select/authorize executable capabilities. It contains no runtime ID, artifact closure, publisher trust decision, capability grant, or host activation authority.
- The likely integration seam is an owner-defined adapter at the Experiences/domain boundary: resolve the StoryBuilder projection's pinned authored references into the appropriate Experiences-owned content/Experience declaration, then let the existing portable publication and AnyApp composition path handle runtime artifacts. That mapping must preserve provenance and fail closed on missing or incompatible revisions; it must not be duplicated inside StoryBuilder.Core or AnyApp's runtime kernel.

This is reconnaissance and an explicit compatibility boundary, not a completed adapter or host activation proof. The current AnyApp development source also shows a separate native host/player workstream in [AnyApp #75](https://github.com/TrentBest/AnyApp/issues/75); StoryBuilder remains responsible for authored narrative continuity, not player/camera/input lifecycle. The shared ecosystem map is [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21).

**Next proof:** agree the projection-to-Experience mapping with the Experiences owner, add a small pinned-reference fixture there, and have AnyApp consume only the resulting canonical Experiences manifest through its existing portable path. Keep the StoryBuilder projection independently inspectable and host-neutral.
