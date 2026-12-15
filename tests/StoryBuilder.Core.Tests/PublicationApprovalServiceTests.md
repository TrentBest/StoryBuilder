# Publication Approval Service Tests

Covers approved-handoff round trips bound to exact snapshot and edition digests, rejection of rejected candidates, prevention of attestation reuse for another snapshot, workspace append behavior, latest-decision semantics (later rejection supersedes approval), and the requirement for a recorded decision before workspace handoff.

Run with `dotnet test tests/StoryBuilder.Core.Tests/StoryBuilder.Core.Tests.csproj`.