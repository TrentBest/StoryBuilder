# Model Railway Table — first creator journey

**Status:** authored proposal; every beat remains proposed. This is not an accepted canon scene, persisted workspace record, playable runtime, or proof of train/track physics.

**Coordination:** StoryBuilder [#68](https://github.com/TrentBest/StoryBuilder/issues/68), Experiences [#89](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/89) and [#90](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/90), Hermit [#26](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/issues/26) and [#13](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/issues/13), CreatorNetwork [#11](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/issues/11).

The companion [v1 scene manifest](examples/model-railway-table-opening.v1.json) uses the existing `storybuilder.authored-scene-beat.v1` contract. It is a portable authored proposal, not a new StoryBuilder schema.

## Narrative promise

A working HO trainset is already moving. The visitor does not arrive at an empty editor or a lecture about future features: they arrive at a miniature railway, meet Hermit as a creative collaborator, inspect what is actually present, and decide what kind of railway to make next.

The trainset and its operational facts belong to Experiences. StoryBuilder owns this journey's canonical scene/beat identities and continuity. Hermit participates in the journey by welcoming, observing, explaining, asking, proposing, and narrating; it does not become a second authoring runtime or source of simulation truth.

## Proposed beat sequence

| Beat | Visitor experience | Evidence / authority boundary |
|---|---|---|
| 1. The table is alive | Arrive at the HO table and notice the running train. Establish the table as a bounded miniature world. | Experiences supplies the exact current scene/layout revision and whether a train is actually running. |
| 2. Hermit joins in | Hermit welcomes the visitor, introduces the hobby and offers to explore together. | Hermit's identity/capability profile is host-provided and revision-pinned; dialogue is character portrayal. |
| 3. Meet this train | Approach and inspect the locomotive, cars, controller and current consist. Hermit explains only fields exposed by the Experience. | Product identity/specification comes from the pinned catalogue and its source records; current consist/controller state comes from the live Experience. |
| 4. Choose what comes next | Hermit asks what the visitor wants to build toward: a richer loop, a freight yard, a harbour, a museum line, a logging branch, or a passenger excursion. | These are creative proposals, not claims that those layouts or operations already exist. The visitor makes the choice. |
| 5. Shape the next railway | Hermit offers a small set of trade-offs and helps turn the visitor's choice into an editable proposal. | The proposal references an exact layout revision and remains a proposal until the visitor accepts it through the owning Experience. |
| 6. Change perspective | Invite the visitor to move from table-side observer to trackside explorer and, when implemented, into the locomotive cab. | The host reports which movement/cab interactions are currently available. If unavailable, remain at the table and provide an honest preview rather than a fake transition. |
| 7. Operate what exists | Invite one supported train operation and observe the actual controller/consist response. A freight task may be introduced only when the Experience exposes that task. | Experiences owns command acceptance, operation state and delivery evidence. A requested action is not a successful action; motion is not proof of validated Physics unless Physics evidence says so. |
| 8. The making-of | Hermit reflects on the visitor's chosen direction and the actual work observed, then prepares a private making-of draft for creator review. | Cite exact approved layout/catalogue revisions and operation/validation evidence. CreatorNetwork owns creator revisions, rights and publication. No automatic publication. |

The scene manifest uses captions and accessibility descriptions for each beat. Hosts remain responsible for actual skip/replay, reduced-motion, focus, input and playback behavior.

## Dynamic observations and transition gates

Never bake changing runtime facts into the authored scene:

- Current train motion, selected locomotive, consist, controller values, layout revision and available interactions are host observations.
- Catalogue descriptions and historical claims must point to exact source-backed catalogue records. Unverified or conflicting details remain labelled as such.
- A visitor's design choice is an input to an Experience-owned proposal, not an accepted layout mutation.
- Cab entry, turnout operation, coupling, freight dispatch, delivery, reward and Physics validation are conditional on the owning systems exposing and accepting the corresponding operation.
- Hermit's making-of draft is private and reviewable. Creator approval and publication are separate actions.

If a requested interaction is missing or denied, the next beat should explain what is unavailable and offer an honest nearby action. It must never narrate a purchase, movement, delivery, or physical outcome that the host did not report.

## Creator collaboration loop

1. StoryBuilder exports the selected scene revision and stable beat identities.
2. Experiences exposes the current scene/layout revision, catalogue pins, supported interactions, and operation observations.
3. Hermit interprets those observations, welcomes the visitor, proposes choices, and drafts narration without changing authoritative state.
4. The visitor chooses and explicitly approves any Experience-owned design change.
5. Hermit prepares a private making-of draft with exact evidence references.
6. CreatorNetwork receives the draft only through its creator/revision workflow; publication remains creator-authorized.

This same narrative pattern can support multiple railway adventures without hard-coding a single adventure into railway mechanics.

## Current implementation boundary

The sibling Experience contract describes a visual-first HO showcase and records the broader shop, cab, yard, freight, wiring, Physics and Economy loops as staged work. This StoryBuilder proposal therefore does not claim those mechanics are implemented. It is ready for owner review and for the Experience owner to map each beat to its actual scene controls and observations.

The proposal intentionally uses no Renderer, Visualize, GUI, Physics, Economy, FSM_API, or host-specific commands. Those systems retain their own contracts and evidence.

## Acceptance for the first authored pass

- The scene and every beat have stable IDs and explicit proposal status.
- The visitor meets a moving train before being asked to design a railway.
- Hermit is a participant in the journey, not a detached voiceover or a parallel story authority.
- The visitor makes the design choice; the Experience owns the resulting proposal and any accepted mutation.
- Every factual product/layout/operation statement can be traced to the relevant owner revision or observation.
- Missing interactions have explicit alternate handling.
- The making-of remains private until creator review and authorization.


## Runtime evidence update

The Experience now has a visible HO trainset with interactive browser throttle, stop, and direction controls. The browser movement remains a deterministic kinematic preview. Physics has a tested longitudinal HO electric stepper, and Experiences has a source-linked adapter plus a deterministic 120-step Physics observation artifact; that artifact is not yet the browser player's live motion authority. Do not describe the public controller as Physics-driven until the host bridge consumes Physics observations and the exact-source replay/pose tests pass.

The current beat-to-capability map, evidence links, and next integration slice are maintained in [Model Railway runtime-to-story handoff](MODEL_RAILWAY_RUNTIME_HANDOFF.md). All eight beats remain `proposed`; the handoff does not promote narrative intent to accepted canon or runtime behavior.
