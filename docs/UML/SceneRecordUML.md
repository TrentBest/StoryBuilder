# SceneRecord UML

## Class diagram

```mermaid
classDiagram
    class SceneRecord {
        +Guid Id
        +string Title
        +string? Location
        +Guid? PlaceId
        +string? Purpose
        +SceneCaptureMode CaptureMode
        +SceneStatus Status
        +List~SceneBeat~ Beats
        +DateTimeOffset CreatedAtUtc
        +DateTimeOffset UpdatedAtUtc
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
        +string Attribution
        +CanonStatus Status
        +List~Guid~ EventIds
    }
    class StoryEvent {
        +Guid Id
        +string Title
    }
    class PlaceRecord {
        +Guid Id
        +string Name
    }
    SceneRecord o-- SceneBeat : contains
    SceneRecord --> PlaceRecord : optional canonical place ID
    SceneBeat --> StoryEvent : references by stable ID
```

## Use cases

- Capture a scene as ordered actions, reactions, dialogue, poses, transitions, or narration.
- Link an event to the exact beat that portrays it without duplicating world truth.
- Reorder beats using a complete duplicate-free permutation; sequence values are normalized to one-based order.
- Assign a scene to a canonical place while retaining optional free-form location text.

## Contract boundary

This diagram describes the current Core model, not a complete cross-host Experience contract. Explicit beat intent, neutral timing, caption/transcript alternatives, authored revision lineage, and rights-aware media references are not yet represented. A beat is authored portrayal data, not a renderer command or evidence that a world event occurred.
