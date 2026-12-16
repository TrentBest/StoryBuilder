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
    class SceneRecord {
        +Guid Id
        +Guid RevisionId
        +int RevisionNumber
        +Guid? SupersedesRevisionId
    }
    class SceneBeat {
        +Guid Id
        +int Sequence
        +string? Intent
        +int? IntendedDurationMilliseconds
        +List~SceneBeatTextAlternative~ TextAlternatives
        +List~SceneBeatMediaReference~ MediaReferences
    }
    class SceneBeatTextAlternative {
        +Guid Id
        +SceneBeatTextKind Kind
        +string LanguageTag
        +string Text
        +List~Guid~ SourceIds
    }
    class SceneBeatMediaReference {
        +Guid Id
        +Guid VisualAssetId
        +Guid VisualAssetRevisionId
        +string Role
    }
    class VisualAssetRecord {
        +Guid Id
        +List~Guid~ SourceIds
        +List~VisualAssetRevision~ Revisions
    }
    class VisualAssetRevision {
        +Guid Id
        +int RevisionNumber
        +MediaRightsStatus RightsStatus
        +string? RightsHolder
        +string? AttributionText
        +string? RightsStatement
        +string? LicenseIdentifier
        +string? LicenseUri
        +Guid? RightsEvidenceSourceId
    }
    class MediaRightsStatus {
        <<enumeration>>
        Unspecified
        RequiresReview
        DocumentedPermission
        Licensed
        PublicDomainClaim
        Restricted
    }
    class SourceRecord {
        +Guid Id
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
    StoryWorkspaceBinaryDocument ..> SceneBeatTextAlternative
    StoryWorkspaceBinaryDocument ..> SceneBeatMediaReference
    StoryWorkspaceBinaryDocument ..> VisualAssetRecord
    StoryWorkspaceBinaryDocument ..> VisualAssetRevision
    StoryWorkspaceBinaryDocument ..> SourceRecord
    StoryWorkspaceBinaryDocument ..> PublicationOutlet
    StoryWorkspaceBinaryDocument ..> InWorldPublicationEdition
    StoryWorkspaceBinaryDocument ..> VocabularyConcept
    StoryWorkspaceBinaryDocument ..> BinaryCodec
    StoryWorkspaceBinaryDocument ..> StoryBuilderSession
    SceneRecord o-- SceneBeat
    SceneBeat o-- SceneBeatTextAlternative
    SceneBeat o-- SceneBeatMediaReference
    SceneBeatMediaReference --> VisualAssetRecord : asset ID
    SceneBeatMediaReference --> VisualAssetRevision : exact revision ID
    SceneBeatTextAlternative --> SourceRecord : source IDs
    VisualAssetRevision --> SourceRecord : rights evidence
    PublicationOutlet "1" --> "0..*" InWorldPublicationEdition : issues
    InWorldPublicationEdition "0..1" --> "0..1" InWorldPublicationEdition : supersedes
```

## Current SBW1 format

The payload begins with the `SBW1` marker. The current writer emits **format 11**. The reader accepts formats **4 through 11** and rejects unsupported versions.

Version gates are cumulative:

- **Format 5:** accepted narration provenance.
- **Format 6:** publication-approval attestations.
- **Format 7:** composition-manifest provenance.
- **Format 8:** organization founding/active-period descriptions, direct source references, and attributed organization relationships.
- **Format 9:** scene revision identity/lineage; beat intent and optional duration; caption, transcript, and accessibility-description alternatives with source IDs; exact visual-asset revision references; and rights metadata on each immutable visual-asset revision.\n- **Format 10:** append-only attributed campaign-session journal entries, including stable identity, campaign/session ownership, per-session sequence, category, actor, narrative, and UTC timestamp. Older formats restore an empty journal.
- **Format 11:** append-only participant-action adjudications and independent GM interventions, including typed affected-record references, private rationale, explicit participant-summary visibility, canonical event links, and supersession lineage. Formats 4–10 restore empty adjudication/intervention collections.

Format-4-through-8 payload layouts remain unchanged. Legacy scene records receive `RevisionId = SceneRecord.Id`, `RevisionNumber = 1`, and no superseded revision. Legacy beats receive empty intent/text/media fields, and legacy media revisions restore with rights status `Unspecified`.

The workspace record stream is domain-specific and deterministic for its ordered records; it is not a general-purpose object graph serializer. It persists the current workspace model, including scene/beat records, manuscript publication snapshots, visual asset provenance and review decisions, exact page-composition revision selections, organizations and their relationships, in-world publication outlets and editions, explicit vocabulary synonyms, publication approvals, and composition-manifest provenance. Runtime FSM handles and UI state are not serialized.

When changing a persisted record, update the writer and reader together, preserve every explicitly supported legacy format, and add byte-level compatibility fixtures plus deterministic round-trip tests. Never append fields to an existing record layout without a versioned migration.
