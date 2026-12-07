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

This first archive implementation proves round-trip persistence for the temporal domain. It does **not** yet compose those records into `LocalStoryWorkspaceRepository`, nor does it establish cross-document transactionality with canonical workspace events, manuscript ordering, or AnyApp commands. Those remain integration work, not capabilities implied by this serializer.

## Verification

`StoryForgePersistenceTests` covers round-trip preservation, query reconstruction, missing timeline rejection, duplicate identifiers, and trailing-byte rejection.