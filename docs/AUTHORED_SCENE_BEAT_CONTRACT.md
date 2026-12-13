# Authored scene/beat contract

## Purpose

StoryBuilder owns canonical authored scene and beat identity. Experience repositories may portray those records in an FPS, an observatory, a laboratory, a stage, or another host without creating a parallel story schema.

The first consumer boundary is the read-only JSON manifest `storybuilder.authored-scene-beat.v1`. Its C# model is `AuthoredSceneBeatManifest`; export it with `AuthoredSceneBeatManifestExporter.Export` or `ExportJson`. The normative shape is [authored-scene-beat.v1.schema.json](../contracts/authored-scene-beat.v1.schema.json).

## Canonical ownership

StoryBuilder owns stable logical scene and beat identities; scene revision identity, revision number, and the immediate supersession pointer; authored beat order, kind, intent, actor references, action/reaction/dialogue/pose, attribution, and canon status; optional timing intent; caption, transcript, and accessibility-description alternatives with language, attribution, and source references; links to canonical world-event IDs; exact visual-asset revision references and author-declared rights provenance; and deterministic read-only export of the selected current scene revision.

Experience repositories own their local scene composition, input controls, physics, simulation, presentation timing, animation, audio playback, and evidence of actual runtime behavior. Renderer owns observer-relative representation decisions and neutral frame contracts. Visualize owns image manifestation and backend execution. GUI and the host own controls, surfaces, lifecycle, permissions, and device integration.

StoryBuilder.Core has no Renderer, Visualize, GUI, browser, or host dependency.

## Revision semantics

- `SceneRecord.Id` is the logical scene identity.
- `SceneRecord.RevisionId` identifies the current authored revision.
- `RevisionNumber` starts at 1 and advances when `StoryBuilderSession.UpdateScene` replaces the current revision.
- `SupersedesRevisionId` identifies the immediately preceding revision.
- The mutable workspace retains the current scene record, not a full append-only archive of every previous scene body. A consumer or publication process that needs an exact historical snapshot must retain the exported manifest bytes and their content digest.

The manifest is exported only after workspace integrity validation. It sorts beats by authored sequence, resolves each media reference to its exact asset/revision, and preserves event/source identities.

## Beat semantics

Each beat can express authored intent; optional positive timing intent; caption, transcript, or accessibility-description alternatives with language tags, attribution, and source IDs; and exact `visualAssetId` + `visualAssetRevisionId` references with role and usage note.

A scene beat remains distinct from a canonical world event. The `eventIds` collection references existing StoryBuilder events and never promotes a proposal into accepted canon.

## Media rights and provenance

Rights fields are stored on the exact immutable `VisualAssetRevision`: `rightsStatus` (`unspecified`, `requiresReview`, `documentedPermission`, `licensed`, `publicDomainClaim`, or `restricted`), rights holder, attribution text, rights statement, license identifier/URI, the asset's source IDs, and an optional StoryBuilder source record supporting the rights declaration.

These are author-declared provenance fields, not legal determinations or automatic permission to reproduce, distribute, or create derivatives. Unspecified and review-required states remain explicit in the export.

## Persistence and compatibility

The internal `SBW1` workspace writer emits format 9. Formats 4–8 remain readable without changing their byte layouts. Older scenes receive a stable initial revision identity equal to their logical scene ID; their new beat fields default empty and their media rights status defaults to `unspecified`.

The versioned JSON manifest is a separate read-only consumer contract. Changing its shape requires a new schema identifier and schema file; do not silently repurpose v1.

## Evidence boundaries

The manifest is authored data. It does not claim that a scene was played, that an event occurred, that a media license is legally valid, that a provider has playback rights, or that Renderer/Visualize/GUI consumed the manifest. Consumer repositories must retain their own mapping and runtime evidence.

## Consumer handoff

A consumer should select an explicit scene identity and current revision, retain the exact exported manifest bytes/digest, map beat identity/order/intent to local stations or authored moments, keep local geometry/camera/controls/playback/domain behavior in the consumer, display source revision and media rights state where relevant, and report missing fields as a contract request rather than inventing a parallel schema.

See [StoryBuilder issue #32](https://github.com/TrentBest/StoryBuilder/issues/32) for cross-repository acceptance and [issue #35](https://github.com/TrentBest/StoryBuilder/issues/35) for the Renderer Observer's Edge experience handoff.
