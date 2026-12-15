# Host Workspace Browser Tests

Uses browser-driven host tests to verify that manuscript state and the Story Forge temporal archive survive browser reload and Web host process restart. It also verifies that browser-storage denial is reported explicitly while an intentional fresh-start path still persists to the host.

Run with `dotnet test tests/StoryBuilder.WebDemo.BrowserTests/StoryBuilder.WebDemo.BrowserTests.csproj` after the workflow's Chromium installation step.