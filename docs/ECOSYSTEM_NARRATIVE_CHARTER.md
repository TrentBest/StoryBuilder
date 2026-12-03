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
| Data and persistence | FSM_Serialization, DataWarehouse | Preserve, organize, and retrieve structured state |
| Application and interaction | AnyApp, WebApp, WebPage, GUI | Turn capabilities into usable applications and interfaces |
| Visual expression | Renderer, Visualize, GUI.SVG | Present structured information and create visual experiences |
| Creation and authorship | StoryBuilder, SURPS, Workshop, Gestures, SFX Studio | Author worlds, rules, interactions, and creative assets |
| Intelligence and participation | Hermit, SingularityBot, ServerApp | Build agents and interactive systems with bounded responsibilities |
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
