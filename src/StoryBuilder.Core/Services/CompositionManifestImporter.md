# Composition Manifest Importer

Imports schemaVersion 1 composition-manifest JSON into an editable `StoryBuilderSession`. The import result includes an explicit source-section-to-workspace-section identity map so authored source IDs remain stable across workspace persistence and later export.

The importer validates the manifest shape and source Git blob SHA, builds manuscript sections and associated story-domain records, and retains the manifest's source identity rather than treating generated GUIDs as equivalent. The compatibility `Import` entry point returns only the session; `ImportWithIdentityMap` returns the provenance-bearing result.

Related: [composition provenance](../Models/CompositionManifestProvenance.md), [local repository](../../Persistence/LocalStoryWorkspaceRepository.md), and [publication snapshot exporter](PublicationSnapshotExporter.md).