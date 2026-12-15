# Composition Manifest Provenance

Stores the durable relationship between one imported composition manifest and the manuscript sections generated from it. The record pins the source path and Git blob SHA and maps source-authored section IDs to canonical workspace section GUIDs.

The manifest remains authoritative. Generated workspace IDs are not interchangeable with source IDs; the map preserves that distinction across save/restore and publication export.

The aggregate persistence path embeds this identity map and binds it to the exact workspace bytes with SHA-256. Ambiguous or missing provenance is rejected by publication export.

Related: [composition manifest importer](../Services/CompositionManifestImporter.md), [local workspace repository](../../Persistence/LocalStoryWorkspaceRepository.md), [publication snapshot exporter](../Services/PublicationSnapshotExporter.md).