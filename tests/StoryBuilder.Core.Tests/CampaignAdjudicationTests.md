# CampaignAdjudicationTests

## Purpose

Verifies the first auditable campaign decision vertical slice.

## Coverage

- A participant action remains unchanged when a GM adjudication is appended.
- A later adjudication explicitly supersedes the previous current decision while preserving both records.
- Acceptance requires an existing canonical `StoryEvent` already included in the campaign; failure leaves the adjudication collection unchanged.
- Adjudication and GM intervention records round-trip through binary format 11, including typed affected-record references and participant-summary visibility.
- A GM intervention cannot reference a session owned by another campaign.

## Verification record — 17 December 2026

The exact-head .NET workflow [#49966518872](https://github.com/TrentBest/StoryBuilder/actions/runs/49966518872) passed on `92344ea9ace811dae66a1fc821c5a3c8b1d2427c`. It includes the focused Core tests, persistence compatibility suite, WebDemo/browser-test builds, and Campaign Room browser persistence acceptance. The exact-head Pages artifact [#49966518767](https://github.com/TrentBest/StoryBuilder/actions/runs/49966518767) and Sith Policy [#49966518392](https://github.com/TrentBest/StoryBuilder/actions/runs/49966518392) also passed.

## Remaining coverage and product boundaries

- Add focused malformed-payload and supersession-chain edge cases where they are not already directly asserted.
- Expand the domain with structured journal links/corrections and first-class encounter, clue, and contingency records.
- These checks do not establish a public Pages deployment, hosted multi-user authorization, or remote participant data isolation.
