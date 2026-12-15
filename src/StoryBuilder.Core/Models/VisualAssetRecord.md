# Visual Asset Record

Models a versioned visual artifact associated with a character, scene, manuscript section, or story composition. Asset kind classifies its contribution; source IDs preserve provenance; revisions are append-only and each revision carries a durable repository-relative location/URI, media type, optional SHA-256, creation prompt/production notes, rights metadata, and rights-evidence source.

Review decisions are separate append-only records tied to one exact asset and revision. Rights status is author-declared metadata, not a legal determination or automatic permission. Publication export requires an unambiguous latest Approved review for the selected exact revision.

Related: [Page Composition](PageComposition.md), [Publication Snapshot](PublicationSnapshot.md), and [Jazz Hands Visual Contract](../../../docs/JAZZ_HANDS_VISUAL_CONTRACT.md).