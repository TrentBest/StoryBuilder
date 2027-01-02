# StoryWorkspace

![The Singularity Workshop moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

## Purpose

StoryWorkspace groups the implementation record for an Experience with creator-owned StoryPremise proposals and related fictional records: timelines, characters, organizations and their attributed relationship graph, canonical places, scenes, claims, events, campaigns, adventures, quests, quest objectives, participant actions, campaign session journal entries, append-only participant-action adjudications and GM interventions, sources, continuity issues, immutable published-book snapshots, and pinned sourcebook attachments. The collections remain distinct so implementation facts do not silently become fictional canon. Timeline definitions are canonical domain records; executable Process Groups are optional runtime projections. Branch timelines must reference a parent already present in the same workspace.

## Experience definition boundary

The workspace's single `ExperienceDefinition` describes the implementation/design record for an Experience or Tool being built: its name, purpose, audience, intended capabilities, constraints, and reviewable design decisions. It is not a nested runtime Experience container, and it does not currently declare parent/child Experiences, multiple contained creative works, medium-specific presentations, or host lifecycle.

Do not interpret the singular `Experience` property as evidence that nested Experience composition is implemented. The proposed first-class Experience container is tracked separately in [StoryBuilder #63](https://github.com/TrentBest/StoryBuilder/issues/63) and documented in [Creator-First Experience Architecture](../../../docs/CREATOR_FIRST_EXPERIENCE_ARCHITECTURE.md). Existing story, scene, campaign, manuscript, publication, page-composition, and visual-asset records retain their own distinct meanings.

## UML class card

See the focused [StoryWorkspace UML](../../../docs/UML/StoryWorkspaceUML.md) for the class diagram and use case.

## Evidence provenance and investigative claims

The evidence board keeps source artifacts, captured revisions, exact locators, attributed source assertions, visible-only redaction annotations, review-history entries, and investigative claims as distinct records. A `SourceAssertion` records what a source says at a locator in one exact captured revision; it is not a finding that the statement is true. `InvestigativeClaim` is a separate proposition with supporting and contradicting links that target only source assertions. Both sides may remain empty while a proposition is drafted or reviewed. Adding a link does not promote an assertion or artifact from its existing review state, and the claim's `Draft` default is not an evidentiary conclusion. An assertion cannot be assigned both roles on the same claim. User-submitted material remains unreviewed until explicitly reviewed. Redaction annotations retain only the visible marker and visible span; concealed content is not represented.

The evidence model does not use fictional `HistoricalClaim` records or `CharacterProfile` records to model real-world investigations or people. Identity resolution, corroboration, and conclusions require explicit human review and separate domain contracts. Real-world subjects use `InvestigativeEntity`, with a distinct kind vocabulary; alternate labels are `InvestigativeEntityAlias` records tied to a `SourceAssertion`. An alias is an attributed occurrence, not an identity match. Similar names never merge entities, and the workspace makes no identity-resolution decision.

## Boundary

This is an in-memory aggregate, not a database or serialization format. The host is responsible for durable storage. The WebDemo exposes an organization authoring/relationship-inspection page at `/organizations`; it is a host adapter over the Core session API, not a second source of domain truth. The domain types provide stable identities and explicit status/provenance fields for those adapters. `PublishedEditions` are append-only through the public workspace API; each publication points to its source manuscript, stores exact Markdown plus SHA-256, and may link to a prior edition when correcting a publication. Timeline Process Group execution is supplied by the optional StoryBuilder.FSM adapter.

## Organizations

The workspace stores organized actors as first-class `OrganizationRecord` entries, separate from characters. Events retain `ParticipantIds` for characters and use `OrganizationParticipantIds` for houses, factions, governments, institutions, and other collectives. Historical claims can reference organizations through the generic `RelatedEntityIds` relationship. Organization lifecycle status remains explicit; imported/proposed material is not automatically accepted canon. Organization records preserve author-entered founding/active periods and direct source IDs. `OrganizationRelationshipRecord` stores directed, attributed, reviewable edges with source provenance. `ParentOf` and the normalized `PredecessorOf`/`SuccessorOf` graph are cycle-checked; the other relationship kinds do not imply hierarchy or automatic game behavior. `SBW1` format 9 persists this graph; the reader accepts formats 4–9 and preserves compatibility with formats 4–8. `SBW1` format 10 appends the campaign session journal after the format-9 fields; format 11 appends adjudications and GM interventions after the journal. Readers continue to accept formats 4–10.

## Campaign relationship integrity

Campaigns may reference only characters, scenes, and events already present in the workspace. Participant actions must belong to an existing campaign and may reference only existing characters and resulting events. These relationships are checked when records are added, rather than waiting for a later persistence validation pass. Campaign relationship lists are copied and de-duplicated on both add and replacement so the workspace owns a stable set of references. `ReplaceCampaign` validates status and every participant, scene, and event target before replacing the existing campaign; an invalid revision leaves the stored campaign unchanged.

## Campaign planning hierarchy

Campaigns own adventures. Adventures group quests. Quests own ordered objectives, but objective order is authoring guidance rather than a mandatory execution sequence. Quests may also belong directly to a campaign without an adventure. Objectives can optionally reference an existing scene or target event. The workspace enforces campaign ownership at creation and update boundaries, and the validator repeats those checks after restore. These records describe intent; they do not dictate participant choices or automatically resolve SURPS rules.


## Campaign sessions

A campaign session is a dated unit of actual play, distinct from adventure preparation and quest intent. Its lifecycle is Planned → Prepared → InProgress → Completed, with cancellation permitted before or during play. Start/end timestamps are written by lifecycle transitions and validated by the workspace; completed sessions retain a summary and private Game Master notes. Session records do not automatically promote participant actions or proposed events into canon.

## Campaign adjudication and GM intervention

`ParticipantActionAdjudication` is an append-only decision linked to one participant action and campaign. It preserves the participant proposal, GM attribution, private rationale, optional participant-visible summary, typed affected-record references, and an optional campaign-owned canonical `StoryEvent` required for acceptance. Later decisions explicitly supersede the current decision. `GameMasterInterventionRecord` captures a GM-initiated action that is not necessarily a response to a participant proposal; it separates private rationale from participant-facing summary and may link existing campaign-owned events or supersede an earlier intervention. Both APIs validate references before mutation and preserve decision history. These records do not evaluate SURPS rules.

## Campaign session journal

`CampaignSessionJournalEntry` is append-only actual-play provenance, distinct from mutable session recap/GM notes and distinct from canonical `StoryEvent` history. Each entry has a stable ID, campaign and session IDs, a positive per-session sequence, a defined category, attributed actor, narrative, and non-default UTC timestamp. The workspace rejects unknown sessions, cross-campaign ownership, duplicate sequence numbers, invalid categories, missing attribution/narrative, and non-UTC timestamps before mutating the journal. The Core session API assigns the next sequence and emits the workspace change notification. `StoryWorkspaceBinaryDocument` writes these entries in format 10 and reads older formats 4–9 with an empty journal.
