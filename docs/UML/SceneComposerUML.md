# SceneComposer UML

## Class diagram

```mermaid
classDiagram
class SceneComposer {
  +Create(title, location, mode) SceneRecord
  +AddBeat(scene, beat) SceneRecord
  +ComposeNarration(scene) string
}
class AuthoredSceneBeatManifestExporter {
  +Export(workspace, sceneId) AuthoredSceneBeatManifest
  +ExportJson(workspace, sceneId) string
}
class AuthoredSceneBeatManifest {
  +string Schema
  +Guid WorkspaceId
  +Guid SceneId
  +Guid SceneRevisionId
  +int SceneRevisionNumber
  +List~AuthoredSceneBeatManifestBeat~ Beats
}
SceneComposer ..> SceneRecord
SceneComposer ..> SceneBeat
AuthoredSceneBeatManifestExporter ..> StoryWorkspaceValidator : validates first
AuthoredSceneBeatManifestExporter ..> SceneRecord : selects current revision
AuthoredSceneBeatManifestExporter ..> AuthoredSceneBeatManifest : exports
```

## Use case

After a player or author records beats, the composer produces an editable narration draft in sequence order. It does not silently fill gaps in the record.

The exporter provides a separate read-only consumer boundary: it validates the workspace and serializes the selected current scene revision, beat order/intent, text alternatives, event links, and exact media revision provenance as `storybuilder.authored-scene-beat.v1`. It does not create playback instructions or renderer commands.
