# StoryBuilder Authoring Binary Document Tests

Covers round-trip persistence of the canonical workspace alongside the independent temporal archive, compatibility with the version-one aggregate envelope without a source identity map, and rejection of unsupported envelope versions, truncated nested documents, and trailing bytes.

Run with `dotnet test tests/StoryBuilder.StoryForge.Tests/StoryBuilder.StoryForge.Tests.csproj`.