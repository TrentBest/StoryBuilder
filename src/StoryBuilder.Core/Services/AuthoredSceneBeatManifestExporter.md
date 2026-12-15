# Authored Scene/Beat Manifest Exporter

Exports one current scene revision from a validated `StoryWorkspace` into the v1 authored scene/beat manifest. It preserves scene and revision identities, supersession, capture metadata, ordered beats, event links, attributed text alternatives, and media references resolved to exact visual asset revisions.

`ExportJson` emits indented camelCase JSON with enum values serialized as camelCase strings. Export fails when workspace integrity is broken or the requested scene does not exist; it does not invent missing asset metadata.

Related: [manifest model](../Models/AuthoredSceneBeatManifest.md), [JSON schema](../../../contracts/authored-scene-beat.v1.schema.json), [authoring contract](../../../docs/AUTHORED_SCENE_BEAT_CONTRACT.md).