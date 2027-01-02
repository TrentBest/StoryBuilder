# StoryWorkspaceBinaryDocument

![The Singularity Workshop moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

## Purpose

StoryWorkspaceBinaryDocument defines the single current StoryBuilder workspace binary schema and explicit synonym mappings. It uses FSM_Serialization's IBinarySerializable contract without adding a general-purpose serializer or JSON dependency.

## Current development contract

The payload begins with the four-byte `SBW1` marker followed by schema version `15`. Version 5 added author-accepted narration snapshots to manuscript sections, including accepted text, request/scene identity, author and provider/model attribution, source-beat text ranges, and event claims. Version 6 appends an ordered collection of immutable publication approval attestations bound to published edition and publication snapshot identities/digests. Version 7 appends durable composition-manifest provenance: manuscript identity, exact source path, Git blob SHA-1, and the source-ID-to-section-ID map. Version 8 appends organization founding/active-period descriptions and direct source references to each organization, followed by attributed organization relationship records with directed endpoints, kind, review status, and provenance. Version 9 adds scene revision identity/lineage, beat intent and optional duration, caption/transcript/accessibility text alternatives, exact visual-asset revision references, and rights metadata on each immutable visual-asset revision. Version 10 appends attributed campaign session journal entries, preserving per-session sequence, category, actor, narrative, and UTC timestamp. Version 11 appends participant-action adjudications and independent GM interventions after the format-10 journal payload, including typed affected-record references, private rationale, participant-summary visibility, campaign-owned canonical event links, and supersession lineage. Version 12 appends experience-container records after the format-11 payload. Version 13 appends the evidence provenance collections (source artifacts, captured revisions, locators, visible redaction annotations, source assertions, and append-only evidence review entries). Version 14 appends investigative claims after the format-13 evidence collections; each claim stores its statement, explicit draft/review state, supporting and contradicting source-assertion IDs, and creation timestamp. Version 15 appends real-world investigative entities and source-attributed aliases; aliases retain their own review state and do not perform identity matching or merging.

The writer emits version 15. The reader accepts versions 4 through 15. Version-4/5 workspaces restore with an empty publication-approval collection; version-4/5/6 workspaces restore with no composition-manifest provenance. Version-4 manuscript sections also restore with no narration-acceptance history. The version-6 approval collection and version-7 provenance collection remain in place. Format 8 extends each organization record with authored period/source fields and appends the relationship collection after version-7 provenance. Format 9 extends scene, beat, and visual-asset revision records. Format-4-through-9 payload layouts remain unchanged; format-10 readers restore an empty session journal from older payloads; format-4-through-10 readers restore empty adjudication and intervention collections; format-4-through-11 readers restore empty experience-container collections; format-4-through-12 readers restore empty evidence-provenance collections; format-4-through-13 readers restore no investigative claims; format-4-through-14 readers restore no investigative entities or aliases; legacy scenes receive a stable initial revision identity equal to their scene ID, and legacy media revisions restore with rights status `Unspecified`. The immutable format-11 fixture locks the previous payload layout and must remain unchanged. When the workspace model changes, update the writer, reader, fixtures, tests, and every in-repository consumer together.

This is an internal persistence contract, not a released interchange format. A future public release can establish its own compatibility policy based on actual published data and consumers.

## Persisted workspace shape

The current document includes:

- experience definition, timelines, planning points, manuscripts, append-only accepted narration provenance, premises, and characters;
- canonical places, scenes, claims, events, observer knowledge, campaigns, participant actions, sources, and continuity issues;
- legacy import source text retained as part of the current workspace model;
- immutable published book editions;
- visual assets, append-only reviews, page compositions, discovery settings, and exact selected visual revision IDs;
- organizations, their founding/active-period descriptions and direct sources, typed attributed organization relationships, and organization participants on events;
- stable publication outlets and immutable in-world publication editions, including provenance and correction lineage;
- campaign sourcebook edition pins, adventures, quests, ordered quest objectives, campaign sessions with lifecycle timestamps, append-only attributed session journal entries, append-only participant-action adjudications, and GM interventions;
- source artifacts, immutable captured revision metadata, typed source locators, visible redaction extents, attributed source assertions, append-only evidence reviews, assertion-linked investigative claims, typed investigative entities, and source-attributed entity aliases;
- explicit vocabulary synonym mappings.

## Restore behavior

Records are restored in dependency order so references can be validated: timelines before planning points and timeline-assigned events; manuscripts before published editions; assets before reviews and page compositions; organizations before their relationship graph and event organization references are validated; publication outlets before in-world editions; and campaigns before their attached sourcebooks, adventures, quests, objectives, and sessions; journal entries are restored only after their owning sessions; adjudications and interventions are restored after campaigns, actions, sessions, and events. Evidence claims and investigative entities are restored after their required source assertions; aliases are restored after both entities and assertions. Published editions and in-world editions preserve append-only correction lineage.

Strings and collection sizes are bounded; enum values, booleans, UTF-8, cross-record references, content hashes, and end-of-payload are validated. Runtime FSM handles and UI state are not serialized.

## Verification

Organization graph coverage is in `tests/StoryBuilder.Core.Tests/OrganizationGraphTests.cs`. Persistence coverage is in `tests/StoryBuilder.Core.Tests/StoryWorkspacePersistenceTests.cs`. In-world publication coverage is in `tests/StoryBuilder.Core.Tests/InWorldPublicationEditionTests.cs` and `tests/StoryBuilder.Core.Tests/VesperReachAuthoredWorkspaceTests.cs`.
