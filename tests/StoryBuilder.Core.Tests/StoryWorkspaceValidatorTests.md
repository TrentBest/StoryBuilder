# Story Workspace Validator Tests

Exercises non-mutating detection of dangling and cross-type duplicate identities, nested section/beat references, missing canonical places, invalid character/organization/event/campaign links, and malformed restored enum values. Authoring-boundary tests verify that invalid asset kinds/rights/reviews, non-contiguous revisions, malformed page regions, missing rights evidence, invalid campaign/session state, and invalid experience decisions are rejected without partial mutation. It also verifies validated Experience definition updates and snapshotting of design decisions.

Run with `dotnet test tests/StoryBuilder.Core.Tests/StoryBuilder.Core.Tests.csproj`.