# Campaign Adjudication and GM Intervention Contract

**Status:** Implemented and verified on development commit `92344ea9ace811dae66a1fc821c5a3c8b1d2427c`  
**Owner:** StoryBuilder  
**Tracking:** [Issue #53 — auditable adjudication and GM intervention trail](https://github.com/TrentBest/StoryBuilder/issues/53)

## Implementation status

The first vertical slice is now present on `development`:

- Core records: `ParticipantActionAdjudication`, `GameMasterInterventionRecord`, and typed `CampaignAffectedRecordReference`.
- Workspace append APIs validate action/campaign/session ownership, campaign-owned canonical event links, affected-record scope, and explicit supersession before mutation. The original participant action remains unchanged.
- Session APIs expose both append operations.
- Binary format 11 appends both collections after the format-10 journal payload; older formats restore empty collections.
- Campaign Room exposes status-only proposal lifecycle controls separately from auditable GM adjudication and independent GM intervention forms.
- Focused Core tests cover append-only supersession, canonical event ownership, atomic rejection, intervention session ownership, and format-11 round-trip.

A focused Playwright scenario now drives the Campaign Room through campaign/session creation, an appended journal entry, a participant-action adjudication, and an independent GM intervention, then checks host persistence across browser reload and process restart. The existing persistence suite also reconstructs legacy formats 4–9 and verifies format 10 compatibility. The current-head .NET, Pages, and Sith workflows remain pending; browser execution and final validation-path review are not yet verified. This status is intentionally evidence-bounded; it does not claim the Pages deployment is published.

## Purpose

Campaign play must preserve four different things without collapsing them into one status field:

1. **Participant proposal** — what a participant declared or requested.
2. **GM intervention / ruling** — what the GM deliberately decided, changed, revealed, or overrode, and why.
3. **Adjudication** — how a particular participant proposal was resolved.
4. **Canonical world event** — what the campaign now records as having happened.

A journal entry is an attributed observation. It is not, by itself, a ruling, an adjudication, or canon. Likewise, setting `ParticipantAction.Status` to `Accepted` is only a status change; it must not imply any of the other three records.

## Domain invariants

- Preserve the participant's original `ParticipantAction` identity, description, attribution, campaign, and optional character reference. A ruling does not rewrite the proposal.
- Record each GM intervention and adjudication as a new, append-only decision record. Do not overwrite prior decisions; corrections or reversals create a new record that explicitly supersedes the prior decision.
- Identify the actor who made the decision, the decision time in UTC, the decision kind, and a non-empty rationale. Distinguish the participant's attribution from the GM's identity.
- Bind every decision to exactly one campaign. A session reference, when present, must belong to that same campaign.
- Preserve affected-record references as typed references (record kind plus stable ID), not untyped GUID lists. Validate every referenced record and its campaign/session ownership where applicable.
- An adjudication must reference exactly one existing participant action in the same campaign.
- A decision that accepts an outcome into canon must reference an existing stable `StoryEvent` ID that is included in the owning campaign's event set. Non-accepting decisions must not claim a canonical resulting event.
- Keep rules evaluation outside StoryBuilder. A ruling may cite an external result or state that it is a GM override, but StoryBuilder does not calculate SURPS outcomes, combat, physics, or simulation.
- Keep GM-private rationale/notes separate from participant-visible recap and public narrative projections. Visibility must be explicit rather than inferred from a UI location. The visibility flag is projection metadata, not an authorization boundary: the local WebDemo does not implement multi-user roles or enforce GM/participant access separation. A hosted participant projection must not expose private fields until its host authorization boundary exists.
- Failed validation or append operations leave the workspace unchanged.

## Record responsibilities

### ParticipantAction

Remains the participant-authored proposal. Its existing optional `ResultingEventId` and `Status` fields are legacy/workflow conveniences; neither is sufficient evidence of a GM ruling or adjudication. The proposal text and attribution remain intact after review.

### ParticipantActionAdjudication

An immutable decision concerning one participant action. The minimum persisted data is:

- stable adjudication ID;
- campaign ID and participant-action ID;
- optional campaign-session ID;
- decision kind: accepted into canon, rejected, returned for revision, or deferred;
- GM/decision-maker attribution;
- rationale;
- UTC decision timestamp;
- typed affected-record references;
- optional canonical `StoryEvent` ID, required only for acceptance into canon;
- optional superseded-adjudication ID.

A later decision may supersede an earlier decision, but the earlier record remains inspectable. At most one unsuperseded decision may be the current resolution of a given participant action. Re-adjudication must explicitly supersede the current decision.

### GameMasterInterventionRecord

An immutable record of a GM-initiated action that is not necessarily a response to a participant proposal. The implementation carries a stable ID, campaign and optional session IDs, intervention kind, actor, private rationale, separately visible participant summary, UTC timestamp, typed affected-record references, optional links to existing campaign-owned canonical event IDs, and an optional superseded-intervention ID.

An intervention is not automatically an adjudication. If it resolves a participant action, create the adjudication record as well and link the two records explicitly.

### Typed affected-record reference

A reference consists of a supported record-kind discriminator and stable record ID. The initial supported set should be limited to record kinds StoryBuilder can validate today (campaign, session, participant action, StoryEvent, character, scene, quest, objective, and adventure). Do not advertise arbitrary cross-repository graph edges or accept unknown record kinds. Extend the set only with corresponding existence and ownership validation.

## Lifecycle and atomicity

- A participant action is proposed independently of adjudication.
- A GM reviews it and appends a decision. The proposal remains unchanged.
- A returned-for-revision proposal may be revised by the participant as a new proposal identity or an explicitly versioned proposal revision; do not silently mutate the original submitted text.
- An accepted-into-canon decision is valid only when the `StoryEvent` already exists, has `CanonStatus.Accepted`, and belongs to the campaign's event set. Event creation and adjudication acceptance must be one atomic workspace operation, or the event must be created as a proposal first and accepted only after validation. Never persist a dangling acceptance.
- Rejection and deferral do not create canonical events.
- Reversal is a new decision that supersedes the prior one. It does not erase the historical ruling or automatically delete an event; any canon correction must be explicit and separately represented.
- Append, supersession, and any related event-link changes validate before mutation and commit as one operation.

## Persistence and compatibility

The writer now appends the adjudication and GM-intervention collections after the existing format-10 payload and writes format 11. Readers continue to accept formats 4–10 unchanged and restore empty adjudication/intervention collections for those older documents. Existing fields are not reordered or reinterpreted.

Round-trip tests must cover format 11, and compatibility fixtures must prove that format-4-through-10 payloads still restore with empty new collections. Update the schema companion document, UML, domain/workbench documentation, documentation index, and Pages claims in the same change set.

## Verification record — 17 December 2026

The exact-head .NET workflow [#49966518872](https://github.com/TrentBest/StoryBuilder/actions/runs/49966518872) passed on `92344ea9ace811dae66a1fc821c5a3c8b1d2427c`. This workflow includes Core/Story Forge tests, WebDemo and browser-test builds, and the Campaign Room browser persistence scenario (including reload/host restart). The focused tests and format-10 compatibility fixture described above are included in that verified run. The adjacent [Pages artifact workflow #49966518767](https://github.com/TrentBest/StoryBuilder/actions/runs/49966518767) and [Sith Policy workflow #49966518392](https://github.com/TrentBest/StoryBuilder/actions/runs/49966518392) also passed on the same exact head. This is source/build/test evidence only: it does not establish public deployment, hosted multi-user authorization, or persistence beyond the implemented local host.

## Remaining domain work

- Structured journal links and explicit correction/retraction semantics.
- First-class encounter, clue, and contingency records and authoring workflows.
- Stronger malformed-payload and supersession-chain tests where the current suite does not yet exercise every contract bullet.
- Multi-user authorization and participant projection remain host responsibilities, not current WebDemo capabilities.

## Required verification

- valid adjudication and intervention round trips;
- old-format compatibility (4–10);
- missing and cross-campaign action/session/event references;
- invalid typed affected-record references;
- duplicate IDs and duplicate/current unsuperseded decisions;
- invalid supersession chains, cycles, and cross-action supersession;
- acceptance without an existing campaign-owned StoryEvent;
- non-accepting decisions carrying a canonical event link;
- append/supersession failure leaves the workspace unchanged;
- browser workflow verifies proposal, review, rationale, confirmation, and distinct participant-visible/private projections;
- UI copy never calls a status-only change “canon acceptance.”

## Explicit non-goals

This contract does not make StoryBuilder a rules engine, combat simulator, physics engine, shared multi-user database, or generic entity-graph store. SURPS remains the rules authority; execution and simulation remain with their owning systems. The WebDemo's local persistence limits remain unchanged until a separately verified host/storage integration exists.
