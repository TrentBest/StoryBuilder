# CampaignAdjudicationTests

## Purpose

Verifies the first auditable campaign decision vertical slice.

## Coverage

- A participant action remains unchanged when a GM adjudication is appended.
- A later adjudication explicitly supersedes the previous current decision while preserving both records.
- Acceptance requires an existing canonical `StoryEvent` already included in the campaign; failure leaves the adjudication collection unchanged.
- Adjudication and GM intervention records round-trip through binary format 11, including typed affected-record references and participant-summary visibility.
- A GM intervention cannot reference a session owned by another campaign.

## Remaining verification

A focused format-10 compatibility fixture now verifies empty adjudication/intervention restoration. Formats 4–9 remain covered by the existing persistence compatibility chain; broader malformed-payload/supersession validation and browser-level interaction coverage remain part of the verification gate. These tests do not establish a public Pages deployment or multi-user hosted persistence.
