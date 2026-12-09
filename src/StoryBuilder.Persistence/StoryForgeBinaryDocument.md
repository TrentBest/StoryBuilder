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

The `StoryForgeBinaryDocument` remains the standalone `SFG1` archive. `StoryBuilderAuthoringBinaryDocument` adds an outer `SBA1` envelope that stores the canonical `SBW1` workspace document and this `SFG1` archive as bounded, independently-versioned nested payloads. It deliberately does not flatten or duplicate the two models. See [StoryBuilder authoring snapshot](StoryBuilderAuthoringBinaryDocument.md) for the envelope contract.\n\nThe aggregate is currently a codec only: it is **not** yet wired into `LocalStoryWorkspaceRepository`, the WebDemo persistence coordinator, or AnyApp. Repository-level atomic save/reopen, source identity-map preservation, and runtime integration remain open.

## Verification

`StoryForgePersistenceTests` covers round-trip preservation, query reconstruction, missing timeline rejection, duplicate identifiers, and trailing-byte rejection.