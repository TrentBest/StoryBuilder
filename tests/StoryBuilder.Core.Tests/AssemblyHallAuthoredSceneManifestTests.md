# AssemblyHallAuthoredSceneManifestTests

## Purpose

Protect the StoryBuilder-authored Assembly Hall scene proposal as a stable consumer handoff in the existing `storybuilder.authored-scene-beat.v1` shape.

## Coverage

- Deserializes the checked-in proposal using the canonical camel-case enum representation.
- Pins the workspace, logical scene, and scene-revision identities.
- Requires scene status `ReadyForReview` and all nine beats to remain `Proposed`.
- Verifies the exact nine-beat sequence from the threshold through Host Intake, dependency discovery, validation, dependency-first loading, arbitration, handoff, registry gallery, and return.
- Requires each beat to carry a caption and accessibility description in `en-US`.
- Confirms the proposal does not invent canonical event links or unreviewed media references.

## Boundary

This is a structural regression test for an authored proposal fixture. It does not claim that the manifest was exported from a saved workspace, accepted into canon, consumed by FSM_COS, rendered in 3D, or deployed. The technical consumer and runtime evidence remain owned by FSM_COS and its downstream presentation/host integrations.
