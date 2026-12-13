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

The suite round-trips all thirteen Houses named in raWWar's current *Empire History & Faction Origins* source: Veyr, Cael, Oris, Sere, Avar, Talan, Merid, Rhen, Solenne, Kharos, Nyr, Voss, and Draven. Veyr appears in the source's faction lists and is associated with stability, but does not yet have a dedicated origin section; that source-authoring gap is not filled in by StoryBuilder. The fixture deliberately preserves mixed proposed/accepted review statuses and keeps character and organization event participants in separate identity collections.

Typed organization relationships, parent/predecessor cycle detection, founding/active periods, and direct source references are covered by `OrganizationGraphTests.cs` and `OrganizationGraphTests.md`. The WebDemo organization page at `/organizations` implements organization create/edit, direct source attachment, explicit lifecycle transitions, and attributed relationship authoring/inspection. The UI does not automatically accept proposed organizations or relationships.
