# Publication Snapshot

A self-contained, immutable publication handoff with schema version, snapshot identity, creation time, content digest, source provenance, manuscript metadata, and ordered sections. Each section carries its stable source ID, canonical section ID, sequence, kind, title/body, body digest, and optional page composition.

A composed page pins an exact visual asset revision and includes the review decision that approved that revision. The snapshot contains no StoryBuilder runtime objects; consumers can deserialize it into their own runtime model.

The exporter validates section identity coverage, exact frozen edition correspondence when supplied, media revision approval, and content hashes. See [Publication Snapshot Exporter](../Services/PublicationSnapshotExporter.md) and [Publication Approval Service](../Services/PublicationApprovalService.md).