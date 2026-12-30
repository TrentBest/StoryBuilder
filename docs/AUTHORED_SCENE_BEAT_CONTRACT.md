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

The internal `SBW1` workspace writer emits format 12. Readers accept formats 4–12; each historical version retains its original byte layout. Format 10 appends the campaign-session journal, format 11 appends participant-action adjudication and GM-intervention records, and format 12 appends experience-container records after the format-11 payload. The authentic format-11 fixture remains the compatibility baseline for that prior layout. Older scenes receive a stable initial revision identity equal to their logical scene ID; their new beat fields default empty and their media rights status defaults to `unspecified`. These persistence changes do not alter the v1 scene/beat JSON contract.

The versioned JSON manifest is a separate read-only consumer contract. Changing its shape requires a new schema identifier and schema file; do not silently repurpose v1.

## Evidence boundaries

The manifest is authored data. It does not claim that a scene was played, that an event occurred, that a media license is legally valid, that a provider has playback rights, or that Renderer/Visualize/GUI consumed the manifest. Consumer repositories must retain their own mapping and runtime evidence.

## Consumer handoff

A consumer should select an explicit scene identity and current revision, retain the exact exported manifest bytes/digest, map beat identity/order/intent to local stations or authored moments, keep local geometry/camera/controls/playback/domain behavior in the consumer, display source revision and media rights state where relevant, and report missing fields as a contract request rather than inventing a parallel schema.

See [StoryBuilder issue #32](https://github.com/TrentBest/StoryBuilder/issues/32) for cross-repository acceptance and [issue #35](https://github.com/TrentBest/StoryBuilder/issues/35) for the Renderer Observer's Edge experience handoff. The FSM_COS Assembly Hall has a StoryBuilder-authored nine-beat proposal in [ASSEMBLY_HALL_AUTHORING_PROPOSAL.md](ASSEMBLY_HALL_AUTHORING_PROPOSAL.md) and [assembly-hall.v1.json](examples/assembly-hall.v1.json); its scene is ready for review and every beat remains proposed. The Archive of Becoming now has a separate five-beat opening proposal in [archive-of-becoming-opening.v1.json](examples/archive-of-becoming-opening.v1.json), also ready for review with every beat proposed. The Creator Freedom introduction now has a separate six-beat proposal in [CREATOR_FREEDOM_OPENING_AUTHORING_PROPOSAL.md](CREATOR_FREEDOM_OPENING_AUTHORING_PROPOSAL.md) and [creator-freedom-opening.v1.json](examples/creator-freedom-opening.v1.json), also ready for review with every beat proposed.


## Minimal neutral example

This fixed-ID example demonstrates the v1 shape without binding the scene to a specific renderer or host. The media reference is intentionally marked `requiresReview`; it is not a permission grant or an assertion that the asset may be reproduced.

```json
{
  "schema": "storybuilder.authored-scene-beat.v1",
  "workspaceId": "00000000-0000-4000-8000-000000000001",
  "sceneId": "00000000-0000-4000-8000-000000000002",
  "sceneRevisionId": "00000000-0000-4000-8000-000000000003",
  "sceneRevisionNumber": 1,
  "supersedesRevisionId": null,
  "title": "The Observatory Threshold",
  "location": "An orbital observatory",
  "placeId": null,
  "purpose": "Give the visitor a clear arrival point before exploration.",
  "captureMode": "beatByBeat",
  "status": "readyForReview",
  "beats": [
    {
      "id": "00000000-0000-4000-8000-000000000004",
      "sequence": 1,
      "kind": "action",
      "actorId": null,
      "actorLabel": "Visitor",
      "action": "The archive doors open onto a layered observatory.",
      "reaction": null,
      "dialogue": null,
      "poseOrPosition": "At the threshold",
      "emotionalTone": "Curiosity",
      "captureNote": "Illustrative authoring example only.",
      "intent": "Establish a stable point of arrival before the visitor changes focus.",
      "intendedDurationMilliseconds": 2400,
      "attribution": "StoryBuilder contract example",
      "status": "draft",
      "eventIds": [],
      "textAlternatives": [
        {
          "id": "00000000-0000-4000-8000-000000000005",
          "kind": "caption",
          "languageTag": "en-US",
          "text": "The observatory opens beyond the archive doors.",
          "attribution": "StoryBuilder contract example",
          "sourceIds": []
        }
      ],
      "mediaReferences": [
        {
          "id": "00000000-0000-4000-8000-000000000006",
          "visualAssetId": "00000000-0000-4000-8000-000000000007",
          "visualAssetRevisionId": "00000000-0000-4000-8000-000000000008",
          "role": "Opening environment reference",
          "usageNote": "Illustrative only; review rights before use.",
          "assetLocation": "assets/example-observatory.webp",
          "mediaType": "image/webp",
          "contentSha256": null,
          "assetSourceIds": [],
          "rightsStatus": "requiresReview",
          "rightsHolder": null,
          "attributionText": null,
          "rightsStatement": null,
          "licenseIdentifier": null,
          "licenseUri": null,
          "rightsEvidenceSourceId": null
        }
      ]
    }
  ]
}
```


## Consumer proposal: Laboratories opening

StoryBuilder has authored a separate seven-beat proposal for Singularity Laboratories' **From the Unknown to Evidence** opening. It is deliberately marked `readyForReview` at scene level and `proposed` at every beat; it is not accepted canon, a persisted workspace record, a rendered cinematic, or scientific evidence. The [proposal note](LABORATORIES_OPENING_AUTHORING_PROPOSAL.md) explains the ownership boundaries, and the [v1 manifest](examples/laboratories-from-unknown-to-evidence.v1.json) carries the exact scene/revision/beat identities, order, intent, optional timing, captions, and accessibility descriptions. The 65-second editorial target contains no event references, measurements, or media references. Laboratories owns any factual experimental content and its evidence; media and runtime integration remain separately gated.
