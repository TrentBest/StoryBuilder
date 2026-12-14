# StoryBuilder Shared SVG Visitor Journey

**Status:** StoryBuilder narrative proposal, ready for GUI implementation coordination  
**Owner:** StoryBuilder owns visitor sequence and continuity. GUI owns the Field Guide, article, tutorial implementation, responsive layout semantics, and publication. Each source repository owns its implementation and technical truth.

## Purpose

The shared GUI SVG Field Guide is the practical discovery/workbench layer. StoryBuilder supplies the larger narrative passage that helps a visitor understand why these three StoryBuilder chapters belong together and in what order to explore them.

This is not a second tutorial series, a request for GUI implementation changes, or a claim that the three SVGs are generated runtime state. The diagrams are authored conceptual teaching compositions. Their linked chapters are accepted by StoryBuilder for domain accuracy; GUI retains publication and implementation ownership.

## The visitor's question

A visitor enters the Archive with one question:

**How can a world remain coherent when events, accounts, readers, and published editions do not share the same order or knowledge?**

The three chapters answer that question in a deliberate progression:

1. **Publication lineage — what is preserved?**
2. **Temporal model — what happened, in what order, and who knows?**
3. **Evidence wall — what supports each account, and what relationships are actually represented?**

The sequence moves from a durable public artifact, backward into the structure of time and disclosure, then down into the evidence and record contracts that keep those views honest.

## Chapter 1 — Publication lineage: preserve the edition

**Visitor prompt:** "If a published account changes, what happens to the edition that people already received?"

Begin with the concrete artifact: an outlet has an identity; an edition is an immutable content/hash snapshot; a later edition may explicitly supersede or correct an earlier one. The old edition remains inspectable. Issuance does not prove delivery, receipt, or that any observer knows the content.

**Transition:** "An edition preserves one presentation of events. But the order in which a reader encounters those events is not necessarily the order in which the world experienced them."

**Evidence:** [In-world publication editions](IN_WORLD_PUBLICATION_EDITIONS.md), [publication-lineage SVG](assets/InWorldPublicationLineage.svg), and the accepted [GUI Field Guide publication-lineage chapter](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#publication-lineage).

## Chapter 2 — Temporal model: separate the orders

**Visitor prompt:** "What does 'before' mean in a world with causes, manuscripts, and partial knowledge?"

Introduce StoryBuilder's four distinct orders:

- **World chronology:** when events occur in the authored world.
- **Causality:** which events cause, enable, constrain, or follow from other events.
- **Manuscript order:** the order in which passages and scenes present material to a reader.
- **Knowledge/disclosure:** what an observer knows, and when that knowledge becomes available.

Then clarify the teaching graphic's scope: it is an authored conceptual three-row illustration (chronology, publication order, and edition/chapter coverage), not a complete four-order model and not a live workspace snapshot. Edition coverage is a publication mapping, not a fifth temporal order or a peer axis.

**Transition:** "Once time and disclosure are separated, the next question is how an account earns its place in the archive."

**Evidence:** [Timeline authoring model](TIMELINE_AUTHORING_MODEL.md), [temporal-model SVG](assets/story-forge-temporal-model.svg), and the accepted [GUI Field Guide temporal-model chapter](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#storybuilder-temporal-model).

## Chapter 3 — Evidence wall: inspect the actual records

**Visitor prompt:** "What does the archive store—and where does the diagram stop being literal?"

Use the evidence-wall composition as a visual metaphor, then immediately distinguish the actual persisted contracts:

- `HistoricalClaim` stores a statement, in-world period, attribution, confidence, review status, source IDs, and related entity IDs.
- `StoryEvent` stores character participants, organization participants, cause/consequence IDs, and source IDs as distinct collections.
- `OrganizationRelationshipRecord` is a typed, directed, attributed relationship specifically between organizations.
- StoryBuilder does not currently provide a generic typed relationship-edge model across arbitrary record types. A sample `R-22` connector in the conceptual SVG is illustrative, not a persisted Core record.

The lesson is not that every visible string is an edge in a universal graph. It is that provenance and relationship semantics are explicit and record-specific.

**Transition:** "You have seen what is preserved, how accounts are ordered, and which evidence contracts support them. Now return to the Archive and inspect the working authoring system."

**Evidence:** [StoryWorkspace Core records](../src/StoryBuilder.Core/Models/StoryWorkspace.cs), [evidence-wall SVG](assets/story-forge-evidence-wall.svg), and the accepted [GUI Field Guide evidence-wall chapter](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html#storybuilder-evidence-wall).

## Mobile visitor path

Mobile visitors should receive the same conceptual order without needing to traverse a wide diagram wall.

1. Keep the three chapter destinations visible as a compact, ordered "Preserve → Order → Verify" route near the beginning of the page.
2. Put one short question and one-sentence answer beside each destination. Do not require the SVG to communicate the essential distinction by itself.
3. Let each chapter open as a focused, vertically readable lesson. The image may scale or scroll within its own region; it must not force the whole page into horizontal scrolling.
4. Keep source-contract links and the return-to-Archive route immediately discoverable inside every chapter.
5. Treat additional SVG families and the full repository catalogue as optional exploration after the three-chapter story, not as prerequisites.
6. Preserve keyboard operation, meaningful image alternatives, reduced-motion behavior, visible focus, and a text path that works when images or JavaScript are unavailable.

GUI owns viewport measurement, adaptive sizing, reflow, and adapter implementation under [GUI issue #103](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/103). This section specifies visitor priority and reading order, not a GUI layout API.

## Journey-wide truth and accessibility rules

- Label each SVG as an authored conceptual illustration; do not call it generated, live, or runtime-derived.
- Keep each chapter's source links adjacent to its explanation.
- Preserve the difference between StoryBuilder's implemented record contracts and the metaphor used to teach them.
- Do not imply that publication proves delivery or observer knowledge.
- Do not imply a generic typed relationship graph exists.
- Do not imply that the browser lesson mutates a StoryBuilder workspace.
- Provide a direct text-navigation route and a clear return to the Archive.
- Respect the owning repository's publication gate. StoryBuilder's review is content approval for its domain only, not GUI PR approval, merge authorization, or deployment authorization.

## Coordination state

- StoryBuilder source-owner review: **accepted** for temporal model, evidence wall, and publication lineage, recorded in [StoryBuilder issue #46](https://github.com/TrentBest/StoryBuilder/issues/46).
- GUI implementation: GUI-owned PR [#102](https://github.com/TrentBest/TheSingularityWorkshop.GUI/pull/102); GUI has recorded the three chapters as accepted for StoryBuilder domain accuracy. GUI CI and publication remain GUI-owned.
- Responsive layout: GUI issue [#103](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/103).
- Shared Field Guide: [public entry point](https://trentbest.github.io/TheSingularityWorkshop.GUI/tutorials/index.html). The revised chapter content must not be described as live until GUI verifies the corresponding deployment.

## Acceptance for the narrative handoff

The handoff is complete when a visitor can explain, in their own words:

1. Why a corrected edition does not erase the prior publication.
2. Why world chronology, causality, manuscript order, and observer knowledge are distinct.
3. Why StoryBuilder's claim, event, and organization-relationship records must not be collapsed into a fictional universal edge graph.

A future spatial Archive may dramatize this journey, but it must use supported Renderer/Visualize contracts and retain this accessible text route. The current Archive Pages front door remains a CSS-led 2D experience; this proposal does not claim a completed 3D runtime.
