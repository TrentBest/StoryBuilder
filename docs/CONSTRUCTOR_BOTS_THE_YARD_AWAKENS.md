# ConstructorBots — The Yard Awakens

**Status:** narrative and cinematic treatment proposal; updated against the latest ConstructorBots implementation/evidence and awaiting technical capture-point review. Not accepted fictional canon, not a runtime implementation, and not yet a persisted/exported StoryBuilder scene manifest.

**Working destination:** The Construction Foundry  
**Working opening title:** The Yard Awakens  
**Editorial target:** 55 seconds  
**Primary hand-off:** the live, browser-local Ground Fabrication Yard

## The promise

This is not a trailer asking the visitor to watch someone else play. It is an arrival into a working industrial frontier, followed by an invitation to take responsibility for it.

The emotional proposition is simple:

> Nothing appears from nowhere. Machines are made, materials must arrive, routes must work, and a project earns the right to become real.

The cinematic should make the visitor feel the scale of the world, then deliberately bring that scale down to one machine, one route, one worksite, and finally the visitor's own hands.

## Seven-beat opening

### 1. First signal — 0:00–0:05

**Picture:** Begin in near-black. A small status glyph or instrument wakes; a relay indicator answers in the distance. Do not begin with a logo, title card, stock footage, or a rapid montage.

**Sound:** Near-silence, a restrained low industrial pulse, one relay click, then the first distant mechanical response. Audio is optional; the image and captions carry the beat without it.

**Visitor understanding:** Something is waiting to be operated.

### 2. The frontier wakes — 0:05–0:13

**Picture:** Work lights travel outward across an authored industrial landscape. Reveal the Yard, fabrication structures, material handling, and the unfinished network in layers. Start wide enough to establish scale, then descend toward the working facility. Use a deliberate camera move rather than a spinning starfield or arbitrary fly-through.

**Sound:** Power contactors, distant gantry movement, a restrained spatial industrial bed. The sound should feel like machinery occupying a place, not a generic cinematic music cue.

**Truth boundary:** This is authored cinematic staging. Do not imply that the entire vista is a live, persistent planetary simulation or Physics-derived terrain unless the exact scene source proves that.

### 3. Matter has a ledger — 0:13–0:21

**Picture:** Cut from the landscape to close, legible details: a finite source, a material manifest, a cargo hand-off, a receiving point. Show the difference between material existing at a source and material arriving where work can use it. If live values are available, project them from the Simulation's source-derived scenario; otherwise label the insert as an authored explanatory portrayal.

**Sound:** A measured conveyor rhythm, loading impacts, a short confirmation tone at the completed hand-off.

**Visitor understanding:** Logistics is not decoration. A project cannot consume what has not arrived.

### 4. Machines are made — 0:21–0:31

**Picture:** Enter the fabrication bay. Show a construction machine as a manufactured asset: chassis, mobility, tools/transactors, and handling capacity come together. Give the assembly a few strong, readable close-ups, then reveal the finished machine in the hangar. Avoid the familiar trick of units simply popping into existence.

**Sound:** Tool engagement, fasteners, a controlled power-up, engine or actuator spool. Use original SingularitySFX material, not an unlicensed soundtrack or recognizable borrowed sound.

**Truth boundary:** Tie every specific assembly action to a ConstructorBots-owned mechanic or clearly mark it as cinematic-only presentation. Do not suggest that the browser currently exposes a fully general constructor-bot factory editor if it does not.

### 5. Proving ground — 0:31–0:41

**Picture:** The visitor moves from the Yard into the Ground Garage. A selected ground hauler is assembled; its calculated resultant is inspected; it traverses the ordered proving checkpoints. At the successful end, a commissioning indicator changes state. The visual language should make the receipt feel earned and bound to this exact build—not like a generic green success badge.

**Sound:** Engine load rises under motion, tire/track contact, checkpoint confirmations, then a clean mechanical latch at commissioning.

**Visitor understanding:** A machine must prove this build before it is trusted with operational work.

**Truth boundary:** This is deterministic in-game acceptance, not real-world Physics certification. The assembly and architecture commissioning receipts now bind to Simulation-owned route evidence: domain, start/end nodes, ordered route IDs, expected node sequence, and a route fingerprint. Consumption re-resolves the exact route and terminal position before commissioning; Ground also rechecks junction eligibility. This refinement is exact-source verified: Simulation [#50208773906](https://github.com/TrentBest/ConstructorBots/actions/runs/50208773906) passed on Ubuntu 24.04, Windows 2025, and macOS 15; CiAi [#50208774422](https://github.com/TrentBest/ConstructorBots/actions/runs/50208774422) passed at the same source `15915003b8fc685147ad1af78bfe4cce1fdac66b`; Pages [#50208790668](https://github.com/TrentBest/ConstructorBots/actions/runs/50208790668) passed the route-evidence acceptance gates at the immediately following workflow-only commit `a355d710e2da000bcdfd2da0265cb7cdff5bb9cd`. Keep this as deterministic in-game acceptance, not Physics certification. The narrower remaining regression gap is assembly-specific Air/Water stale-topology mutation coverage; the visitor-operated Garage remains Ground-only.

### 6. Work begins — 0:41–0:50

**Picture:** The commissioned machine joins the work loop. Follow it into a material delivery or construction beat that is demonstrably supported by the current Fabrication Yard scenario. Let the camera reveal the relationship between machine, cargo, route, and project. End on a worksite that has changed because the system did the work.

**Sound:** The pulse from the opening returns, now synchronized with purposeful machine activity. Resolve the sound bed rather than escalating into battle-trailer bombast.

**Visitor understanding:** The machine is not the reward. The working network it helps create is.

### 7. Your turn — 0:50–0:55

**Picture:** Settle to the visitor's ground-level position at the Yard. Match the final cinematic composition to the live Yard where practical; otherwise use a clean match-cut that preserves horizon and orientation. Fade away cinematic-only overlays and expose the actual playable experience.

**On-screen invitation:** **TAKE THE CONTROLS**

The transition must land in the real browser-hosted Ground Fabrication Yard—not a mockup, a screenshot, or a second cinematic screen. Keep a visible skip/continue path throughout the opening.

## Portrayal and technology direction

- **Renderer** owns observer-relative representation and detail selection. Use it to make the camera's changing focus reveal meaningful detail without rebuilding the entire world indiscriminately.
- **Visualize** owns visual manifestation and backend execution. Use the Workshop's own pipeline and resources; do not substitute Unity, Three.js, stock-video hero sections, or a parallel renderer.
- **Physics** owns physical-world measurements and feasibility evidence. Use Physics-backed terrain/material/water facts only when the exact source and integration support them; authored scenery must remain identified as authored.
- **SingularitySFX** owns original sound-source/synthesis/DSP artifacts. Design a restrained industrial sound vocabulary with independent caption/quiet paths. Do not make audio necessary to understand or operate the scene.
- **ConstructorBots** owns the Simulation, browser host, Garage/Yard mechanics, camera/interaction implementation, and all technical evidence.
- **StoryBuilder** owns this authored treatment, scene/beat identity, visitor order, continuity, and cross-destination narrative links. StoryBuilder must not become a runtime dependency of ConstructorBots.

The opening should be an authored, deterministic sequence with explicit states—signal, reveal, survey, fabrication, proving, work, hand-off—rather than an opaque video file. The host can portray those authored beats using its own camera, animation, and audio systems. This treatment does not prescribe a renderer command format.

## Visitor route after the opening

1. **Live Yard:** enter the actual browser-local Simulation and understand the current scenario.
2. **Fabrication / logistics:** inspect the source, material, delivery, and work relationships the Yard genuinely exposes.
3. **Ground Garage:** assemble a ground hauler, inspect its resultant, prove it, commission it, and put it to work.
4. **Evidence hatch:** inspect source, tests, and exact-revision evidence without confusing an exhibit with live state.
5. **Frontier Ahead:** present multi-modal freight, persistent worlds, faction conflict, broader factory systems, and 100k+ bot scale as roadmap/design ambitions until implemented and measured.

The Yard is a bounded browser-local experience. Do not claim durable hosted-world persistence, process-restart save/load, an unrestricted planetary RTS, visitor-playable Air/Water garage stations, or measured 100k+ bot performance.

## Workshop continuity

The Foundry should feel like one institution in the larger Workshop, not a tour of unrelated repositories:

- **World Foundry / StoryBuilder:** the authored world and continuity archive behind the destination.
- **Economy:** financial authority and receipts, kept distinct from physical inventory and cargo.
- **Physics:** physical feasibility and world measurements, not game acceptance.
- **Renderer / Visualize:** observer-relative detail and visual realization.
- **SingularitySFX:** the industrial sound language.
- **ConstructorBots:** the working simulation and the visitor's actual controls.

Keep the provisional lost-age / ancient-constructor fiction unresolved. It may appear as a clearly attributed rumour, recovered fragment, or future mystery only after StoryBuilder accepts the relevant canon. It must not be used as an explanation for implemented mechanics by implication.

## Camera and live-handoff contract

The cinematic must hand off to the real Yard without pretending that StoryBuilder owns the simulation camera or that the cinematic has transferred authoritative game state. The following is the proposed consumer-facing contract for ConstructorBots to confirm or refine:

1. **Arrival anchor:** resolve the final camera pose from the live Yard's own initial visitor view (or a ConstructorBots-owned named camera anchor). Do not invent world coordinates in this narrative document. The target is the actual Yard's initial playable orientation and horizon.
2. **Ready condition:** do not reveal **TAKE THE CONTROLS** until the browser host has mounted the live Yard, initialized the local Simulation session, and made its controls available. A loading/failure state must retain a retry and a direct Garage link.
3. **Composition match:** the last authored frame should align horizon, heading, and major foreground silhouette with the live Yard entry view. If exact pose matching is not supported, use a deliberate cut at the same visual landmark rather than a fake continuous camera move.
4. **Authority boundary:** cinematic-only props, staged cargo, camera actors, and overlay telemetry never seed or mutate the live Simulation. The Yard initializes from its own documented scenario/session path.
5. **Input handoff:** release cinematic camera/input capture before enabling Yard controls; do not leave pointer lock, keyboard focus, audio, or animation ownership stranded across the transition.
6. **Exit behavior:** Skip / Explore now bypasses the authored sequence and enters the same Yard-ready path. Replay returns to the cinematic without resetting or silently mutating a running Simulation session.
7. **Fallback:** if the live Yard cannot initialize, preserve a truthful unavailable state and links to the verified evidence and Garage route; never substitute a screenshot and call it playable.

**Reliable narrative capture targets:** the deployed Yard entry; the Ground Garage's typed build selection and calculated resultant; the ordered Ground proving route; the commissioning state transition after receipt consumption; and the supported post-commissioning work/recall loop. These are target states, not a claim that ConstructorBots has supplied stable cinematic camera anchors. The ConstructorBots owner must identify actual selectors/state hooks, camera constraints, and whether the embedded Yard can expose a controlled handoff pose before the shot list is locked.

## Production and acceptance gates

Before calling the cinematic complete:

- The sequence is portrayed by the Workshop's custom technology, with no Unity/Three.js/stock-video dependency.
- Every beat has a skip/replay path, captions or equivalent text, and a reduced-motion/quiet route.
- The final hand-off reaches the live Yard quickly and reliably on desktop and mobile.
- The visible Simulation details are either live/source-derived or explicitly labelled as authored illustration.
- The proving beat uses the exact-source-verified route-bound Ground Garage contract; keep the remaining Air/Water stale-topology regression gap visible only in technical evidence, not as a playable visitor feature.
- The destination links back to the Workshop and to the evidence that supports its technical claims.
- ConstructorBots confirms exact supported capture points and camera/scene integration constraints before the treatment is frozen.

## Canonical authoring status

This Markdown treatment is a StoryBuilder coordination artifact, not a substitute for the canonical `storybuilder.authored-scene-beat.v1` manifest. No scene, beat, workspace, or place UUIDs are invented here. Once the treatment is reviewed, StoryBuilder should author it in the canonical workspace, export the selected revision with `AuthoredSceneBeatManifestExporter`, retain the exact manifest bytes and SHA-256 digest, and hand those bytes to ConstructorBots for a strict consumer mapping. Until then, the title and beat order remain proposed.

## Current deployed destination

ConstructorBots reported successful Pages deployment at [https://trentbest.github.io/ConstructorBots/](https://trentbest.github.io/ConstructorBots/) from exact source `e752a86fcdb889eef38a5f04fdc1efa2828c90e9`, Pages run [#50222479851](https://github.com/TrentBest/ConstructorBots/actions/runs/50222479851). The deployed page embeds the actual browser-local Ground Fabrication Yard and links directly to the Yard and Garage. The later explicit construction-archetype mapping passed Simulation [#50224728057](https://github.com/TrentBest/ConstructorBots/actions/runs/50224728057), CiAi [#50224728336](https://github.com/TrentBest/ConstructorBots/actions/runs/50224728336), and Pages [#50224728349](https://github.com/TrentBest/ConstructorBots/actions/runs/50224728349) at exact feature source `afa544399b10462c96c51c1a962740fa7ee9cc16`; Pages deployed successfully and evaluated the public URL. The mapping remains explicit and bounded. The route-bound commissioning refinement has separate exact-source evidence above. These deployments do not establish persistent hosted-world state or a full planetary RTS.
