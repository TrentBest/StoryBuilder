# Authored Scene/Beat Manifest — UML and Use Cases

## Class model

```mermaid
classDiagram
  class StoryWorkspace {
    +Scenes
    +VisualAssets
    +Validate()
  }
  class SceneRecord {
    +Id
    +RevisionId
    +RevisionNumber
    +Beats
  }
  class SceneBeat {
    +Id
    +Sequence
    +EventIds
    +TextAlternatives
    +MediaReferences
  }
  class VisualAssetRecord {
    +Id
    +Revisions
  }
  class VisualAssetRevision {
    +Id
    +AssetLocation
    +ContentSha256
    +RightsStatus
  }
  class AuthoredSceneBeatManifestExporter {
    +Export(workspace, sceneId)
    +ExportJson(workspace, sceneId)
  }
  class AuthoredSceneBeatManifest {
    +Schema
    +WorkspaceId
    +SceneRevisionId
    +Beats
  }
  StoryWorkspace "1" --> "*" SceneRecord
  SceneRecord "1" --> "*" SceneBeat
  StoryWorkspace "1" --> "*" VisualAssetRecord
  VisualAssetRecord "1" --> "*" VisualAssetRevision
  AuthoredSceneBeatManifestExporter ..> StoryWorkspace : validates and reads
  AuthoredSceneBeatManifestExporter ..> AuthoredSceneBeatManifest : creates
  SceneBeat --> VisualAssetRevision : exact revision reference
```

## Use cases

- **Export a scene revision:** validate the complete workspace, resolve the requested scene, sort beats by sequence, and produce the v1 portable record.
- **Preserve provenance:** retain scene/revision lineage, beat event IDs, text alternative source IDs, and exact visual revision/rights metadata.
- **Reject unsafe export:** fail on workspace integrity errors or a missing scene rather than silently emitting an incomplete manifest.

The manifest is a snapshot contract. It does not execute a cinematic, own visual bytes, or replace the editable workspace.

Source: `AuthoredSceneBeatManifest.cs`, `AuthoredSceneBeatManifestExporter.cs`, and `VisualAssetRecord.cs`.