<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" />
  </a>
</p>

# ✳️ 00 StoryBuilder

[![Build and test](https://img.shields.io/github/actions/workflow/status/TrentBest/StoryBuilder/dotnet.yml?branch=development&style=flat-square&logo=github)](https://github.com/TrentBest/StoryBuilder/actions/workflows/dotnet.yml) [![Pages](https://img.shields.io/github/actions/workflow/status/TrentBest/StoryBuilder/pages.yml?branch=development&style=flat-square&logo=github)](https://github.com/TrentBest/StoryBuilder/actions/workflows/pages.yml)

[![Publication branch gate](https://github.com/TrentBest/StoryBuilder/actions/workflows/sith-policy.yml/badge.svg?branch=development)](https://github.com/TrentBest/StoryBuilder/actions/workflows/sith-policy.yml)
**Build the Experience. Compose its history. Let the campaign make it live.**

**[Enter the StoryBuilder Archive](https://trentbest.github.io/StoryBuilder/)** — the immersive public front door for the story domain, campaign boundaries, and source-backed evidence. Continue into the [ten-scene authoring journey](https://trentbest.github.io/StoryBuilder/journey.html) for the full creation-to-publication narrative. See the [CiAi repository manifest](.ciai/repository.json) and [declared workstreams](.ciai/progress.json) for the machine-readable dependency and readiness contracts. Explore StoryBuilder's [three SVG evidence exhibits](https://trentbest.github.io/StoryBuilder/#living-diagrams) in the Archive, then follow the [Workshop SVG Field Guide](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#storybuilder-temporal-model) to learn how to recreate the temporal model, evidence wall, and publication lineage.


**Branch-policy semantics:** Sith is a final publication/deployment gate, not an operational development constraint. Normal build, test, contract validation, and Pages artifact assembly run independently. The live branch inventory is expected to contain exactly `development` and `master`; `master` is the immutable published snapshot and direct development work belongs on `development`. Pushes and pull requests build and validate the Pages artifact but do not deploy it. Pages deployment is restricted to an explicit manual workflow dispatch on `development` with `deploy: true`, after exact-source .NET/browser validation, CiAi repository/progress contract checks, and a fresh read-only check confirms the canonical branch pair. No push-triggered Pages deployment is implied.

## 🟦 01 What

StoryBuilder is a workbench for **creating and running stories**. It records how an Experience or Tool is built, gives authors low-friction ways to define characters and worlds, and helps campaigns preserve choices, events, and continuity. Its longer-term direction is a GM workbench: the story that is actually happening to the players, prepared and operated through a campaign dashboard.

The tool is genre-neutral. Our far-future science-fiction setting is its first demanding demonstration—not a dependency of the product.

The canonical [authored scene/beat contract](docs/AUTHORED_SCENE_BEAT_CONTRACT.md) exports versioned, provenance-aware scene snapshots for Visualize, Renderer, and other Experience consumers without introducing renderer or host dependencies into StoryBuilder.Core. The shared [Cinematic Pages Experience Contract](docs/CINEMATIC_PAGES_EXPERIENCE_CONTRACT.md) also requires every interactive destination to brief the player on the place, premise, objective, actual controls, first action, and evidence boundaries before play, with immediate skip and replay.

## 🟣 02 Why

A story tool should not make someone write a dissertation before they can create a character. Start with a name, a role, a phrase, a few adjectives, or a rough action. Defaults and prompts help when wanted; synonyms help users find related language; every record can be revised later.

StoryBuilder also needs to understand how words are used across the story domain. “Brave” and “fearless” may map to one concept, but the tool must preserve which word was used, where it appeared, and who said it. A character's self-description is not the same as a rival's accusation.

## 🩵 03 How

The .NET 10 domain core includes:

- **Casting:** create, select, revise, and add/remove character traits from editable drafts; record stable-ID relationships between characters.
- **Organizations:** author houses, factions, governments, and institutions as distinct records; attach direct source provenance and authored founding/active periods; connect them through attributed, reviewable typed relationships. Parent hierarchy and normalized predecessor/successor lineage are cycle-checked. The Core API, SBW1 persistence, and WebDemo relationship authoring/inspection are implemented.
- **Places:** create canonical place records, optionally nest places under parent places, and assign scenes to place IDs without losing free-form location notes.
- **The Stage:** author ordered action, reaction, dialogue, and pose beats inside revisioned scenes; each beat has a stable identity, authored intent, optional duration, caption/transcript/accessibility alternatives, canonical event links, and exact visual-asset revision references. Export the renderer-neutral, versioned `storybuilder.authored-scene-beat.v1` JSON manifest for Experience consumers. The manifest describes authored content and provenance—not renderer commands, playback authorization, or proof that an event occurred. See the [authored scene/beat contract](docs/AUTHORED_SCENE_BEAT_CONTRACT.md) and [JSON Schema](contracts/authored-scene-beat.v1.schema.json).
- **Vocabulary:** index character and scene words, record explicit synonyms, and refresh counts when an author edits a record.
- **World Archive and Continuity Review:** record historical claims with optional source provenance and explicit canon status; open Continuity Review from the workbench navigation to inspect causal cycles, inconsistent cause/consequence links, and cyclic timeline branches. Findings are advisory and do not edit records.
- **Campaign Room:** create campaigns, record attributed participant proposals, and review them through append-only GM adjudications. Independent GM interventions have their own audit records. The `Accepted` action-status control remains status-only; canon acceptance is a separate GM decision that must link an existing accepted `StoryEvent` already owned by the campaign. Private GM rationale and explicitly visible participant summaries remain separate. The local WebDemo now has this first decision-workflow vertical slice; it is not a complete hosted GM console or a rules engine. See the [Campaign Builder and GM Workbench](docs/CAMPAIGN_BUILDER_AND_GM_WORKBENCH.md) and [adjudication contract](docs/CAMPAIGN_ADJUDICATION_AND_GM_INTERVENTION_CONTRACT.md).
- **Review lifecycle:** the optional StoryBuilder.FSM adapter uses FSM_API to govern draft, proposed, accepted, rejected, and deprecated transitions.
- **Composition contract:** StoryBuilder.MicroBundle exposes authoring capabilities through MicroBundleDomain. An automated test composes it through FSM_COS; the bundle itself does not depend on the composition kernel.
- **Temporal story domain (StoryForge):** named timelines and story-time ranges; provenance- and certainty-aware events and entity-state facts; exact-coordinate queries, proposal filtering, and conflict reporting; publication coverage and immutable edition snapshots. A read-only projection can index canonical workspace events when the host supplies an explicit coordinate resolver. Standalone temporal facts and publication snapshots persist through `SFG1`; the new `SBA1` aggregate nests `SBW1` and `SFG1` without flattening their ownership. `LocalStoryWorkspaceRepository` exposes atomic `.sbwa` save/load and verified `.sbws`/`.sbmap` upgrade support. The WebDemo coordinator and `/story-forge` workbench use the aggregate path, with browser reload and host-process restart query verification. The opt-in native AnyApp source-mode host now uses the same `LocalStoryWorkspaceRepository` contract; its two-process probe verifies a timeline, provenance-bearing temporal event, time-bounded entity-state fact, stable identity, and query restoration after restart. [AnyApp #69](https://github.com/TrentBest/AnyApp/issues/69) is closed. AnyApp development head `b353d5df04915b09bd4785e433e9178de1e10cc6` passed [.NET workflow #48885046921](https://github.com/TrentBest/AnyApp/actions/runs/48885046921) with 151 tests, including the two-process native temporal-archive restore probe. Its [Pages workflow #48885047481](https://github.com/TrentBest/AnyApp/actions/runs/48885047481) passed artifact build and CiAi contract validation; deployment was skipped. The separate [CiAi evidence run #48885047070](https://github.com/TrentBest/AnyApp/actions/runs/48885047070) passed. The native UI still exposes only a bounded subset of Story Forge authoring operations; see [Story Forge ownership and migration](docs/STORY_FORGE_OWNERSHIP_AND_MIGRATION.md).
- **Book output and in-world publication:** render deterministic Markdown and freeze manuscripts as hashed `PublishedBookEdition` snapshots. Separately, `PublicationOutlet` and `InWorldPublicationEdition` preserve the exact artifacts issued inside a fictional setting, their claim/source/event provenance, authored audience/access scope, and append-only correction lineage. Issuance does not imply distribution, delivery, receipt, or observer knowledge.
- **Visual asset provenance:** track character, scene, and manuscript-section artwork with append-only revisions, source links, prompts, content hashes, and approval evidence attached to the exact revision. The WebDemo's Visual Assets studio exposes the creation and review workflow.
- **Page composition:** author per-section portrait, landscape, or square layouts; select an exact visual asset revision; tune image/text regions, focal point, fit, and layer order; and preview through the same renderer used by the reader. Publication export resolves only that selected revision and requires its latest review to be unambiguously Approved.
- **Discover-to-advance:** optionally gate a reader page turn behind an authored discovery target. The target has normalized placement, an optional prompt, and a configurable hint delay; it gently animates after the delay, is keyboard accessible, and resets on each page. This is generic composition behavior, not story-specific code.
- **Persistence:** StoryBuilder.Persistence uses FSM_Serialization's binary stream contract with current `SBW1` workspace format 12; the reader accepts formats 4 through 12. Format 10 added append-only attributed campaign-session journal entries; format 11 appends participant-action adjudications and independent GM interventions with typed affected-record references, private rationale, explicit participant-summary visibility, campaign-owned canonical event links, and supersession lineage; format 12 appends revisioned Experience containers and their typed content references. Formats 4–9 restore with an empty session journal; formats 4–10 restore with empty adjudication/intervention collections; formats 4–11 restore with an empty Experience-container collection. The workspace stores the complete current shape, including canonical places, book and in-world publication editions, organizations with typed relationship graph and direct source provenance, revisioned scenes and beats, text alternatives, exact visual-asset revision references and author-declared media-rights metadata, visual asset revisions and reviews, page-composition layouts, exact visual-revision selections, discovery settings, campaign-session journals, adjudications, and GM interventions. The reader intentionally does not preserve compatibility with unpublished development snapshots; model changes update the writer, reader, tests, fixtures, and consumers together. The separate `SBA1` aggregate API stores `SBW1` plus `SFG1` in one atomically replaced `.sbwa` file, including a hash-bound source-section identity map; its reader supports the original map-less envelope version. The WebDemo coordinator now saves the combined workspace and Story Forge archive through `LocalStoryWorkspaceRepository` as one atomic `.sbwa` file in a configurable host-filesystem directory (default `App_Data/workspaces`). The opt-in AnyApp source-mode host also uses this aggregate repository API. It upgrades the legacy `StoryBuilder.workspace.bin` (`SBW1`) only after the aggregate write succeeds, retains a `.migrated` backup, and fails closed if a preferred `.sbwa` aggregate is corrupt. Its native UI remains a bounded authoring surface rather than the full Story Forge workbench. Uploaded media bytes remain separate in a configurable host directory (default `App_Data/visual-assets`) and are served from `/visual-assets`. Both directories require host-volume persistence and backup; this is not cloud storage, account isolation, or multi-user collaboration.

The architecture follows the Workshop's boundaries: [FSM_API](https://github.com/TrentBest/FSM_API) governs explicit state behavior where appropriate; [FSM_COS](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS) composes capabilities at the host boundary; [GUI](https://github.com/TrentBest/TheSingularityWorkshop.GUI) and GUI.SVG provide the semantic model and living SVG manifestation; [WebApp](https://github.com/TrentBest/TheSingularityWorkshop.WebApp) and [WebPage](https://github.com/TrentBest/WebPage) are the intended Workshop hosts. The local Blazor workbench now includes a GUI.SVG map rendered from live StoryBuilderSession records; embedding the Experience into the Workshop's WebPage remains open.

## 🟢 04 See it in a minute

Prerequisite: .NET 10 SDK. Initialize the pinned GUI.SVG source submodule once with `git submodule update --init --recursive`, then run the interactive workbench from the repository root:

```sh
dotnet run --project samples/StoryBuilder.WebDemo/StoryBuilder.WebDemo.csproj --urls http://localhost:5080
```

Open http://localhost:5080. Narrator is the first stop: enter one idea and receive an editable premise proposal. Then try Casting to revise a character, The Stage to capture a scene, World Archive to record a sourced claim, Campaign Room to record a participant choice and review it through the GM decision docket, Living Map to see the current cast and vocabulary rendered by GUI.SVG, Visual Assets to track artwork revisions and author decisions, Page Compositions to arrange the canonical manuscript and discovery targets, or Reader to experience the shared composition in read-only mode.

The demo uses real StoryBuilder domain records and a session created through StoryBuilderAuthoringBundle. It autosaves a versioned binary workspace to the host filesystem (`App_Data/workspaces` by default) and restores it after refresh. Set `StoryBuilder:Workspaces:StoragePath` and `StoryBuilder:VisualAssets:StoragePath` to configure the workspace and media directories. This is single-workspace host-local persistence, not cloud sync, account isolation, or multi-user sharing. It is a local proving ground, not yet the integrated WebPage experience.

For the smaller console recipe:

```sh
dotnet run --project samples/StoryBuilder.Quickstart/StoryBuilder.Quickstart.csproj
```

To run the automated tests:

```sh
dotnet test tests/StoryBuilder.Core.Tests/StoryBuilder.Core.Tests.csproj --configuration Release
```

## 🟪 05 Available documentation and theory

- [Ecosystem Narrative Charter](docs/ECOSYSTEM_NARRATIVE_CHARTER.md) — the shared story, visitor experience contract, evidence rules, and cross-repository coordination protocol.
- [Creator-First Experience Architecture](docs/CREATOR_FIRST_EXPERIENCE_ARCHITECTURE.md) — medium-neutral creative work, nested Experience containers, historical recreation, creator-first economics, and the inspect/copy/modify creation loop.
- [Tier 1 ADP Narrative and Evidence Contract](docs/TIER1_ADP_NARRATIVE_AND_EVIDENCE_CONTRACT.md) — the eight-repository ADP journey, ownership map, evidence semantics, human decision boundary, and StoryBuilder coordination deliverables.
- [SURPS Integration Boundary](docs/SURPS_INTEGRATION.md) — the ownership boundary and traceable campaign/sourcebook handoff between StoryBuilder, SURPS, Experiences, and the Workshop runtime.
- [Cinematic Pages Experience Contract](docs/CINEMATIC_PAGES_EXPERIENCE_CONTRACT.md) — shared opening-scene beats, factual integrity, media/accessibility rules, and publication boundaries.
- [ConstructorBots — The Yard Awakens](docs/CONSTRUCTOR_BOTS_THE_YARD_AWAKENS.md) — the proposed Construction Foundry opening, exact-source commissioning evidence, and live Yard hand-off contract.
- [Repository Cinematic and Navigation Contract](docs/REPOSITORY_CINEMATIC_AND_NAVIGATION_CONTRACT.md) — repository-specific openings, FPS/RPG interaction conventions, and cross-repository visitor continuity.
- [Repository Experience Roster](docs/REPOSITORY_EXPERIENCE_ROSTER.md) — candidate destinations, pilot status, ownership, and evidence-backed readiness.
- [Cinematic Pages readiness wave](https://github.com/TrentBest/StoryBuilder/issues/62) — active-repository outreach, cinematic-first visitor requirements, deployment/public-route follow-up, and owner response tracking.
- [Nested Experiences domain proposal](https://github.com/TrentBest/StoryBuilder/issues/63) — first-class Experience containers, nested journeys, and medium-neutral story composition.

- [Phone Review Guide](docs/PHONE_REVIEW.md) — concise readiness, evidence, and next steps for reviewing this work on a phone.
- [Documentation Index](DOCUMENTATION_INDEX.md) — choose a path through the repository.
- [Legacy Project Migration](docs/LEGACY_PROJECT_MIGRATION.md) — import the first-generation JSON schema while preserving the original source payload across binary saves.
- [Story Domain Contract](docs/STORY_DOMAIN_CONTRACT.md) — implemented record meanings, canon and observer-knowledge rules, event-to-prose links, persistence boundaries, and Alpha limitations.
- [In-World Publication Editions](docs/IN_WORLD_PUBLICATION_EDITIONS.md) — immutable issued artifacts, outlet identity, provenance, correction lineage, and the boundary from runtime delivery.
- [Campaign Builder and GM Workbench](docs/CAMPAIGN_BUILDER_AND_GM_WORKBENCH.md) — the campaign lifecycle, GM dashboard, adventure/quest model, SURPS execution boundary, and first playable vertical slice.
- [Runtime and Package Boundaries](docs/ARCHITECTURE.md) — what each package owns, how workspace operations and persistence behave, and current host limitations.
- [WebDemo Guide](samples/StoryBuilder.WebDemo/README.md) — how to run and explore the interactive prototype, including Continuity Review.
- [Continuity Review](samples/StoryBuilder.WebDemo/Components/Pages/Continuity.md) — what the live workspace checks report and what they do not establish.
- [Narrator Experience](docs/NARRATOR_EXPERIENCE.md) — low-friction, visual-first story creation; target output discovery; and the digital publication boundary.
- [SceneComposer](docs/SCENE_COMPOSER.md) — deterministic beat-level narration formatting and the boundary between composition and author acceptance.
- [Character Casting Studio](docs/CHARACTER_CASTING_STUDIO.md) — cast roles, the three-sided mirror concept, word occurrences, and careful pronoun-reference tracking.
- [Timelines, Gestures, and Multiverse History](docs/TIMELINES_GESTURES_MULTIVERSE.md) — world events distinct from prose, timeline branches and divergence, gesture-driven animation, and Visualize/Renderer capability boundaries.
- [Character Creation](docs/CHARACTER_CREATION.md) — defaults, prompts, templates, and editable character profiles.
- [Scene Capture](docs/SCENE_CAPTURE.md) — playing scenes, beat capture, pose sequences, and narration drafts.
- [Vocabulary and Provenance](docs/VOCABULARY_AND_PROVENANCE.md) — synonym usage, attribution, source records, and canon status.
- [Little Lenny Composition Pilot](docs/LENNY_COMPOSITION_PILOT.md) — the first author-respecting path from manuscript and StoryBuilder composition through visual assets, animation, and a GitHub Pages reading edition.
- [Visual Asset Records](docs/VISUAL_ASSET_RECORDS.md) — the implemented asset/revision model, provenance rules, validation, and binary persistence contract.
- [Gallery](docs/Gallery.md) — runnable recipes and honest evidence of current behavior.
- [Development Status](docs/DEVELOPMENT_STATUS.md) — historical 2026-10-22 snapshot; use this README and [Runtime and Package Boundaries](docs/ARCHITECTURE.md) for current implementation.
- [Alpha Release Checklist](docs/ALPHA_RELEASE_CHECKLIST.md) — evidence-based gates for the first public source Alpha.
- [Storycraft Workshop](docs/STORYCRAFT_WORKSHOP.md) — a practical writing course from premise and character through plot, scenes, prose, point of view, theme, revision, genre, and continuity.
- [Story Foundation](docs/STORY_FOUNDATION.md) and [Historical Scale](docs/HISTORICAL_SCALE.md) — the initial science-fiction setting and its nested chronology.
- [Diegetic StoryBuilder](docs/DIEGETIC_STORYBUILDER.md) — the in-world tool concept.

## Current boundary

The domain core, FSM_API lifecycle adapter, FSM_COS-composable MicroBundle, versioned binary persistence adapter, Narrator-first Blazor workbench, Casting Studio role lanes and three-sided mirror, GUI.SVG living map, and host-neutral event-to-manuscript authoring commands are implemented. The WebDemo coordinator persists the combined StoryBuilder workspace and Story Forge archive through LocalStoryWorkspaceRepository as an atomic .sbwa aggregate (SBA1), composing the canonical SBW1 workspace and SFG1 temporal archive. The aggregate embeds its hash-bound source identity map. Browser acceptance verifies restoration after browser reload and host-process restart. Uploaded media bytes remain separate in a configurable host directory. Native AnyApp's opt-in source-mode host now persists the `SBA1` aggregate; the remaining native gap is full temporal-authoring UI coverage and ordinary Experience/FSM_COS package-launch integration, not aggregate persistence. This is host-local persistence, not cloud sync, account isolation, simultaneous multi-user collaboration, or a backup service. Embedding the live WebDemo into the Workshop WebPage, full campaign runtime/GM operation, Gestures-backed character animation, physics-backed fight playback, and broader source-derived visualizations remain open. Alpha release preparation is underway; no release has been created and no package has been published. NuGet publishing remains gated on final package validation and explicit approval.

## License

StoryBuilder is licensed under the [MIT License](LICENSE). You may use, modify, distribute, and build on it under the license terms. The aim is to make adoption easy and encourage a community around the tools.

## Additional engineering references

- [Composition manifest import](docs/COMPOSITION_MANIFEST_IMPORT.md) — import source-linked manuscripts into the canonical `StoryWorkspace` model.
