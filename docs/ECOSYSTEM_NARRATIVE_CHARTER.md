# Ecosystem Narrative Charter

**Status:** Proposed coordinating charter  
**Owner:** StoryBuilder  
**Applies to:** The Singularity Workshop repositories and their public Pages experiences  
**Branch:** `development`

## 1. The one story

The Singularity Workshop is an ecosystem of instruments for creating, operating, and evolving software and interactive experiences.

Its public story is:

> **From dependable foundations to worlds people can build and inhabit.**

The ecosystem begins with reliable state, data, execution, and composition. Those capabilities become applications, authoring instruments, simulations, intelligent agents, and complete experiences. CiAi provides evidence-led development and governance so the system can be improved without confusing automation with authority.

This is not a claim that every capability is complete today. It is the direction that connects the work.

A visitor should understand that the repositories are independent products and technologies that can work together—not one monolithic application and not a collection of unrelated experiments.

## 1A. The creator's promise

The Workshop exists to reduce the cognitive friction between a person's creative intention and a finished, shareable digital work. StoryBuilder is intrinsic to this purpose: it helps creators express, structure, compose, adapt, present, and experience what they want to make. It is not limited to prose or conventional narrative media.

The creative domain includes (without implying every output pipeline is already implemented) books, comics, scripts, plays, performances, music, sound, films, animation, games, simulations, interactive installations, virtual places, educational experiences, and other digitally expressible works. A creator should be able to begin with an intention rather than first learning the implementation details of a particular medium.

The Workshop should make the creative process discoverable through diegetic tooling: the visitor encounters instruments in the context of the work they help create. A creator can inspect a working example, copy an editable starting point, modify it, combine it with other instruments, and build a distinct work. Public experiences should repeatedly make this invitation concrete: **you can create this too**. Copy-and-modify is a product pathway, not merely a slogan; examples should identify their source, license/permission, dependencies, and the smallest useful next step.

### Creation, presentation, and the Experience container

Keep three concepts distinct:

- **Creative work / story:** the authored content, meaning, rules, events, expression, and continuity. A story may be expressed in several media without duplicating its canon.
- **Experience:** the container and runtime context in which one or more works are presented, explored, performed, or played. Experiences can contain nested Experiences. A nested Experience may itself host multiple stories or modes.
- **Presentation / medium:** one portrayal or delivery of a work, such as a manuscript, performance, film, score, game session, simulation, or interactive scene.

The same work may be read, watched, heard, performed, played, or explored. The Experience determines the context and available interactions; it must not be confused with the work itself or with a spatial Place in a fictional world.

### The wider world as creative material

The long-term direction is to let the ecosystem ingest, preserve, describe, and recreate increasingly broad aspects of the real world as digital material. This includes historical and obsolete experiences: for example, a creator might stage a faithful dial-up modem connection as a foreground interaction, or preserve its sounds and rituals as ambient background detail inside a larger experience. Such recreations must distinguish captured evidence, authored interpretation, simulation, and live physical integration. This is a long-term direction, not a claim that universal world ingestion already exists.

### Creator-first economics

The Workshop's intended economic model is to help creators retain more of the value they generate. Any platform fee or transaction share should be transparent, nominal, fair, and sufficient to sustain operations and a reasonable return—not extractive by default. The exact rate, payment flows, legal obligations, taxes, refunds, chargebacks, creator rights, and marketplace safeguards require explicit product and operational decisions; this charter does not declare those mechanisms implemented or authorize financial activity.

The design test is whether the ecosystem makes it easier for creators to make, distribute, reach audiences, and earn from their work without unnecessary platform friction or disproportionate intermediary costs.

### The ecosystem grows through creators

The Workshop's reach should grow through distinct, excellent Experiences made by many creators, not merely through more repositories or more page views. Each destination should help visitors discover both what its instrument does and what they could make with it. A successful journey leaves a visitor with curiosity, a practical starting point, and confidence that the same creative power is available to them.

## 2. The visitor's journey

The ecosystem story has six connected movements:

1. **Establish trust.** Deterministic state, data, serialization, execution, and testable contracts make dependable systems possible.
2. **Compose capability.** Reusable packages, bundles, services, and application hosts turn individual technologies into working systems.
3. **Give capability form.** Interfaces, rendering, visualization, media tools, and authoring environments make systems usable by people.
4. **Add intelligence.** Agents and AI-assisted workflows interpret context and propose or perform bounded actions.
5. **Create experiences.** Games, simulations, stories, worlds, and creator tools demonstrate what the instruments make possible.
6. **Keep improving responsibly.** CI, CiAi, provenance, policy, and human approval make change observable and governable.

These movements are a narrative map, not a strict dependency graph. Actual dependency and ownership claims must come from repository manifests, project references, tests, and verified integration evidence.

## 3. Repository identity is not homogenized

Every repository keeps its own name, visual motif, domain vocabulary, technical documentation, and product promise.

Every repository's Pages experience must answer:

- **What is this?** A concise identity and category.
- **Why does it exist?** The real problem or opportunity it addresses.
- **Who benefits?** The developer, creator, operator, player, or organization it serves.
- **What can I do with it?** Concrete workflows and outcomes.
- **What works now?** Demonstrations and evidence tied to the current source.
- **What is next?** Honest boundaries, not implied completion.
- **Where does it fit?** A small number of meaningful links into the wider Workshop.

The commonality is the visitor journey, quality bar, interaction grammar, and ecosystem navigation—not identical product pages or interchangeable marketing copy.

## 4. Pages experience contract

Pages should feel like entering an instrument, station, studio, lab, archive, or other fitting environment—not reading a repository README in a browser.

The shared experience pattern is:

1. **Arrival / identity:** a strong opening, repository identity, and one-sentence promise.
2. **Status / trust:** immediate build, test, Pages, and relevant readiness evidence, with exact source/run identity where available.
3. **Demonstration:** the shortest useful proof of the product's distinctive capability.
4. **Use cases:** what a visitor can accomplish and why they would choose this tool.
5. **Connections:** contextual links to the upstream, downstream, or complementary Workshop instruments.
6. **Departure / invitation:** a clear next action—try, install, build, contribute, inspect evidence, or explore a related instrument.

Prefer a focused cockpit or scene with deliberate transitions, panels, maps, cards, living diagrams, and progressive disclosure. Avoid defaulting to a long scrolling article. Make the experience responsive, keyboard-accessible, readable, and respectful of reduced-motion settings. Sound and voice may enrich an experience but must never be required to understand or operate it.

The first visible screen should establish identity and useful status quickly. A visitor should not have to hunt through decorative animation to discover whether the build is passing or what the product does.

## 5. Evidence and truth contract

The ecosystem's credibility depends on precision.

- Label capabilities as **implemented**, **partially implemented**, **planned**, or **unverified** where that distinction matters.
- Tie implementation claims to source, tests, documentation, or workflow evidence.
- A successful Pages build proves the Pages artifact was built; it does not prove every product feature works.
- A green CI run proves only the checks that actually ran against its exact source commit.
- A dependency relationship is not an integration proof. Show the project reference, package contract, test, or runtime evidence.
- Distinguish source builds from published package consumption.
- Never present illustrative SVGs, mock data, or concept art as live runtime state.
- Never imply that a planned capability, future host, or neighboring repository is already integrated.
- Preserve each repository's authority over its implementation and release readiness.

## 6. Initial narrative map

This is a starting orientation, not an exhaustive inventory or a replacement for machine-readable dependency manifests.

| Narrative role | Example repositories / systems | Visitor promise |
|---|---|---|
| State and deterministic behavior | FSM_API | Model and execute explicit state transitions |
| Composition and system boundaries | FSM_COS, MicroBundleDomain | Compose independent capabilities without collapsing their ownership |
| Remote capability exchange | FSM_REST | Describe and observe reusable REST operations while domain owners retain remote application meaning |
| Bounded construction journey (candidate) | ConstructorBots — Execution / Fabrication Yard | Investigate how a declared construction specification becomes an inspectable artifact; FSM_Execution retains general workflow execution authority; the domain contract and first vertical slice remain unaccepted |
| Private operator control plane | The (private) | Inspect and govern the repository estate behind the public Workshop; not a visitor destination or an implied execution/deployment authority |
| Data and persistence | FSM_Serialization, DataWarehouse | Preserve, organize, and retrieve structured state |
| Application and interaction | AnyApp, WebApp, WebPage, GUI | Turn capabilities into usable applications and interfaces |
| Visual expression | Renderer, Visualize, GUI.SVG | Present structured information and create visual experiences |
| Creation and authorship | StoryBuilder, SURPS, Workshop, Gestures, SFX Studio | StoryBuilder composes narrative canon, history, and campaigns; SURPS supplies reusable roleplaying ontology, rules, sourcebooks, and adapters; the other studios contribute their owned creative capabilities |
| Intelligence and participation | Hermit, SingularityBot | Build agents and interactive systems with bounded responsibilities |
| Operations and hosting | ServerApp | Turn approved server-role intent into observable, governed hosted capabilities with bounded lifecycle and persistence |
| Simulation and experiences | Physics, raWWar, FSM_Dungeon, SimpleDemos | Demonstrate systems in action through tangible experiences |
| Governance and delivery | CiAi and ADP | Verify changes, coordinate development, and preserve human authority |

Repository placement can change as capabilities mature. StoryBuilder coordinates the narrative map; it does not unilaterally redefine another repository's technical ownership.

## 7. Cross-repository coordination protocol

StoryBuilder maintains the shared narrative and Pages experience contract.

For each participating repository:

1. Read its current `development` documentation, source, workflows, manifests, and Pages implementation before proposing a story.
2. Identify its product promise, primary visitor, demonstrated capability, dependencies, and honest limitations.
3. Ask its owning workstream to validate any interpretation of implementation or roadmap.
4. Propose a concise page narrative and the links needed to connect it to the wider Workshop.
5. Keep technical corrections in the owning repository. Keep ecosystem-wide narrative rules here.
6. Reconcile cross-links and shared language after the owning repository's changes are visible.
7. Recheck claims against the exact current source and workflow evidence before presenting them as verified.

Do not overwrite another repository's README, Pages, architecture, or roadmap merely to make the story look uniform. Coordinate through explicit proposals, issues, or pull requests and preserve the repository owner's authority.

## 8. Governance boundaries

- Follow the Sith branch policy: `development` is active work; `master` is the published/released immutable state. Do not create arbitrary parallel release/version shapes.
- Do not publish packages, create releases, deploy manually, delete branches, force-push, or alter secrets as a side effect of narrative work.
- Pages deployment remains an Actions/CiAi workflow responsibility and must follow that repository's verified deployment contract.
- Keep credentials and privileged setup out of the narrative workflow.
- Evidence precedes authority: a build, agent proposal, or generated artifact does not authorize a privileged action.
- When a product claim cannot be verified, say so and identify the evidence needed.

## 9. StoryBuilder's own responsibility

StoryBuilder is both a product in the Workshop and the coordinator of this narrative.

As a product, it helps people create and run stories: characters, places, scenes, campaigns, continuity, manuscripts, and publications. Its fictional setting is a demonstration, not a requirement for adoption.

As coordinator, it maintains:
- this ecosystem narrative charter;
- the cross-repository narrative map and vocabulary;
- a record of each repository's visitor promise and Pages status;
- coordination proposals and unresolved ownership questions;
- evidence-backed consistency between the ecosystem story and each product's actual state.

The coordination role must never turn StoryBuilder into the technical authority for the other repositories.

## 10. First coordination priorities

1. Establish this charter as the shared narrative reference.
2. Audit the current Pages experiences against the arrival/status/demo/use-case/connections/departure contract.
3. Prioritize repositories with missing, stale, or conventional README-like Pages experiences.
4. Coordinate each repository's product story with its owning workstream and StoryBuilder's shared map.
5. Ensure every public experience has immediate status evidence and at least one real, runnable or inspectable proof.
6. Maintain a compact ecosystem navigation map that helps visitors move between complementary instruments without overwhelming them.
7. Revisit the map as actual dependencies and verified integrations change.

---

**The promise:** each instrument stands on its own, and together they make more possible than any one instrument could alone.

## 11. Canonical coordination index and destination truth

StoryBuilder issue [#21 — Shared coordination index / unified Workshop universe](https://github.com/TrentBest/StoryBuilder/issues/21) is the coordination entry point for the cross-repository story. This charter defines the rules; issue #21 tracks the active destination map, handoffs, and unresolved coordination.

The canonical visitor journey is:

1. **WebPage — The Workshop front door:** establish the overall identity and offer a small number of meaningful entrances.
2. **StoryBuilder — The Archive:** explain the shared world, preserve continuity and provenance, and orient the visitor to the instruments, including the distinct SURPS roleplaying system.
3. **Domain destinations:** visit the relevant city, studio, service, application, or laboratory. Each destination remains responsible for its own technical truth.
4. **Gauntlet — The proving grounds:** inspect demonstrations and challenge claims with observable behavior.
5. **CiAi — The evidence and governance layer:** inspect build, test, policy, and approval evidence that supports responsible change.
6. **Return to the Workshop:** preserve orientation and make the ecosystem feel like one connected place rather than a chain of unrelated sites.

This is a visitor route, not a mandatory sequence and not a dependency graph. A visitor may enter at any destination and should always be able to understand where they are and how to return.

### Navigation is not integration

A Pages link establishes discoverability only. It does not establish a package dependency, runtime connection, shared data contract, or tested integration. Those claims require evidence from the owning repositories: project/package references, explicit contracts, tests, or runtime demonstrations tied to identifiable source revisions.

Every destination record should distinguish:
- **Owner:** the repository or workstream accountable for its implementation and technical claims.
- **Narrative role:** why the destination exists in the Workshop story.
- **Canonical route:** the confirmed public Pages destination, if one exists.
- **Source:** the repository and relevant issue, documentation, or implementation reference.
- **Readiness:** one of the status terms below, with evidence and a checked revision where available.
- **Handoff:** the next destination or owning workstream, without implying technical integration.

### Shared status vocabulary

Use these terms consistently across StoryBuilder's register and public narrative:

- **Implemented:** the capability or destination exists in the identified source revision and has direct supporting evidence.
- **Partial:** a real portion exists, but a material part of the described capability or visitor journey is absent.
- **Planned:** an accepted intention or coordinated work item exists, but the capability is not yet implemented.
- **Unverified:** a claim or destination is known or visible, but current source or execution evidence has not been checked.

A green Pages workflow is evidence that the site artifact built; it is not proof that every linked destination is live, current, or integrated. A status must never be upgraded solely because a link was added.

The destination register is a narrative index. It must not become a competing dependency manifest or silently take ownership of another repository's roadmap.



## 12. Experience-first scene contract

**A Workshop Pages destination is an experience, not a webpage.** Treat the browser as the visitor's window into a place, instrument, or unfolding event. Conventional website structure may provide accessibility and fallback, but it must not define the visitor's mental model.

Each repository chooses a setting that expresses its actual technology. The shared scene grammar is:

The repository-specific opening cinematic and FPS/RPG navigation conventions are specified in the [Repository Cinematic and Navigation Contract](REPOSITORY_CINEMATIC_AND_NAVIGATION_CONTRACT.md). That contract complements this charter: StoryBuilder coordinates the narrative and visitor expectations; each repository owns its implementation and technical truth.

1. **Threshold:** establish where the visitor has arrived, what they can do here, and how to return to the Workshop. Do not begin with a README-like explanation.
2. **Encounter:** let the visitor see or try the distinctive capability in its natural context. The first meaningful interaction should reveal the product's purpose.
3. **Understanding:** progressively expose what happened, why it happened, which domain records or algorithms caused it, and which repository owns each part.
4. **Experiment:** provide safe, bounded controls to alter inputs, rules, parameters, choices, or authored content and observe the consequences. Prefer a real implementation path; label deterministic fixtures and illustrative models honestly.
5. **Adaptation:** show how a creator or developer can take the capability, configure it, extend it, combine it with other Workshop instruments, and apply it to a different intention. Give a concrete starting point, not merely a source link.
6. **Passage:** offer a diegetic transition to a complementary destination. Preserve the sense of place, explain why the next instrument is relevant, and provide a clear return route.

A scene should teach in layers rather than dump all documentation at once. Keep the visitor oriented: current place, available actions, relevant status/evidence, and a way back must remain discoverable. Keyboard, touch, responsive layout, readable contrast, and reduced-motion support are part of the experience, not optional polish. Sound, voice, cinematic transitions, and animation may enrich the scene but never gate comprehension or operation.

### Learning outcomes are the acceptance test

For every destination, its owning repository should be able to answer:

- What did the visitor experience or change?
- What did that reveal about the technology?
- Why does this capability exist, and what problem does it solve?
- Which parts are implemented, illustrative, partial, or planned?
- What can the visitor now modify, reuse, compose, or build?
- What is the next meaningful place to explore, and why?

A visually impressive scene that does not teach or invite creation is incomplete. A technically accurate catalogue that offers no encounter or experimentation is also incomplete.

### Cross-repository passages

The visitor may cross a repository boundary without experiencing a narrative reset. Use contextual destination names, consistent Workshop identity, shared arrival/return affordances, and a short explanation of the connection. Do not require a single-page application, shared JavaScript runtime, common visual theme, or direct package dependency to achieve continuity. Each repository remains independently buildable, deployable through its approved gate, and authoritative for its own technology.

For example, **FSM_Dungeon — The Descent** should feel like entering an underground expedition. The visitor explores, examines formations and passages, changes a bridge or other safe world condition, observes how traversability/objectives respond, and then opens an in-context explanation of the Dungeon domain, SURPS inhabitants, Physics, Renderer, and Visualize boundaries. The teaching experience must distinguish authored teaching geometry from authoritative generated world facts, and browser presentation from verified Renderer/Visualize output. The visitor should leave understanding how to create or adapt an underground environment—not merely having toured a decorative cave.
