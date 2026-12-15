# Authored Scene/Beat Manifest

A versioned, portable snapshot of one authored scene revision. The v1 schema carries workspace, scene, revision and supersession identities; title, location/place, purpose, capture mode and status; and ordered beats.

Each beat preserves actor/action/reaction/dialogue/pose/tone/capture intent, optional duration, attribution and canon status, linked event IDs, language-tagged text alternatives with source IDs, and exact visual-asset revision references with location, media type, digest, rights and attribution metadata.

This is an export contract, not a second editable workspace or a runtime cinematic. The exporter validates workspace integrity and resolves media references to exact asset revisions before producing it.

Related: [schema](../../../contracts/authored-scene-beat.v1.schema.json), [exporter](../Services/AuthoredSceneBeatManifestExporter.md), [authoring contract](../../../docs/AUTHORED_SCENE_BEAT_CONTRACT.md).