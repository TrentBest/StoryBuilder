# Publication Approval Attestation

Records an explicit human Approved or Rejected decision for one exact immutable publication snapshot, itself bound to one frozen published edition. The attestation repeats both edition and snapshot IDs and content digests, plus approver, UTC decision time, and optional notes.

This is an attribution record, not a cryptographic signature or proof of identity. It is deliberately outside the snapshot hash to avoid circular hashing. A later appended decision supersedes an earlier decision for the same candidate through the approval service's latest-decision path.

Related: [Publication Approval Service](../Services/PublicationApprovalService.md).