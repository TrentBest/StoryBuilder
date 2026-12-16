# Campaign Adjudication Domain

## Purpose

Defines auditable, append-only GM decisions for participant proposals and independent GM-initiated interventions. The records preserve the distinction between a participant's declaration, a GM ruling, the adjudication of that declaration, and canonical world history.

## Records

- `ParticipantActionAdjudication` binds a decision to one participant action and campaign. It stores the decision kind, optional session, GM attribution, private rationale, optional participant-facing summary with explicit visibility, UTC timestamp, typed affected-record references, optional canonical `StoryEvent`, and optional superseded adjudication.
- `GameMasterInterventionRecord` captures a GM action that is not necessarily a response to a participant proposal. It stores the intervention kind, campaign/session scope, GM attribution, private rationale, optional participant-facing summary, UTC timestamp, typed affected-record references, optional campaign-owned resulting event IDs, and optional superseded intervention.
- `CampaignAffectedRecordReference` pairs a supported record-kind discriminator with a stable workspace ID. The initial set is intentionally bounded to record families the workspace can validate.

## Invariants

- Records are appended through `StoryWorkspace` and `StoryBuilderSession`; there is no replace operation.
- A participant action and optional session must belong to the same campaign.
- Acceptance into canon requires an existing `StoryEvent` with `CanonStatus.Accepted` already included in the owning campaign's event set. Non-accepting decisions cannot carry a canonical event link.
- A later adjudication explicitly supersedes the one current decision for that action. The proposal and prior decisions remain unchanged.
- Intervention event links must resolve to existing events already included in the same campaign. Supersession must point to an existing intervention in the same campaign.
- Private rationale and participant-facing summary are separate fields; summary visibility is explicit. The visibility flag is projection metadata, not access control; the local WebDemo does not enforce multi-user GM/participant permissions.
- All decision timestamps are non-default UTC values.
- Rules evaluation remains with SURPS and the appropriate execution systems; StoryBuilder records provenance and decisions.

## Persistence and verification

Binary format 11 appends adjudication and intervention collections after the format-10 session journal. Formats 4–10 restore empty collections. See [Campaign Adjudication and GM Intervention Contract](../../../docs/CAMPAIGN_ADJUDICATION_AND_GM_INTERVENTION_CONTRACT.md), [StoryWorkspace UML](../../../docs/UML/StoryWorkspaceUML.md), and [CampaignAdjudicationTests](../../../tests/StoryBuilder.Core.Tests/CampaignAdjudicationTests.md).
