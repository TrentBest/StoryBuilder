# Story domain contract

This document describes the domain StoryBuilder implements today. It is a guide to interpreting and consuming the records, not a proposal for a future architecture.

## The author's working loop

1. Create or restore a `StoryWorkspace` through `StoryBuilderSession`.
2. Create characters and scenes; capture a scene as ordered `SceneBeat` records.
3. Create a `TimelineDefinition` and record world events as `StoryEvent` records. Events may remain proposed or temporally unresolved while the author works.
4. Create a `ManuscriptEdition` and ordered `ManuscriptSection` records. Link sections and scene beats to existing event IDs when they portray those events.
5. Review claims, sources, observer knowledge, and continuity issues; accept only what should be treated as established.
6. Render the manuscript as deterministic Markdown and persist the workspace through the host's versioned binary persistence adapter.

The same world event can be referenced from more than one scene beat or manuscript section. Those links express portrayals of one event; they do not create duplicate world events or copy the event's truth into the prose.

`StoryBuilderSession.LinkEventCausality(causeId, consequenceId)` updates both sides of the causal edge, and unlinking removes both sides without deleting either event. `UpdateTimelineEvent` replaces the event and refreshes indexed title/summary terms. Planning points keep alternate outcomes and their affected scene/event IDs separate from canon; `SetPlanningPointAlternatives`, `LinkPlanningPointToScene`, and `LinkPlanningPointToEvent` edit those links explicitly. Continuity analysis reports causal cycles for review rather than silently repairing the graph.

## Records that must not be confused

| Record | Meaning | What it does not mean |
| --- | --- | --- |
| `TimelinePlanningPoint` | An intentionally incomplete point on a timeline, useful while chronology is being worked out. | A confirmed event or exact date. |
| `StoryEvent` | The author's canonical identity for a world event, including status, timeline placement, participants, causes, consequences, and source references. | Proof that the event has been accepted, or proof that a character knows about it. |
| `TimelineEventRecord` | An inspectable runtime observation emitted by a timeline Process Group. | An automatic declaration of story canon. |
| `SceneBeat` | An ordered captured action, reaction, dialogue, pose, or related scene element. | The world event itself. |
| `ManuscriptSection` | A reading-order unit containing editable prose and references to scenes/events it portrays. | A second source of truth for the linked event. |
| `PublishedBookEdition` | An immutable, content-hashed Markdown snapshot of a manuscript, with section/event provenance and correction lineage. | The mutable working manuscript; later edits do not rewrite a published artifact. |
| `HistoricalClaim` / `SourceRecord` | A claim about the world's past and provenance for an account or artifact. | The fact that a source made a statement is not, by itself, proof that the statement is canon. |
| `ObserverKnowledgeRecord` | What a particular observer is established to know, how they know it, and when they acquired it. | Objective world state or unrestricted narrator access. |
| `CharacterRelationship` | A character's attributed relationship to another character, with its own label, notes, and review status. | A free-text name; `TargetCharacterId` must resolve to a character in the same workspace. |
| `OrganizationRecord` | A collective actor with stable identity, review status, authored founding/active-period descriptions, and direct source references. | A character with a different label, or proof that its claims are accepted canon. |
| `OrganizationRelationshipRecord` | A directed, attributed, reviewable assertion between two organizations, with typed kind and source provenance. | A game mechanic, automatic alliance, or proof that an organization controls another. `ParentOf` means source is parent of target; `ParentOf` and the normalized `PredecessorOf`/`SuccessorOf` graph must be acyclic. |
| `PlaceRecord` | A named world location with stable identity, descriptive type, status, and optional parent place. | A scene's free-form location note; scenes can retain that note and separately reference a canonical place ID. |
| `ParticipantAction` | A participant's attributed proposed choice. | An accepted campaign consequence until deliberately resolved. |

These distinctions are enforced in different places: record identity and basic workspace membership in the domain models/session; author-review status in the record lifecycle; narration constraints in `ObserverKnowledgeEvaluator` and the accepted-knowledge projection; and storage compatibility in the versioned persistence layer. A record's existence alone must not be presented as acceptance. `StoryWorkspaceValidator.Validate` also checks cross-record references after assembly or restore, including character-to-character relationships, organization relationship endpoints and source provenance, organization parent and normalized predecessor/successor cycles, character and organization participation in events, event causes and consequences, source attribution, scene-beat actors, and manuscript portrayals. It detects duplicate IDs within record collections and IDs reused across different record types. It reports integrity issues without repairing or deleting data; callers should resolve the reported IDs explicitly before persisting a workspace that must be internally consistent.

## Canon, attribution, and point of view

StoryBuilder keeps objective event records separate from the information available to a narrator or character. The observer-knowledge evaluator is conservative:

- no matching knowledge record means the requested claim is denied;
- knowledge records that are only proposed leave the result unresolved;
- accepted witnessed knowledge can support a direct-fact claim;
- accepted reports require attributed-report framing;
- inference supports inference or belief framing;
- belief or disputed knowledge supports belief framing;
- accepted forgotten knowledge does not support a claim at that narration point.

Knowledge acquired at a particular event is available later only when that acquisition event is in the causal history of the narration point. Knowledge with no acquisition event is treated as already available; if a narration point is supplied, event-scoped acquisition must be reachable through the event's cause links. This is a constraint for drafting and portrayal, not an automatic prose generator or a guarantee that every possible continuity contradiction is detected.

## Author identity and fictional characters

`CharacterProfile` represents a fictional/story-world character. It is not a real-person Profile, account, authenticated principal, publisher persona, or identity link. Its ID must remain local to the story domain.

The `Author` properties on `ManuscriptEdition` and `PublishedBookEdition` are currently plain display strings. The WebDemo does not currently authenticate authors or resolve Profiles personas, so those strings are not trusted identity or authorization evidence. In an authenticated host, a trusted adapter must validate the principal and selected persona, request an observer-specific Profiles representation, and map only explicitly allowlisted display fields into the manuscript/publication. Untrusted form values and arbitrary client-supplied Profile IDs must never establish authorship or permission.

Profiles disclosure is not authorization. Workspace access, editing, campaign participation, and publication require independent host authorization. Private claims, canonical identity links, external identity bindings, credentials, and access records must remain outside StoryBuilder workspaces and published editions. Core, persistence, MicroBundle, and standalone consumers remain Profiles-independent. See [Profiles Integration Boundary](PROFILES_INTEGRATION_BOUNDARY.md) for the host contract and currently unimplemented integration gates.

## Story Forge temporal query boundary

StoryBuilder.StoryForge is a separate, StoryBuilder-owned temporal query package. It provides named story-time coordinates and half-open ranges, provenance- and certainty-aware event/state assertions, exact-coordinate queries, proposal filtering, and conflict reporting. Its `StoryWorkspaceTemporalProjection` reads canonical `StoryWorkspace.Events` into a derived query index only when the host supplies an explicit numeric coordinate resolver for an existing timeline. Human-authored or approximate date text is not parsed or guessed.

This projection currently includes canonical workspace events, participants, and source provenance; it does not project workspace entity-state facts. The standalone Story Forge `EntityStateFact`, `PublicationCoverage`, and `PublishedEdition` records are not currently members of `StoryWorkspace` and are not serialized by the `SBW1` workspace document. The query index is not a second canonical store. Standalone Story Forge temporal records are persisted by the versioned `SFG1` archive. The `SBA1` aggregate composes that archive with the canonical `SBW1` workspace and is used by the WebDemo coordinator and the opt-in native AnyApp source-mode host through `LocalStoryWorkspaceRepository`; its embedded source-identity map is hash-bound to the aggregate. WebDemo browser acceptance verifies temporal records remain queryable after browser reload and host-process restart. AnyApp's separate-process test verifies a timeline, provenance-bearing event, and time-bounded entity-state fact can be restored and queried after restart. Exact AnyApp development head `b353d5df04915b09bd4785e433e9178de1e10cc6` passed [.NET workflow #48885046921](https://github.com/TrentBest/AnyApp/actions/runs/48885046921) with 151 tests. This is source-mode persistence evidence, not complete native Story Forge authoring UI or public package compatibility; see [Story Forge ownership and migration](STORY_FORGE_OWNERSHIP_AND_MIGRATION.md).

## Identity and persistence

Relationships are stored as stable record IDs, not as copied prose. A section's `EventIds` and a beat's event references let tools inspect where an event is portrayed without making the manuscript the authority on world history. Timeline IDs likewise identify timeline records; presentation order and approximate placement should not be mistaken for a precise global chronology.

`StoryBuilderSession.PublishManuscript` freezes the current deterministic Markdown as a `PublishedBookEdition`. A later publication of the same manuscript becomes a new record whose `PreviousEditionId` points to the preceding edition; correction notes describe the change without rewriting the older snapshot. The stored SHA-256 is validated against the exact Markdown content. `PublishedBookEdition` snapshots and `InWorldPublicationEdition` artifacts are both represented in the workspace and covered by persistence and validation tests.

The current `StoryWorkspaceBinaryDocument` writer emits workspace format **8** (`SBW1`) and its reader accepts formats **4, 5, 6, 7, and 8**. Format 6 adds publication-approval attestations, format 7 adds composition-manifest provenance, and format 8 adds organization founding/active-period descriptions, direct organization source references, and the attributed organization relationship graph. The current document serializes the complete workspace record set; do not infer historical introduction versions for individual records from the current format. This compatibility window is specific to the complete workspace document; it must not be confused with a separate record schema or sidecar format. Hosts use `LocalStoryWorkspaceRepository` for validated working-copy persistence through FSM_Serialization. The legacy `.sbws` workspace plus `.sbmap` source-identity sidecar can be loaded and explicitly upgraded to the aggregate. The WebDemo uses the SBA1 aggregate path and configured host-filesystem storage; browser automation exercises save, reload, and host-process restart. A serializer round-trip alone remains a narrower test than the full host lifecycle.

## What the Alpha does and does not promise

The current WebDemo is a browser-based authoring interface backed by host-local workspace files, not browser local storage as its primary persistence mechanism. The host repository validates and serializes the workspace; the demo can import a legacy browser-local snapshot when no host workspace exists, then clears that legacy copy only after a successful host save. The configured host storage location is local to the running host. Automated browser coverage verifies persistence through browser reload and host-process restart.

The implemented domain includes immutable, content-hashed manuscript publication editions and immutable in-world publication editions with correction lineage; these are not future-only promises. The WebDemo does not thereby provide cloud synchronization, simultaneous multi-user collaboration, authenticated author identity, or hosted Workshop WebPage deployment. LLM-backed drafting and complete Renderer integration also remain outside the guarantees described here.

## Places and scene location identity

`PlaceRecord` is the canonical, stable identity for a named place. A place can be classified by `Kind` and contained by another place through `ParentPlaceId`. Create the parent before its child. A `SceneRecord` may keep its original free-form `Location` note and independently set `PlaceId` to the canonical place. Use `StoryBuilderSession.CreatePlace` to create a place, `AssignSceneToPlace` to link a scene, and `UpdatePlace` to revise the record. The workspace validator reports a scene link or parent link that points to a missing place.

The current format 8 workspace document serializes canonical place records and scene-to-place IDs alongside the legacy free-form scene location text. The reader accepts formats 4–8; the source does not establish a separate historical format number for the introduction of place identity.

## Practical rule

When reading or extending StoryBuilder, ask three separate questions:

1. **What happened in the world?** Inspect the canonical event and its status.
2. **Who knows what, and when?** Inspect accepted observer knowledge and its acquisition history.
3. **Where is it portrayed?** Follow the event's scene-beat and manuscript-section references.

Keeping those questions separate is the core domain contract that makes multiple perspectives, disputed accounts, and multiple portrayals possible without silently rewriting canon.
