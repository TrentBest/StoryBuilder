# OrganizationGraphTests

## Purpose
Verifies the organization relationship graph, direct provenance, review status, cycle validation, and versioned persistence.

## Use cases
- Preserve authored founding/active period descriptions without coercing them into exact dates.
- Link organizations with directed, attributed, reviewable relationship records.
- Distinguish parent hierarchy and predecessor/successor lineage from alliances, rivalries, membership, constituent, client, and institutional affiliation assertions.
- Reject self-links and missing organization endpoints.
- Detect cycles in parent and normalized predecessor/successor graphs while allowing other relationship kinds to remain non-hierarchical.
- Round-trip organization metadata, relationship IDs, source provenance, attribution, and review status through SBW1 format 8; retain proposed historical claims that relate to organizations without promoting them to canon.

## Verification
Run `dotnet test tests/StoryBuilder.Core.Tests/StoryBuilder.Core.Tests.csproj`.

## Boundary
The graph records assertions; they do not define raWWar faction mechanics, dispositions, doctrines, or canon. Relationship direction is source organization to target organization. `ParentOf` means the source is parent of the target. The Core API, format-8 persistence, and WebDemo relationship-authoring/inspection surface are implemented. The UI exposes proposed/accepted/rejected lifecycle transitions without silently accepting new assertions.
