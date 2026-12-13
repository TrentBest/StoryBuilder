# SceneComposer

## Purpose

`SceneComposer` converts explicit scene-beat fields into deterministic, editable narration text. It does not infer missing actions, motives, outcomes, or sensory detail.

## Operations

- `Create` constructs a scene shell with a title, optional location, and capture mode.
- `AddBeat` appends a recorded beat to a scene.
- `ComposeNarrationBeat` produces the first-pass line for exactly one beat. This supports authoring surfaces that need a one-to-one text-to-beat provenance mapping.
- `ComposeNarration` composes the ordered beat lines and optional location heading for whole-scene preview/copy.

## Provenance boundary

The composer is a text transformation, not a canon acceptance service. The Stage can use `ComposeNarrationBeat` to seed independently editable text blocks, then construct a `NarrationDraftProposal` whose text ranges cite only the corresponding source beat and its linked event IDs. The proposal validator and `StoryBuilderSession.AcceptNarrationDraft` remain responsible for validation, stale-source rejection, and explicit acceptance.

## Native authoring workflow

The native `StoryBuilderAuthoringSurface` exposes the deterministic path from a selected scene to a selected manuscript passage:

1. Select a scene, manuscript, and passage.
2. Compose a preview from the scene's recorded beats in sequence.
3. Review the preview; composition does not mutate the manuscript.
4. Supply an author identity and explicitly accept the preview.
5. Acceptance stores the text, scene link, linked event IDs, and an immutable `NarrationAcceptanceRecord` in one manuscript replacement.

The authoring controller builds a `NarrationDraftRequest` from the exact selected beat snapshot and constructs one provenance segment per emitted beat line. The deterministic composer identifies itself as `storybuilder.scene-composer`; this is not an external model/provider call. If a source beat changes before acceptance, the session rejects the stale request. AnyApp explicitly allow-lists scene selection, preview, author-draft input, and acceptance; preview and author-draft input do not save manuscript changes.

The accepted passage records the source scene in `SceneIds` and unions the referenced event IDs into `EventIds`. Editing the passage later does not erase its append-only narration acceptance history.

## Example

```csharp
var composer = new SceneComposer();
var line = composer.ComposeNarrationBeat(scene.Beats[0]);
var fullDraft = composer.ComposeNarration(scene);
```

The two methods use the same per-beat formatter, so whole-scene preview and individually mapped blocks do not drift in sentence formatting.


## Versioned consumer snapshot

`AuthoredSceneBeatManifestExporter` provides a read-only, versioned snapshot for external Experience and presentation consumers. It exports the selected current scene revision, ordered beat identities, intent, optional timing, text alternatives, event links, and exact visual-asset revision metadata. The export is not a playback plan or renderer command stream. See [the authored scene/beat contract](AUTHORED_SCENE_BEAT_CONTRACT.md) and its [JSON Schema](../contracts/authored-scene-beat.v1.schema.json).
