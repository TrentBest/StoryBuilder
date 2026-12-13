# Repository Cinematic and Navigation Contract

**Status:** Proposed shared experience contract  
**Owner:** StoryBuilder (narrative and coordination); each repository owns its implementation  
**Applies to:** The Singularity Workshop repository Pages experiences  
**Branch:** `development`

## 1. Purpose

Every repository should introduce itself through a short, purposeful cinematic and then invite the visitor into an explorable experience. The cinematic communicates what the repository is for; the interaction model lets the visitor learn its purpose by doing something meaningful.

This contract establishes shared visitor expectations without forcing repositories into identical scenes, art direction, controls, or technical implementations.

StoryBuilder coordinates the narrative grammar and records the contract. It does not own another repository's runtime, rendering, input system, or technical roadmap.

## 2. Repository-specific cinematic

Each repository authors its own opening. It must communicate that repository's actual purpose, not merely display an ecosystem logo or generic animation.

### Recommended sequence

Target approximately 20–45 seconds, with a clear beginning and a deliberate handoff into exploration:

1. **Threshold:** establish a place, question, problem, or situation that belongs to the repository.
2. **Reveal:** show the capability or subject the repository exists to address.
3. **Demonstration:** present one meaningful transformation, experiment, or result. Distinguish live behavior from deterministic illustration or concept art.
4. **Identity:** state the repository name and a concise purpose statement.
5. **Invitation:** hand control to the visitor and introduce the selected navigation model.

A repository may use fewer or more beats when its subject calls for it. The sequence is guidance, not a rigid storyboard.

### Playback and accessibility

- Provide Skip and Replay controls. Never trap a visitor in the opening.
- The opening must work without sound. Captions or equivalent text communicate any essential spoken information.
- Respect reduced-motion preferences and avoid flashing or disorienting camera movement.
- Do not autoplay audio. Sound begins only after an intentional visitor action or a browser-permitted interaction.
- Preserve a clear route to the repository's purpose, current status, evidence, and primary interaction.
- Support narrow screens, keyboard navigation, and touch where the host supports them.
- The cinematic is an introduction, not evidence that the depicted capability is implemented.

### Creative and technical ownership

- StoryBuilder coordinates the purpose statement, story beats, and continuity with the Workshop.
- The repository owner supplies technical truth, domain subject matter, and approval of its portrayal.
- CreatorNetwork may supply approved music and sound assets when its publication, rights, and delivery capabilities support the intended use. Do not claim composition or playback integration until provider-backed behavior is verified.
- Visualize owns visualization capabilities and their semantic scene inputs; Renderer owns rendering representations and rendering behavior. A Pages scene must not claim either integration merely because it resembles their intended output.
- The repository's own build and Pages workflow remains authoritative for its artifact and deployment gate.

## 3. Spatial 3D immersion baseline

The Workshop's target public experience is a **spatial, immersive 3D environment**, not a conventional landing page with a decorative science-fiction theme. Each repository should open directly into a place or instrument that expresses its own domain. Its first cinematic should reveal what the repository does, show a source-backed capability, and hand control to the visitor.

The shared baseline is:

- **3D first:** use a navigable spatial scene as the primary visitor environment. A static illustration, CSS orbit, 2D dashboard, or scrolling explainer may support the experience but is not the completed target.
- **FPS by default where spatial locomotion is meaningful:** WASD / arrow movement, look, and left-click interaction should be the common starting grammar. A repository may use a cockpit, tabletop, node instrument, or direct manipulation as its in-world interaction when walking would add no learning value.
- **Diegetic interfaces:** status, evidence, help, documentation, controls, and repository connections should appear as instruments, projections, terminals, archives, signs, or other objects belonging to the environment. Keep conventional accessibility controls available without making them the visitor's primary mental model.
- **Domain-specific spectacle:** the opening must demonstrate the actual repository domain. Do not reuse a generic space corridor for every repository.
- **Agency quickly after spectacle:** provide Skip / Explore now immediately, then let visitors inspect, experiment, create, save, and continue to a relevant destination.
- **Honest rendering ownership:** StoryBuilder coordinates story and handoffs. Renderer owns rendering representations; Visualize owns visualization and scene execution backends; the repository owns its domain data and proof. A page must not claim a Renderer or Visualize integration until its actual contract and runtime path are verified.
- **Progressive capability:** where a repository cannot yet provide a true 3D runtime, label the current scene as a prototype or illustrative presentation and record the missing implementation. Do not silently downgrade the ecosystem target to a conventional website.

The browser is a delivery surface, not the product metaphor. A 2D panel is welcome as a diegetic instrument inside the 3D environment; it should not replace the environment.

## 4. Shared navigation models

Each repository selects a primary navigation model that suits its environment. The models share consistent interaction intent, but they are not interchangeable implementations.

### FPS / first-person

| Input | Expected intent |
|---|---|
| W / A / S / D | Move forward, left, backward, right |
| Arrow keys | Equivalent movement fallback |
| Mouse movement | Look / aim when the experience supports pointer capture |
| Left click | Interact with the focused or selected object |
| Escape | Release pointer capture or close the active interaction layer, where applicable |

The experience must communicate when pointer capture is active and provide a keyboard-accessible way to reach important interactions. Do not require pointer capture merely to read status, navigate menus, or use accessible controls.

### RPG / point-and-click

A left click on the world expresses a movement intention:

1. Resolve the clicked world position.
2. Determine the closest reachable destination using the active navigation representation.
3. Move the avatar toward that reachable destination; do not teleport it.
4. If the click resolves to an interactable, resolve its valid interaction position (the initial interaction position) and move as close as the navigation and interaction rules allow.
5. Trigger the interaction only when the avatar reaches a valid interaction range and the interaction remains valid.
6. If no path exists, communicate that the destination is unreachable rather than pretending movement or interaction succeeded.

The interaction position belongs to the interactable's interaction contract, not necessarily its visual center or the raw click coordinate. Multiple valid interaction positions may be selected by reachability and approach direction.

### Shared rules

- Make the active navigation model discoverable before the first required action.
- Provide visible feedback for movement intent, selected targets, blocked paths, and successful interactions.
- Keep interface controls usable without moving the avatar.
- Do not let decorative overlays intercept world input unexpectedly.
- Keep keyboard and touch alternatives available for essential actions.
- Respect pause, focus loss, and reduced-motion behavior.
- Keep movement, collision, reachability, and interaction authority in the owning experience/runtime. A Pages presentation must label simplified or illustrative movement honestly.

## 5. Cross-repository continuity

A visitor should recognize the Workshop without confusing one repository for another.

Every destination should provide:
- a clear repository identity and purpose;
- a consistent way to return to the Workshop front door;
- a visible route to current status and source evidence;
- contextual links to genuinely complementary destinations;
- a short explanation of why a cross-repository handoff is relevant.

Navigation is not integration. A link, shared visual style, cinematic asset, or common input convention does not establish a package dependency or runtime connection.

## 6. StoryBuilder coordination record

For each participating repository, StoryBuilder should maintain or link a concise record containing:

- repository and accountable owner;
- purpose statement and intended visitor;
- cinematic premise and beat outline;
- chosen navigation model (FPS, RPG, or an explicitly justified alternative);
- live, simulated, illustrative, and planned elements;
- media sources and rights/provenance status;
- implementation owner and relevant source/test evidence;
- Pages build and deployment evidence;
- accessibility and input verification;
- unresolved decisions and next handoff.

StoryBuilder may propose a narrative or shared contract change. The owning repository validates technical claims and implements its own experience. Do not overwrite another repository's Pages, source, README, or roadmap merely to create visual uniformity.

## 7. Acceptance checks

A repository experience is ready for visitor review when:

- [ ] Its opening explains the repository's real purpose.
- [ ] Skip and Replay work.
- [ ] Essential meaning is available without audio.
- [ ] Reduced-motion and keyboard paths are respected.
- [ ] The selected navigation model is clearly introduced.
- [ ] FPS movement and interaction, or RPG movement/pathfinding/interaction, behave as described—or are explicitly labelled as a prototype.
- [ ] Visitors can identify current build/test status and inspect source evidence.
- [ ] Illustrative content is not presented as live system behavior.
- [ ] The visitor can return to the Workshop and discover a relevant next destination.
- [ ] The repository's own validation passes on the exact source revision being presented.

A successful Pages build proves only that the Pages artifact was assembled and validated by that workflow. It does not, by itself, prove runtime controls, cinematic playback, media rights, rendering quality, or integration with another repository.

## 8. Initial pilot strategy

Use one representative experience to validate each navigation model before asking every repository to implement both:

- **FPS pilot:** FSM_Dungeon is the candidate for first-person exploration.
- **RPG pilot:** choose a repository/scene with a traversable world and meaningful interactables; validate click-to-move, reachable interaction positions, and blocked-path feedback.
- **Cockpit candidate:** raWWar may use a domain-specific control scheme where piloting is the actual product experience; do not force it into generic FPS or RPG controls.

The pilots validate the shared contract. They do not make the pilot repository the owner of another repository's input or rendering technology.

---

**Shared promise:** every repository introduces its own purpose, then gives the visitor a meaningful way to explore it.
