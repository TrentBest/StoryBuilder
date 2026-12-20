# First-Class Experience Container — Domain Audit

**Status:** Core in-memory model and aggregate validation implemented; persistence and runtime activation remain out of scope  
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

The initial Core slice now adds a separate ExperienceContainerRecord and an in-memory StoryWorkspace.ExperienceContainers collection. It does not add a second story database or change the binary workspace format. The collection is not persisted yet, so save/reopen durability is explicitly not claimed.

## Existing implementation inventory

| Area | Verified current shape | Implication |
|---|---|---|
| `ExperienceDefinition` | One `StoryWorkspace.Experience` property; implementation/design brief for an Experience or Tool being built | Retained as the design brief; it is not the container collection |
| `StoryWorkspace` | Owns canonical story collections and now exposes an in-memory `ExperienceContainers` collection with add/replace operations | Existing authoring records remain authoritative; Experience containers hold typed references only |
| `SceneRecord` | Scene identity/revision and a `PlaceId` relationship; beats are part of the authored scene | Experiences should reference scene identities/revisions, not copy scene content |
| `PlaceRecord` | `ParentPlaceId` models spatial hierarchy | Do not overload this with narrative/operational nesting |
| `CampaignRecord` | References participant characters, scenes, and events | Campaigns remain a domain-specific story/play structure |
| Authored scene/beat export | `AuthoredSceneBeatManifestExporter` exports a validated snapshot for one scene revision | A neutral Experience manifest can reference this contract without owning rendering or input behavior |
| Persistence | `StoryWorkspaceBinaryDocument` serializes the singleton Experience brief and existing workspace collections | Adding a collection requires an explicit format/migration decision and round-trip fixtures |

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
- `StoryWorkspace.AddExperienceContainer` and `ReplaceExperienceContainer` manage the in-memory collection. `ValidateExperienceContainers` combines graph validation with canonical target resolution.
- Graph validation rejects duplicate container/revision/reference identities, missing or self parents, parent cycles, invalid revision metadata, invalid/ambiguous sibling sequence, and incomplete reference metadata.
- `StoryWorkspaceValidator.Validate` now includes Experience graph and typed-target findings in its standard whole-workspace integrity report, translating them into `WorkspaceIntegrityIssue` without mutating authored records.
- Experience container and content-reference identities participate in workspace-wide identity checks.
- Focused tests cover valid nested containers, parent errors/cycles, duplicate identities, revision lineage, sibling ordering, target resolution, dangling references, replacement, deterministic issue ordering, and the whole-workspace validation entry point.

This slice remains deliberately in-memory. It is not serialized by `StoryWorkspaceBinaryDocument` (format 11). The standard whole-workspace validator now checks the in-memory collection, but save/restore durability and persistence migration are not implemented. No host activation, Renderer/Visualize integration, or cross-host manifest loader is claimed.
## Persistence and compatibility gate

Do **not** append fields to the current binary stream or increment its format version in this slice. The existing serializer writes a fixed ordered sequence of workspace members, and the restore path rebuilds records through domain add methods. A new collection changes that persisted contract.

Before persistence implementation:

1. Identify the current format version and preserve authentic fixtures for every supported prior version.
2. Add a fixture produced by the unmodified current writer; do not fabricate a "legacy" fixture from the new writer.
3. Define an explicit migration/defaulting rule for workspaces with no Experience containers.
4. Add deterministic save/reopen tests for stable IDs, order, revision lineage, provenance, and nested references.
5. Add invalid-parent, self-parent, multi-node cycle, duplicate-order, missing-target, and cross-workspace-reference tests.
6. Verify old fixtures still restore and round-trip without data loss.

The first implementation should remain local-first and require no hosted registry. A composition/export DTO may be introduced independently only after its semantics are stable; it must not be mistaken for persisted canonical records.

## Consumer boundaries

- StoryBuilder.Core owns Experience identity, hierarchy, ordered composition, revision/provenance, and validation.
- StoryBuilder.Persistence owns deterministic storage and migration.
- Renderer and Visualize consume presentation resources they own; StoryBuilder exports references and narrative intent, not renderer-specific scene graphs.
- FSM_UserIO owns semantic input intents and accessibility-equivalent interactions.
- GUI and host applications own their own activation/presentation lifecycle.
- AnyApp, WebApp, MyVR, ServerApp, and ConsoleApp may host an Experience through neutral declarations; none is hard-coded into the Core model.

## Suggested implementation sequence

1. **Audit (this document):** establish the semantic gap and guardrails.
2. **Core model (implemented):** add the container record, ordered typed reference model, in-memory aggregate operations, graph validator, and workspace-level reference resolution without changing persistence.
3. **Tests (whole-workspace coverage implemented):** deterministic identity/order/revision and graph-integrity coverage, including the standard whole-workspace validation entry point; add restore-path checks alongside the persistence migration.
4. **Persistence:** only after authentic fixtures and an explicit format migration are committed.
5. **Neutral export:** emit a versioned composition declaration with provenance and exact source revision.
6. **Consumer proof:** load one nested Experience in a host and demonstrate one StoryBuilder-backed operation against the existing workspace records.

## Explicit non-claims

This audit does not claim that nested Experiences, a 3D Archive runtime, a Renderer → Visualize bridge, or cross-host activation are implemented. It does not change the workspace binary format, NuGet packages, `master`, or branch topology.
