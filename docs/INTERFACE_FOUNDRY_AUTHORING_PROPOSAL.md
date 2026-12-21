# Interface Foundry — authored visitor journey proposal

**Destination identity:** `interface-foundry`  
**Experience:** The Meridian Exchange — The Blind Approach  
**Status:** authored proposal for owner review; not accepted canon  
**Coordinating issue:** [StoryBuilder #69](https://github.com/TrentBest/StoryBuilder/issues/69)  
**Consumer coordination:** GUI #112 / #110; Visualize #30 / #62; WebPage #125  
**Manifest:** [interface-foundry.v1.json](./examples/interface-foundry.v1.json)  
**Contract:** `storybuilder.authored-scene-beat.v1`

## Editorial decision: not a reactor crisis

Set the experience in **The Meridian Exchange**, a remote orbital transfer station where freight capsules, service craft, and station crews exchange equipment. The visitor arrives as a temporary systems operator during a routine but consequential transfer window. A sealed cargo capsule is on approach to a transfer cradle. The automated arrival is paused because the station's camera network no longer provides complete, trustworthy coverage of the final approach corridor.

The task is not to save the universe or press a magic red button. It is to restore enough observability to make a safe, evidence-backed operational decision:

1. inspect the camera network and distinguish unavailable, stale, obstructed, and healthy feeds;
2. retrieve spare cameras from the equipment room;
3. install, orient, power, and connect cameras at meaningful physical locations;
4. compose a multi-feed monitoring wall;
5. identify the remaining blind sector and reconcile conflicting observations;
6. request a bounded hold / resume decision from the station's actual operational authority;
7. after the guided scenario, enter a sandbox to experiment with layouts, camera placement, and diagnostics.

The station is a foundry for interfaces: every control exists because the visitor has a real operational question. The visitor learns GUI by using it, not by touring a catalog of widgets.

## Dramatic structure

The authored journey is eight beats, with a target opening of roughly 35 seconds before free movement. The tutorial and operational challenge then proceed at the visitor's pace.

| Beat | Station / action | What the visitor learns |
|---|---|---|
| 1. Arrival — Meridian Exchange | A quiet orbital transfer station. A freight capsule waits beyond the observation glass; the transfer is paused, not in immediate danger. | This is an operating place with a real task, not a feature gallery. |
| 2. The Architect | The station's AI operations architect appears as a world-space presence and can also speak through nearby terminals. It introduces the uncertainty: the network reports coverage, but coverage is not the same as trustworthy observation. | GUI is the means by which people inspect, compare, and act on meaningful state. |
| 3. Camera service bay | The visitor inspects inventory, selects a spare camera, carries it to a mount, chooses orientation, connects power and signal, and sees explicit device state. | Selection, configuration, validation, and confirmation are distinct interactions. |
| 4. Blind-sector walk | The visitor walks the corridor, compares physical sightlines with camera coverage, and installs or re-aims cameras. | Spatial context and interface state must agree; a green icon alone is not proof. |
| 5. Monitoring wall | The visitor builds a multi-feed layout, switches feeds, zooms, compares timestamps/health, and pins observations. | GUI composition, focus, panels, and controls solve a concrete operator problem. |
| 6. The discrepancy | Two feeds disagree: one is stale or obstructed while another has a current view. The visitor identifies which evidence is current and which uncertainty remains. | The Architect communicates probability and uncertainty without inventing perception or hiding missing evidence. |
| 7. Transfer decision | The visitor submits a recommendation. The owning station/operations domain returns an authoritative hold or resume outcome. A teaching fixture may demonstrate this path, but must be visibly labelled as a deterministic fixture. | GUI presents and routes semantic intent; it is not the authority for cargo physics, camera truth, or operational policy. |
| 8. Open operations floor | The guided route releases the visitor into free play: add cameras, build alternate walls, inspect diagnostics, and replay the scenario. The Architect offers challenges rather than taking control away. | The visitor can now experiment with the same instruments. |

## The Architect — character and behavior

**Role:** station operations architect; a persistent character in the place, not a chatbot window.  
**Presence:** a restrained volumetric/world-space figure when the environment supports it; otherwise a visible station-local avatar on consoles and camera feeds. The same character identity and continuity persist across channels.

**Voice:** composed, economical, analytical. It states observations, confidence, and missing evidence separately. It does not say "I see" unless the host has actually supplied the relevant feed or observation. It distinguishes:
- observed: a feed or device state actually received;
- inferred: a conclusion derived from supplied observations;
- uncertain: competing or incomplete evidence;
- unavailable: no current evidence exists.

**Reactive deviations:** when an unexpected state change is actually delivered, the Architect may briefly break its measured cadence — a pause, a sharper phrase, a quick glance toward the affected instrument — then return to analysis. These are authored reactions to explicit triggers, not random mood, hidden omniscience, or simulated emotion presented as telemetry.

**Example lines:**
- "The network reports four cameras. It does not yet prove four useful views."
- "That timestamp is old. The image is clear; the evidence is not current."
- "I can calculate a likely path. I cannot certify a blind corner."
- "You moved the camera. Good. Now ask whether the new view answers the question."
- On a genuine unexpected state transition: "Wait. That feed changed after the hold was requested. Let's inspect the source before we proceed."

The Architect may request an interface action, highlight a known state, compare supplied feeds, and explain uncertainty. It may not claim to have accessed a camera, changed a device, authorized a transfer, or observed a physical event unless the relevant owner-owned runtime reports that result.

## Canonical proposal identities

These identifiers are stable proposal identities for cross-repository mapping. They are not yet accepted canon or saved workspace records. A substantive revision should create a new scene revision and preserve the supersession chain.

- Destination: `interface-foundry`
- Experience: `meridian-exchange`
- Scene: `meridian-blind-approach`
- Scene revision: `meridian-blind-approach-r1`
- Architect character: `the-architect`
- Beats: `if-arrival`, `if-architect`, `if-service-bay`, `if-blind-sector`, `if-monitoring-wall`, `if-discrepancy`, `if-transfer-decision`, `if-open-floor`

The v1 manifest assigns deterministic UUIDs to the scene, revision, beats, and caption/accessibility alternatives. It deliberately contains no invented canonical events, no unsupported camera assets, and no claims that another repository has implemented the scene.

## Interaction and capability map

| Visitor action | Required semantic interface | Authority / evidence owner |
|---|---|---|
| Inspect camera inventory and state | Selectable inventory rows, detail panel, state/status controls | Camera/device domain; GUI presents |
| Install and aim a camera | Contextual action, orientation control, confirmation and cancellation | Host owns spatial hit testing and lifecycle; camera domain owns device state |
| Compose monitoring wall | Multi-panel layout, feed selection, focus, zoom, pin/unpin | GUI owns semantic interaction; supplied feed references belong to camera domain |
| Compare feeds | Timestamp, health, source identity, stale/current distinction | Feed/camera domain supplies facts; StoryBuilder authors explanatory beats |
| Request hold/resume | Typed semantic command, confirmation, result and provenance | Operations authority owns policy and decision; GUI routes intent |
| Inspect Architect's reasoning | Structured observation/inference/uncertainty display | Architect provider may only use supplied observations; host owns delivery and permissions |

No new GUI simulation authority is proposed. The visitor journey is portable across WebApp, AnyApp, MyVR, ServerApp, and ConsoleApp only to the extent that each host supplies the required capabilities. StoryBuilder describes the experience and its neutral intent; it does not embed a renderer, scene graph, camera simulator, host lifecycle, or command executor.

## Technical proof ladder

Each implementation is labelled independently:

- **Implemented:** source-backed interface or host behavior exists at the cited revision.
- **Verified:** a test or reproducible run exercises that exact behavior.
- **Teaching fixture:** deterministic data used to teach the workflow; visibly identified as synthetic.
- **Planned:** requested but not implemented.
- **Fictional framing:** character dialogue and atmosphere that do not assert system capability.

Minimum vertical slice before calling the challenge playable:
1. a real GUI-owned interface surface with keyboard-accessible inventory and monitoring-wall interactions;
2. host-owned focus, capture, cancel, and spatial selection semantics;
3. at least two distinct feed states, with source identity and timestamps supplied by an owning domain or explicitly labelled fixture;
4. one camera placement/configuration action whose result is returned by its owner;
5. a hold/resume request routed to an authoritative owner, or a clearly labelled deterministic teaching fixture;
6. an accessible text/caption path, reduced-motion path, and complete keyboard alternative.

A static screenshot, authored scene, mock feed, or successful Pages artifact does not satisfy this runtime proof.

## Visual, sound, and accessibility direction

- **Environment:** practical orbital architecture — transfer cradle, observation windows, service corridor, equipment bay, and monitoring wall. The environment should feel inhabited and operational, not like a generic spaceship bridge.
- **Camera language:** show physical mounting positions and actual view cones. Never imply a feed covers an area it does not.
- **Architect:** composed silhouette with subtle material/light response; expressive motion is sparse and triggered by delivered state changes.
- **Sound:** low station ambience, equipment latch/power/connect cues, and restrained alert tones. No sound is required to understand the task; playback begins only with valid user/host permission.
- **Captions:** every spoken line has a transcript; meaningful non-speech cues receive text equivalents.
- **Accessibility:** keyboard-first alternatives, visible focus, non-colour-only status, pause/skip/replay, reduced-motion mode, readable feed labels, and a non-spatial route through the same semantic workflow.
- **Mobile / VR:** do not promise touch, gamepad, or Quest interaction until the owning host has tested those input paths.

## Cross-repository handoff

- **GUI** — owns semantic interface components, panel/layout behavior, interaction contracts, and adapters. It should map the camera inventory, monitoring wall, diagnostic, and command-confirmation surfaces to genuine GUI semantics.
- **Host / WebPage / AnyApp / MyVR** — owns scene attachment, spatial hit testing, focus/capture/cancel, policy, authorization, command routing, and lifecycle. Each host reports its supported capability set.
- **Visualize / Renderer** — owns scene resource realization, representation, geometry, and rendering. StoryBuilder provides scene intent and asset references, not a competing scene graph.
- **Camera / operations domain** — owns camera identity, physical pose, power/signal/health, feed timestamps, cargo state, and hold/resume authority. No such authority is invented in this proposal.
- **StoryBuilder** — owns this proposal's scene/beat identities, dialogue, character continuity, chronology, captions, and the visitor's narrative route.

## Review gates

1. GUI confirms the semantic interaction map and identifies which panels/controls already exist.
2. Host owners confirm the actual spatial selection, focus/capture/cancel, permissions, and lifecycle capabilities.
3. Visualize / Renderer confirm the scene/resource handoff they can consume today.
4. The relevant domain owner identifies whether camera/feed/operations state is real, fixture-backed, or not yet available.
5. StoryBuilder revises the proposal into an accepted authored revision only after owner feedback; the Pages experience remains honest about the current proof level.

No merge to `master`, NuGet publication, release, or branch-topology change is part of this work.
