# Publication Snapshot Exporter

Builds a validated, immutable publication handoff from a manuscript and its explicit source identity map. Preferred overloads consume the original import result or durable workspace provenance; an edition-bound overload additionally proves that the current manuscript still renders byte-for-byte to the frozen published edition.

Export requires an exact one-to-one source-ID/section-ID map, unique ordered section identities, and exactly one composition for each story-scene section (none for non-story sections). A composed page must select an exact PageIllustration revision with a single unambiguous latest Approved review and durable media location/type/SHA-256.

Serialization and deserialization validate schema, source provenance, section digests, identity-map parity, composition-kind parity, and the snapshot digest. This is a handoff artifact, not a deployment or distribution action.

Related: [snapshot model](../Models/PublicationSnapshot.md), [approval service](PublicationApprovalService.md), [composition provenance](../Models/CompositionManifestProvenance.md).