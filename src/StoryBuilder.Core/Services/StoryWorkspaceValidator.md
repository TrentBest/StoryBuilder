# StoryWorkspaceValidator

## Organization support

Organization IDs and relationship IDs participate in workspace-wide identity validation and generic related-record lookup. Organization and relationship source IDs must resolve to workspace sources. Relationship endpoints must resolve to organizations; self-links are rejected; parent and predecessor directed graphs are cycle-checked. Event organization participant IDs are validated independently of character participants.

## Campaign adjudication support

The validator includes adjudication and GM-intervention identities in workspace-wide duplicate checks. It checks campaign/action/session references, accepted-event ownership, non-accepting decisions with event links, typed affected-record scope, decision metadata, supersession ownership, and multiple current adjudications. Intervention validation covers campaign/session ownership, metadata, affected-record scope, resulting canonical event ownership, and duplicate superseding interventions.

## Verification

See `tests/StoryBuilder.Core.Tests/OrganizationAuthoringTests.cs` for organization identity, mixed participants, vocabulary, and persistence. `tests/StoryBuilder.Core.Tests/OrganizationGraphTests.cs` covers typed graph edges, provenance, cycle validation, and format-8 round-tripping. [CampaignAdjudicationTests](../../../tests/StoryBuilder.Core.Tests/CampaignAdjudicationTests.md) covers the campaign decision vertical slice.
