# StoryBuilderSession

![The Singularity Workshop moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

## Purpose

Coordinates canonical workspace edits, vocabulary indexing, timeline planning, manuscript composition, world-event links, and observer-knowledge records. It keeps host and persistence concerns outside the domain core.

## Use cases

- Capture and revise a premise.
- Create timelines, provisional planning points, and timeline-assigned events.
- Revise campaign name, description, canon status, and canonical participant/scene/event links with `UpdateCampaign`; the session replaces the record only after workspace validation, de-duplicates links, and rebuilds that campaign's vocabulary occurrences.
- Set de-duplicated Plot Twist alternatives and link/unlink the scenes and events each provisional point may affect.
- Explicitly promote a planning point to one Proposed event with `PromotePlanningPointToEvent`; the point stores `PromotedEventId`, becomes Superseded, and repeated promotion returns the same event.
- Revise existing world events with `UpdateTimelineEvent`; title and summary edits rebuild their vocabulary occurrences.
- Add or remove reciprocal cause/consequence edges with `LinkEventCausality`; self-causation and missing endpoints are rejected.
- Create a working manuscript and link its sections to canonical scenes and world events.
- Publish a manuscript with `PublishManuscript`; the returned immutable snapshot contains deterministic Markdown and a SHA-256 content hash, plus stable scene/event provenance.
- Publish a correction as a new edition with optional correction notes; `PreviousEditionId` preserves the lineage and does not rewrite earlier output.
- Link a world event to a specific scene beat with `LinkEventToSceneBeat`; removing a link does not delete either record.
- Add or revise observer-knowledge records with explicit status transitions.
- Notify the host when canonical records change so live views can refresh.

## UML class card

See [StoryBuilderSession UML](../../../docs/UML/StoryBuilderSessionUML.md).

# StoryBuilderSession

## Organization authoring
`CreateOrganization` creates a draft organization and indexes its name, kind, and description. `UpdateOrganization` normalizes editable text, refreshes indexed vocabulary, and updates its timestamp; it also preserves authored founding/active periods and de-duplicates direct source IDs. `CreateOrganizationRelationship` and `UpdateOrganizationRelationship` create and revise directed, attributed, reviewable graph edges between existing organizations. Relationship source IDs are retained as provenance. Restoring a workspace rebuilds organization vocabulary along with other records.

## Campaign decision APIs

The session exposes append-only `AddParticipantActionAdjudication` and `AddGameMasterIntervention` methods. Each delegates invariant enforcement to the workspace and emits the normal workspace-change notification only after a successful append. Failed validation leaves the session's workspace unchanged.

See [Campaign Adjudication Domain](../Models/CampaignAdjudication.md) and [CampaignAdjudicationTests](../../../tests/StoryBuilder.Core.Tests/CampaignAdjudicationTests.md).
