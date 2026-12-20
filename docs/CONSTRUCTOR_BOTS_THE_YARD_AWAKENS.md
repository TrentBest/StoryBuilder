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

**Picture:** Resolve the authored sequence into a deliberate interface cut: the current live Yard is a browser-hosted Blazor interface, not a 3D camera scene. Fade the cinematic layer and reveal the real Yard at its documented entry route. Do not imply a continuous camera match, first-person pose transfer, or pointer-lock hand-off until ConstructorBots implements and verifies those capabilities. The live Garage's current vehicle visualization is a state-driven SVG side elevation, explicitly not a 3D or Physics result.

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

## Current browser-host audit and live-handoff contract

The latest inspected ConstructorBots `development` source has a real browser-local .NET 10 Blazor Yard and Garage, but it does **not** expose a 3D camera scene or a documented camera-pose API. The outer Pages destination embeds `./fabrication-yard/` in an iframe and also provides direct fullscreen Yard and Garage links. The Yard is a DOM-driven command interface; the Garage's vehicle view is a state-driven SVG side elevation. Its own markup explicitly says that this is not photorealistic geometry or a Physics result.

That changes the current production hand-off: **use an interface transition, not a camera match-cut.** The 55-second authored sequence may portray a cinematic camera, but the final frame should resolve into the actual Yard interface. Do not claim a first-person camera transfer, pointer-lock hand-off, or 3D scene continuity. Those become valid targets only after ConstructorBots implements and verifies a real camera/scene host contract.

### Source-grounded capture points

The current Garage markup exposes useful Chromium-test selectors. They are implementation/test anchors, not yet a versioned consumer API:

- `garage-vehicle-stage`, `garage-vehicle-build-state`, and `garage-vehicle-visual` distinguish preview from a registered vehicle and expose its current SVG projection.
- `garage-mobility`, `garage-powertrain`, and `garage-build` identify configuration and the calculate/build action.
- `garage-vehicle-step` and `garage-checkpoints` expose accepted proving progress.
- `garage-commissioning` exposes the receipt-consumed state; `garage-prove` advances the next checkpoint.
- `garage-duty-status`, `garage-delivered`, `garage-mine-stock`, `garage-yard-ore`, `garage-assign-mine-duty`, `garage-deliver-ore`, and `garage-recall` expose the post-commissioning work loop.

The Yard similarly exposes test selectors for dispatch, construction, mine duty, corridor design, and bridge traffic. These selectors can support capture and Chromium acceptance, but ConstructorBots must either declare them stable or provide a dedicated host-facing state contract before StoryBuilder treats them as durable integration points.

### Handoff requirements to confirm

1. **Ready condition:** the WebAssembly entry currently shows an initialization boot screen, while the outer page uses an iframe. No explicit parent-facing Yard-ready event or documented readiness selector was found. ConstructorBots should expose a reliable readiness signal before the opening removes its loading state and displays **TAKE THE CONTROLS**.
2. **Navigation:** the current supported hand-off is to the live Yard route or its direct Garage route. Keep the fullscreen link available if the embedded frame is still starting.
3. **Input and focus:** the current Yard/Garage uses ordinary DOM buttons and select controls; no pointer-lock or mouse-capture API was found. Move focus predictably to the destination heading or first useful control. If a future 3D host adds pointer lock, keyboard capture, or camera ownership, it must define an explicit release/activation sequence.
4. **Skip and replay:** Skip should bypass only the authored opening and enter the same already-initialized Yard path. Replay should replay presentation only; it must not silently reset or reconstruct a live Simulation. The current host does not yet document a cinematic Skip/Replay contract.
5. **Authority boundary:** cinematic-only props, staged cargo, actors, and telemetry never seed or mutate the live Simulation. The Yard initializes through its own scenario/session path.
6. **Failure path:** if the embedded runtime cannot initialize, retain a truthful loading/unavailable state and the direct Yard/Garage links. Never substitute a screenshot and call it playable.

### Manufacturing portrayal boundary

ConstructorBots `development` now contains a headless `Simulation.VehicleManufacturing` path with explicit finite-resource recipes, deterministic work-operation identity, and typed MiningDrill/CargoHandling/HandCollection capabilities derived from mounted transactors. At exact source `99f12766affcbe3a8dc73b2078d8e9fabc72e292`, Simulation [#801](https://github.com/TrentBest/ConstructorBots/actions/runs/50416629751) has passed; CiAi [#135](https://github.com/TrentBest/ConstructorBots/actions/runs/50416630012) and Pages [#1104](https://github.com/TrentBest/ConstructorBots/actions/runs/50416630189) remain in progress. The slice does not yet provide physical inbound supply, durable restart recovery, factory-to-Garage delivery, or player-facing factory controls. Therefore Beat 4 may portray the domain concept, but must not depict this as an already playable browser factory or as a completed factory-to-Garage journey. Keep the direct Garage assembly/proving route as the current visitor-operated path.

**Reliable current capture targets:** the deployed Yard entry; Garage preview/configuration/build; accepted Ground proving checkpoints; receipt-consumed commissioning; and supported mine-duty, delivery, and recall states. These are real DOM-backed states, not camera anchors. ConstructorBots remains responsible for deciding whether the selectors are stable and for implementing any future 3D camera/host transition.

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

ConstructorBots reports the public Pages destination at [https://trentbest.github.io/ConstructorBots/](https://trentbest.github.io/ConstructorBots/). The latest verified deployed browser baseline is Pages [#50229618567](https://github.com/TrentBest/ConstructorBots/actions/runs/50229618567) at exact source `9f15d029cd0ab685056d5eecec7c8472275d705b`; its .NET 10 WebAssembly build, source-derived projection, Chromium Yard/Garage journey, artifact upload, and deployment passed. The current entry embeds the actual browser-local Ground Yard and provides direct fullscreen Yard/Garage links. A later headless vehicle-manufacturing slice is present in `development` at regression source `99f12766affcbe3a8dc73b2078d8e9fabc72e292`; Simulation #801 and CiAi #135 were still queued/in progress at the latest check, so it is not yet called verified or deployed. Its current documented limits remain no inbound supply, durable restart recovery, physical factory-to-Garage delivery, or player-facing factory controls. The route-bound commissioning refinement has separate exact-source evidence above. The public browser experience remains bounded and local; it does not establish persistent hosted-world state or a full planetary RTS.

## 2026-12-20 narrative refresh — logistics-fed ConstructorBot workcell

The earlier seven-beat treatment above is retained as design history, but its Yard/Garage-only hand-off is no longer the latest visitor opportunity. ConstructorBots now has a deployed first-person Renderer → Visualize WebGPU Worksite with Physics-owned static collision/support integration and a real FSM_API-backed ConstructorBot work agent. The deployed workcell is now logistics-fed: the visitor requests a project-bound RawOre delivery, watches the Simulation hauler stock the workcell, then dispatches BOT-01. Dispatch remains gated until delivery completes and the material is present. The agent consumes the delivered material, completes its three-unit Simulation project, and the Refinery appears only after `WorkComplete`.

**Exact-source evidence:** ConstructorBots Pages [#1252](https://github.com/TrentBest/ConstructorBots/actions/runs/50606077493) deployed source `00d9db8c53a42e7b880ca7e34931d3bbeee7b06e`. The later semantic-dispatch contract was deployed by Pages [#1245](https://github.com/TrentBest/ConstructorBots/actions/runs/50604202486) at `17016b9842225b936f3ca6a57d309bb8e7df31a0`. These are separate exact-source checkpoints; do not imply that the earlier source contains the later semantic-dispatch refinement.

### Revised canonical visitor beat proposal

1. **Survey the workcell.** Arrive in the real first-person Worksite and inspect the empty BOT-01 station. Establish the work order and the material requirement before showing a machine at work.
2. **Call the supply.** The visitor requests the project-bound RawOre delivery. The Simulation hauler moves the material; the workcell remains unavailable for bot dispatch until the delivery completes.
3. **Dispatch BOT-01.** The visitor issues the declared machine-dispatch action. The host validates the semantic request, schema, target, and station authorization before starting the FSM_API work agent.
4. **Watch work become state.** Portray staged → working → completed from the real agent/Simulation state. The bot consumes the delivered RawOre and advances the three-unit project; do not fabricate progress or treat cinematic animation as execution.
5. **Reveal the result.** Show the Refinery only after the Simulation reports `WorkComplete`. Tie the reveal to the exact project/output identity and leave the visitor with a clear next worksite action.

This is the strongest current factual centre for the Foundry opening: material delivery is a prerequisite, dispatch is an authorized semantic action, and the output is earned through the real work loop. It should replace the previous generic “commissioned machine joins the work loop” portrayal when the treatment is next composed into canonical scene/beat records.

### Updated capability boundary

- **Implemented and deployed:** first-person WebGPU Worksite; bounded static AABB collision and geometric support observations; BOT-01 workcell; Simulation-backed RawOre delivery; semantic machine dispatch; FSM_API work-agent progression; post-completion Refinery realization.
- **Not established by these runs:** full articulated/dynamic bot physics, gravity or jumping, unrestricted persistent planetary RTS, manifest-loaded MicroBundle runtime, or acceptance across AnyApp/WebApp/MyVR/ServerApp/ConsoleApp.
- **Presentation still outstanding:** StoryBuilder's canonical cinematic/scene sequence and exported `storybuilder.authored-scene-beat.v1` manifest. ConstructorBots owns the technical scene projection and Simulation truth; StoryBuilder owns canonical beat identity, order, narrative framing, and continuity.
- **Accessibility and transition requirements remain:** silent-first audio, captions/text equivalents, reduced-motion behavior, skip/replay, keyboard/touch access, and an honest transition into the actual Worksite. Do not claim camera matching or pointer-lock transfer unless the consumer implements and verifies it.

The cinematic may foreshadow the larger foundry, conflict, ships, and air/sea frontier as clearly labelled conceptual staging, but the playable hand-off must centre on the verified Worksite and this logistics-fed bot workcell. No StoryBuilder Pages deployment, NuGet release, package publication, or cross-host compatibility claim is implied by this narrative update.
