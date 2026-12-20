# Cinematic Pages Experience Contract

**Status:** proposed shared experience contract  
**Owner:** StoryBuilder (visitor narrative, scene grammar, continuity)  
**Consumers:** repository-owned Pages experiences and their browser/host adapters  
**Coordination:** [StoryBuilder issue #26](https://github.com/TrentBest/StoryBuilder/issues/26)  
**Audio/media coordination:** [CreatorNetwork issue #7](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/issues/7)

## Purpose

Every Workshop repository Pages destination should introduce its package through a short, cinematic opening that explains the package's actual purpose, then hand the visitor into an explorable environment.

The opening is not a logo animation or generic trailer. It is a compressed explanation of:

1. the problem or capability this package exists to address;
2. the responsibility this repository owns (and what it deliberately does not own);
3. one concrete capability, artifact, or source-backed proof;
4. how this capability relates to the wider Workshop;
5. what the visitor can do next.

The visitor then becomes an explorer rather than a passive viewer.

## Shared Workshop grammar: frame, instrument, proof, and route

The shared language is a connective frame, not a site template. It should make destinations recognizable as parts of one Workshop while preserving each repository's own visual identity and technical authority.

### Shared frame (StoryBuilder-coordinated)

- A recognizable Workshop/Jazz Hands identity and an accessible route back to the Workshop atlas/front door.
- Consistent expectations for readable typography, focus visibility, responsive behavior, reduced motion, skip/replay, captions or text equivalents, and optional sound.
- A compact evidence vocabulary and clear separation between the destination's authored world and verified implementation facts.
- Contextual navigation to related destinations using stable StoryBuilder destination identities; a link is a visitor handoff, not an integration claim.

### Destination instrument (repository-owned)

- The owning repository chooses its own place, metaphor, opening, scene assets, controls, demonstration, domain vocabulary, and technical content.
- The destination supplies authoritative structured data and source-backed claims. Shared chrome must not duplicate domain records, invent capabilities, or impose an unnecessary package dependency.
- A cockpit, observatory, archive, warehouse, city, laboratory, or other instrument is preferable to a generic dashboard when it expresses the real domain. FPS is a useful default only where spatial locomotion teaches something; a direct instrument or point-and-click model may be more truthful.

### Evidence surface (joint presentation, domain-owned facts)

- The first useful view should identify the repository, its purpose, and current evidence state without requiring the visitor to complete a cinematic.
- Each material capability claim is classified as implemented, verified, illustrative, planned, or fictional framing, and links to the owning source/docs/tests/workflow or artifact.
- Show exact source SHA and workflow/run/attempt identity for generated evidence when available. Keep build/test, artifact assembly, deployment, public-route observation, and runtime/device acceptance as separate states.
- A diagram or projection must be derived from real structured data or visibly labelled conceptual/synthetic. Stale, missing, skipped, or mismatched evidence must never be displayed as a pass.

### Destination identity and navigation

- StoryBuilder owns stable destination identity, canonical narrative placement, authored scene/beat identity, shared chronology, and cross-destination continuity.
- The owning repository owns its implementation, technical truth, and evidence. Consumers should link to or pin exact owner revisions rather than copy domain data or create a competing identity system.
- Keep `canonicalRoute` unset until a deployment is authorized, succeeds, and the public route is independently observed. Keep readiness partial/unverified while those gates remain open.
- Every destination provides an accessible return path and contextual next step. The route back to the Workshop is part of the visitor story, not proof of a runtime integration.

This grammar can be implemented in static Pages without a hosted service or new dependency. It describes visitor continuity and evidence presentation; it does not grant publication authority or certify the destination's technical behavior.

## Ownership boundaries

- **StoryBuilder** owns shared narrative vocabulary, scene/beat grammar, continuity, visitor handoff semantics, and the Workshop destination journey.
- **Each repository** owns its domain explanation, technical claims, authored script, scene/assets, chosen interaction mode, working demonstration, and evidence links.
- **GUI** owns semantic human-facing interaction and presentation contracts; it does not own domain truth.
- **Renderer** owns rendering/output representation; **Visualize** owns visualization and scene execution backends. Neither is implied by a static illustration.
- **Physics and other domain packages** own their models, assumptions, units, and measured results.
- **CiAi and repository workflows** own build, test, policy, artifact, and deployment evidence.
- **CreatorNetwork** may provide creator/media publication, rights-aware references, attribution, and delivery under its actual contracts. Do not assume it is a music composition engine or that any particular playback integration exists until proven.
- **The browser or application host** owns device access, playback initiation, focus, and runtime permissions.

A link, shared visual, or media reference does not establish a package dependency or runtime integration.

## Shared cinematic sequence

Target a concise opening of approximately **20–45 seconds**, with an immediate **Skip / Explore now** action. Duration is a design target, not a hard timing requirement; the repository may choose a shorter sequence when the purpose is simple.

| Beat | Visitor question | Required content |
|---|---|---|
| 1. Arrival | Where am I? | Establishing image, place/instrument identity, repository/package name |
| 2. Purpose | Why does this exist? | The problem, domain responsibility, and intended outcome |
| 3. Composition | How does it fit? | One or two real neighboring capabilities and explicit ownership boundaries |
| 4. Proof | What can it actually do? | A source-backed capability, measured result, test, artifact, or honestly labelled illustration |
| 5. Handoff | What can I do here? | Controls preview, interaction mode, and a clear transition into exploration |

The sequence should feel authored for the repository. Shared beats do not mean shared footage, scenery, script, or visual metaphor.

### Narrative and factual integrity

Every claim must be classifiable as one of:

- **Implemented:** present in the identified source revision.
- **Verified:** supported by a named successful test, workflow, benchmark, or reproducible observation at an exact revision.
- **Illustrative:** a teaching model, authored fixture, diagram, or conceptual rendering.
- **Planned:** intended but not implemented.
- **Fictional framing:** in-world language that does not assert software capability.

A cinematic may dramatize a verified concept, but it must not convert an illustrative fixture into a live runtime, a build into a deployment, or a deployed page into proof of healthy runtime behavior.

## Exploration modes

Each destination declares one primary interaction mode based on its domain and actual implementation. Do not force all repositories into one controller.

### First-person exploration (FPS)

- Keyboard movement: **WASD** and/or **arrow keys**.
- Turning, looking, interaction, and pause/help behavior must be discoverable.
- Avoid trapping keyboard focus; provide an obvious way to pause, exit, or return to the cinematic/atlas.
- Touch and gamepad support may be added where the host can support them, but must not be claimed until tested.

### Point-and-click exploration (RPG)

- Left-click (or tap) a reachable location to move the avatar there.
- Show a visible destination/selection cue and communicate blocked or unreachable movement.
- Provide keyboard alternatives for navigation and interaction wherever practical.
- Do not imply autonomous character intelligence when movement is a simple path-following controller.

### Other modes

A cockpit, instrument panel, node graph, or direct manipulation interface may be more truthful for some packages. The repository may declare another mode with a short explanation. The mode is a destination-owned decision, not a StoryBuilder mandate.

## Audio and media

Use original, appropriately licensed material. A repository may combine reusable audio layers with a distinctive local identity:

- opening motif / title cue;
- ambient environment bed;
- transition and scene-change cues;
- interaction feedback and domain-specific sound effects;
- optional narration or character voice;
- optional closing / handoff cue.

Audio requirements:

- Never start audible playback without a clear user gesture or other valid host permission.
- Provide visible mute and volume controls; preserve the choice during the current visit.
- Respect reduced-motion and quiet preferences; provide a silent path with equivalent information.
- Provide captions/transcripts for speech and meaningful non-speech audio descriptions where needed.
- Keep audio optional; the experience must remain understandable without it.
- Preload only what is needed for the opening; load larger or later assets on demand.
- Declare format, duration, size, loop behavior, attribution, creator, rights scope, and immutable asset/version reference.
- Do not infer that display permission includes transformation, caching, replication, redistribution, or commercial use.

CreatorNetwork coordination should establish whether it currently supports authoring/composition, ingest, publication, rights metadata, and media delivery separately. The Pages consumer must be able to use a versioned media asset without taking an unnecessary dependency on CreatorNetwork's runtime.

## Accessibility and user control

- Always offer **Skip / Explore now** and a replay option.
- Respect the user's reduced-motion preference; use restrained cuts/fades instead of camera movement when requested.
- Do not rely on sound, color, animation, or visual effects alone to communicate meaning.
- Keep captions readable and synchronized with narration.
- Make controls keyboard reachable, labelled, and visible.
- Provide a pause/stop path for moving scenes and audio.
- Ensure the experience remains usable at narrow viewport sizes and with touch input where supported.
- Avoid forced full-screen, pointer lock, or persistent audio without an explicit user action.

## Destination declaration

A destination should publish a small machine-readable declaration alongside its authored assets. The exact schema can evolve after the first pilots; the following fields define the minimum semantic contract:

| Field | Meaning |
|---|---|
| destinationId | Stable StoryBuilder destination identifier |
| repository | Owning repository |
| sourceRevision | Exact source SHA represented by the experience |
| purpose | Plain-language package purpose |
| ownership | What this package owns and what it does not |
| beats | Ordered opening scenes, captions/narration, and referenced assets |
| proof | Evidence references and claim classifications |
| interactionMode | first-person, point-and-click, or a declared domain-specific mode |
| controls | Inputs, help text, and accessibility alternatives |
| audio | Optional versioned media references, cue roles, rights, and attribution |
| accessibility | Skip, replay, reduced-motion, captions, mute, pause, keyboard/touch behavior |
| handoffs | Related Workshop destinations and return-to-atlas route |

The declaration describes the experience. It does not certify the source, prove the assets are hosted, or authorize deployment.

## Static Pages versus hosted runtime

A static Pages site can deliver a cinematic and an exploration mode when all required scene assets and interaction logic run safely in the browser. It may use authored fixtures or deterministic browser-side teaching models, clearly labelled as such.

A hosted runtime is required when the experience depends on server-side state, protected media, privileged device access, multi-user coordination, authoritative simulation, or capabilities not available in the browser. The Pages surface may introduce and link to that host, but must identify the handoff and its requirements.

Always report these states separately:

1. source implemented;
2. exact-revision build/tests verified;
3. Pages artifact assembled and inspected;
4. publication authorized and deployment completed;
5. public route observed;
6. runtime behavior independently exercised.

## Pilot sequence

1. **Shared handoff prototype in StoryBuilder:** opening beats, skip/replay, accessibility, destination declaration, and return-to-atlas semantics. Use clearly authored placeholder media only.
2. **FPS pilot — FSM_Dungeon:** reuse its existing first-person browser expedition as the movement/control foundation; add the cinematic as a separate opening phase. Keep authored inhabitants distinct from SURPS identity/behavior and keep Renderer → Visualize integration claims evidence-bound.
3. **Point-and-click RPG pilot:** select a destination whose actual domain is better expressed through avatar movement; prove click-to-move, path feedback, keyboard alternatives, and handoff. Do not select a repository solely to fill a matrix.
4. **Audio pilot with CreatorNetwork:** prove one original, rights-declared music/ambience asset and one interaction cue end-to-end, including user-initiated browser playback, attribution, versioning, and a silent fallback.
5. **Scale by evidence:** only after these pilots are accepted should the declaration and asset workflow be generalized to other repositories.

## Publication and safety boundary

A successful cinematic build is not permission to publish. Repository Pages workflows must continue to require their existing explicit human deployment gate. No automatic merge, release, package publication, deployment, credential change, or branch deletion is part of this contract.

## Player synopsis before first play

For an interactive destination, the cinematic opening is also the player's briefing. It must finish (or be skipped) before the experience asks the visitor to perform its first meaningful gameplay action. This is a required information handoff, not a requirement to lock the visitor into a timed movie.

The synopsis must answer, in plain language:

1. **Where am I?** Name the place, instrument, or situation the visitor has entered.
2. **What is happening?** Give the immediate premise and why it matters, without requiring prior repository knowledge.
3. **What am I here to do?** State the objective, experiment, or kind of activity; avoid spoilers that would undermine discovery.
4. **How do I begin?** Preview the actual controls and identify the first meaningful action.
5. **What is real here?** Distinguish implemented/verified behavior from illustrative staging, simulation, and planned capabilities.

The final beat must provide an explicit **Begin / Explore** handoff. The player should never have to infer whether the cinematic is still in control or whether gameplay has begun. If the visitor skips the opening, the same essential synopsis and controls must remain available in an accessible briefing/help surface before the first required action.

### Required visitor controls

- **Skip / Explore now** is available immediately; no forced wait or unskippable sequence.
- **Replay synopsis** is available after handoff.
- Captions or equivalent text carry all essential narration; the silent path is complete.
- Reduced-motion presentation avoids forced camera travel, flashing, and disorienting transitions.
- Keyboard focus remains usable; the visitor can pause, leave, and return without losing access to the briefing.
- Audio never starts without an intentional visitor gesture and is never required to understand the objective.

### Authored content and host boundary

The destination repository supplies the factual premise, objective, controls, first action, and evidence classification. StoryBuilder coordinates the shared beat grammar and authored continuity. The host/runtime owns cinematic playback, input focus, and the actual transition into gameplay. A StoryBuilder manifest can describe the authored beats; its presence alone does not prove that a host played them or that gameplay is ready.

For **The Observer's Edge**, the synopsis should establish the orbital observatory, explain that observer distance/focus changes representation detail, show one grounded example of approaching or refocusing on an object, then preview the actual available controls and hand off. It must not portray CPU fixtures or software-Vulkan pixel evidence as live telemetry or a production world feed.
