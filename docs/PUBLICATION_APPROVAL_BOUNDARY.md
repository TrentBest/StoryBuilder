# Publication Approval Boundary

## Purpose

Define the evidence boundary between a frozen manuscript edition, its visual/composition set, author approval, and the publication handoff. This document is an implementation contract; it does not claim that an author-approval workflow already exists.

## Existing guarantees

- `PublishedBookEdition` freezes manuscript Markdown, its SHA-256, ordered section IDs, and correction lineage.
- The edition-bound `PublicationSnapshotExporter` verifies that the supplied edition belongs to the workspace, its digest is correct, its ordered section IDs still match, and the current deterministic render has not drifted from the frozen edition.
- The publication snapshot captures the selected page compositions and visual revision identities, content hashes, and visual-review evidence.
- Visual-asset review and author approval are different decisions. A visual reviewer does not approve the manuscript or the publication as a whole.
- The live-session export overload remains useful for draft/internal work; it is not proof of an immutable published edition.

## Required approval contract

An author approval must be an explicit, attributable, immutable record. It must not be inferred from calling `PublishManuscript`, from a visual-asset approval, or from the existence of a successful export.

The approval must bind to all of the following:

1. Published edition ID and edition Markdown SHA-256.
2. The exact publication snapshot content SHA-256.
3. The exact ordered section IDs represented by the snapshot.
4. The exact selected composition IDs and selected visual asset revision IDs represented by the snapshot.
5. The approving author/principal and approval timestamp.
6. An explicit decision. Only an affirmative decision authorizes the approved handoff; rejection or withdrawal must not be silently treated as approval.

The snapshot hash is the binding key. It must be computed over a deterministic canonical representation of the handoff content, excluding the approval record itself. This avoids a circular hash. The approval record then attests to that exact hash. A changed section, composition, selected visual revision, visual asset digest, or edition produces a different snapshot hash and invalidates the prior approval for that candidate.

## Recommended lifecycle

1. Freeze the manuscript as a `PublishedBookEdition`.
2. Export a candidate snapshot using the edition-bound exporter.
3. Present that exact candidate (including composition and visual revision evidence) to the author.
4. Record the author's explicit decision against the candidate snapshot hash.
5. Produce the approved handoff as a package containing the immutable snapshot and its separate approval attestation.
6. A consumer verifies the snapshot hash, edition identity/hash, and approval attestation before treating the handoff as author-approved.

A revised manuscript or visual/composition selection is a new candidate and requires a new approval. Existing editions, snapshots, and approval attestations remain immutable.

## Persistence and compatibility constraints

- Approval evidence must survive `StoryWorkspaceBinaryDocument` round trips.
- The current workspace binary document is format version 5 (`SBW1`) and reads versions 4 and 5. Adding persisted approval data requires an intentional format-version increment with explicit version-4/5 read compatibility and round-trip tests. Do not append fields to the existing version-5 payload while continuing to label it version 5.
- Keep the existing publication snapshot schema at version 1 unless a genuinely incompatible public contract requires a deliberate version decision. Do not introduce parallel version shapes for convenience.
- The implementation must fail closed: missing, mismatched, malformed, or non-affirmative approval evidence means the handoff is not author-approved.

## Not yet implemented

This document records the target contract only. The current code does not yet provide a distinct author-approval record, approval capture workflow, or approval-attested handoff package. The existing exporter verifies edition identity and current visual-review evidence, but does not prove that an author approved the complete snapshot.
