# CampaignSessionJournalTests

## Purpose

Verifies append-only campaign session journal behavior: per-session sequence assignment, stable identity and campaign/session links across binary round-trip, separation from canonical StoryEvents, cross-campaign ownership rejection, and duplicate-sequence rejection without mutation.

## Coverage boundary

These tests cover the first journal vertical slice. They do not claim complete GM intervention audit, participant-action adjudication, structured affected-record links, browser workflow, or publication readiness.
