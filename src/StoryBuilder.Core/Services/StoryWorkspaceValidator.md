# StoryWorkspaceValidator

## Organization support
Organization IDs and relationship IDs participate in workspace-wide identity validation and generic related-record lookup. Organization and relationship source IDs must resolve to workspace sources. Relationship endpoints must resolve to organizations; self-links are rejected; parent and predecessor directed graphs are cycle-checked. Event organization participant IDs are validated independently of character participants.

## Verification
See `tests/StoryBuilder.Core.Tests/OrganizationAuthoringTests.cs` for organization identity, mixed participants, vocabulary, and persistence. `tests/StoryBuilder.Core.Tests/OrganizationGraphTests.cs` covers typed graph edges, provenance, cycle validation, and format-8 round-tripping.
