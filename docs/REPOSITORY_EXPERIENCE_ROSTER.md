# Repository Experience Roster

**Coordinator:** StoryBuilder  
**Purpose:** Keep the Workshop's repository introductions and visitor journeys coherent while preserving each repository's identity and implementation ownership.

This roster is a coordination index, not a claim that the listed experiences or integrations are already implemented. Every entry must be backed by an owner-reviewed brief and exact-revision evidence before being presented as ready.

## Current coordination

| Repository / experience | Candidate introduction | Navigation direction | Coordination state | Evidence boundary / next step |
|---|---|---|---|---|
| StoryBuilder | Enter a workbench where a story is composed, staged, preserved, and reviewed | Existing guided authoring journey | Static Pages experience exists; cinematic 3D and FPS/RPG runtime are not established | Keep the current seven-stage authoring journey honest; prepare a distinct opening only when its actual runtime is chosen |
| FSM_UserIO | Enter the Interaction Threshold: inspect how a person's signal becomes semantic interaction while host authority stays separate | Domain-specific interaction observatory / semantic control surface | In progress — a five-beat browser opening, semantic lifecycle inspector, local policy trace, and simulated independent audio-source states now exist on `development`; exact Pages artifact and browser validation are pending | See the [FSM_UserIO experience brief](https://github.com/TrentBest/FSM_UserIO/blob/development/docs/EXPERIENCE_BRIEF.md) and [Interaction Observatory](https://github.com/TrentBest/FSM_UserIO/blob/development/docs/interaction-observatory.html). The browser instrument does not load the .NET assembly, access real devices, or authorize real actions. Alpha 1 remains `SemanticIntent`-only; Windows hardware verification remains open. Pages publication requires manual `deploy=true`; no deployment is authorized. Coordinate under [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21). |
| ServerApp | Enter an operations control room for approved server roles: inspect host posture, provisioning evidence, persistence, authority gates, and fleet direction | Domain-specific operations cockpit with evidence-first panels; not generic FPS/RPG navigation | In progress — Operations Control Room and a silent five-beat opening sequence are implemented on ServerApp `development`; public Pages publication remains pending owner authorization | The source opening provides Skip/Replay, a reduced-motion static summary, keyboard focus containment/restoration, and an explicit illustrative-not-live boundary. ServerApp's owner-reviewed brief and Domain Charter now distinguish baseline CI #816 from later lifecycle CI #835, Pages artifact run #26, and development-tip CI #863; #835/#863 remain queued and #26 remains pending. The documentation updates themselves are later than #863 and require exact-head validation. The original PR #28 build does not validate the later development port. PR #28 remains a donor at 7 ahead / 42 behind the `e6941c17` comparison snapshot. Browser responsive/zoom checks and owner approval remain open; no deployment has been performed. |
| FSM_Dungeon | Enter a dungeon as a first-person visitor and learn the state-driven world by exploring it | FPS pilot candidate | Candidate only; not verified in this roster | Owning repository must confirm scene, controls, collision, interaction, build, and Pages evidence |
| RPG pilot | Explore a traversable world and approach meaningful interactables | RPG / point-and-click | Repository and scene not selected | Select a world with real navigation and interaction semantics; prove reachable approach positions, no teleporting, and blocked-path feedback |
| raWWar | Arrive at a starbase / cockpit environment and inspect the flight or landing mission | Domain-specific cockpit controls | Candidate only; not a generic FPS/RPG target | Owning repository must confirm autopilot, flight controls, approach corridor, pad interaction, and live-versus-illustrative elements |
| SURPS | Enter a roleplaying world through its rules, sourcebooks, and playable scenario | Domain-specific tabletop / immersive scene controls | Documented cross-repository handoff; end-to-end runtime exchange unverified | See [SURPS Integration Boundary](SURPS_INTEGRATION.md); first proof is traceable sourcebook and campaign-event provenance |
| FSM_COS | Enter the Assembly Hall: a distinct Workshop domain experience where declared capabilities become a dependency-ordered RuntimeAssembly | Composition instrument / capability assembly | In progress — repository-owned static portal exists on `development`; cinematic and live runtime portrayal remain unverified | Current source `0367c25f9fb3e9199dca027051703915f77c8844`; exact-head validation is queued/pending and the earlier Pages artifact passed at [run 47479133486](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/47479133486). FSM_Execution is the Workshop workflow-execution owner, but a RuntimeAssembly adapter is not implemented. Sith policy remains non-compliant with the extra `fix/markdown-footer-validation` branch; no deployment or live runtime claim |
| FSM_REST | Enter the Capability Exchange and inspect how REST operations become reusable, bindable capabilities | Domain-specific operation instrument / exchange console | In progress — static site and offline teaching console exist; no live .NET runtime or remote API demonstration is claimed | Current source `cee062e3f0a8bffded0a900659b21aaf9b6e89d0`; latest Pages build is queued at [run 47693193556](https://github.com/TrentBest/TheSingularityWorkshop.FSM_REST/actions/runs/47693193556), after an earlier artifact pass. Current branch inventory has five branches; package-consumer and Sith evidence remain unresolved. See [coordination brief #31](https://github.com/TrentBest/StoryBuilder/issues/31) |
| ConstructorBots | Candidate: Execution / Fabrication Yard — investigate bounded construction of inspectable artifacts | Candidate Execution instrument; not yet a verified destination | Candidate — public repository and conceptual site source exist; domain discovery remains open; no constructor implementation or automated tests are verified | Latest Pages candidate source `9219b31d5d18327ee486689c0545a61c5dc70ace`; exact-head run [#22](https://github.com/TrentBest/ConstructorBots/actions/runs/47695522385) is queued. Previous source `939cd61c600679efeb2da44be1d154fa1d194070` passed run [#21](https://github.com/TrentBest/ConstructorBots/actions/runs/47694549010), which assembled/uploaded the artifact; deploy and Sith gate were skipped on push. Exactly `development` and `master` branches exist. No deployment or public route is claimed. Manual CiAi deployer and Sith pre-publication gate exist on `development`; manual-dispatch availability is unverified while `master` remains default. See [coordination brief #30](https://github.com/TrentBest/StoryBuilder/issues/30) and the [owner-maintained experience brief](https://github.com/TrentBest/ConstructorBots/blob/development/docs/EXPERIENCE_BRIEF.md) |
| Experiences | Enter the Experiences Observatory and choose a door into games, puzzles, laboratories, learning journeys, and authored worlds; Holiday Sudoku is the first featured playable exhibit | Repository-level discovery institution with distinct exhibit overtures and playable experiences | In progress — five-beat Observatory arrival and separate Holiday Sudoku exhibit overture exist in source; exact-head build checks are pending and no new Pages deployment is claimed | [Pages experience brief](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/blob/development/docs/PAGES_EXPERIENCE.md), [Observatory source](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/blob/development/docs/site/index.html), [Sudoku exhibit](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/blob/development/docs/site/sudoku/index.html), [exact-head build](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/actions/runs/47693854083). Experiences owns playable domain rules and manifestations; StoryBuilder owns narrative continuity and Archive placement. Return to the StoryBuilder Archive; no destination route is claimed here |
| ServerSC2 | Enter the Match Operations Deck / Simulation Control Deck to inspect game-session topology, lifecycle, evidence, and replay handoff | StarCraft II-specific session operations cockpit; distinct from ServerApp competition coordination and SingularityBot strategy | In progress — repository-owned interactive scene source exists; exact-head validation is queued; no live SC2 handshake, three-client topology, PortSet, observer perspective, terminal result, or replay capture is proven | [ServerSC2 source overview](https://github.com/TrentBest/TheSingularityWorkshop.ServerSC2/blob/development/README.md), [Simulation Control Deck source](https://github.com/TrentBest/TheSingularityWorkshop.ServerSC2/blob/development/site/index.html), [exact-head workflow](https://github.com/TrentBest/TheSingularityWorkshop.ServerSC2/actions/runs/47693758876), [StoryBuilder coordination note](https://github.com/TrentBest/StoryBuilder/issues/21#issuecomment-7463717067). Place: Match Operations Deck. Scene: Simulation Control Deck. Return through the StoryBuilder Archive; no Pages deployment or live-SC2 runtime is claimed |

## Archived destinations

Archived repositories remain discoverable as historical Workshop material, but they are not active visitor destinations or implementation workstreams.

| Repository | Historical identity | Archive treatment | Visitor guidance |
|---|---|---|---|
| [DoctorFSM](https://github.com/TrentBest/DoctorFSM) | Early Unity-oriented FSM experiment | Intentionally retired; source preserved | Present as a closed chapter, not a live demo, supported package, or current architecture example. Use the shared [Abandoned Mine marker](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/ABANDONED_REPOSITORY_MARKER.md). |

Do not infer a successor from an archived repository's name or implementation. A replacement link belongs here only when the owning domain has identified and verified that relationship.

## Shared visitor grammar

1. A repository introduces its own purpose and identity.
2. The opening demonstrates one meaningful capability, with its evidence classification visible.
3. The visitor can skip or replay and can understand the opening without audio.
4. The visitor receives a clear invitation into the repository's own interaction model.
5. Status and source evidence remain reachable throughout the experience.
6. Cross-repository links explain why the next destination is relevant.

## Ownership boundaries

- **StoryBuilder:** narrative grammar, coordination roster, shared brief template, and continuity of the Workshop visitor journey.
- **Each repository:** technical truth, implementation, tests, Pages workflow, scene-specific controls, and approval of its own portrayal.
- **Visualize:** visualization capabilities and semantic scene inputs; do not imply integration without source/test evidence.
- **Renderer:** rendering representations and behavior; do not imply integration from visual resemblance.
- **CreatorNetwork:** approved media assets and their rights/provenance/delivery; do not imply composition or playback integration without verified behavior.

## Promotion states

Use these words consistently:

- **Candidate:** proposed pilot or destination; not yet verified.
- **In progress:** an owner has an active implementation and can point to its source revision.
- **Prototype:** executable but intentionally incomplete; limitations are visible.
- **Verified:** acceptance checks pass against an exact source revision and owner-reviewed evidence.
- **Published:** the owning repository's authorized deployment workflow has published the verified artifact.

A successful Pages build alone does not make an experience Verified or Published. Deployment remains an explicit authorization step.

## Per-repository record

Use [Repository Experience Brief Template](REPOSITORY_EXPERIENCE_BRIEF_TEMPLATE.md) for each participating repository. Link the completed brief here only after the owning repository has reviewed it.
