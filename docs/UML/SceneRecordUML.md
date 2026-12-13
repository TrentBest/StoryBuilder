# SceneRecord UML

## Class diagram

```mermaid
classDiagram
    class SceneRecord {
        +Guid Id
        +Guid RevisionId
        +int RevisionNumber
        +Guid? SupersedesRevisionId
        +string Title
        +string? Location
        +Guid? PlaceId
        +string? Purpose
        +SceneCaptureMode CaptureMode
        +SceneStatus Status
        +List~SceneBeat~ Beats
        +DateTimeOffset CreatedAtUtc
        +DateTimeOffset UpdatedAtUtc
        +CreateRevision() SceneRecord
        +AddBeat(beat) SceneRecord
        +ReorderBeats(beatIds) SceneRecord
    }
    class SceneBeat {
        +Guid Id
        +int Sequence
        +SceneBeatKind Kind
        +Guid? ActorId
        +string? ActorLabel
        +string? Action
        +string? Reaction
        +string? Dialogue
        +string? PoseOrPosition
        +string? EmotionalTone
        +string? CaptureNote
        +string? Intent
        +int? IntendedDurationMilliseconds
        +string Attribution
        +CanonStatus Status
        +List~Guid~ EventIds
        +List~SceneBeatTextAlternative~ TextAlternatives
        +List~SceneBeatMediaReference~ MediaReferences
    }
    class SceneBeatTextAlternative {
        +Guid Id
        +SceneBeatTextKind Kind
        +string LanguageTag
        +string Text
        +string Attribution
        +List~Guid~ SourceIds
    }
    class SceneBeatMediaReference {
        +Guid Id
        +Guid VisualAssetId
        +Guid VisualAssetRevisionId
        +string Role
        +string? UsageNote
    }
    class VisualAssetRecord {
        +Guid Id
        +List~Guid~ SourceIds
        +List~VisualAssetRevision~ Revisions
    }
    class VisualAssetRevision {
        +Guid Id
        +int RevisionNumber
        +string AssetLocation
        +string MediaType
        +MediaRightsStatus RightsStatus
        +string? RightsHolder
        +string? AttributionText
        +string? RightsStatement
        +string? LicenseIdentifier
        +string? LicenseUri
        +Guid? RightsEvidenceSourceId
    }
    class SourceRecord {
        +Guid Id
    }
    class TimelineEventRecord {
        +Guid Id
        +Guid TimelineId
        +long Sequence
        +string Kind
        +string Description
        +DateTimeOffset RecordedAtUtc
    }
    class PlaceRecord {
        +Guid Id
        +string Name
    }
    SceneRecord o-- SceneBeat : contains
    SceneBeat o-- SceneBeatTextAlternative : localized text
    SceneBeat o-- SceneBeatMediaReference : exact media revision
    SceneRecord --> PlaceRecord : optional canonical place ID
    SceneBeat --> TimelineEventRecord : references by stable ID
    SceneBeatTextAlternative --> SourceRecord : source attribution
    SceneBeatMediaReference --> VisualAssetRecord : asset identity
    SceneBeatMediaReference --> VisualAssetRevision : pinned revision identity
    VisualAssetRevision --> SourceRecord : rights evidence
```

## Revision semantics

`SceneRecord.Id` is the stable logical scene identity. `RevisionId` identifies the current authored revision, `RevisionNumber` advances at the `StoryBuilderSession.UpdateScene` replacement boundary, and `SupersedesRevisionId` identifies the immediately preceding revision. The mutable workspace stores the current scene body, not an append-only archive of prior bodies; consumers that need an exact historical snapshot retain the exported manifest bytes and digest.

## Use cases

- Capture a scene as ordered actions, reactions, dialogue, poses, transitions, or narration.
- Record beat intent and optional timing intent without binding to a playback engine.
- Add caption, transcript, and accessibility-description alternatives with language and source attribution.
- Link a canonical event to the beat that portrays it without duplicating world truth.
- Pin a beat to an exact visual-asset revision and expose the rights/provenance state of that revision.
- Reorder beats using a complete duplicate-free permutation; sequence values are normalized to one-based order.
- Assign a scene to a canonical place while retaining optional free-form location text.

## Consumer contract

`AuthoredSceneBeatManifestExporter` validates the workspace and exports the selected current scene revision as `storybuilder.authored-scene-beat.v1`. The JSON schema is `contracts/authored-scene-beat.v1.schema.json`. The export is authored narrative data—not a renderer command, playback plan, event proof, or host authorization. Renderer, Visualize, GUI, and host implementations retain their own domain responsibilities and evidence.

## Boundaries

StoryBuilder.Core owns scene/beat identity, revision lineage, authoring semantics, order, canon status, text alternatives, event/source links, and rights-aware media references. A beat is authored portrayal data, not proof that a world event occurred. See [the authored scene/beat contract](../../docs/AUTHORED_SCENE_BEAT_CONTRACT.md).
