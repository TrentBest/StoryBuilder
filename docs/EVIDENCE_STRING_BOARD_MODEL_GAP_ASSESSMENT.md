# Evidence String Board — Existing Model Gap Assessment

**Status:** design/contract audit; no investigative corpus imported and no new canonical record types introduced by this document.

**Scope:** StoryBuilder `development`, issue [#73](https://github.com/TrentBest/StoryBuilder/issues/73).

## Executive finding

StoryBuilder already has a canonical, persisted workspace model for sources, attributed historical claims, events, organizations, and directed organization relationships. Story Forge already builds a read-only temporal query projection from canonical workspace events and carries source provenance into the query index.

These are useful foundations, but they are not yet a complete real-world investigative evidence model. In particular, the current Core types are deliberately story-world oriented. The existing `CharacterProfile` must not be silently repurposed as a real-person identity record: the Story Domain Contract explicitly defines it as a fictional/story-world character, not a real-person profile or identity link.

The correct next step is a carefully bounded extension of the canonical StoryBuilder workspace and persistence contract, with no parallel truth store and no premature ingestion of sensitive or contested records.

## Verified existing contracts

| Existing record or service | Current capability | Boundary relevant to investigations |
| --- | --- | --- |
| `SourceRecord` | Stable GUID, title, source type, location/URI, perspective, reliability note. | No first-class content digest, issuing authority, publication date, retrieval timestamp, exact page/line/paragraph locator structure, rights/access metadata, or source revision identity. |
| `HistoricalClaim` | Statement, optional in-world period, attribution, confidence, `CanonStatus`, source IDs, related entity IDs. | Described as a claim about a fictional world's past. It does not separately model a source's assertion versus an investigator's normalized claim, nor competing claim versions/correction lineage. |
| `StoryEvent` | Title, summary, optional date/period and timeline, participants, organizations, causal links, sources, status. | Participants are currently character IDs and organization IDs. Its date text is not a normalized real-world date interval. |
| `OrganizationRecord` | Stable identity, name/kind/description, status, authored founding/active-period descriptions, direct source IDs. | Useful for institutions/departments, but its temporal descriptions are free text and it does not model offices, office holders, case assignments, or responsible officials as typed records. |
| `OrganizationRelationshipRecord` | Directed typed relationship, attribution, notes, review status, source IDs, timestamps. | Endpoints are organizations only; no validity interval or interview/person/official/case relationship kinds. |
| `PlaceRecord` | Stable named place, kind, description, optional containment, status. | Not a real-person or evidence identity type. |
| `StoryBuilderSession` / `StoryWorkspace` | Canonical authoring APIs, in-memory aggregate, identity/reference validation. | The workspace is not itself a database or authorization boundary. |
| `StoryWorkspaceBinaryDocument` | Versioned `SBW1` binary persistence through FSM_Serialization; current writer format is 12 and older supported formats are read. | Any new persisted fields/records require explicit format evolution, backward compatibility, validation, and round-trip tests. |
| `StoryWorkspaceTemporalProjection` | Read-only projection of workspace events with explicit coordinate resolver and source provenance. | It does not create a second canonical graph, but only projects events with a resolvable coordinate on an existing timeline. |
| `Story Forge TemporalQueryEngine` | Provenance/certainty-aware event and state queries, proposal filtering, conflict reporting. | Its standalone temporal state facts are not yet canonical workspace records; its event certainty is a query projection, not a source review workflow. |

## Required domain distinctions

The investigation capability should not collapse these different statements:

1. **Source artifact:** a particular document or recording as issued or published by an identified source owner.
2. **Source passage/assertion:** what that artifact visibly says at an exact location. This records the source's assertion, not its truth.
3. **Investigative claim:** a normalized proposition an author/researcher wants to assess, with attribution and review history.
4. **Entity and relationship assertion:** a typed claim that two identified entities were related in a particular way and during a bounded or explicitly unknown period.
5. **Event/interview record:** an occurrence with its own date precision, participants, conducting body, location, and source references.
6. **Redaction annotation:** an observed visible withheld span at an exact source location. It must preserve what is visibly redacted without guessing the concealed content.
7. **Review decision:** a human-attributed acceptance, rejection, dispute, correction, or supersession decision. Automated extraction is a proposal, never an approval.

A single source may support multiple claims; a claim may have multiple supporting and contradicting sources; a source passage may be quoted by a report without independently corroborating it. These are separate edges and must remain separately inspectable.

## Model gaps to close

### 1. Source identity and immutable provenance

Extend source metadata (or add a source-artifact revision record only if the existing `SourceRecord` cannot safely represent immutable revisions) to preserve:
- issuing/publishing authority as an attributed entity/reference;
- canonical source URI and retrieval/access route;
- exact artifact digest and digest algorithm;
- published/issued date separately from retrieval timestamp, each with explicit precision/unknown state;
- artifact format/media type and source revision/version when supplied;
- rights, access, and disclosure constraints;
- stable source-location selectors (page, paragraph, line, timestamp, or byte/text range) without assuming every format has every selector.

A URL alone is not immutable provenance. A digest alone does not establish authenticity or issuing authority.

### 2. Real-person identity separation

Introduce an explicit real-world person/participant record only with a strong separation from fictional `CharacterProfile`:
- stable local identity, source-attributed names and aliases, and identity-resolution status;
- no automatic identity merge from matching names;
- no sensitive personal detail unless essential, lawful, and authorized;
- private/withheld identity support that does not expose hidden identities in public projections;
- explicit distinction among witness, interviewee, official, author, source, and other attributed roles.

An uncertain identity match remains unresolved; it must not silently merge records.

### 3. Time-bounded typed relationships and interviews

Represent relationship assertions as directed, typed, attributed, source-linked assertions with:
- source and target identities;
- relationship kind;
- validity interval with start/end precision and unknown/open bounds;
- source-reported date versus analyst-normalized date;
- attribution, review state, supporting and contradicting source references.

Interviews should be distinct records, not merely generic event titles. They need interview date/period precision, participants, conducting department/organization, interviewer identity where sourced, case/investigation reference, recording/transcript/document references, and explicit unknown fields. Office holding and case leadership must be modeled as attributed, time-bounded assertions rather than inferred from a job title or organizational proximity.

### 4. Redaction spans

A redaction annotation should reference:
- exact source artifact revision and source locator;
- visible span/bounds and the representation in which those bounds are measured;
- observed redaction marker/type only when the source provides it;
- whether the extent is exact, approximate, or not machine-resolvable;
- review attribution and notes.

No inferred identity, text completion, or hidden content should be stored as if it were observed evidence. A public board may show the visible withheld region and its source location while suppressing sensitive adjacent content according to policy.

### 5. Claim review, contradiction, and correction

The existing `CanonStatus` and `HistoricalClaim` are not a complete investigative review lifecycle. Define an explicit review vocabulary and immutable decision history that can distinguish sourced, corroborated, disputed, inferred, unverified, rejected, corrected, superseded, and unknown. Avoid treating confidence as a substitute for evidence or human review.

Conflicting assertions must coexist. A correction should preserve the earlier assertion and record who changed the assessment, when, why, and which evidence changed. No automatic winner should be selected merely because a source is newer or has a higher configured reliability.

## Projection and UI contract

The first board projection should be renderer-neutral and read-only over canonical records. Each rendered node, edge, date, source passage, and redaction must resolve to a stable record ID and open an evidence inspector showing:
- the exact source and source revision;
- source locator and quoted/visible passage where permitted;
- whether the item is a source assertion, normalized claim, event, relationship, or review decision;
- attribution, date precision, review status, supporting sources, contradictory sources, and unresolved gaps.

Useful initial views are:
- evidence string board (typed graph, not free-form untyped connections);
- source document with visible redaction overlays;
- person/organization/case dossier with identity ambiguity shown;
- timeline with date precision and unknown periods retained;
- department/interview/case responsibility view showing only explicit sourced relationships;
- conflict and correction view.

The graph layout, string/connector visuals, and filters are presentation only. They must not change canonical evidence or silently promote a claim.

## Safe implementation sequence

1. Add tests that lock down current boundaries: `CharacterProfile` remains fictional; source statements are not automatically accepted claims; organization links remain organization-only; unresolved dates remain unresolved; current workspace format round-trips.
2. Decide the smallest source-artifact revision and source-location extension that preserves current `SourceRecord` compatibility.
3. Define separate real-person, interview, relationship-assertion, redaction, and review-decision contracts only where existing types demonstrably cannot represent them without semantic collision.
4. Add workspace APIs and validator rules; version `SBW1` only when persisted schema changes are implemented, with legacy format fixtures retained.
5. Build deterministic, provenance-preserving import against a tiny, explicitly public, rights-reviewed sample set. Preserve original bytes/digest and never treat OCR/LLM extraction as accepted truth.
6. Add the renderer-neutral projection and inspectors; then timeline and department/case views.
7. Add user-submission intake, human review/correction, and CreatorNetwork handoff only after privacy, authorization, and rights gates exist.

## Acceptance guardrails

- No public-record corpus has been imported by this audit.
- No identity, wrongdoing, motive, or concealed redaction content is inferred.
- No partnership or endorsement by MeidasTouch or another publisher is implied.
- A visual edge is never proof of misconduct.
- Source provenance and source assertion are not equivalent to corroboration.
- StoryBuilder owns authored investigation structure; source owners remain authoritative for their artifacts; host authorization governs private submissions and consequential access; creator publication remains a separate explicit action.

## Files inspected on `development`

- `src/StoryBuilder.Core/Models/StoryWorkspace.cs`
- `src/StoryBuilder.Core/Models/StoryWorkspace.md`
- `src/StoryBuilder.Core/Models/OrganizationRecord.md`
- `src/StoryBuilder.Core/Models/PlaceRecord.cs`
- `src/StoryBuilder.Core/Models/PlaceRecord.md`
- `src/StoryBuilder.Core/Services/StoryWorkspaceValidator.cs`
- `src/StoryBuilder.Persistence/StoryWorkspaceBinaryDocument.cs`
- `src/StoryBuilder.Persistence/LocalStoryWorkspaceRepository.cs`
- `src/StoryBuilder.StoryForge/StoryFacts.cs`
- `src/StoryBuilder.StoryForge/StoryWorkspaceTemporalProjection.cs`
- `src/StoryBuilder.StoryForge/TemporalQueryEngine.cs`
- `docs/STORY_DOMAIN_CONTRACT.md`
- `tests/StoryBuilder.Core.Tests/OrganizationAuthoringTests.cs`

This assessment records the verified gap only. It does not claim that the proposed investigation contracts, import pipeline, board, or publisher integration are implemented.
