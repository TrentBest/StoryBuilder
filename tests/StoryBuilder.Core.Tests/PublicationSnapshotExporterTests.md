# Publication Snapshot Exporter Tests

Covers source order, exact page composition/revision, visual approval, immutable edition binding, source provenance from import and restored workspace, serialization round trips, and content digests. Negative cases exercise malformed source SHA, missing/ambiguous/rejected visual review, absent explicit revision, malformed snapshot/section digest, missing or ambiguous manifest provenance, mutated manuscript or edition, renderer-normalized text, and mismatched edition identity.

Run with `dotnet test tests/StoryBuilder.Core.Tests/StoryBuilder.Core.Tests.csproj`.