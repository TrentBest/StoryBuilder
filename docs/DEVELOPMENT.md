# Development and Verification

## Prerequisites

- .NET 10 SDK
- Git
- PowerShell (for the Playwright browser-test installation script)
- Chromium for the WebDemo browser acceptance suite

The interactive workbench uses the GUI.SVG source pinned as a Git submodule. Initialize it after cloning:

```sh
git submodule update --init --recursive
```

A fresh clone can use `git clone --recurse-submodules https://github.com/TrentBest/StoryBuilder.git`.

## Build and test

The authoritative command sequence is maintained in [`.github/workflows/dotnet.yml`](../.github/workflows/dotnet.yml). From the repository root:

```sh
dotnet build src/StoryBuilder.Core/StoryBuilder.Core.csproj --configuration Release
dotnet build src/StoryBuilder.FSM/StoryBuilder.FSM.csproj --configuration Release
dotnet build src/StoryBuilder.MicroBundle/StoryBuilder.MicroBundle.csproj --configuration Release
dotnet build src/StoryBuilder.FSM_COS/StoryBuilder.FSM_COS.csproj --configuration Release
dotnet build src/StoryBuilder.Persistence/StoryBuilder.Persistence.csproj --configuration Release
dotnet build src/StoryBuilder.StoryForge/StoryBuilder.StoryForge.csproj --configuration Release
dotnet build samples/StoryBuilder.Quickstart/StoryBuilder.Quickstart.csproj --configuration Release
dotnet build samples/StoryBuilder.WebDemo/StoryBuilder.WebDemo.csproj --configuration Release
dotnet test tests/StoryBuilder.Core.Tests/StoryBuilder.Core.Tests.csproj --configuration Release
dotnet test tests/StoryBuilder.StoryForge.Tests/StoryBuilder.StoryForge.Tests.csproj --configuration Release
dotnet build tests/StoryBuilder.WebDemo.BrowserTests/StoryBuilder.WebDemo.BrowserTests.csproj --configuration Release
pwsh tests/StoryBuilder.WebDemo.BrowserTests/bin/Release/net10.0/playwright.ps1 install --with-deps chromium
dotnet test tests/StoryBuilder.WebDemo.BrowserTests/StoryBuilder.WebDemo.BrowserTests.csproj --configuration Release --no-build
```

The verification layers are deliberately separate:

- **Core tests** cover authoring records and workflows, lifecycle transitions, workspace identity and reference integrity, composition contracts, binary persistence and backward-compatible readers, and campaign-session journal ownership/sequence/canon boundaries.
- **Story Forge tests** cover temporal records, projections, and query behavior.
- **Browser acceptance tests** verify the interactive WebDemo host's persisted workspace through browser reload and host-process restart.
- **Pages workflow** assembles and validates the static showcase artifact, its destinations, accessibility structure, build provenance, and CiAi repository/progress contracts. A successful artifact build is not a deployment.

Run the exact current-head Actions checks before treating a change as verified. A build passing does not imply that the test suites, browser acceptance, Pages artifact, or publication gate passed.

## Architecture guardrails

- Keep the domain core host-neutral and dependency-light.
- Keep StoryBuilder responsible for authoring, composition, provenance, and publication semantics; do not absorb Story Forge, Experiences lifecycle, FSM_COS arbitration, or AnyApp host responsibilities.
- Keep implementation records separate from fictional canon.
- Preserve surface wording and attribution in vocabulary indexing.
- Do not turn suggested character traits into facts without author action.
- Keep scene narration editable and grounded in recorded beats.
- Treat campaign-session journal entries as attributed actual-play observations, not canonical world events. Canonical outcomes require explicit adjudication and confirmation.
- Keep the GUI.SVG dependency source-pinned; do not require an unpublished NuGet package.
- Keep Renderer and Visualize integrations behind their actual contracts; illustrative Pages art is not proof of runtime integration.

## Pages and publication

The Pages artifact is built and validated automatically from `development`. Deployment is a separate, explicitly authorized manual operation: dispatch the Pages workflow from `development` with `deploy: true`, after its build and CiAi contract checks pass and the canonical `development` / `master` branch pair is confirmed.

No package publishing or release is enabled by this development guide. Package publication requires explicit authorization from the repository owner.
