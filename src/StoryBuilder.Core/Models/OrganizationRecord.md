# OrganizationRecord

## Purpose
Represents an organized actor in a story world: a house, faction, government, institution, corporation, guild, military body, or other collective. Organizations have stable identity and their own lifecycle status; they are not characters.

## Data
- Stable GUID identity.
- Name, descriptive kind, and description.
- Draft/proposed/accepted/rejected/deprecated status through `CanonStatus`.
- Creation and update timestamps.
- Author-entered founding and active-period descriptions (stored as authored text, not guessed dates).
- Direct `SourceIds` provenance links.

## Relationships
`StoryEvent.OrganizationParticipantIds` references organizations independently from `StoryEvent.ParticipantIds`, which continues to reference characters. Historical claims can reference an organization through `RelatedEntityIds`.

`OrganizationRelationshipRecord` connects two organizations with a directed `OrganizationRelationshipKind`, attribution, notes, review status, and direct source references. `ParentOf` means source is parent and target is child; `PredecessorOf` expresses predecessor-to-successor direction; `SuccessorOf` preserves the inverse authored assertion. Both are normalized to the same temporal graph for cycle detection. Parent hierarchy and the normalized predecessor/successor graph are cycle-checked. Other relation kinds include alliance, rivalry, membership, constituent, client, and institutional affiliation; they are not treated as hierarchy.

## Authoring and persistence
`StoryBuilderSession.CreateOrganization` and `UpdateOrganization` maintain the vocabulary index. `CreateOrganizationRelationship` and `UpdateOrganizationRelationship` author attributed graph edges. `SBW1` writer format 9 persists organization period/source metadata and the relationship graph; readers accept formats 4–9, with older records restoring empty new fields.


## Current domain boundary

The Core graph, cross-record validation, binary persistence, and WebDemo `/organizations` authoring/inspection surface are implemented. The page creates and edits organizations, attaches direct sources, applies explicit review lifecycle transitions, authors typed directed relationships with attribution/notes/source references, and reviews relationship status. These actions do not automatically establish canon or raWWar game behavior. raWWar owns the meaning and canon of faction relationships; StoryBuilder preserves only the attributed, reviewable domain assertions.
