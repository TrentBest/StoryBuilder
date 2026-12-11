# OrganizationAuthoringTests

## Purpose
Verifies first-class organization authoring, distinct organization participation in events, validation, vocabulary refresh, and versioned workspace persistence.

## Use cases
- Create a political house or institution without representing it as a character.
- Associate an organization with an event independently of character participants.
- Reject dangling organization references and workspace-wide identity collisions.
- Persist and restore organization records and event organization-participant IDs.

## Verification
Run `dotnet test tests/StoryBuilder.Core.Tests/StoryBuilder.Core.Tests.csproj`.

## Current coverage boundary

The suite now round-trips the twelve House names explicitly present in raWWar's current *Empire History & Faction Origins* source, with both character and organization participants on one event and mixed proposed/accepted review statuses. The source document says there are thirteen major factions but currently names twelve Houses; it discusses the Empire/Empress separately, so the intended thirteenth organization must be confirmed with raWWar rather than invented. Tests do not yet cover organization-to-organization relationships, parent/suborganization cycles, founding/active periods, or direct organization source references.
