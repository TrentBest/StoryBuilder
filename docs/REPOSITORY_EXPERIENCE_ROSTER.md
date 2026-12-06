# Repository Experience Roster

**Coordinator:** StoryBuilder  
**Purpose:** Keep the Workshop's repository introductions and visitor journeys coherent while preserving each repository's identity and implementation ownership.

This roster is a coordination index, not a claim that the listed experiences or integrations are already implemented. Every entry must be backed by an owner-reviewed brief and exact-revision evidence before being presented as ready.

## Current coordination

| Repository / experience | Candidate introduction | Navigation direction | Coordination state | Evidence boundary / next step |
|---|---|---|---|---|
| StoryBuilder | Enter a workbench where a story is composed, staged, preserved, and reviewed | Existing guided authoring journey | Static Pages experience exists; cinematic 3D and FPS/RPG runtime are not established | Keep the current seven-stage authoring journey honest; prepare a distinct opening only when its actual runtime is chosen |
| ServerApp | Enter an operations control room for approved server roles: inspect host posture, provisioning evidence, persistence, authority gates, and fleet direction | Domain-specific operations cockpit with evidence-first panels; not generic FPS/RPG navigation | In progress — Operations Control Room source and cross-links are now on ServerApp `development`; public Pages publication remains pending owner authorization | Original PR #28 head `929d66835a89eae70c14f0f13a85faab869e50c1` passed ServerApp CI and Pages artifact build; its branch remains an unmerged donor. The page was selectively ported to `development` at `c13583ca45b17dfa6d28810bbeec3c618a57306f` and updated to show current lifecycle/evidence boundaries. New development Pages artifact validation is pending. It is a static review snapshot, not live telemetry. Browser responsive checks and the owner-reviewed brief remain open. |
| FSM_Dungeon | Enter a dungeon as a first-person visitor and learn the state-driven world by exploring it | FPS pilot candidate | Candidate only; not verified in this roster | Owning repository must confirm scene, controls, collision, interaction, build, and Pages evidence |
| RPG pilot | Explore a traversable world and approach meaningful interactables | RPG / point-and-click | Repository and scene not selected | Select a world with real navigation and interaction semantics; prove reachable approach positions, no teleporting, and blocked-path feedback |
| raWWar | Arrive at a starbase / cockpit environment and inspect the flight or landing mission | Domain-specific cockpit controls | Candidate only; not a generic FPS/RPG target | Owning repository must confirm autopilot, flight controls, approach corridor, pad interaction, and live-versus-illustrative elements |
| SURPS | Enter a roleplaying world through its rules, sourcebooks, and playable scenario | Domain-specific tabletop / immersive scene controls | Documented cross-repository handoff; end-to-end runtime exchange unverified | See [SURPS Integration Boundary](SURPS_INTEGRATION.md); first proof is traceable sourcebook and campaign-event provenance |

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
