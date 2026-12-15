# Composition Manifest Importer Tests

Covers successful import of the 33-page Lenny composition in source order, stable source-ID mapping, and generated visual targets. Negative cases cover unsupported or missing schema version, missing/out-of-order pages, malformed Git blob SHA, and duplicate source IDs across dedication, story pages, and closing material.

Run with `dotnet test tests/StoryBuilder.Core.Tests/StoryBuilder.Core.Tests.csproj`.