# StoryBuilder and GUI Interaction Contract

## Purpose

This document records the implemented boundary between StoryBuilder's authoring domain, the Workshop semantic GUI tree, GUI renderer adapters, and a native host such as AnyApp. It distinguishes domain state from UI projection, host authorization, and persistence.

## Ownership

- **StoryBuilder.Core** owns story records, identity, authoring operations, provenance, and workspace semantics. It has no dependency on WPF, AnyApp, or a GUI renderer.
- **StoryBuilder.MicroBundle** exposes StoryBuilder capabilities through MicroBundleDomain and projects one StoryBuilder session into a semantic authoring surface.
- **GUI.Core** owns the platform-neutral recursive `GuiNode` model, semantic builders, and typed control definitions for text input, selection, and toggles. Text input can explicitly declare multiline behavior without introducing a platform dependency.
- **GUI.WPF** manifests semantic nodes as native WPF controls and forwards value changes and activation commands to host-supplied dispatchers.
- **AnyApp** owns native host composition, authorization, command allow-listing, dispatch, aggregate persistence/migration through StoryBuilder.Persistence, and refreshing the rendered surface.

## Implemented authoring workflow

`StoryBuilderAuthoringSurface` wraps one `StoryBuilderSession`. Its `Root` getter creates a fresh `GuiNode` snapshot from the current workspace. The semantic tree is a projection, not a second source of story state.

The surface currently exposes:

| Capability | Semantic identity / command |
|---|---|
| Name draft | `storybuilder-name-draft` / `storybuilder.draft.name.set` |
| Create timeline | `storybuilder.timeline.create` |
| Create character | `storybuilder.character.create` |
| Create scene | `storybuilder.scene.create` |
| Create manuscript | `storybuilder.manuscript.create` |
| Create timeline event | `storybuilder.event.create` |
| Create manuscript passage | `storybuilder.manuscript.section.create` |
| Link latest event to latest passage | `storybuilder.manuscript.section.link-latest-event` |
| Create publication outlet | `storybuilder.publication.outlet.create` |
| Select manuscript | `storybuilder-manuscript-select` / `storybuilder.manuscript.select` |
| Select passage | `storybuilder-passage-select` / `storybuilder.manuscript.passage.select` |
| Edit passage title | `storybuilder-passage-title` / `storybuilder.manuscript.passage.title.set` |
| Edit passage body | `storybuilder-passage-body` / `storybuilder.manuscript.passage.body.set` |
| Save passage | `storybuilder-passage-save` / `storybuilder.manuscript.passage.save` |

Manuscript and passage selectors use stable GUID identities rather than display labels. The controller verifies that a selected passage belongs to the selected manuscript. Invalid or foreign IDs fail closed without changing workspace state.

Passage title and body edits are held as controller drafts until the explicit Save passage command. Saving calls `StoryBuilderSession.UpdateManuscriptSection`, so the domain session remains the mutation boundary and emits its normal change notification. The body control uses the semantic multiline text-input option. The surface then projects the updated manuscript and passage from the same session.

The controller still exposes only a bounded set of known command IDs. Unknown commands and invalid selections are rejected; arbitrary method names and reflection dispatch are not supported.

In-world publication issuance remains a typed operation: `IssuePublicationEdition(StoryBuilderPublicationEditionDraft)`. The draft carries outlet identity, edition number, title/content, authored in-world publication time, intended audience, access scope, content format, provenance references, and optional correction lineage. StoryBuilder computes the SHA-256 content hash. Issuance does not imply delivery, receipt, distribution, or observer knowledge; publication-edition issuance is not yet a native surface control.

## Native AnyApp integration

The opt-in source-mode launch path is:

```powershell
dotnet run --project AnyApp.csproj -p:WorkshopUseRepositorySources=true -- --storybuilder
```

When the StoryBuilder source checkout is present, AnyApp references the MicroBundle and Persistence projects and supplies its shared GUI.Core project path. This preserves one semantic GUI assembly identity rather than compiling a parallel GUI.Core copy.

The native host:

1. Creates a StoryBuilder session and restores the preferred `SBA1` aggregate when present; a legacy workspace-only save is an explicit migration input.
2. Preserves an unreadable existing save and disables persistence for that session rather than silently replacing the file with an empty workspace.
3. Renders `StoryBuilderAuthoringSurface.Root` through the combined `WpfGuiRenderer.Render(root, commandDispatcher, controlDispatcher)` entry point.
4. Allows only the known StoryBuilder button commands and semantic value-change command IDs.
5. Routes selection and text changes by the stable `ChangeCommandId` declared on each typed GUI control.
6. Refreshes the tree after selection changes and after successful save commands.
7. Does not rebuild the visual tree on each text change, preserving native text-box focus while typing.
8. Saves successful domain edits through StoryBuilder.Persistence `LocalStoryWorkspaceRepository.SaveAuthoringAsync` as one atomic `SBA1` `.sbwa` aggregate containing the canonical workspace and independent Story Forge archive. AnyApp does not duplicate the serializer.

The preferred host-local aggregate is `%LOCALAPPDATA%/TheSingularityWorkshop/AnyApp/bundle-{StoryBuilderAuthoringBundle.BundleId:X16}.sbwa`. The legacy `StoryBuilder.workspace.bin` is read through StoryBuilder's existing `SBW1` reader and renamed `.migrated` only after the aggregate write succeeds. A corrupt preferred `.sbwa` fails closed rather than falling back to a stale legacy file. The two-process native probe creates a timeline, provenance-bearing temporal event, and time-bounded entity-state fact, then verifies stable IDs, certainty, provenance, and query results after restart. Separate passage tests verify event-to-passage links and edited passage title/body restoration.

## GUI dependency pin

StoryBuilder pins GUI as a Git submodule at the exact validated commit:

`78d8f314343726a2a119d2c380cc5aa6b05ede88`

That GUI revision adds opt-in multiline behavior to `TextInputDefinition`, renders it as a wrapping WPF text box with return-key and vertical-scroll support, and includes Core and WPF regression coverage. The GUI package workflow for this exact revision completed successfully; package publication was skipped. Do not replace the submodule with a moving branch reference. Validate an exact source revision before changing the pin.

AnyApp source mode separately checks out its source dependencies and supplies the shared GUI.Core project path. The host must continue to use the combined renderer overload so button activation and value-change dispatch coexist in one tree.

## Latest CI evidence

The implementation described above has completed these repository workflow checks:

- StoryBuilder site-bearing source commit [844d29f](https://github.com/TrentBest/StoryBuilder/commit/844d29f57e092c54644dcbdea90ece36478e0abc) passed [.NET workflow #48901336006](https://github.com/TrentBest/StoryBuilder/actions/runs/48901336006): 220 StoryBuilder Core tests, 31 Story Forge tests, and 3 WebDemo browser tests passed, including browser reload and host-process restart verification. Later development commits through `02425271` are documentation-only refinements; their exact-head CI runs are tracked separately.
- [GUI Package GUI workflow 47468326239](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/47468326239) completed successfully, including WPF tests and package-consumer verification. NuGet publication was skipped.
- StoryBuilder Pages run [48901336282](https://github.com/TrentBest/StoryBuilder/actions/runs/48901336282) passed static experience assembly, Jazz Hands stamping, destination/HTML validation, asset packaging, artifact upload, and the CiAi repository/progress/AgentOnboarding contract. Artifact `github-pages` ID `16583072424` (69,423 bytes); canonical branch-pair and deploy jobs were skipped.
- Historical prior workspace-only increment: [AnyApp .NET workflow 47468796945](https://github.com/TrentBest/AnyApp/actions/runs/47468796945) passed 107 tests and produced a Windows x64 self-contained single-file artifact. It predates native `SBA1` aggregate adoption and is not the current persistence proof.
- Current exact-head native aggregate proof: AnyApp development commit `b353d5df04915b09bd4785e433e9178de1e10cc6`; [.NET workflow #48885046921](https://github.com/TrentBest/AnyApp/actions/runs/48885046921) passed 151 tests, including legacy migration, stable aggregate save/load, fail-closed corrupt-aggregate handling, and the two-process temporal archive restart probe. [Pages workflow #48885047481](https://github.com/TrentBest/AnyApp/actions/runs/48885047481) passed the artifact build and CiAi contract validation; its deploy job was skipped. [CiAi evidence run #48885047070](https://github.com/TrentBest/AnyApp/actions/runs/48885047070) passed. This is opt-in source-mode evidence, not public package compatibility or a Pages deployment.

The Sith Policy checks still report additional branches outside the two-branch policy. They were not deleted:

- StoryBuilder: `feature/surps-storybuilder-pages` (owned by the separate Pages workstream).
- AnyApp: `fix/bridge-origin-allowlist` and `integration/ciai-repository-contract`.

The human owner should review these branches and decide when to delete them.

## Verification and remaining boundaries

Automated coverage now includes:

- StoryBuilder controller tests for selection, draft editing, save-through-session behavior, and rejection of a passage that belongs to another manuscript.
- StoryBuilder surface tests for stable manuscript/passage selectors, title input, multiline body input, and the explicit save command.
- Existing authoring, lifecycle, composition, publication, and persistence tests.
- GUI Core tests for multiline semantic input definitions.
- GUI WPF tests for multiline rendering, return-key support, wrapping, scrolling, and the combined command/value dispatcher.
- AnyApp aggregate persistence tests for stable `SBA1` save/load, legacy workspace-only migration after durable write, fail-closed corrupt preferred aggregate, and two-process restoration/query of temporal events and entity-state facts with provenance and certainty; separate tests verify edited passage content and event links across restart.

The native authoring increment is intentionally narrow: it edits the title and body of an existing passage. It does not yet provide rich-text composition, passage reordering, scene-to-passage composition, direct event provenance editing, or publication-edition issuance through the native GUI. Event linking remains the existing explicit latest-event/latest-passage action; it is not a substitute for a full provenance editor.

The StoryBuilder Pages build remains owned by the separate Pages workstream. This implementation does not modify Pages deployment behavior. No package release, NuGet publication, merge, branch deletion, or deployment is performed by this integration work.
## Cross-host Story Forge aggregate persistence — 11 December 2026

StoryBuilder now provides a tested `SBA1` aggregate document and an atomic `.sbwa` repository API that compose the canonical `SBW1` workspace with the separate `SFG1` temporal archive. The aggregate also embeds a source-section identity map bound to the exact workspace bytes.

Native AnyApp now uses this aggregate through `StoryBuilderDesktopPersistenceStore` and `LocalStoryWorkspaceRepository`. The legacy `StoryBuilder.workspace.bin` is loaded by StoryBuilder's existing `SBW1` reader and migrated only after the aggregate write succeeds; a corrupt preferred `.sbwa` fails closed. The exact-head two-process test proves restoration and querying of timeline, temporal event, and entity-state records with stable identity, certainty, and provenance. The broader native UI still does not expose every Story Forge authoring operation.

The WebDemo `StoryBuilderPersistenceCoordinator` and native AnyApp store both use the aggregate repository API. The `/story-forge` page authors timelines, events, and state facts, with browser acceptance across reload and host restart; AnyApp's separate-process probe verifies temporal archive restoration/query after process restart. AnyApp issue [#69](https://github.com/TrentBest/AnyApp/issues/69) is closed. No Pages deployment is implied by this local host integration.

