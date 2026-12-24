# Model Railway — runtime-to-story handoff

**Status:** coordination snapshot for the StoryBuilder authored journey. This document maps narrative intent to current owner evidence; it does not declare the StoryBuilder scene accepted canon or make runtime claims on behalf of sibling repositories.

**Canonical story contract:** `storybuilder.authored-scene-beat.v1`  
**Story owner:** StoryBuilder #68  
**Experience owner:** [Experiences #89](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/89)  
**First operable trainset:** [Experiences #92](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/92)  
**Playable scene / Pages:** [Experiences #90](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/90)  
**Visual-first showcase:** [Experiences #95](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/95)

## Current visitor-facing truth

The Model Railway Pages experience has a visible HO trainset and interactive browser controls for throttle, stop, and direction/reversal. The browser player's movement is still a deterministic kinematic preview. Do not describe it as Physics-driven.

Physics owns the first tested longitudinal HO electric locomotive stepper. Experiences now has a source-linked adapter that invokes that stepper, and the Pages build generates a deterministic 120-step Physics observation trace with parameter provenance and maturity. That is a real source-level calculation and evidence artifact, but it is **not yet the browser player's live motion authority**. The browser control loop and the Physics trace remain separate demonstrations until the host bridge is connected and tested.

The first Physics slice is longitudinal and aggregated. It does not yet establish individual wheelset/bogie contact, articulated coupler dynamics, derailment, collision response, or deformation. Those advanced mechanics are separately tracked in Physics #89.

## Beat-to-runtime map

| Beat | Story intent | Current evidence-backed status | Narrative rule |
|---|---|---|---|
| 1. The table is alive | Arrive to a running HO trainset. | **Visible proof exists.** Experiences #90/#92 describe the deployed showcase and operating browser player. | Say that the train is visible and the browser controls work. Do not imply a walkable world unless the current host exposes it. |
| 2. Hermit joins in | Hermit welcomes and collaborates. | **Authored intent; integration pending.** StoryBuilder #68 coordinates with Hermit #26/#13. | Hermit may welcome, ask, explain and propose only through host-authorized capabilities. |
| 3. Meet this train | Inspect locomotive, controller and consist. | **Partially supported by exposed state.** The Experience contract and #92 define locomotive/consist/controller state; a complete visitor-facing inspection dossier is not established by this evidence. | Bind factual callouts to the live Experience state and pinned catalogue revision. Never invent manufacturer facts or parameter provenance. |
| 4. Choose what comes next | Visitor chooses a railway direction. | **Narrative proposal only.** No accepted layout-design choice flow is established by the current trainset proof. | Present directions as ideas, not existing playable destinations. Record the visitor's choice separately from an accepted layout change. |
| 5. Shape the next railway | Hermit helps create a revision-bound layout proposal. | **Not yet demonstrated in the current browser player.** Layout planning and player-approved placement remain Experience-owned work. | Keep this as a proposal beat until Experiences exposes a revision-bound proposal/approval operation. |
| 6. Change perspective | Move trackside and optionally enter the cab. | **Not verified by the first operating oval evidence.** Experiences #90 retains first-person/cab acceptance items. | Offer only when the active host advertises and accepts the interaction; otherwise remain in the current view and explain the limitation. |
| 7. Operate what exists | Use the controller and observe train response. | **Interactive browser kinematics exist. Physics sidecar evidence and a source adapter exist, but live browser Physics integration is pending.** Freight-yard operations are not part of the first trainset proof. | Describe browser movement as kinematic preview. Describe the Physics trace as a separate tested observation artifact. Do not narrate freight delivery, coupling, or validated vehicle-track dynamics without owner evidence. |
| 8. The making-of | Hermit prepares a private evidence-linked creator draft. | **Narrative handoff only.** CreatorNetwork review/publication is not demonstrated by the railway player evidence. | Draft privately; cite the exact Experience/layout/catalogue/Physics evidence revisions. CreatorNetwork owns rights, revision and publication; never auto-publish. |

## Evidence and ownership links

- [Experience contract](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/blob/development/experiences/ModelRailway/design/EXPERIENCE.md) — scene, player journey, and domain ownership.
- [First operable HO trainset](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/92) — controller, consist, and source-level Physics integration status.
- [First playable table scene](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/90) — Pages player and remaining walk/cab/freight acceptance.
- [Visual-first showcase](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/95) — rail/train geometry and observer-driven fidelity.
- [Physics HO electric stepper](https://github.com/TrentBest/TheSingularityWorkshop.Physics/blob/development/Physics/Mechanics/HoElectricTrainStepper.cs) and [v1 consumer contract](https://github.com/TrentBest/TheSingularityWorkshop.Physics/blob/development/docs/HO_ELECTRIC_TRAIN_PHYSICS_V1.md) — authoritative longitudinal motion kernel and its declared limits.
- [StoryBuilder railway coordination](https://github.com/TrentBest/StoryBuilder/issues/68) — canonical narrative owner.

## Activation rule

The eight-beat manifest remains `proposed`. Do not promote a beat to accepted/implemented merely because a sibling issue, source adapter, build artifact, or static Pages link exists. Promotion requires the owning Experience to expose the interaction and observation contract, exact-source tests to pass, and the StoryBuilder consumer to bind to those exact owner revisions. A request is not an accepted action; a generated trace is not live player state; a visual pose is not Physics authority.

## Next vertical slice

1. Experiences completes the supported host bridge so the browser controller consumes fixed-step Physics observations without duplicating the solver in JavaScript.
2. Add replayable tests proving that displayed route pose follows Physics-integrated distance and that route geometry never overwrites motion state.
3. Expose a compact, inspectable operation/evidence panel for controller intent, accepted Physics observation, parameter provenance/maturity, and current consist.
4. Hermit consumes those observations read-only, invites the visitor's next creative choice, and prepares an evidence-linked private draft.
5. StoryBuilder updates beat mappings only after the Experience owner confirms the exact interaction and evidence fields.

No NuGet dependency is required or permitted for this handoff; retain the source-checkout/project-reference workflow. Keep `development` as the working branch and leave `master`, existing pull requests, and branch inventory untouched.
