# StoryBuilder Publication Pipeline — UML and Use Cases

## Class model

```mermaid
classDiagram
  class CompositionManifestImporter {
    +ImportWithIdentityMap(json)
  }
  class CompositionManifestProvenance {
    +ManuscriptId
    +SourcePath
    +SourceBlobSha
    +SourceSectionIds
  }
  class StoryBuilderSession
  class PublishedBookEdition {
    +Id
    +ContentSha256
    +SectionIds
  }
  class PublicationSnapshotExporter {
    +Export(session, edition)
    +Serialize(snapshot)
    +Deserialize(json)
  }
  class PublicationSnapshot {
    +Id
    +ContentSha256
    +Source
    +Sections
  }
  class VisualAssetRecord
  class VisualAssetRevision
  class VisualAssetReview {
    +Decision
    +ReviewedAtUtc
  }
  class PublicationApprovalService {
    +RecordDecision()
    +GetLatestDecision()
    +SerializeApprovedHandoff()
  }
  class PublicationApprovalAttestation {
    +PublishedEditionId
    +PublishedEditionContentSha256
    +PublicationSnapshotId
    +PublicationSnapshotContentSha256
    +Decision
  }
  CompositionManifestImporter --> StoryBuilderSession : creates
  CompositionManifestImporter --> CompositionManifestProvenance : records mapping
  StoryBuilderSession --> PublishedBookEdition : publishes immutable edition
  PublicationSnapshotExporter --> CompositionManifestProvenance : resolves source map
  PublicationSnapshotExporter --> PublishedBookEdition : verifies frozen bytes
  PublicationSnapshotExporter --> PublicationSnapshot : creates
  PublicationSnapshotExporter --> VisualAssetRevision : pins exact media
  VisualAssetRecord --> VisualAssetRevision
  VisualAssetRevision --> VisualAssetReview : reviewed separately
  PublicationApprovalService --> PublicationSnapshot : validates exact snapshot
  PublicationApprovalService --> PublicationApprovalAttestation : records decision
```

## Use cases

1. **Import source-authored composition:** retain the manifest path/blob identity and map every authored section ID to its generated workspace section ID.
2. **Freeze a publication candidate:** verify the manuscript still matches the immutable published edition, preserve exact source-section mapping, and export section/body hashes and page composition.
3. **Approve or reject:** record a human decision against both the exact edition and exact snapshot digests. The attestation is separate from the snapshot hash.
4. **Produce an approved handoff:** serialize only when the latest workspace decision is Approved and the attestation still binds the candidate. A later rejection supersedes an earlier approval.

## Trust boundaries

- Visual review is distinct from author approval. Export selects an exact visual revision with one unambiguous latest Approved review.
- Author approval is not a cryptographic signature or identity proof.
- A snapshot is a portable immutable handoff, not a distribution, deployment, or delivery event.
- Source manifest IDs and generated workspace GUIDs remain separate namespaces joined by explicit provenance.

Sources: composition importer/provenance, publication snapshot/exporter, visual asset records, and publication approval service/attestation companion guides.