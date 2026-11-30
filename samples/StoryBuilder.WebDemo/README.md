# StoryBuilder Web Demo

The StoryBuilder WebDemo is the repository's first interactive authoring environment. It is not a mock product tour: its controls operate on a real `StoryBuilderSession` created through `StoryBuilderAuthoringBundle`, and the host autosaves the working workspace to a versioned binary document.

## Run

Prerequisite: **.NET 10 SDK** (the WebDemo project targets `net10.0`).

The GUI.SVG dependency is source-pinned as a Git submodule. Initialize it with:

```sh
git submodule update --init --recursive
```

From the repository root:

```sh
dotnet run --project samples/StoryBuilder.WebDemo/StoryBuilder.WebDemo.csproj --urls http://localhost:5080
```

Open http://localhost:5080.

## Take the first authoring journey

Follow one evolving workspace rather than treating each studio as an isolated feature demo:

1. **Narrator — begin with an idea.** Enter a premise and review the editable proposal. The proposal is an authoring aid; it does not silently become accepted canon.
2. **Casting — give the world people.** Create and revise character records, traits, relationships, and attributed descriptions. Preserve who used a word and in what context.
3. **The Stage — make something happen.** Capture ordered action, reaction, dialogue, and pose beats. Link portrayals to existing world-event identities where appropriate; a beat is not itself the world event.
4. **World Archive — ask what is known.** Record historical claims and their sources. Keep the source's assertion, the author's interpretation, and canon status distinct.
5. **Timelines and Continuity Review — inspect consequence.** Organize events and branches, inspect causal relationships and continuity findings, and resolve issues deliberately. Analysis is advisory; it does not rewrite the workspace.
6. **Observer Lens — respect point of view.** Inspect the accepted knowledge available to an observer at a chosen event anchor. The projection is constrained by the workspace's accepted knowledge and causal history; it is not unrestricted narrator omniscience.
7. **Campaign Room — preserve participant agency.** Record a participant's choice as a proposal. Accept, reject, reopen, or deprecate it through the explicit review lifecycle; recording a choice alone does not make it an accepted consequence.
8. **Visual Assets and Page Compositions — author the reading experience.** Track artwork revisions and reviews, select exact revisions, arrange manuscript sections, and configure discovery targets. A selected asset revision and its approval evidence matter; an uploaded image is not automatically publication-ready.
9. **Reader and Book Preview — inspect the result.** Read the composed work and render deterministic Markdown/book output from the authored manuscript and selected composition data.
10. **Living Map — see the workspace manifest itself.** GUI.SVG renders a live projection from StoryBuilderSession records. Change the workspace and the view refreshes. It is a compact presentation of the same records, not a second data store and not a geographic map of Singularity City.

The studios are different views into one evolving workspace. Revisit earlier records as the story changes; do not treat the numbered sequence as a mandatory linear script.

## Doors and implemented behavior

- **Narrator:** editable premise proposals from a low-friction starting point.
- **Casting:** character creation/revision, trait editing, attribution, synonyms, indexed vocabulary, and FSM_API-backed review controls.
- **The Stage:** ordered scene beats, beat editing/reordering, event links, and editable narration drafts.
- **World Archive:** historical claims, source provenance, and explicit canon status.
- **Timelines:** root histories, branches, planning points, event placement, and links from event markers to manuscript/scene portrayals.
- **Continuity Review:** advisory checks for causal cycles, inconsistent cause/consequence links, and cyclic timeline branches.
- **Campaign Room:** campaigns and participant choices with explicit proposal/review lifecycle.
- **Living Map:** GUI.SVG projection of live StoryBuilderSession character/status/vocabulary data.
- **Observer Lens:** constrained projection of accepted observer knowledge at an event anchor.
- **Visual Assets:** uploaded media, content hashes, append-only revisions, source/prompt provenance, and review records.
- **Page Compositions:** section layouts, exact visual-revision selection, image/text regions, focal point, fit, layer order, and discovery gates.
- **Reader and Book Preview:** read-only composition preview and deterministic manuscript/book output.

For the domain meanings and limits of these records, see [Story Domain Contract](../../docs/STORY_DOMAIN_CONTRACT.md), [Historical Discovery and Place-Based Lore](../../docs/HISTORICAL_DISCOVERY_AND_PLACE_BASED_LORE.md), [Visual Asset Records](../../docs/VISUAL_ASSET_RECORDS.md), and [Page Composition](../../docs/PAGE_COMPOSITION.md).

## City and external place boundary

StoryBuilder owns authored narrative, historical claims, canon status, chronology, observer knowledge, and source provenance. Singularity City owns its spatial/civic records: districts, places, parcels, routes, buildings, and their spatial relationships.

The current StoryBuilder `PlaceRecord` has a StoryBuilder-owned `Guid` identity. City place IDs are provider-owned strings. Do not copy City geometry into StoryBuilder, convert a City string ID into a fabricated `Guid`, or place it in StoryBuilder's GUID-based `RelatedEntityIds` list.

A revision-pinned City record may be cited through a StoryBuilder `SourceRecord` as a **reference-only provenance link**. That is not a typed external-place relationship or runtime integration. A City-to-StoryBuilder narrative handoff is available only when an actual StoryBuilder-authored place/claim/source record exists. Until then, the honest state is **narrative record not yet linked**; do not invent history or canon to fill the gap.

City's current Civic Quarter candidate is explicitly a synthetic authored fixture, not surveyed/georeferenced reality or accepted fictional canon. Its status must remain visible wherever it is explored. See [StoryBuilder issue #19](https://github.com/TrentBest/StoryBuilder/issues/19) and [City issue #9](https://github.com/TrentBest/TheSingularityWorkshop.SingularityCity/issues/9) for the cross-repository contract review.

## Persistence and host limits

The WebDemo autosaves one workspace slot as a versioned `.sbws` binary document under `App_Data/workspaces` by default. Configure `StoryBuilder:Workspaces:StoragePath` to choose another host directory.

Uploaded PNG, JPEG, and WebP files are stored separately under `App_Data/visual-assets` by default and served at `/visual-assets`. Configure `StoryBuilder:VisualAssets:StoragePath` to choose another directory. The workspace stores asset URIs and SHA-256 metadata; the media bytes are not embedded in the workspace document. Back up both directories.

This is host-local persistence when the host volume is persistent. It is not cloud storage, account isolation, multi-user collaboration, multi-host shared storage, or a backup service. The WebDemo is not yet integrated into the Workshop WebPage host or hosted by the static GitHub Pages site. It does not provide Physics simulation or a fully visual claymation stage; those remain future work.
