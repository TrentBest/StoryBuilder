# Publication Approval Service

Records and verifies human decisions for immutable publication candidates. Approval is allowed only for a valid snapshot bound to a frozen published edition; the attestation binds both edition and snapshot identities and SHA-256 digests.

The service supports append-to-workspace decisions, retrieval of the latest appended decision for the exact candidate, and serialization/deserialization of an approved handoff. Rejected or stale/mismatched attestations fail closed. Append order—not timestamps—is authoritative when determining the latest decision.

The attestation is attribution evidence, not a cryptographic signature or identity proof. Related: [attestation model](../Models/PublicationApprovalAttestation.md), [snapshot exporter](PublicationSnapshotExporter.md).