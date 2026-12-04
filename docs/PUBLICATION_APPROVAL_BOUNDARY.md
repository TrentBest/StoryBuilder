# Publication Approval Boundary

## Purpose

Define the evidence boundary between a frozen manuscript edition, its visual/composition set, author approval, and the publication handoff. The code provides an explicit snapshot-bound decision attestation, an approved-handoff envelope, append-only workspace storage, and binary format-6 persistence. An interactive author review workflow and authenticated principal source remain outstanding.

## Existing guarantees

- `PublishedBookEdition` freezes manuscript Markdown, its SHA-256, ordered section IDs, and correction lineage.
- The edition-bound `PublicationSnapshotExporter` verifies that the supplied edition belongs to the workspace, its digest is correct, its ordered section IDs still match, and the current deterministic render has not drifted from the frozen edition.
- The publication snapshot captures the selected page compositions and visual revision identities, content hashes, and visual-review evidence.
- Visual-asset review and author approval are different decisions. A visual reviewer does not approve the manuscript or the publication as a whole.
- The live-session export overload remains useful for draft/internal work; it is not proof of an immutable published edition.

## Required approval contract

An author approval must be an explicit, attributable, immutable record. It must not be inferred from calling `PublishManuscript`, from a visual-asset approval, or from the existence of a successful export.

The approval binds to the published edition ID and Markdown SHA-256, exact publication snapshot ID and content SHA-256, approving principal, UTC decision timestamp, and explicit decision. The snapshot itself carries the exact ordered section IDs, composition IDs, selected visual revision IDs, asset hashes, and visual-review evidence. Binding the attestation to the complete snapshot digest therefore binds those details without duplicating a second mutable list in the approval record.

The snapshot hash is computed over its deterministic representation with its own digest field empty and excludes the approval record. The separate attestation then binds to that digest, avoiding circular hashing. A changed section, composition, selected visual revision, visual asset digest, or edition produces a different snapshot hash and invalidates the prior attestation for that candidate.

## Implemented: decision attestation and approved handoff

- `PublicationApprovalAttestation` records the edition ID/hash, snapshot ID/hash, approver, UTC timestamp, explicit Approved/Rejected decision, and optional notes.
- `PublicationApprovalService.RecordDecision` validates the complete snapshot and requires it to be bound to a frozen published edition. It does not infer approval from export or visual review.
- `SerializeApprovedHandoff` only emits an approved envelope and rejects a rejected decision.
- `DeserializeApprovedHandoff` revalidates the snapshot digest and every attestation binding before returning the handoff.
- An attestation cannot be reused for a different snapshot identity or digest.
- `GetLatestDecision` reads the last appended decision for the exact edition/snapshot binding. `SerializeApprovedHandoff(workspace, snapshot)` requires that latest decision to be Approved, so a later rejection supersedes an earlier approval in the workspace workflow. Append order is authoritative; timestamps remain evidence, not a sorting mechanism.
- The approver string is attribution supplied by the caller, not authenticated identity. The attestation is not a cryptographic signature and does not independently prove who supplied that value.

## Recommended lifecycle

1. Freeze the manuscript as a `PublishedBookEdition`.
2. Export a candidate snapshot using the edition-bound exporter.
3. Present that exact candidate (including composition and visual revision evidence) to the author.
4. Record the author's explicit decision against the candidate snapshot hash.
5. Produce the approved handoff as a package containing the immutable snapshot and its separate approval attestation.
6. A consumer verifies the snapshot hash, edition identity/hash, and approval attestation before treating the handoff as author-approved.

A revised manuscript or visual/composition selection is a new candidate and requires a new approval. Existing editions, snapshots, and approval attestations remain immutable.

## Persistence and compatibility constraints

- `StoryWorkspace` now exposes `PublicationApprovalAttestations` as a read-only collection and `AddPublicationApprovalAttestation` as an append-only operation. Duplicate attestation IDs, incomplete decisions, invalid digests, and edition/hash mismatches are rejected.
- `StoryWorkspaceBinaryDocument` now writes format version 6 (`SBW1`) and reads versions 4, 5, and 6. The approval collection is appended after the unchanged version-5 workspace body; older payloads restore with no approval attestations.
- Format-6 round-trip coverage verifies that the complete attestation survives persistence. A compatibility test removes the sole appended empty-list count from a version-6 empty workspace to exercise the version-5 reader path.
- The approver string remains caller-supplied attribution, not authenticated identity. The attestation is not a cryptographic signature and does not independently prove who supplied that value.
- Keep the existing publication snapshot schema at version 1 unless a genuinely incompatible public contract requires a deliberate version decision. Do not introduce parallel version shapes for convenience.
- The implementation must fail closed: missing, mismatched, malformed, or non-affirmative approval evidence means the handoff is not author-approved.

## Remaining work

- Add an actual author review interaction that presents the exact candidate snapshot before recording a decision.
- Establish an authenticated principal source before describing the approver field as verified identity.
