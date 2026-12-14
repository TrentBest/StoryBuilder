# StoryBuilder Gallery

StoryBuilder is a narrative authoring and campaign-composition workbench. The gallery distinguishes three different things: the working authoring application, the static Pages introduction, and the evidence that verifies the source.

## Public Pages experience

The Pages front door is the **Archive of Becoming** (site/archive-experience.html). The Pages workflow assembles it as the published index.html. The current implementation is a responsive, CSS-led 2D composition with orbital decoration and explanatory sections; it is **not** a true 3D scene, FPS controller, WebGL/WebGPU runtime, or diegetic spatial workbench. The next major presentation milestone is to replace this as the primary visitor environment with a repository-specific 3D Archive arrival and explorable authoring environment, coordinated with Renderer and Visualize under their actual contracts. The existing static route remains a fallback/reference until that implementation is verified. It introduces the product through four connected movements:

1. **The Archive** — people, relationships, canonical places, source-backed claims, timelines, and observer knowledge.
2. **Campaign Room** — preparation, participant agency, proposed choices, and the current boundary between campaign authoring and live GM operation.
3. **Composition and publication** — scene beats, Story Forge, visual-asset revisions, immutable editions, and reader presentation.
4. **Evidence and boundaries** — links to the source workflows and an exact Pages artifact build record when available.

The continuity decision lab is an explicitly illustrative teaching interaction. It does not write to a StoryBuilder workspace or claim to execute a domain command. The static Pages artifact is not the interactive authoring application.

## Run the working WebDemo

Prerequisite: **.NET 10 SDK**. The GUI.SVG dependency is source-pinned as a Git submodule; initialize it once:

```sh
git submodule update --init --recursive
dotnet run --project samples/StoryBuilder.WebDemo/StoryBuilder.WebDemo.csproj --urls http://localhost:5080
```

Open http://localhost:5080.

The WebDemo uses real StoryBuilder domain records through StoryBuilderAuthoringBundle and the host's local workspace repository. It exposes Narrator, Casting, The Stage, World Archive, Timelines, Continuity Review, Observer Lens, Campaign Room, Visual Assets, Page Compositions, Reader, and Story Forge.

## Persistence and verification

The WebDemo stores the combined workspace and Story Forge temporal archive through LocalStoryWorkspaceRepository as an atomic .sbwa aggregate. The aggregate composes the canonical SBW1 workspace and SFG1 temporal archive; its source identity map is embedded and hash-bound. Uploaded visual media remains in a separate configurable host directory. Browser acceptance tests verify restoration after browser reload and host-process restart.

The opt-in native AnyApp source-mode host also uses the aggregate repository contract and persists the combined workspace/temporal archive. This does **not** mean the native authoring UI is feature-complete: its temporal-authoring controls remain bounded, and ordinary Experience/FSM_COS package-launch integration remains open. AnyApp's two-process probe verifies restoration of a timeline, provenance-bearing temporal event, and time-bounded entity-state fact after restart. See [Runtime and Package Boundaries](ARCHITECTURE.md), [Story Forge ownership and migration](STORY_FORGE_OWNERSHIP_AND_MIGRATION.md), and [AnyApp issue #69](https://github.com/TrentBest/AnyApp/issues/69) for the host boundary and handoff evidence.

This is host-local persistence, not cloud sync, account isolation, simultaneous multi-user collaboration, or a backup service.

## Domain proof points

- **Casting:** create and revise character records, roles, traits, relationships, and attributed descriptions.
- **The Stage:** capture ordered action, reaction, dialogue, and pose beats; link portrayals to existing event identities.
- **World Archive:** record historical claims, source provenance, and explicit canon status.
- **Timelines and Continuity Review:** organize histories and branches, inspect causal relationships, and review advisory findings without silently rewriting records.
- **Observer Lens:** inspect accepted observer knowledge at a selected event anchor.
- **Campaign Room:** create campaigns and record participant choices as proposals. A full live GM console and rules adjudicator are not yet implemented.
- **Story Forge:** author named timelines, events, and time-bounded state facts; query point-in-time state and inspect conflicts.
- **Visual Assets and Page Compositions:** preserve append-only asset revisions, provenance, review evidence, exact revision selection, layout, and discovery targets.
- **Reader and Book Preview:** inspect authored composition and render deterministic manuscript output.

## Architecture and ownership boundaries

StoryBuilder owns narrative canon, chronology, provenance, observer knowledge, campaign history, and authored publications. SURPS owns reusable roleplaying ontology and rules semantics. Host/runtime repositories own execution and delivery. GUI.SVG, Renderer, and Visualize are presentation capabilities, not competing sources of story truth.

See Story Domain Contract, Runtime and Package Boundaries, Campaign Builder and GM Workbench, and Story Forge ownership and migration for details.
