# Ukraine Historical Archive — StoryBuilder Consumer Contract

## Status and ownership

This document defines StoryBuilder's role in a proposed, source-backed archive of the Russia–Ukraine war and its geographic context. It is a coordination contract, not a claim that a Ukrainian partnership, dedicated archive repository, live source integration, or historical dataset has already been established.

The project tracker is [StoryBuilder issue #72](https://github.com/TrentBest/StoryBuilder/issues/72). The general provider and geography acquisition foundation remains [FSM_REST issue #24](https://github.com/TrentBest/TheSingularityWorkshop.FSM_REST/issues/24).

**StoryBuilder is not the original evidence vault.** The proposed dedicated domain repository, provisionally named `TheSingularityWorkshop.UkraineArchive`, should own source catalogues, lawful original artifacts, acquisition manifests, checksums, licensing/attribution, geographic and temporal coverage, source assertions, review state, corrections, and source-to-derived lineage. The repository has not yet been created.

StoryBuilder owns a reviewed temporal and narrative projection: canonical event identities, timelines, place and organization references, multiple attributed perspectives, uncertainty, source links, editorial review, scene/beat relationships, and immutable publication editions. The projection must preserve the distinction between evidence and the authored presentation of evidence.

## Why Story Forge is a useful consumer

StoryBuilder already has a temporal story domain (StoryForge) with named timelines and story-time ranges, provenance- and certainty-aware events and entity-state facts, exact-coordinate queries, conflict reporting, publication coverage, and immutable edition snapshots. The `SFG1` temporal archive is persisted inside the `SBA1` authoring aggregate without flattening the underlying ownership.

That provides a strong starting point for:
- a chronological history with uncertain or ranged dates;
- location histories and synchronized regional timelines;
- separate perspectives without pretending that one perspective is the whole record;
- source-linked scenes and educational narratives;
- immutable editions whose source set and editorial state can be inspected later.

It does **not** remove the need for an independently preserved evidence archive, a GIS-aware geography pipeline, source licensing checks, or human editorial review.

## Evidence model and editorial rules

A source record and a historical event are different things.

A source record should identify the publisher/creator, original URL or archive reference, dataset/document identity and revision, publication date, retrieval date, license and terms, attribution, permitted commercial uses, geographic/temporal coverage, content type, byte size, cryptographic hash when bytes may be preserved, and any access restrictions.

A historical event projection should retain:
- stable event ID and event classification;
- event-time value or range, precision, timezone/basis, and whether the time is reported, inferred, or unknown;
- publication and retrieval timestamps separately from event time;
- location identity and geometry with coordinate reference system, spatial precision, and uncertainty;
- one or more source assertions, each linked to its own evidence and attribution;
- corroboration, disagreement, confidence, review state, and reviewer rationale;
- correction/supersession links without overwriting earlier assertions;
- affected places/communities and participant references only where responsibly documented;
- links to StoryBuilder scenes, beats, and publication editions that portray the event.

Do not merge multiple reports into one unqualified fact. Preserve source disagreement. An estimate remains an estimate even if it is visually compelling. A correction adds a new revision and points to the earlier assertion; it does not erase the record of what was previously reported.

The archive should distinguish at least:
- `reported` — a source made this assertion;
- `corroborated` — independent evidence supports it;
- `estimated` — a source or analyst provides an estimate;
- `disputed` — credible sources conflict;
- `corrected` / `superseded` — a later record changes or replaces an earlier assertion;
- `unverified` — evidence is insufficient;
- `unknown` — no reliable answer is currently available.

These labels are proposed editorial vocabulary, not existing StoryBuilder enum names. Map them to actual domain contracts only after source inspection and tests.

## Geography and time

Places and geographic features must be time-aware. A settlement, building, road, bridge, rail line, waterway, administrative boundary, terrain tile, satellite scene, or damage assessment can have different identities, geometries, or states across revisions.

Every spatial artifact must preserve:
- coordinate reference system and axis order;
- horizontal and vertical datum where applicable;
- units and altitude/elevation semantics;
- acquisition/capture date and publication date;
- resolution, footprint, and coverage gaps;
- source product identity and processing lineage;
- licensing and redistribution restrictions.

Never present a 30 m elevation model as building-scale terrain. Never infer that a building was destroyed solely because a map feature disappears. A damage assessment must preserve its own source, imagery date, methodology, confidence, and review limitations.

## Initial regional pilot

The proposed first case study is the Kyiv–Irpin–Bucha region. The boundary must be fixed as a versioned area-of-interest artifact before acquisition, with CRS and extent recorded. Expand only after the first region can be reconstructed from preserved, legally usable inputs.

Candidate source families to evaluate include:
- Copernicus DEM and Sentinel-1/Sentinel-2 imagery;
- dated OpenStreetMap extracts and other appropriately licensed building/transport layers;
- UNOSAT satellite-derived damage assessments;
- UCDP and other research event datasets with clear codebooks and version history;
- ACLED or other event datasets only after commercial licensing and redistribution terms are confirmed;
- Ukrainian government open-data and archive collections;
- Ukrainian academic, local-history, cultural-heritage, and civil-society contributions.

This list is a research queue, not an approval to copy or redistribute any dataset.

## Ukrainian participation and governance

The project should invite Ukrainian institutions, researchers, local communities, archivists, and affected people to guide the record and contribute where they wish. Ukrainian participation must be meaningful, not decorative.

Before accepting contributions, define:
- who can submit, review, correct, restrict, or withdraw material;
- separate consent for preservation, research, public display, and commercial/game use;
- contributor attribution preferences and anonymity options;
- protection of witnesses, civilians, minors, and sensitive personal information;
- moderation, provenance checks, duplicate detection, and correction/appeal processes;
- Ukrainian editorial authority and a clear path to request contextual changes or removal where legally and ethically appropriate;
- translation and transliteration policy that preserves original Ukrainian names alongside alternate forms.

Initial institutional conversations should ask what data already exists, what must not be copied or displayed, what licensing/consent rules apply, and whether the project can contribute technical preservation capacity. No outreach should be sent or partnership implied without human approval of the recipient and message.

## MyVR boundary

MyVR may later consume a deterministic, reviewed historical snapshot. The experience can be a first-person historical reconstruction with authentic geography, documented places, contextual scenes, and the lived consequences of events. It must remain a historical presentation, not a live operational aid.

Do not include live force positions, current dispositions, vulnerabilities, targeting data, or actionable military routes. Do not connect drone or swarm controllers to real-world targets or weapon functions. Swarm research associated with this work must be limited to non-weaponized civilian applications such as construction, reconstruction mapping, environmental survey, infrastructure inspection, and search-and-rescue, using synthetic or safely generalized scenarios.

## First StoryBuilder integration

The first StoryBuilder deliverable should be a small reviewed chronology projection—not a large content import:
1. one timeline for the pilot region and historical window;
2. a small set of events with explicit source assertions and uncertainty;
3. stable place references with dated geography snapshots;
4. two or more attributed perspectives only where source and consent permit;
5. an editorial ledger showing corroborated, disputed, estimated, corrected, and unknown material;
6. one immutable edition snapshot with source manifest and licensing report.

No invented event IDs, dates, locations, participant identities, or outcomes. No fictional campaign canon is implied. A factual historical record must remain distinguishable from raWWar simulation events and other fictional StoryBuilder worlds.

## Related work

- [Issue #72 — Ukraine historical and geographic archive](https://github.com/TrentBest/StoryBuilder/issues/72)
- [FSM_REST issue #24 — general geospatial observatory and provider composition](https://github.com/TrentBest/TheSingularityWorkshop.FSM_REST/issues/24)
- [Timelines, Gestures, and Multiverse History](TIMELINES_GESTURES_MULTIVERSE.md)
- [Story Forge ownership and migration](STORY_FORGE_OWNERSHIP_AND_MIGRATION.md)
- [Authored Scene/Beat Contract](AUTHORED_SCENE_BEAT_CONTRACT.md)
