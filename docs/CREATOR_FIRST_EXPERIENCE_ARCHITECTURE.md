# Creator-First Experience Architecture

**Status:** Domain direction and implementation audit; not a claim of complete runtime support.  
**Owner:** StoryBuilder  
**Branch:** `development`

## Purpose

StoryBuilder helps people turn creative intention into finished, shareable work with less cognitive friction. It is a medium-independent creative production system, not only a prose or tabletop storytelling application.

The creator should be able to start with what they want to make. StoryBuilder and the Workshop should reveal the relevant authoring instruments, explain them through action, and offer editable examples that can be copied, modified, recombined, and made into something new.

## Three separate domain concepts

### Creative work

A work is the authored content and meaning: narrative, dramatic action, music, sound, visual composition, rules, events, performance material, or other creative expression. A work may have several portrayals and editions. Its identity, authorship, revision history, rights, and provenance must not be lost when it is adapted to another medium.

A story is one kind of creative work. It is not a synonym for every digital work, and it is not the container in which the work is experienced.

### Experience

An Experience is a container/context in which one or more works are presented, explored, performed, or played. It can declare its purpose, audience, available modes, contained works, nested Experiences, entry/exit behavior, and the instruments or capabilities it exposes.

Experiences can nest. The Workshop can be an ecosystem-scale Experience containing repository destinations; a destination can contain studios or labs; a studio can contain individual authoring, performance, or play Experiences. Nesting is a composition relationship, not necessarily a spatial relationship.

An Experience declaration is not proof of a running host, deployed destination, or completed integration. Runtime activation and host lifecycle remain owned by the relevant runtime/host.

### Presentation / medium

A presentation is a particular portrayal or delivery of a work: manuscript, book edition, screenplay, stage performance, film, animation, score, audio work, game session, simulation, or interactive scene. Multiple presentations may reference the same canonical work without duplicating it.

## Existing model audit finding

The current `StoryWorkspace.cs` defines `ExperienceDefinition` as “the implementation record for an Experience or Tool being built.” A `StoryWorkspace` owns one `Experience` property alongside story-world records. This is useful design/intent metadata, but it is not yet a first-class nested Experience container with parent/child composition, ordering, multiple contained works, presentation declarations, or lifecycle boundaries.

Do not silently overload this existing `ExperienceDefinition` with every new responsibility. Preserve its existing meaning unless a migration is explicitly designed. The first-class container model should be introduced only after the audit determines whether it belongs in StoryWorkspace, a separate composition document, or a higher-level creator project.

The workspace already distinguishes useful adjacent concepts including `StoryPremise`, `SceneRecord`, `CampaignRecord`, `ManuscriptEdition`, `PublishedBookEdition`, `InWorldPublicationEdition`, `PageComposition`, and `VisualAssetRecord`. These are not interchangeable with an Experience container. `PlaceRecord` describes in-world spatial place and must not become the parent/child Experience hierarchy.

## Persistence audit update (2026-12-18)

The current persistence path sharpens the placement decision:

- `StoryWorkspaceBinaryDocument` is the SBW1 workspace document. Its current writer emits format version 11; the reader explicitly accepts versions 4 through 11 and applies version-gated reads for appended collections.
- The workspace document writes exactly one `ExperienceDefinition` immediately after workspace identity/name. The existing record is therefore part of the long-lived workspace contract, not a safe place to smuggle a second, incompatible container meaning.
- `LocalStoryWorkspaceRepository` uses SBW1 for working copies and can wrap the same workspace in the canonical SBA1 authoring snapshot alongside the Story Forge archive and optional source identity map. A composition feature must survive both the ordinary working-copy path and the canonical authoring save/restore path.
- `StoryBuilderAuthoringBinaryDocument` is the separate SBA1 envelope: the current writer emits version 2 and the reader accepts legacy version 1 plus version 2. It nests the exact SBW1 workspace bytes alongside the Story Forge archive and optional source identity map. This means the composition aggregate must participate in the canonical authoring snapshot's versioning and recovery semantics, not only the SBW1 working-copy model.
- `StoryWorkspaceValidator` already centralizes workspace-wide identity and relationship integrity. New composition references should join that validation boundary rather than create a parallel permissive validation path.
- The repository tree currently exposes persistence tests that synthesize older empty-format payloads by removing appended fields from a current payload. That is useful regression coverage, but it is not an authentic archived v4–v10 fixture set and must not be represented as one.

**Implementation gate:** do not bump SBW1 or add an unversioned sidecar/extension to evade the version contract. First establish authentic historical payload fixtures (or document, with evidence, that none exist and agree on a defensible migration policy), then add explicit migration tests. The new composition aggregate must be represented in SBA1 as well as SBW1 unless the domain decision deliberately places it in a separately versioned authoring document with clear atomicity and recovery semantics.

The domain decision remains: keep `ExperienceDefinition` as tool/build intent; model first-class Experience composition separately; reference works and presentations by stable typed identity rather than copying their content. No runtime composition or persistence support is claimed until the full save/restore path and validation are implemented and tested.

## Composition terminology and existing package capability

A further source audit found an important naming collision: StoryBuilder already has a substantial **composition package** pipeline, but that is not the same domain feature as nested Experience containment.

The existing implementation is real and should be reused where appropriate:

- `CompositionPackageManifest` and `CompositionPackageConfiguration` capture a resolved package, selected MicroBundles, capability/version requirements, output profile, content revision, hashes, and arbitration identity.
- `CompositionPackageValidator` validates those captured decisions against the content/configuration hashes and host capabilities; it does not rerun Workshop arbitration.
- `CompositionPackageCompiler` and `CompositionPackageReader` emit and validate separate versioned binary manifest, configuration, and workspace-content artifacts. The reader restores the workspace only after package validation.
- Tests cover round-trip restoration, tamper rejection, missing required bundles, dependency closure, and deterministic repeated book consumption.

These contracts answer **what resolved content/configuration package is being delivered and whether a host can consume it**. They do not yet provide a first-class Experience graph with parent/child Experience identities, authored containment order, contained-work references, presentation references, or cycle prevention.

There is a second distinct contract: the **AnyApp Experience launch manifest** identifies a host/runtime launch target and requested MicroBundles. It is neither the StoryBuilder package nor the proposed nested Experience graph. The existing documentation correctly records that registering StoryBuilder's bundle alone does not make it launchable in AnyApp; compatible surface/presentation dispatch and native-host integration evidence remain required.

Accordingly, the #63 implementation should not duplicate or rename these existing package/launch contracts. It should define the missing Experience containment layer and explicit adapters between:
1. authored Experience composition and work/presentation references;
2. StoryBuilder workspace/authoring persistence;
3. resolved composition package artifacts; and
4. host-specific launch/runtime lifecycle.

Each adapter must preserve identity and provenance and must fail closed when a referenced revision or required capability is unavailable. Package compilation is not proof of host activation, and a launch manifest is not proof of authored Experience containment.

## Medium-neutral production

The long-term creative domain includes books, comics, scripts, plays, performance, music, sound, film, animation, games, simulations, interactive installations, virtual places, learning experiences, and other digitally expressible works.

This is a domain direction, not a statement that all corresponding renderers, editors, codecs, export pipelines, or distribution integrations already exist. For each medium, the system must identify:
- authored source and canonical identity;
- medium-specific presentation/production representation;
- assets and provenance;
- revision and rights information;
- preview, validation, and export capabilities;
- runtime or publication target;
- exact evidence for implemented versus planned stages.

Where a single work crosses media, preserve source identity and adaptation lineage. Do not imply that an export target exists because a preferred-medium string or a presentation label can be stored.

## Real-world ingestion and historical recreation

The long-term direction includes ingesting and representing real-world material as digital creative resources: objects, places, sounds, practices, interfaces, documents, and experiences. Historical recreation is a meaningful use case. For example, a dial-up connection may be recreated as a foreground interactive sequence or retained as ambient sound and behavior in a different Experience.

Every such representation must distinguish:
- captured or cited evidence;
- creator-authored interpretation;
- procedural or simulated behavior;
- verified live integration with physical systems.

A convincing recreation is not automatically a historically accurate one. Provenance, uncertainty, rights, and preservation format are first-class concerns.

## Creator-first economics and distribution

The Workshop's intended economic direction is transparent, nominal, fair transaction economics that sustain operations and provide reasonable profit while allowing creators to retain more of the value they create. The exact fee, payout, tax, rights, refund, chargeback, and marketplace mechanisms require separate explicit design and governance. No fee or payment mechanism is declared implemented by this document.

The product should reduce avoidable friction across creation, publishing, discovery, audience reach, and earning. Creator rights and control must be clear; copyable examples must state their license or permission and preserve attribution/provenance where required.

## Diegetic tooling and the "create this too" loop

Every public destination should make the creative opportunity tangible:

1. Show a real capability in action.
2. Explain what intention or problem it serves through the demonstration.
3. Let the visitor inspect the source material, inputs, and result.
4. Offer a copyable, editable starting point with clear rights and dependencies.
5. Let the visitor change something and observe the difference.
6. Explain how to take the result into another Workshop instrument or publish/share it, where those paths are implemented.

The cinematic is the opening invitation, not the whole product. The visitor should move from spectacle to understanding, then to authorship. A demonstration that cannot be inspected or adapted is incomplete as a creator onboarding experience.

## Cinematic direction

StoryBuilder's own arrival should demonstrate the creative breadth of the system rather than explain it with a feature list. A possible sequence:

- A blank creative space appears; an intention enters.
- The same authored idea branches into distinct forms: page, performed scene, sound/music, moving image, playable world.
- The visitor sees the common source and the distinct presentation pipelines without implying all pipelines are currently live.
- A historical artifact (for example, a dial-up terminal) is recreated as a selectable foreground scene and then recedes into the atmosphere of a larger world.
- The instruments become visible as diegetic stations; the visitor can approach, inspect, copy, and modify.
- The scene resolves into the Workshop's invitation: make something of your own.

The actual cinematic must be built from available source-backed capabilities and clearly marked illustrative sequences. It must not portray a conceptual renderer, physics effect, or medium pipeline as a live integrated system unless that execution path is verified.

## Architecture and ownership boundaries

- StoryBuilder owns medium-neutral creative authoring, narrative canon, continuity, composition declarations, provenance, and creator-facing workflow contracts.
- Domain repositories own their specialized media, simulation, rendering, physics, audio, interaction, and runtime implementations.
- FSM_UserIO owns the shared semantic interaction surface.
- Renderer and Visualize own their respective presentation and visualization domains.
- Hosts own runtime activation, persistence boundaries, and execution lifecycle.
- Distribution/payment systems own their regulated and operational responsibilities, subject to explicit product governance.
- StoryBuilder coordinates the story of the ecosystem but does not acquire implementation authority over other repositories.

Core authoring contracts should remain host-neutral and should not acquire direct dependencies on specific rendering or runtime hosts merely to express a creative intention.

## Next implementation audit

Before introducing new types or changing a persistence format:
1. Map the current workspace, story, scene, campaign, manuscript, publication, page composition, visual asset, and lifecycle models.
2. Identify which current records are authored work, which are presentation artifacts, and which are container/tool intent.
3. Decide where multi-Experience composition belongs and how it references existing work without copying it.
4. Define identity, ownership, ordering, revisions, provenance, and cycle rules.
5. Establish authentic prior-format fixtures and an explicit migration plan before changing the binary format.
6. Add deterministic round-trip, invalid-reference, cycle, identity, and cross-medium reference tests.
7. Implement a narrow vertical slice: one container with a nested Experience, one shared work, and two distinct presentation declarations, persisted and restored without duplicating the work.
8. Add a creator-facing sample that demonstrates inspect → copy → modify → compare, while clearly labelling any illustrative or planned medium adapter.

## Acceptance principle

A creator can describe an intention without first choosing a technical pipeline, discover the appropriate instruments, produce or adapt a work, preserve its identity and provenance across presentations, and understand what is genuinely supported today. The architecture should make that path progressively real without pretending future capabilities already exist.
