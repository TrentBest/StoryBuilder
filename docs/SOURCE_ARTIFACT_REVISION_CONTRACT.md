# Source Artifact Revision Contract

Status: proposed implementation contract for the Evidence String Board. This document does not claim that the types or persistence described here are implemented.

## Purpose and boundary

The existing `SourceRecord` is a lightweight provenance reference used across StoryBuilder. It has an ID, title, source type, optional location/URI, perspective, and reliability note. It is not an immutable representation of a retrieved public document, a revision history, or a precise citation locator.

Do not expand `SourceRecord` into a document store or reinterpret it as a real-person identity. Preserve its existing meaning and existing serialized representation. Add a separate, explicit source-artifact contract for investigative evidence.

The source artifact layer records what was obtained and where a reviewer can inspect it. It does not decide whether the source is authentic, whether a statement is true, or whether an allegation is substantiated. Those are separate issuer, review, and claim concerns.

## Proposed records

### SourceArtifactRecord

A stable logical identity for a source item across its captured revisions.

Required:
- Stable `Guid Id`.
- Human-readable title.
- Artifact kind / media type classification.
- Issuing authority as an attributed string, not a guessed identity.
- Canonical source URI or repository identifier when one exists.
- Optional publication / release identifier supplied by the issuer.

This record is not itself proof of authorship or authenticity. The issuing authority value must preserve its source attribution and must not be inferred from a filename, logo, or name collision.

### SourceArtifactRevisionRecord

An immutable capture of one exact source artifact revision.

Required:
- Stable revision ID and parent artifact ID.
- Positive, contiguous revision number within that artifact.
- SHA-256 digest of the exact captured bytes, stored as 64 hexadecimal characters.
- Exact byte length.
- Media type and, where applicable, character encoding.
- Retrieval timestamp in UTC.
- Retrieval URI / source locator as observed at retrieval time.
- Retrieval method / acquisition note sufficient to explain how the capture was obtained.
- Rights/access note and any known disclosure restriction, without treating a public URL as a blanket license to republish.

A corrected or re-released source is a new revision; never overwrite the prior digest or retrieval metadata. A digest identifies the captured bytes, not the truth or authority of their contents. Do not normalize, OCR, transcode, or redact the bytes before computing the original-capture digest. Derived OCR/text renditions, if added later, must have their own digest and explicit derivation link.

### SourceLocationRecord

A stable citation locator bound to exactly one source revision.

Required:
- Stable locator ID and source revision ID.
- Locator kind (for example page, printed-page label, paragraph, line, timestamp, or byte range).
- Machine-readable locator values appropriate to that kind.
- Human-readable locator label.
- Explicit precision / availability state.

Do not fabricate printed page numbers from PDF viewer indices, infer dates from source order, or collapse an unavailable locator into a guessed one. Page index and printed page label are distinct fields. A locator must not float across revisions: a correction creates a new revision and any confirmed locator for it.

### RedactionAnnotationRecord

A first-class annotation bound to an exact source revision and location. It records the visible redaction boundary and its observed extent only. It must not contain guessed hidden text, speculative identity, or an inferred reason unless that reason is explicitly stated by the source authority and attributed as such.

### SourceAssertionRecord and investigative claims

Keep three statements distinct:
1. A source artifact exists and has a captured revision.
2. A source makes a particular assertion, with exact locator and attribution.
3. An investigator proposes a claim about the world, with its own status, review history, and supporting / contradicting assertions.

A source assertion is not automatically an accepted investigative claim. A claim may cite multiple assertions and may remain disputed, unverified, or unresolved. Existing `HistoricalClaim` remains a fictional-world model and must not be repurposed for real-world investigative claims.

## Workspace and persistence rules

- Add dedicated workspace collections and explicit add/replace APIs; snapshot caller-owned collections at insertion.
- Validate unique IDs, artifact/revision ownership, contiguous revision numbers, SHA-256 syntax, positive byte lengths, UTC timestamps, and all cross-record references.
- Treat revision records and review decisions as append-only. Corrections add records; they do not rewrite the historical record.
- Reject dangling locators, redactions, and assertions. Never silently drop an invalid reference during load.
- Keep source artifacts, source assertions, investigative claims, relationships, interviews, and review decisions as distinct record families.
- Do not use `CharacterProfile` for a real person. Do not infer identity from name collision, proximity, association, role, or an unverified submission.
- User submissions remain an unreviewed intake class until a human review action explicitly changes their review state.
- Renderer projections are read-only views over canonical workspace records. Every displayed fragment, edge, date, redaction, and claim must resolve to a source revision and locator or be visibly marked unresolved.

## Binary compatibility plan

The current `StoryWorkspaceBinaryDocument` writes format 12. Existing `SourceRecord` serialization is a fixed six-field sequence (ID, title, source type, location/URI, perspective, reliability note). Formats 4 through 12 are accepted by the reader.

Do not insert fields into that sequence or reorder existing workspace collections. When the dedicated records are implemented, append their collections at the end of the current format-12 payload and introduce format 13. The format-13 reader reads those appended collections only when the version is 13; formats 4–12 must retain their exact historical read path and default the new collections to empty. Add fixtures that prove old format payloads still load and that a format-13 round trip preserves all IDs, digests, retrieval metadata, locator precision, redaction spans, and review states.

The serializer remains an explicit FSM_Serialization-backed domain codec, not a general-purpose object graph serializer. Validate the restored workspace after unpacking, as today.

## Required test sequence

1. Source artifact identity is distinct from each immutable revision identity.
2. Revision digest validation rejects malformed SHA-256 values and byte-length underflow/invalid values.
3. Adding a second revision does not mutate the first revision.
4. Locator references must resolve to the exact revision; page index and printed label remain distinct.
5. Redaction annotations round-trip with exact offsets/extent and no hidden-text field.
6. Source assertions remain distinct from investigative claims; a source assertion alone never accepts a claim.
7. Conflicting source assertions can coexist without an automatic winner.
8. Format 12 and representative earlier fixtures still load unchanged; format 13 round-trips all new records.
9. Invalid cross-references and malformed revisions fail validation rather than being discarded.
10. Projection output preserves unresolved precision and source attribution.

## Non-goals for this increment

This contract does not import a real-world corpus, perform OCR, resolve real-person identities, determine authenticity, infer redacted content, adjudicate allegations, or publish material through CreatorNetwork. A small public-record pilot requires a separate rights/access review and a human-reviewed source manifest before ingestion.

## Verified implementation insertion points (2027-01-01)

The following locations were checked on `development`; these are concrete implementation seams, not claims that the new records already exist.

- Canonical record definitions and workspace collections: `src/StoryBuilder.Core/Models/StoryWorkspace.cs`. `SourceRecord` is defined near the top of the file; `StoryWorkspace` is a partial class with private collection fields and read-only collection properties. The current `AddSource(SourceRecord)` API is near the end of the class. Add the new record families in a separate model file and add their collections/APIs in a separate `StoryWorkspace` partial file to avoid expanding the already large model file.
- Cross-record integrity: `src/StoryBuilder.Core/Services/StoryWorkspaceValidator.cs`. `Validate(StoryWorkspace)` builds identity sets and reports missing references without mutation. Extend it for artifact/revision/location/redaction/assertion references and duplicate IDs; do not rely only on insertion order or silently repair records during restore.
- Binary persistence: `src/StoryBuilder.Persistence/StoryWorkspaceBinaryDocument.cs`. The current writer is format 12. `WriteWorkspace` currently ends with the `ExperienceContainers` collection; `ReadWorkspace` conditionally reads that collection for format 12 and restores it after its target collections. Format 13 should append the new evidence collections after `ExperienceContainers` in the workspace payload, then read and restore them only for version 13. The outer synonym list is written after the workspace and must remain in its existing position. The existing six-field `WriteSource` / `ReadSource` pair must remain unchanged.
- Tests: `tests/StoryBuilder.Core.Tests/EvidenceBoundaryTests.cs` covers source-versus-claim separation and unresolved event time through persistence. `WorkspaceFormatCompatibilityTests.cs` now restores the immutable format-11 fixture, verifies byte-for-byte output from the format-12 writer against `Fixtures/story-workspace-format-12.sbw.b64`, and reopens that format-12 payload. Keep this compatibility baseline green before changing the writer to 13; then add format-13 round-trip and invalid-reference tests.
- Existing revision precedent: `VisualAssetRecord` already has revision collections, contiguous revision-number checks, and caller-collection snapshots in `StoryWorkspace`. Reuse its append-only and snapshot discipline where appropriate, but do not reuse visual-asset records as document evidence.

Implementation order is therefore: preserve the new format-12 compatibility fixture/test; add the dedicated immutable evidence records and workspace APIs; extend integrity validation; append and version-gate the format-13 binary payload; then add round-trip, malformed-digest, revision immutability, locator precision, and redaction-boundary tests. Do not start corpus ingestion until this sequence is green.
