# Local Story Workspace Repository Tests

Covers SBW1 workspace round trips, verified source-identity-map round trips, and fail-closed behavior when the workspace bytes no longer match the map. Aggregate tests exercise workspace + Story Forge archive + source map persistence, legacy upgrade, corrupt preferred snapshot rejection without fallback, and missing-working-copy behavior.

Run with `dotnet test tests/StoryBuilder.Core.Tests/StoryBuilder.Core.Tests.csproj`.