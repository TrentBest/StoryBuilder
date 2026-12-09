# Story Forge binary archive

`StoryForgeBinaryDocument` is the versioned persistence boundary for Story Forge's standalone temporal records. It uses the repository's existing `FSM_Serialization` `IBinarySerializable` contract and the shared bounded `BinaryCodec`; it is not a general-purpose object serializer.

## Archive contents

- Named timelines and their units/tick intervals.
- Timeline markers and stable target references.
- Story events, participant IDs, certainty, descriptions, and provenance.
- Entity-state facts, validity ranges, certainty, and provenance.
- Immutable published-edition snapshots, including publication-unit sequence and story-time coverage.

The archive preserves decimal story-time coordinates exactly. It rejects duplicate stable identifiers, references to timelines absent from the archive, unsupported format versions, malformed enum/decimal values, and trailing bytes.

## Deliberate boundary

The archive is separate from `StoryWorkspaceBinaryDocument` (`SBW1`) so `StoryBuilder.Core` does not acquire a dependency on Story Forge. `StoryBuilder.Persistence` may reference both packages without creating a cycle.

The `StoryForgeBinaryDocument` remains the standalone `SFG1` archive. `StoryBuilderAuthoringBinaryDocument` adds an outer `SBA1` envelope that stores the canonical `SBW1` workspace document and this `SFG1` archive as bounded, independently-versioned nested payloads. It deliberately does not flatten or duplicate the two models. See [StoryBuilder authoring snapshot](StoryBuilderAuthoringBinaryDocument.md) for the envelope contract.\n\nThe aggregate codec is wired into `LocalStoryWorkspaceRepository` through a single-file atomic `.sbwa` save/load path, including an embedded hash-bound source identity map and explicit legacy `.sbws`/ `.sbmap` upgrade support. The WebDemo persistence coordinator now adopts the aggregate API; the `/story-forge` workbench and browser acceptance test verify temporal event/state-fact restoration after reload and host restart. The native AnyApp host still uses its existing workspace-only path and has not yet adopted the aggregate API; native temporal archive restart verification remains open.

## Verification

`StoryForgePersistenceTests` covers round-trip preservation, query reconstruction, missing timeline rejection, duplicate identifiers, and trailing-byte rejection.