# StoryWorkspacePersistenceTests

![The Singularity Workshop moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

## Purpose

Verifies that the StoryBuilder binary document preserves workspace identity, characters, organizations and their attributed relationship graph, scene/beat identities and revision lineage, intent/timing, caption/transcript/accessibility alternatives, exact media-revision references and rights provenance, event-to-manuscript-section links, event-to-scene-beat links, accepted narration snapshots, observer knowledge, source provenance, campaigns, participant choices, session journals, GM adjudications and interventions, visual assets and review evidence, page-composition revision selections, discovery settings, and synonym mappings.

It also verifies deterministic authored-scene manifest export, fail-closed media-revision ownership and rights-evidence validation, legacy format compatibility, and rejection of unsupported versions or truncated payloads.

## Format boundary

The document is versioned and bounded. It uses the FSM_Serialization byte-stream contract, while StoryBuilder owns the semantic field order. The writer emits binary format 11; the reader retains compatibility with formats 4–11. Format 10 appends the attributed campaign-session journal; format 11 appends participant-action adjudications and independent GM interventions. Formats 4–9 restore an empty journal and empty decision collections; format 10 restores empty adjudication and intervention collections. Version 5 persists accepted narration provenance, version 6 appends publication approvals, version 7 appends composition-manifest provenance, version 8 appends organization periods/sources and attributed relationships, and version 9 extends scene, beat, and visual-asset revision records. Older scene records receive a stable initial revision identity equal to their scene ID; their new beat fields default empty and legacy media rights restore as `Unspecified`.

## Verification

The round-trip tests assert that authored scene revision identity, ordered beat identity, intent, optional duration, text alternatives, exact media asset/revision identity, rights status, and rights evidence survive a binary round-trip. Manifest tests assert stable JSON output with the `storybuilder.authored-scene-beat.v1` schema. Validation tests reject media references to revisions owned by another asset and rights claims without supporting metadata.
