# StoryWorkspaceBinaryDocument UML

## Class diagram

```mermaid
classDiagram
    class StoryWorkspaceBinaryDocument {
        +StoryWorkspace Workspace
        +List~VocabularyConcept~ Synonyms
        +FromSession(session) StoryWorkspaceBinaryDocument
        +RestoreInto(session)
        +Pack(stream)
        +Unpack(stream)
        -WriteWorkspace(stream, workspace)
        -ReadWorkspace(stream, formatVersion) StoryWorkspace
    }
    class PublicationOutlet {
        +Guid Id
        +string Name
        +string ArtifactType
        +string Description
    }
    class InWorldPublicationEdition {
        +Guid Id
        +Guid OutletId
        +int EditionNumber
        +string Content
        +string ContentSha256
        +string InWorldPublishedAt
        +Guid? SupersedesEditionId
    }
    StoryWorkspaceBinaryDocument ..|> IBinarySerializable
    StoryWorkspaceBinaryDocument ..> StoryWorkspace
    StoryWorkspaceBinaryDocument ..> SceneRecord
    StoryWorkspaceBinaryDocument ..> SceneBeat
    StoryWorkspaceBinaryDocument ..> PublicationOutlet
    StoryWorkspaceBinaryDocument ..> InWorldPublicationEdition
    StoryWorkspaceBinaryDocument ..> VocabularyConcept
    StoryWorkspaceBinaryDocument ..> BinaryCodec
    StoryWorkspaceBinaryDocument ..> StoryBuilderSession
    PublicationOutlet "1" --> "0..*" InWorldPublicationEdition : issues
    InWorldPublicationEdition "0..1" --> "0..1" InWorldPublicationEdition : supersedes
```

## Current SBW1 format

The payload begins with the `SBW1` marker. The current writer emits **format 7**. The reader accepts formats **4, 5, 6, and 7** and rejects unsupported versions. The version gates currently add publication-approval attestations in format 6 and composition-manifest provenance in format 7.

Format 7 is the checked-in implementation contract on the `development` branch. Compatibility claims for other versions must be backed by reader code and fixtures; do not infer support from a version number mentioned elsewhere. The workspace record stream is domain-specific and deterministic for its ordered records; it is not a general-purpose object graph serializer.

The schema persists the current workspace model, including scene/beat records, manuscript publication snapshots, visual asset provenance and review decisions, exact page-composition revision selections, organizations, in-world publication outlets and editions, explicit vocabulary synonyms, publication approvals, and composition-manifest provenance. Runtime FSM handles and UI state are not serialized.

When changing a persisted record, update the writer and reader together, preserve every explicitly supported legacy format, and add byte-level compatibility fixtures plus deterministic round-trip tests. Never append fields to an existing record layout without a versioned migration.
