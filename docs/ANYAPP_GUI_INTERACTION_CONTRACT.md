# StoryBuilder and GUI Interaction Contract

## Purpose

This document records the verified boundary between StoryBuilder's host-neutral authoring domain, the Workshop semantic GUI tree, and a native host such as AnyApp. It distinguishes implemented source integration from interaction and verification gaps that remain.

## Ownership

- **StoryBuilder.Core** owns story records, identity, authoring operations, provenance, and workspace semantics. It must not depend on WPF, AnyApp, or a GUI renderer.
- **StoryBuilder.MicroBundle** exposes StoryBuilder capabilities through MicroBundleDomain and provides the semantic authoring adapter.
- **GUI.Core** owns the platform-neutral recursive `GuiNode` model, builders, and typed value-control definitions. It represents controls and stable interaction metadata; it does not execute StoryBuilder operations.
- **GUI.WPF** owns native WPF manifestation and host-supplied dispatch. The renderer does not own story meaning or persistence.
- **AnyApp** owns composition, authorization, command dispatch, persistence, and refreshing the rendered surface.

## Implemented StoryBuilder surface

`StoryBuilderAuthoringSurface` wraps one `StoryBuilderSession`. Its `Root` getter creates a fresh `GuiNode` snapshot from the current workspace; it does not maintain a second copy of story state.

The current root contains stable node IDs and eight actionable controls:

| Control | Command |
|---|---|
| Create timeline | `storybuilder.timeline.create` |
| Create character | `storybuilder.character.create` |
| Create scene | `storybuilder.scene.create` |
| Create manuscript | `storybuilder.manuscript.create` |
| Create timeline event | `storybuilder.event.create` |
| Create manuscript passage | `storybuilder.manuscript.section.create` |
| Link latest event to latest passage | `storybuilder.manuscript.section.link-latest-event` |
| Create publication outlet | `storybuilder.publication.outlet.create` |

The controller accepts these explicit command IDs and rejects unknown IDs without mutation. The link operation requires an event and a passage and reports failure without changing the workspace when either is absent.

In-world publication issuance is a separate typed operation: `IssuePublicationEdition(StoryBuilderPublicationEditionDraft)`. The draft carries outlet identity, edition number, title/content, authored in-world publication time, intended audience, access scope, content format, provenance references, and optional correction lineage. StoryBuilder computes the SHA-256 content hash. Issuance does not imply delivery, receipt, distribution, or observer knowledge.

## Native AnyApp integration

AnyApp's opt-in source-mode launch path is implemented:

```powershell
dotnet run --project AnyApp.csproj -p:WorkshopUseRepositorySources=true -- --storybuilder
```

When the StoryBuilder source checkout is present, AnyApp references the MicroBundle and Persistence projects and passes its shared GUI.Core project path into StoryBuilder's MicroBundle project. This preserves one semantic GUI assembly identity rather than compiling a parallel GUI.Core copy.

The native host currently:

1. Creates a StoryBuilder session and attempts to restore its host-local workspace.
2. Preserves an unreadable existing save and disables persistence for that session rather than silently replacing the file with an empty workspace.
3. Renders `StoryBuilderAuthoringSurface.Root` through `WpfGuiRenderer.Render`.
4. Dispatches the explicit authoring command IDs through a host allow-list.
5. Saves successful edits through `FSM_Serialization` using a temporary file and atomic replacement.
6. Rebuilds the rendered tree from the current domain session after a successful command.

The host allow-list includes the eight commands exposed by the current surface, including publication-outlet creation. Publication-edition issuance remains a typed domain operation; it is not currently exposed as a native GUI control.

The host-local binary save is `%LOCALAPPDATA%/TheSingularityWorkshop/AnyApp/StoryBuilder.workspace.bin`. The persistence store has isolated round-trip tests, a corrupt-save preservation test, and a two-process probe that creates an event and passage, links them, saves in one AnyApp process, and verifies the restored link in a second process.

This is an implemented integration slice, not a claim that StoryBuilder is a complete authoring application or that the entire AnyApp test suite is green. The latest inspected AnyApp .NET workflow (`46820615192`, commit `c67b4708`) built and published the Windows executable but its test step failed. The available workflow summary did not expose the failing test details, so the cause remains unresolved and the process-restart test must not be described as passing CI evidence.

## GUI renderer integration

GUI.Core provides typed semantic definitions for text input, selection, and toggle controls. GUI.WPF has a command-dispatch render overload and a separate value-control-dispatch render overload. StoryBuilder's current semantic surface uses button command metadata only; it does not yet emit editable control definitions.

StoryBuilder pins GUI as a Git submodule at `b2102b263780d78d30f614cb6b2411a15b0613b5`. AnyApp source mode supplies the shared GUI.Core project path from its own source checkout. Do not silently replace the pinned dependency with a moving branch reference or assume that every GUI development API exists in the pinned checkout. Review and validate an exact source revision before changing the submodule pointer.

The current WPF renderer exposes separate button and value-control dispatcher overloads. A combined dispatcher contract is still needed before a single StoryBuilder tree can use editable value controls and actionable buttons together without a host-side composition workaround.

## Current verification

StoryBuilder authoring-surface tests cover:

- Stable root identity and explicit command metadata for the timeline, character, scene, and manuscript controls.
- Publication-outlet button identity and command metadata.
- A successful command changing the next semantic snapshot.
- Publication-outlet and issued-edition records appearing in the refreshed projection.
- Rejection of an unsupported command without workspace mutation.

AnyApp's StoryBuilder persistence tests cover:

- Workspace round-trip with stable event, manuscript, and section identities and preserved event-to-section links.
- A two-process native application persistence probe.
- Preservation of an unreadable existing save.

These source tests and workflow declarations do not establish that the latest AnyApp CI test step passed. They also do not yet prove interactive native value editing, record selection/edit workflows, publication-edition issuance through the GUI, or the full composition-package path through FSM_COS.

## Remaining work

1. Add a combined GUI.WPF dispatch entry point so buttons and typed value controls can be rendered and dispatched in one semantic tree.
2. Add stable editable field definitions and field-change command IDs to StoryBuilder without creating a second source of story state.
3. Extend the AnyApp host to dispatch and validate those field changes, then refresh from the same session.
4. Add host-level tests for button dispatch, value changes, refreshed projection, save, process exit, and reopen; diagnose the failing AnyApp test workflow before treating the native proof as verified.
5. Expose typed publication-edition issuance through an intentional authoring workflow, including provenance and correction lineage.
6. Keep the SVG view derived from the same workspace/session records; it remains a projection, not a second source of canon.
7. Validate the exact GUI dependency revision before updating StoryBuilder's submodule pointer.

No package publication, release, merge, branch deletion, force-push, or deployment is authorized by this interaction contract.
