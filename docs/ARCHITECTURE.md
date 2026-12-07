# StoryBuilder Runtime and Package Boundaries

This page describes the code that ships in the repository and how its pieces behave when used. The domain meanings and authoring rules are defined in [Story Domain Contract](STORY_DOMAIN_CONTRACT.md).

## Package responsibilities

- **StoryBuilder.Core** owns host-neutral records and in-memory authoring operations: premises, characters and relationships, canonical places, scenes and beats, timelines and planning points (including alternatives, impact links, and explicit promotion), world events and reciprocal causal links, working manuscripts, immutable published book editions, sources and historical claims, campaigns, participant actions, observer knowledge, continuity issues, and vocabulary indexing.
- **StoryBuilder.StoryForge** owns the separate temporal query model: named story-time coordinates/ranges, provenance-aware events and entity-state facts, publication coverage snapshots, exact-coordinate queries, proposal filtering, and conflict reporting. It references Core and projects canonical workspace events into a read-only index through an explicit coordinate resolver. Its standalone records round-trip through the separate versioned `StoryForgeBinaryDocument` archive; they are not yet composed into the canonical workspace save/load transaction.
- **StoryBuilder.Persistence** encodes and restores the canonical workspace through the bounded FSM_Serialization binary stream contract, and owns the separate versioned Story Forge temporal archive. The `SBW1` workspace document and `SFG1` temporal archive are currently distinct persistence documents. The `SBW1` workspace writer emits format 7; the reader accepts formats 4, 5, 6, and 7. The current document contains the complete workspace record set, including timelines and planning points, manuscripts and immutable publications, characters and relationships, organizations and places, scenes and events, claims and sources, observer knowledge, campaigns, adventures, quests, sessions and participant actions, visual assets and review decisions, page compositions, publication outlets and in-world editions, sourcebook attachments, publication approvals, and composition-manifest provenance. Format 6 adds publication-approval attestations; format 7 adds composition-manifest provenance. The source-identity map is a separate JSON sidecar format 1 bound to the exact workspace bytes by SHA-256.
- **StoryBuilder.FSM** supplies optional FSM_API lifecycle integration.
- **StoryBuilder.MicroBundle** exposes the authoring bundle through the neutral MicroBundleDomain contract. It does not depend directly on FSM_COS.
- **StoryBuilder.WebDemo** hosts the local Blazor workbench and persists workspace documents through `LocalStoryWorkspaceRepository` to a configurable host-filesystem directory; uploaded visual media uses a separate configurable host directory.
- **StoryBuilder.Quickstart** demonstrates Core authoring from a console application.

The core records do not depend on GUI, renderer, physics, or host implementations. Hosts choose how to present and persist the workspace.

## Working with a workspace

Create a `StoryBuilderSession` to author records and keep the derived vocabulary index synchronized. Use session methods for creating and revising characters, places, scenes, timelines, events, and manuscript sections; edit cause/consequence edges reciprocally; record provisional alternatives and impact links; explicitly promote a planning point into one proposed event; link sections to scenes/events; and publish immutable Markdown snapshots. `StoryWorkspace` owns the records; IDs are the links between them.

For point-in-time temporal queries, use `StoryBuilder.StoryForge.TemporalQueryEngine`. Its `StoryWorkspaceTemporalProjection` adapter reads canonical `StoryWorkspace.Events` and requires the host to resolve authored date/period text to a numeric coordinate on an existing timeline. Events without an assigned timeline or resolved coordinate are omitted, not guessed. The projection is a derived read-only index; it does not create a second canonical event store. Standalone `EntityStateFact` and Story Forge `PublishedEdition` records can now be saved and restored with `StoryForgeBinaryDocument` (`SFG1`), but they remain outside `StoryWorkspaceBinaryDocument` (`SBW1`) and the `LocalStoryWorkspaceRepository` transaction. The AnyApp native authoring surface covers an exercised subset; expanded Story Forge event/fact/publication command dispatch and unified save/reopen remain open.

For a canonical location, create a `PlaceRecord` and assign its ID to a scene with `StoryBuilderSession.AssignSceneToPlace`. The scene's free-form `Location` text remains available for older data and additional notes. Parent places must be created before child places.

Use `StoryWorkspaceValidator.Validate` after assembling or restoring a workspace. It reports duplicate identities, dangling references, and invalid links without mutating the workspace or inventing replacements. Resolve reported issues explicitly when a consistent workspace is required.

## Story meaning and portrayal

- A `StoryEvent` is the stable identity for something that happens in the story world. Its status, timeline, participants, causes, consequences, and sources are separate from prose that portrays it.
- A `SceneBeat` captures an ordered action, reaction, dialogue line, pose, transition, or narration beat. It can reference the event it portrays.
- A `ManuscriptSection` stores reading-order text and may reference scenes and events. Multiple sections or beats may portray the same event without creating duplicate world events.
- A `HistoricalClaim` records an assertion about the world's past; `SourceRecord` records its provenance. A source making a claim does not by itself establish that claim as canon.
- `ObserverKnowledgeRecord` records what an observer knows, the basis for that knowledge, and its acquisition point. `ObserverKnowledgeEvaluator` denies unsupported claims, distinguishes witnessed facts from reports and inference, and checks event-scoped knowledge against causal history.
- `ParticipantAction` is an attributed proposal. It does not become an accepted campaign consequence merely because it exists.
- `TimelinePlanningPoint` supports intentionally incomplete planning. Its presence is not a confirmed event or an exact date.

These distinctions let one world history support multiple portrayals and perspectives without treating manuscript order, chronology, causal order, and observer knowledge as interchangeable.

## Persistence and presentation

The binary workspace document validates references at the persistence boundary and preserves supported records and IDs through save/restore. Story Forge temporal records use a separate `SFG1` archive with exact decimal coordinates, provenance, markers, state facts, and immutable publication coverage; it validates stable IDs and timeline references. The two documents are not yet transactionally composed. The current `SBW1` writer emits format 7 and the reader accepts formats 4–7. Format 6 introduced publication-approval attestations; format 7 introduced composition-manifest provenance. The current format serializes canonical places, scene links, immutable manuscript publications and correction lineage, timeline planning, visual asset revisions and reviews, page-composition layouts, optional discovery-interaction settings, campaigns and quest records, sourcebook attachments, and the other workspace records listed above. Do not infer older format introduction points from the current record set. Older free-form scene location text remains intact. Legacy JSON import stores the original source payload alongside the mapped records so legacy fields without direct equivalents remain recoverable.

The WebDemo autosaves through `LocalStoryWorkspaceRepository` to a configurable host-filesystem directory (default `App_Data/workspaces`) and restores after browser refresh or host restart. Uploaded media bytes are stored separately (default `App_Data/visual-assets`) and served by the host. These are host-local directories requiring persistent volume configuration and backup; they are not cloud sync, account isolation, or cross-device collaboration. Browser tests exercise save, reload, and host-process restart. A successful persistence probe proves only the exercised host path, not every desktop-host integration contract.

The workbench includes Casting, Stage, Archive, Campaign, Living Map, Timeline, Book Preview, and Observer Lens views. Book output is deterministic Markdown. GUI.SVG views are projections of live workspace data; they are not an independent source of canon.

## Current host boundary

The Core, persistence adapter, local workbench, FSM_API adapter, and neutral MicroBundle adapter are implemented. The bundle declares its capabilities but is not, by that fact alone, a complete AnyApp presentation surface. AnyApp now has a native StoryBuilder surface for the exercised authoring flow, including manuscript/passage selection, multiline passage drafts, explicit save, and a two-process persistence probe. Broader native coverage—especially scene composition, observer-aware presentation, and real-host composition-package consumption—must be verified separately before claiming complete end-to-end integration.

Cloud persistence, simultaneous collaboration, LLM-backed drafting, full reader-disclosure policy, direct Renderer-backed narration, and dedicated authoring screens for Plot Twist alternatives/promotion are not provided by the current package. Markdown can be written to a caller-owned stream; choosing a filesystem destination remains a host responsibility.
