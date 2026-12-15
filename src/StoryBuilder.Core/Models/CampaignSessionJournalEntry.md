# Campaign Session Journal Entry

## Purpose

`CampaignSessionJournalEntry` records one attributed observation, participant declaration, Game Master ruling note, consequence, or table note during a specific campaign session. It is an append-only provenance record, not a canonical `StoryEvent`.

## Invariants

- A journal entry references an existing campaign and session, and both must have the same campaign owner.
- Sequence numbers are positive and unique within a session.
- Kind must be a defined `CampaignJournalEntryKind`.
- Actor and narrative are required.
- Recorded timestamps must be non-default UTC values.
- The workspace exposes append, not replacement, so ordinary editing cannot silently rewrite the play record.

## Persistence

`StoryWorkspaceBinaryDocument` format 10 appends the journal collection after format-9 organization relationship data. Readers accept formats 4–9 and restore an empty journal for those older documents.

## Boundary

Journal entries preserve what the table recorded. They do not adjudicate rules, create canonical events, or implement simulation. A future adjudication/intervention model must preserve the distinction between player declaration, GM ruling, and explicit canon acceptance.
