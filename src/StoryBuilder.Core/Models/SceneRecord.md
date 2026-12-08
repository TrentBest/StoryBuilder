# SceneRecord and SceneBeat

![The Singularity Workshop moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

## Purpose

`SceneRecord` is an authored portrayal container: it groups ordered `SceneBeat` records without turning those beats into canonical world events. Stable scene and beat IDs let manuscripts, timeline events, and other StoryBuilder records refer to the same authored material.

## Current scene fields

- **Identity and context:** `Id`, `Title`, free-form `Location`, optional canonical `PlaceId`, and `Purpose`.
- **Capture lifecycle:** `CaptureMode` and `Status`.
- **Ordered content:** `Beats`, `CreatedAtUtc`, and `UpdatedAtUtc`.
- **Beat identity/order:** `Id` and `Sequence`.
- **Portrayal content:** `Kind`, optional `ActorId` / `ActorLabel`, `Action`, `Reaction`, `Dialogue`, `PoseOrPosition`, `EmotionalTone`, and `CaptureNote`.
- **Interpretation/provenance:** `Attribution`, `CanonStatus` (`Status`), and linked canonical `EventIds`.

These are the fields implemented today. Explicit beat intent, neutral timing, caption/transcript alternatives, authored revision lineage, and rights-aware external media references remain gaps in the canonical authoring contract; they must not be implied by the existing capture notes or event links.

## Use cases

1. Create a scene with a title and optional location/place identity.
2. Capture only the material the author knows: an actor, action, reaction, line, pose, or transition.
3. Reorder beats with `ReorderBeats`; it requires a complete, duplicate-free permutation and normalizes sequence numbers.
4. Link a canonical world event to the beat that portrays it. Removing a link does not delete the event or beat.
5. Generate editable narration from recorded information. The composer must not invent missing motive, physics, injury, sensory detail, or outcomes.

## Domain boundaries

A scene beat is an authored instruction/portrayal, not proof that an event occurred and not a renderer command. StoryBuilder.Core owns identities, authoring semantics, ordering, canon status, and provenance. Visualize/Renderer/GUI/host providers own portrayal and presentation. No provider-specific frame, playback, GPU, browser, or host lifecycle belongs in this Core model.

## Persistence

Scenes and beats are stored inline in `StoryWorkspaceBinaryDocument` (`SBW1`). The current writer emits format 7 and the reader accepts formats 4–7. A future extension must use a deliberate format migration, retain all supported legacy reads, and add deterministic round-trip and byte-level compatibility tests. See [StoryWorkspaceBinaryDocument UML](../../../docs/UML/StoryWorkspaceBinaryDocumentUML.md).

## UML

See [SceneRecord UML](../../../docs/UML/SceneRecordUML.md) for the class diagram and use cases.
