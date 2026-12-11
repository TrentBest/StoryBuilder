# OrganizationRecord

## Purpose
Represents an organized actor in a story world: a house, faction, government, institution, corporation, guild, military body, or other collective. Organizations have stable identity and their own lifecycle status; they are not characters.

## Data
- Stable GUID identity.
- Name, descriptive kind, and description.
- Draft/proposed/accepted/rejected/deprecated status through `CanonStatus`.
- Creation and update timestamps.

## Relationships
`StoryEvent.OrganizationParticipantIds` references organizations independently from `StoryEvent.ParticipantIds`, which continues to reference characters. Historical claims can reference an organization through `RelatedEntityIds`.

## Authoring and persistence
`StoryBuilderSession.CreateOrganization` and `UpdateOrganization` maintain the vocabulary index. The current `SBW1` writer format 7 serializes organization records and event organization participation; the supported reader window is formats 4–7. The precise introduction version of these fields is not established in this note.


## Current domain boundary

The first-class record does not yet model organization-to-organization relationships, parent/suborganization hierarchy, founding or active periods, or direct source references. Those remain open in [StoryBuilder issue #13](https://github.com/TrentBest/StoryBuilder/issues/13); event participation and claim related-entity references do not substitute for a typed organization relationship graph.
