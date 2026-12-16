# Host Workspace Browser Tests

Uses browser-driven host tests to verify that manuscript state, the Story Forge temporal archive, and Campaign Room actual-play records survive browser reload and Web host process restart. The campaign scenario exercises session journaling, participant-action adjudication, and an independent GM intervention through the actual UI, then verifies the persisted workspace records. It also verifies that browser-storage denial is reported explicitly while an intentional fresh-start path still persists to the host.

Run with `dotnet test tests/StoryBuilder.WebDemo.BrowserTests/StoryBuilder.WebDemo.BrowserTests.csproj` after the workflow's Chromium installation step.