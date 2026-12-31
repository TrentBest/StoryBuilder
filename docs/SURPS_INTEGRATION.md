# SURPS Integration Boundary

**Status:** Coordinated architecture and visitor handoff; end-to-end runtime integration is not verified.  
**Owners:** StoryBuilder owns narrative records and campaign continuity. SURPS owns shared roleplaying ontology, rules, MicroBundles, and book views. Experiences owns portable Experience identity and the runnable-world composition boundary.

## Why these systems belong together

StoryBuilder gives a world narrative continuity: history, places, people, institutions, claims, revisioned scenes and beats, campaigns, participant choices, and consequences. Its versioned `storybuilder.authored-scene-beat.v1` manifest exports stable authored identities, order, intent, optional timing, text alternatives, event links, and exact visual-asset revision/provenance references. SURPS gives roleplaying worlds reusable semantics for entities, capabilities, attributes, behavior, interactions, environments, rules, MicroBundles, and audience-specific book views. Experiences supplies the portable identity and composition boundary for a runnable world.

The goal is a world that is narratively coherent and governed by explicit, inspectable roleplaying semantics—without merging their authority or identity models.

## Authority boundaries

| Concern | Authority | Boundary |
|---|---|---|
| Historical canon, claims, sources, chronology, and continuity decisions | StoryBuilder | SURPS scenarios may reference accepted facts and campaign context |
| Campaigns, adventures, quests, scenes, participant choices, and manuscript composition | StoryBuilder | SURPS supplies selected roleplaying rules and domain views |
| Shared roleplaying ontology, entity semantics, capabilities, attributes, behavior, and interaction rules | SURPS | StoryBuilder references definitions; it does not redefine them |
| MicroBundle identity, ownership, revisions, book/view selection, and LOD semantics | SURPS and each owning domain repository | StoryBuilder records exact selected identities and revisions |
| Portable Experience identity/definition and runnable-world composition boundary | Experiences | StoryBuilder and SURPS declare narrative/rule content and capability needs against that contract |
| Artifact storage, admission/ingestion, and repository-level composition | MicroBundleRepository and ingestion owners | Other systems reference admitted artifacts; they do not take over storage/admission authority |
| Composition/execution machinery | FSM_COS / FSM_Execution and selected host | Host assembles admitted capabilities and enforces runtime authorization |
| Physical laws and simulation | Physics | Other systems consume domain-owned contracts without creating a competing physics model |
| Narration companion | Hermit, within bounded permissions | May assist or narrate; does not adjudicate rules or accept consequential outcomes |
| World facts, authorization, persistence, and consequential outcomes | The relevant domain and trusted host | StoryBuilder and SURPS record or reference outcomes within their respective authority |

StoryBuilder's local `ExperienceDefinition` is a design record for an Experience or tool being built; it is not the canonical portable Experience definition. FSM_COS / FSM_Execution provide execution machinery, but do not own portable Experience identity or domain content.

A StoryBuilder character is a narrative record with a StoryBuilder identity. A SURPS entity/character definition supplies roleplaying semantics. A future integration may link those records explicitly; it must not silently merge identity namespaces or duplicate canonical rules.

## Intended campaign handoff

1. An author creates the world, history, places, characters, and campaign in StoryBuilder.
2. The campaign declares whether it uses SURPS and selects applicable SURPS book views and domain MicroBundles.
3. Those views resolve to canonical, owner-maintained records. StoryBuilder stores references and exact revision/provenance information rather than copying them into a competing authority.
4. An Experiences definition identifies the portable Experience and its required composition boundary.
5. MicroBundleRepository admits and resolves referenced artifacts; FSM_COS / FSM_Execution and the selected host assemble and execute required capabilities.
6. During play, the host presents only the participant-authorized view. StoryBuilder records participant choices and narrative consequences; SURPS rules and domain providers govern the semantics and outcomes they own.
7. Accepted campaign events can inform later scenes and continuity while remaining distinguishable from proposals, rumors, observer beliefs, and unresolved claims.

This is a target flow, not a claim that all seven steps are connected end to end.

## First practical proving ground

Use SURPS's existing [CORE Spying sourcebook](https://github.com/TrentBest/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/blob/development/docs/books/core-spying.md) and [The Missing Ledger experience](https://github.com/TrentBest/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/tree/development/docs/experiences/missing-ledger) as the first shared reference scenario.

Keep the first proof deliberately small:

- StoryBuilder records a campaign premise, cast, locations, and narrative continuity.
- The campaign references the exact CORE Spying book/view and source revision.
- A participant choice is recorded as a StoryBuilder campaign event.
- The record distinguishes authored scenario, SURPS rule source, participant action, and accepted consequence.
- The portable Experience definition and composition boundary are identified by their owning contract.
- Pages links visitors between the narrative archive and the SURPS rulebook/play experience.

Initially, a traceable cross-reference is sufficient. Do not claim live runtime composition until a test or running host proves the complete handoff.

## Current implementation truth

- StoryBuilder implements character/place authoring, revisioned scene/beat composition, the renderer-neutral [authored scene/beat v1 contract](AUTHORED_SCENE_BEAT_CONTRACT.md) and [JSON Schema](../contracts/authored-scene-beat.v1.schema.json), manuscript composition, campaign records, participant-choice proposals, append-only participant-action adjudications, independent GM interventions, typed affected-record references, continuity review, and local workspace persistence. The `SBW1` writer emits format 12 and the reader accepts formats 4–12; format 10 appends the campaign-session journal, format 11 appends participant-action adjudication and GM-intervention collections, and format 12 appends experience-container records after the format-11 payload. Historical versions retain their original byte layouts, and the authentic format-11 fixture remains the compatibility baseline for that prior layout. Accepted adjudications link only to an existing accepted `StoryEvent` already included in the campaign. GM-private rationale and participant-facing summaries are separate, but the local WebDemo visibility flag is projection metadata, not an authorization boundary or multi-user role system. Media-rights fields are author-declared provenance metadata, not legal determinations or playback grants. See the [README](../README.md), [Campaign Builder and GM Workbench](CAMPAIGN_BUILDER_AND_GM_WORKBENCH.md), [Campaign Adjudication and GM Intervention Contract](CAMPAIGN_ADJUDICATION_AND_GM_INTERVENTION_CONTRACT.md), and [Story Domain Contract](STORY_DOMAIN_CONTRACT.md).
- SURPS has a first playable CORE Spying tabletop module, the Missing Ledger scenario, a repository-local MicroBundle registry, book-selection views, and provenance-preserving projections. Its current [StoryBuilder integration boundary](https://github.com/TrentBest/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/blob/development/docs/storybuilder-integration.md) documents an authoritative in-memory scene lifecycle, revision-checked interaction intents, observer-scoped projections, JSON-portable session snapshots, and an in-memory semantic event journal. Those SURPS runtime semantics are not yet connected to StoryBuilder campaign persistence through a verified adapter; portable Experience composition and durable cross-domain commit remain separate gates.
- No end-to-end StoryBuilder-to-SURPS runtime exchange is asserted here. A navigation link, shared vocabulary, authored manifest, or sourcebook reference is interoperability preparation—not evidence of a live adapter, shared session, durable transaction, or accepted campaign outcome.

## Authored scene/beat input

StoryBuilder's canonical [authored scene/beat contract](AUTHORED_SCENE_BEAT_CONTRACT.md) and [v1 JSON Schema](../contracts/authored-scene-beat.v1.schema.json) are the neutral narrative boundary. A consumer should pin the exact scene revision and exported JSON bytes, preserve beat UUIDs and authored order, and treat event IDs and media-rights declarations as references/author-declared metadata. The manifest does not define SURPS entities, rule procedures, scene mutations, observer projections, host authorization, or durable outcomes. SURPS or a trusted host may map authored content into its own domain model without importing StoryBuilder.Core or creating a competing narrative schema.


### Shop-to-table authored identity checkpoint (2026-12-30)

The current [SURPS shop-to-table Hermit manifest](examples/surps-shop-to-table-hermit.v1.json) has stable StoryBuilder workspace, scene, scene-revision, and beat UUIDs, but its `placeId` is still `null`. Its `location` value, “Singularity Games Shop, SURPS,” is descriptive text—not a canonical `PlaceRecord` identity or an accepted route binding. The scene is `readyForReview`; all ten beats remain `proposed`. Do not treat the label as a canonical place, mark the scene accepted, or synthesize a replacement place ID.

This narrows the remaining narrative-authoring gate: create or select the canonical shop `PlaceRecord` in the StoryBuilder workspace, bind its exact ID to a reviewed scene revision, and export/validate that revision before claiming the destination identity is complete. The separate runtime gate remains unchanged: a live host adapter must still supply current SURPS observations and trusted checkout evidence. Neither a canonical place binding nor a valid manifest proves a live shop session, basket, purchase, receipt, or post-checkout vlog.

## Pages and publication boundary

The destinations have complementary roles:

- [StoryBuilder — The Archive](https://trentbest.github.io/StoryBuilder/) introduces shared narrative, world history, campaign continuity, and the creator journey.
- [SURPS — The Living Game](https://trentbest.github.io/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/) introduces the roleplaying system, sourcebooks, rules, and playable demonstrations.

Each repository owns its Pages artifact and technical claims. StoryBuilder Pages is a public static guide, not its interactive authoring server. SURPS Pages is a public static publication surface, not a trusted runtime. Neither site may expose referee-only facts, private workspace data, credentials, or secrets to the browser.

StoryBuilder's Pages workflow builds and validates on ordinary pushes and pull requests. Its deployment job runs only for a manual dispatch on `development` with the explicit boolean input `deploy=true`; build permissions remain read-only, while Pages write and OIDC permissions are scoped to the deploy job.

The repositories' Pages workflows remain authoritative. This coordination does not authorize a merge, release, or deployment.

## Related contracts

- [SURPS architecture](https://github.com/TrentBest/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/blob/development/docs/architecture.md)
- [SURPS MicroBundles and rulebook views](https://github.com/TrentBest/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/blob/development/docs/microbundles-and-views.md)
- [SURPS Experience composition](https://github.com/TrentBest/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/blob/development/docs/experience-composition.md)
- [SURPS immersive scene experiences](https://github.com/TrentBest/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/blob/development/docs/immersive-scene-experiences.md)
- [StoryBuilder ecosystem narrative charter](ECOSYSTEM_NARRATIVE_CHARTER.md)


## Walkable shop runtime artifact checkpoint (2026-12-30)

SURPS `development` at `878213a140864eece25baac571c9317bf717a821` adds `WalkableShopRuntimeSceneArtifact.Create(...)` in `src/TheSingularityWorkshop.SURPS.Core/WalkableShopRuntimeSceneArtifact.cs` (blob `04cefa56dd9e904c71047fa3c29785bad17b8157`). This is a useful source-owned semantic/layout join for the shop experience, but it is not a StoryBuilder adapter or a complete live host integration.

The artifact binds one SURPS session ID/revision and participant observer projection to the expected source revision, exact SHA-256 of canonical catalogue bytes, and matching generated walkable layout. It validates canonical book identities, unique scene/display identities, participant-visible inspect/take affordances, layout affordance authorization, finite coordinates, bounds, and revision consistency during capture. `IsCurrent(...)` rechecks session identity/revision, observer projection, and catalogue digest before reuse. Focused tests are in `tests/TheSingularityWorkshop.SURPS.Tests/WalkableShopRuntimeSceneArtifactTests.cs` (blob `f63815edd38ad80142921aed999ad59c64e5dc18`).

Keep these distinct shop paths explicit:

- The pinned first-person `game-store-fps.html` prototype has local book and Economy-stock display staging (including the eight expected miniature/terrain stock identities described in the SURPS shop source). This is an in-memory visual arrangement, not a durable basket or transaction.
- The newer Renderer-backed walkable catalogue proof consumes the canonical book catalogue and generated layout through the runtime artifact. Its sample constructs a proof `SceneSession` and a build-time Renderer/Visualize frame; it is not yet a live AnyApp/FSM_COS composition, host-owned session, dynamic observer-policy loop, or durable checkout flow.
- The newer layout's book displays and participant inspect/take affordances do not establish purchase authority, stock reservation, basket persistence, Digiten interaction, checkout commit, or a receipt.

For StoryBuilder's SURPS shop-to-table scene, host observations remain mandatory: exact source/catalogue/layout revisions, the visitor-scoped projection, selected identities, and the resulting local staging projection. A source artifact can support identity and authorization checks; StoryBuilder must not treat it as evidence that a basket, purchase, or receipt exists. The post-checkout vlog remains blocked until a trusted host supplies a committed simulated receipt bound to the exact presented basket and operation.

The next cross-repository seam is a trusted host adapter that resolves this artifact and the relevant Economy transaction contract, emits revisioned participant observations to StoryBuilder, and separately proves durable basket/receipt semantics. Until that adapter exists, the authored scene is a reviewable proposal and the static/browser proofs remain build-time demonstrations.

Economy's current `SimulationPurchaseBook` is a real but deliberately narrower transaction primitive: it coordinates one listed `CommerceItem` and quantity against a process-local `SimulationLedger` and private process-local stock, and returns an idempotently replayable `SimulationPurchaseReceipt` carrying the ledger receipt. It does not persist across process restarts, coordinate distributed hosts, or model a multi-item basket. `SimulationLedger` is also explicitly process-local and does not provide persistence or real-money custody. These primitives are a possible host-side building block for a simulated purchase, not evidence that the SURPS shop's staged books/stock are connected to them. A trusted adapter must still authorize the buyer and seller accounts, map the exact staged selection to one or more Economy purchase operations, define the basket-level all-or-nothing policy, persist the committed outcome, and expose a receipt bound to the exact basket/operation set before StoryBuilder can unlock its post-checkout beat.
