# StoryBuilder and GUI Interaction Contract

## Purpose

This document records the verified boundary between StoryBuilder's host-neutral authoring domain, the Workshop semantic GUI tree, and a native host such as AnyApp. It distinguishes the implemented StoryBuilder projection from host integration that is still outstanding.

## Ownership

- **StoryBuilder.Core** owns story records, identity, authoring operations, provenance, and workspace semantics. It must not depend on WPF, AnyApp, or a GUI renderer.
- **StoryBuilder.MicroBundle** exposes StoryBuilder capabilities through MicroBundleDomain and provides the semantic authoring adapter.
- **GUI.Core** owns the platform-neutral recursive `GuiNode` model and builders. It represents controls and stable interaction metadata; it does not execute StoryBuilder operations.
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

## Required host interaction path

1. Construct or select the StoryBuilder session belonging to the composed bundle.
2. Obtain `StoryBuilderAuthoringSurface.Root` and render that semantic snapshot through the shared GUI adapter.
3. Bind each actionable node's `onClickCommand` to an explicit host dispatcher. The host must not invoke arbitrary method names or use reflection.
4. Dispatch the command to `StoryBuilderAuthoringSurface.Execute`; display the result to the author.
5. After a successful mutation, request `Root` again and render the new snapshot. A stale visual tree is not evidence of a completed interaction.
6. Persist the changed workspace through the host's selected persistence boundary.
7. Verify the complete path with host-level tests: activation, domain mutation, refreshed projection, save, process exit, and reopen.

The current surface is a useful semantic proof, not a complete authoring application. It currently exposes create/link actions and publication summaries; it does not yet provide stable editable field definitions or full record-selection/editing workflows.

## GUI renderer integration

The GUI `development` branch provides a WPF renderer overload with host-supplied command dispatch, as well as a separate typed control-change dispatcher for editable text, selection, and toggle definitions. StoryBuilder's current semantic surface uses button command metadata only; it does not yet emit those editable control definitions.

StoryBuilder pins GUI as a Git submodule at `b2102b263780d78d30f614cb6b2411a15b0613b5`. At the time of this document review, GUI `development` is `6c782decfbec1cc9f050d3cd788614453909bf7f`, 598 commits ahead of that pin. Do not silently replace the pinned dependency with a moving branch reference or assume the newer renderer API is present in the pinned checkout. Review and validate an exact source revision before changing the submodule pointer.

A source-mode host that already builds GUI.Core should override `WorkshopGuiCoreProject` to the same absolute GUI.Core project path used by the host. This avoids compiling parallel copies of the semantic assembly. It does not, by itself, complete bundle materialization, surface selection, dispatch, refresh, or persistence integration.

## Current verification

The StoryBuilder authoring-surface tests currently cover:

- Stable root identity and command metadata for the timeline, character, scene, and manuscript controls.
- A successful command changing the next semantic snapshot.
- Publication-outlet and issued-edition records appearing in the refreshed projection.
- Rejection of an unsupported command without workspace mutation.

These tests do not yet prove native host dispatch, editable control changes, GUI renderer integration, or a full AnyApp create/edit/save/exit/reopen journey. The browser persistence tests are a separate WebDemo host proof and must not be presented as native AnyApp integration evidence.

## Remaining work

1. Select and materialize the StoryBuilder surface for a real AnyApp-composed bundle.
2. Consume a reviewed, exact GUI source revision that includes the required renderer dispatch contract.
3. Wire button dispatch and refreshed-root rendering through the actual host.
4. Add typed editable controls and stable field-change command IDs for the authoring operations that need editing.
5. Add host-level tests for dispatch, mutation, refresh, and persistence across restart.
6. Keep the SVG view derived from the same workspace/session records; it remains a projection, not a second source of canon.

No package publication, release, merge, branch deletion, force-push, or deployment is authorized by this interaction contract.
