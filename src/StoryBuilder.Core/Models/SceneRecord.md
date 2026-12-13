# SceneRecord and SceneBeat

![The Singularity Workshop moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

## Purpose

`SceneRecord` is an authored portrayal container: it groups ordered `SceneBeat` records without turning those beats into canonical world events. Stable scene and beat IDs let manuscripts, timeline events, and other StoryBuilder records refer to the same authored material.

## Scene identity and revision

- **Logical identity:** `Id` remains stable when a scene is revised.
- **Revision identity:** `RevisionId` identifies the current authored revision; `RevisionNumber` is positive and advances when `StoryBuilderSession.UpdateScene` replaces the current scene.
- **Lineage:** `SupersedesRevisionId` identifies the immediately preceding revision. This is a lineage pointer, not an embedded historical-content archive. Consumers that need to retain an exact selected revision should retain the exported manifest bytes and their content digest.
- **Context:** title, free-form location, optional canonical `PlaceId`, purpose, capture mode, lifecycle status, and authored timestamps.

## Beat content

Each `SceneBeat` has a stable `Id`, authored `Sequence`, category, optional actor identity/label, action, reaction, dialogue, pose/position, emotional tone, capture note, attribution, canon status, and links to canonical world-event IDs.

The canonical authored contract also includes:

- **Intent:** why this beat belongs in the scene. Intent is not proof that an event occurred and is not a renderer command.
- **Timing intent:** optional positive `IntendedDurationMilliseconds`. It describes author intent only; a consumer decides how or whether to play it.
- **Text alternatives:** stable-ID caption, transcript, or accessibility-description text with language tag, attribution, and source references.
- **Media references:** stable-ID links to one exact `VisualAssetRecord` and `VisualAssetRevision`, with a role and optional usage note. The reference does not copy media bytes or imply permission.

## Media rights and provenance

Rights metadata belongs to the exact immutable `VisualAssetRevision`: declared rights status, rights holder, attribution text, rights statement, license identifier/URI, and an optional StoryBuilder source record supporting the declaration. These are author-supplied provenance fields, not legal conclusions or automatic grants of derivative-use rights. A revision marked `Unspecified` or `RequiresReview` remains visibly unresolved.

## Versioned consumer export

`AuthoredSceneBeatManifestExporter` emits the selected current scene as `storybuilder.authored-scene-beat.v1`. The manifest carries scene/revision identity, ordered beats, explicit intent/timing, text alternatives, event links, and resolved exact media-revision metadata. Its JSON contract is defined in `contracts/authored-scene-beat.v1.schema.json` and documented in [AUTHORED_SCENE_BEAT_CONTRACT.md](../../../docs/AUTHORED_SCENE_BEAT_CONTRACT.md).

The manifest is a read-only authoring snapshot. It contains no renderer commands, GPU handles, browser controls, playback engine, host authorization, or claim that a referenced event occurred.

## Persistence

Scenes and beats are stored inline in `StoryWorkspaceBinaryDocument` (`SBW1`). The writer emits format 9 and the reader accepts formats 4–9. Formats 4–8 remain readable with deterministic defaults for the new fields. See [StoryWorkspaceBinaryDocument UML](../../../docs/UML/StoryWorkspaceBinaryDocumentUML.md).
