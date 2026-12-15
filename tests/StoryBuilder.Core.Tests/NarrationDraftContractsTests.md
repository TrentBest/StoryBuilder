# Narration Draft Contract Tests

Verifies that provider proposals remain request-scoped and that text provenance segments reference only supplied beats/events. Tests cover observer-projection claim restrictions, complete text coverage by source beats, null deserialized collections, event claims outside the projection, and event provenance not associated with cited beats.

Run with `dotnet test tests/StoryBuilder.Core.Tests/StoryBuilder.Core.Tests.csproj`.