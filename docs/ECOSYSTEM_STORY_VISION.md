# The Singularity Workshop: An Ecosystem Story

**Review draft — 3 December 2026**  
**Status:** Aspirational narrative and architectural synthesis; not a claim that every described capability is implemented or deployed.  
**Narrative authority:** StoryBuilder.  
**Public entry:** WebPage.  
**Implementation and evidence authority:** The repository that owns each capability.

---

## The invitation

Imagine arriving at a place that does not behave like a conventional software company's website.

There is no long corridor of marketing pages asking you to believe a list of promises. Instead, there is a Workshop: a living environment of studios, laboratories, libraries, classrooms, cities, ships, games, instruments, and machines. Each door leads somewhere you can explore. Some doors open into working tools. Some reveal experiments. Some lead to a story, a simulation, or a technical demonstration. Others lead to the evidence that explains exactly what is real today, what remains incomplete, and what is being attempted next.

The Workshop is not one monolithic application. It is an ecosystem of independently owned capabilities that can be composed into experiences. Its central proposition is that software should be understandable by entering it, using it, inspecting it, and tracing its claims back to reproducible evidence.

The visitor is not merely a customer looking at screenshots. The visitor becomes an observer, participant, creator, student, operator, or investigator.

The Workshop's promise is not that every room is finished. Its promise is that every room should tell the truth about its state, show what it can do, and provide a path toward the next useful thing.

## One world, many doors

The public journey begins at **WebPage**. It is the front door and guide: it explains why the Workshop exists, who it serves, what problems it addresses, and where a visitor should go next. It should make the value understandable before asking visitors to understand the architecture.

From there, **StoryBuilder** provides the narrative and continuity layer. It is the archive, map room, world atlas, and authoring instrument. It connects places, people, institutions, histories, scenes, campaigns, and experiences into a coherent universe. It records the difference between an established fact, an authored proposition, an in-world account, an observer's interpretation, and an unresolved question.

The Workshop's world is deliberately larger than any single repository. A repository is not automatically a fictional place, and a fictional place is not automatically a software dependency. A place becomes part of the shared canon through deliberate authorship and review. A capability becomes part of the technical architecture through explicit, verifiable contracts. The map may connect things that the dependency graph must not pretend are coupled.

The visitor should be able to move naturally from the public invitation, into the archive, through a chosen question or story, into the specialist destination that can answer it, and back again. The experience should feel like one connected world, not a collection of unrelated project sites.

## The Workshop as a system of institutions

The Workshop contains institutions with different responsibilities.

### The foundry: deterministic state and execution

At the foundation is the finite-state-machine family. **FSM_API** supplies the state-machine API and its compact, integer-oriented execution model. **FSM_Execution** owns orchestration and execution lifecycle concerns. **FSM_COS** explores compute-oriented operating-system and performance foundations. Serialization, REST, neural-network, and integration repositories extend particular boundaries.

These are not merely libraries to list in a catalog. They are the machinery that lets experiences express behavior as explicit state, transitions, and governed execution. The Performance Laboratory, including **FSM_API_Benchmark** and other benchmark repositories, should let visitors inspect measured results rather than rely on adjectives such as fast, lightweight, or scalable.

A benchmark is meaningful only with its workload, environment, revision, method, and limitations attached. A chart without provenance is decoration, not proof.

### The archive and the language of things

**Ontology** explores explicit models and meaning: what a thing is, how it relates to other things, and which statements can be made about it. **MicroBundleDomain** defines portable capability identity and composition boundaries. **MicroBundleRepository** concerns storage, identity, and retrieval. **MicroBundleIngestor** handles the path from incoming material to validated bundles.

These responsibilities form a chain, not a single undifferentiated repository. Ingestion is not execution. A stored artifact is not automatically trusted. An ontology is not a story merely because it contains named entities. Each boundary should be inspectable and independently testable.

The **Ontology Archive** should make these ideas approachable through concrete examples: inspect a concept, follow its relationships, see the source model, and distinguish authored semantics from runtime behavior.

### The instruments: rendering, visualization, and interaction

**Renderer** turns semantic or scene information into rendering work. **Visualize** provides visualization and execution pathways, including the work toward real device-backed GPU output. **GUI** provides interaction surfaces and controls. **FSM_UserIO** defines platform-neutral human input/output and semantic interaction contracts, including boundaries for audio capture and other human-facing capabilities. It must remain distinct from workflow execution, which belongs to FSM_Execution. **Gestures** explores embodied input and movement.

Together they are intended to make the Workshop visible and usable across hosts and devices. The architectural direction is a pipeline, not a set of competing renderers: a domain describes what it means; rendering and visualization manifest it; GUI and gesture systems let a person observe and act.

A screenshot, a CPU reference image, a simulated GPU result, and a pixel capture from a real device are different evidence classes. The experience must label them honestly. The ambition is high-fidelity, responsive, living environments—not a claim that every current demonstration already reaches that ambition.

### The world engine: physics and places

**Physics** is the laboratory for deterministic physical models and experiments: motion, collision, fluids, atmosphere, weathering, thermal behavior, and other phenomena. **SingularityCity** is a world destination whose identity, places, and history require City-owned source material and StoryBuilder continuity review. **raWWar** explores spacecraft, planetary approach, combat, and other simulation experiences.

A visitor might begin with a story about a distant world, enter a City or planetary destination, and then inspect the Physics experiment that supports a visible phenomenon. The world is the experience; the model and its evidence explain how much of that experience is currently simulated, measured, or still aspirational.

A cinematic presentation must never be mistaken for a validated physical model. Determinism, numerical validity, and visual fidelity are separate questions.

### The experience studios

**Experiences** is the composition and catalog space for playable or interactive experiences. It should let one underlying experience have multiple manifestations—browser, desktop, VR, or another host—without confusing the manifestation with the experience's identity or source.

**Workshop** is the visitor-facing idea of a place where capabilities are combined into useful things. It should not become a second source of truth for every domain. Instead, it should provide an approachable route into the specialist studios and show how their capabilities compose.

**SimpleDemos** is the demonstration gallery: small, direct proofs that let a visitor understand one capability quickly. **FSM_Dungeon** is an example of a more immersive, game-like learning environment, where concepts can be explored through play rather than only read about.

A demo should answer a question. It should state what is interactive, what is simulated, what data is fixed, what services are live, and what repository owns the behavior.

### The built environment and information fabric

The Workshop's ambitions are not limited to games, simulations, and digital worlds. A second important frontier is the built environment: buildings, infrastructure, project information, families, parameters, schedules, and the many applications that must work with the same underlying data.

**SingularityWarehouse** carries this thread from its BIM/AEC origins toward a broader data fabric: information should remain the asset, while models and applications are views or consumers of that information. Its relationship to **DataWarehouse** must be described carefully; the similarly named repositories are separate projects with their own source, contracts, and maturity. The public story should explain their distinct responsibilities rather than imply they are one product.

**TheForge** is a broader development and architectural foundation that connects data-driven tooling, automation, and composable systems. **ZeroTouchFTI** focuses on Revit-oriented automation for migrating and restructuring project/family data, including relabeling and parameter tooling. **RevitFamilyManagerBuilders** provides a declarative builder-oriented workflow for family management and catalog configuration, with explicit production-verification boundaries. These destinations make the Workshop relevant to practitioners who work in real project environments, not only to software developers.

**FTI_BIM**, **AmazonBIM**, **DSD_BIM**, and related BIM repositories are project/tool-specific destinations. Their exact place in the public story should be established from their own current documentation and working demonstrations, not inferred from repository names. They should identify the practical workflow they improve, the Revit/Dynamo/API versions they support, the owning code, and whether the behavior has been validated in a real host session.

The visitor journey here is practical: begin with a real information or coordination problem; enter the appropriate BIM/tooling destination; inspect a small, reproducible workflow; understand what data is changed and what is preserved; then inspect the source, test, and host-validation evidence. A successful .NET build is not proof that a Revit transaction, family edit, catalog synchronization, or production model update is safe. Real-host validation and rollback boundaries matter.

This built-environment wing should connect to the Workshop's broader ideas—portable capabilities, explicit data identity, deterministic workflows, creator/operator ownership, and evidence-led automation—without pretending every BIM repository is a runtime dependency of the Workshop platform.

### Learning, authorship, and companionship

**Singularity University** is the learning institution: a place for guided paths, lessons, experiments, and assessment grounded in the actual capabilities of the Workshop. It should connect theory to a practical destination and then to evidence.

**SURPS** (Singularity Universal Roleplaying System) provides a rules and sourcebook framework for authored worlds and play. Rulebooks can be viewed at different levels of detail, with more specific material extending or superseding the core where appropriate. **StoryBuilder** gives worlds, characters, scenes, and campaigns continuity. **Hermit** explores persistent AI companionship and game-master-like interaction, while keeping language-derived proposals separate from deterministic validation and authorized action.

The aim is not to make an AI narrator an unquestioned authority. The aim is to make a companion that can help interpret a world, propose actions, remember the relevant context, and operate within explicit boundaries. The player remains able to inspect what happened and why.

### Sound, creation, and ownership

**CreatorNetwork** explores a creator-centered network in which people retain meaningful control over the hosting, delivery, rights, and presentation of their work. **SingularitySFX** and related sound capabilities provide tools for creating and using audio. A future sound studio could let a musician compose, arrange, perform, or conduct an ensemble in an immersive environment.

A conductor's gestures are not ornamental if they communicate timing, expression, dynamics, and interpretation to performers or an instrumented ensemble. At the same time, the experience should respect the fact that musicians can play without a conductor. The tool should serve the craft rather than pretend to replace it.

**AnyApp** is the local host and application environment through which composed experiences can be launched and operated. It is also a boundary for permissions and access to local capabilities, including GPU compute. A creator should be able to build an experience and deliver it without surrendering the underlying work to an opaque platform algorithm.

### Operations, persistence, and governance

**DataWarehouse** explores structured storage and page-oriented data access. **ServerApp** provides server-side application and durable service boundaries. **ServerSC2** and **SingularityBot** demonstrate headless game operation, evaluation, and evidence capture. These systems make it possible for experiences to persist, operate, and be evaluated beyond a single browser session.

**CiAi** is the autonomous development pipeline: CI exposed to AI, repositories governed by policy, and evidence preceding authority. It observes exact commits, correlates build and test evidence, applies repository policy, and supports bounded repair workflows with human approval where authority is required. Its purpose is not to turn every green check into permission to publish. A build is evidence about a build; a test is evidence about a test; a deployment is a separate action with its own authorization.

**Gauntlet** is the adversarial proving ground. It challenges claims, runs deterministic scenarios, and helps expose weaknesses that ordinary happy-path demonstrations miss. Its evidence should be tied to exact revisions and explicit evaluation criteria.

This governance layer is part of the product story. Visitors should be able to see not only what a system claims, but what evidence supports the claim, what policy applies, and who authorized consequential actions.

## A visitor's journey

A coherent journey might look like this:

1. A visitor arrives at WebPage because they want to understand what the Workshop can help them create.
2. They enter StoryBuilder's Archive and discover a world, institution, person, problem, or experience that gives the question context.
3. They choose a destination: a University lesson, a playable Experience, a City, a ship, a Sound Studio, a Performance Laboratory, or a specialist technical archive.
4. They interact with the destination. They do not merely read that a capability exists; they try it, inspect its controls, and see what it actually does.
5. They open the evidence: source revision, workflow run, test result, benchmark method, device capture, simulation assumptions, or service boundary.
6. If they want to go deeper, they follow the capability to its owning repository and learn how it is composed.
7. They return to the shared world with a better question, a new creation, or a clearer understanding of what remains to be built.

The path is a loop. Learning leads to experimentation; experimentation leads to evidence; evidence informs the next experience; creation adds new material to the world.

## The principles that keep the world coherent

**One front door, many owned destinations.** WebPage introduces and routes. StoryBuilder provides narrative continuity. Domain repositories own their technical truth and implementation.

**Composition without false coupling.** A navigation link is not a package dependency. A story relationship is not a runtime contract. Dependency graphs must come from manifests and source, not from the visual map.

**Evidence before authority.** Claims about builds, tests, performance, deployment, GPU execution, persistence, or live services must point to exact evidence. A Pages build does not prove a domain capability. A passing test does not prove production deployment. A green CI result does not authorize a release.

**Clear maturity.** Use plain status language: proposed, in progress, implemented, verified, deployed, or future. Apply each label to a specific claim and revision. Do not promote an entire repository or story to “complete” because one component works.

**Honest manifestations.** Browser fixtures, deterministic simulations, live services, CPU references, and real device execution are distinct. The visitor should know which one they are using.

**Human authority at consequential boundaries.** AI may research, propose, implement within granted scope, and prepare evidence. Repository policy and explicit human approval govern publishing, releases, secrets, merges, deployments, and other consequential actions.

**A world that can be questioned.** StoryBuilder must preserve provenance and uncertainty. In-world narration can be vivid, but it must not silently convert an aspiration into engineering fact or a creative interpretation into canonical history.

**A high bar for experience.** The destination should feel like a place or instrument, not a README with a background image. Use responsive composition, meaningful interaction, clear status, accessible controls, and deliberate transitions. Avoid unnecessary scrolling and disconnected project-site aesthetics.

## What the ecosystem aspires to become

The long-term ambition is a creator-owned environment in which a person can move from idea to model, from model to capability, from capability to experience, and from experience to delivery—without losing ownership, inspectability, or the ability to change the underlying tools.

A creator might author a world, define its rules, build its spaces, give it sound, populate it with characters, and invite others to explore it. A student might enter the same world to learn physics, computation, design, or systems thinking. An engineer might inspect the same experience as a composition of portable capabilities, then follow each claim to source and test evidence. An operator might run it locally or on a server under explicit permissions. An AI companion might help navigate it, but remain bounded by the same contracts and evidence.

The Workshop therefore aspires to connect several things that are usually separated: creative expression and engineering rigor; immersive presentation and inspectable implementation; portable capabilities and coherent experiences; AI assistance and human authority; public storytelling and reproducible proof.

It will not be achieved by a single grand rewrite or a single finished website. It will emerge as each repository contributes a useful, honest, well-composed part of the whole—and as the doors between those parts become understandable to visitors.

The measure of success is not how many repositories exist, how many diagrams are drawn, or how ambitious the pitch sounds. It is whether a person can arrive with a real question, find a useful experience, understand what it does, trust the evidence behind its claims, create something of their own, and retain control over the result.

That is the Workshop we are building: not a collection of projects, but a connected place for making, learning, testing, playing, and creating—where every room has an owner, every claim has a provenance, and every unfinished frontier is clearly marked.

---

## Review questions

1. Does this capture the ecosystem's intended identity, or is a major institution, audience, or purpose missing?
2. Is the balance between the diegetic world and the engineering architecture right?
3. Which destinations should be central to the first public journey, and which should remain specialist doors?
4. Are any repository responsibilities or relationships described incorrectly?
5. Which aspirational passages should be toned down, expanded, or moved into in-world fiction?
6. What should a first-time visitor be able to accomplish in the first five minutes?
7. What evidence would you require before each major claim is promoted from aspiration to implemented or verified?

**Assessment instruction for a second LLM:** Evaluate this draft for narrative coherence, architectural boundary accuracy, missing ecosystem domains, unsupported implementation claims, visitor comprehension, and contradictions. Treat every future-tense or aspirational statement as intent, not as evidence of delivery. Return specific corrections and questions rather than rewriting repository ownership based on assumption.
