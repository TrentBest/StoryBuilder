# Hermit's First Lap — authored making-of sequence

**Status:** ready for owner review; all six beats remain `proposed`. The v1 manifest is verified byte-for-byte against output from the real exporter after saving and reopening the six-beat `StoryWorkspace`. It is not a rendered video or playable media file.

**Scene identity:** `42000000-0000-4000-8000-000000000002`  
**Revision:** `42000000-0000-4000-8000-000000000003` (revision 1; no superseded revision)  
**Workspace identity:** `42000000-0000-4000-8000-000000000001`  
**Target duration:** 25 seconds (3 + 4 + 4 + 5 + 4 + 5 seconds)  
**Manifest:** [v1 JSON](examples/hermits-first-lap.v1.json)  
**SHA-256 (exact checked-in bytes):** `3d1b5e3b1eda7bfa97bb7a2228920203ade8da4070bf249645cfcce2c2043712`

## Editorial sequence

| # | Duration | Beat | Capture and evidence gate |
|---:|---:|---|---|
| 1 | 3s | Title and premise | Workshop title over the miniature railway; approved visual only. |
| 2 | 4s | Whole layout | Wide view from the exact Experience layout revision. |
| 3 | 4s | Locomotive and consist | Close-up bound to the session's actual locomotive/consist and pinned catalogue. |
| 4 | 5s | First movement | Include movement only when the referenced Experience session proves it; otherwise use the explicit still-frame fallback. |
| 5 | 4s | Honest workshop note | State that browser kinematics and the separate Physics stepper trace are not yet connected. This is a verified production note, not a fabricated blooper. |
| 6 | 5s | Experimental Workshop end card | Close as a private creator draft awaiting CreatorNetwork review. |

## Canon and evidence rules

- StoryBuilder owns scene/beat identity, order, timing intent, narration/caption intent, and continuity.
- Experiences owns layout, locomotive/consist, controller state, and session observations. Beat 4 is conditional; a requested movement is not evidence that movement occurred.
- The browser controller is a deterministic kinematic preview. The tested longitudinal Physics stepper and 120-step trace are separate evidence until the host bridge is connected and tested.
- Hermit consumes the exact StoryBuilder revision and adds execution commentary/evidence only. No parallel shot-plan DTO and no invented runtime facts.
- The production note in beat 5 is deliberately a factual limitation, not an invented blooper. Replace it with a real blooper only if a session capture proves one.
- CreatorNetwork owns creator review, rights, and publication. This manifest does not assert a rendered video, encode media, or publish anything.

## Handoff

The checked-in JSON is the canonical exporter output for this authored scene. `PersistedWorkspaceCanBeReopenedAndExportedAsThePinnedAuthoredSceneManifest` creates the fixed-identity six-beat workspace, saves it through `LocalStoryWorkspaceRepository`, reloads it, and compares `AuthoredSceneBeatManifestExporter.ExportJson` byte-for-byte with this fixture. The exact comparison passed on commit `80a45f792c6e9b38b5f3f4187b8fe2dc18f45922`; the SHA-256 above identifies the checked-in bytes. This proves persisted-workspace/export parity, not media rendering or runtime capture.

Consumer handoffs: [Hermit #26](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/issues/26), [CreatorNetwork #12](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/issues/12), and [StoryBuilder #32](https://github.com/TrentBest/StoryBuilder/issues/32).
