# StoryBuilder authoring snapshot

`StoryBuilderAuthoringBinaryDocument` is the first aggregate byte format for a complete StoryBuilder authoring snapshot. It composes two independently versioned documents:

- `StoryWorkspaceBinaryDocument` (`SBW1`) remains the canonical workspace and vocabulary document.
- `StoryForgeBinaryDocument` (`SFG1`) remains the standalone temporal archive for Story Forge records.

The outer envelope uses the `SBA1` signature and writes format version 2; the reader also accepts the original version 1 envelope, which did not contain source-map metadata. Each nested document is serialized through its existing `FSM_Serialization` `IBinarySerializable` implementation, length-prefixed, and bounded to 256 MiB. Restore delegates to each nested reader, so their own version compatibility, domain validation, and trailing-byte checks remain authoritative. The outer reader also rejects unsupported versions, truncated nested payloads, invalid lengths, and trailing bytes.

## Ownership and identity

The envelope does not flatten the two models into one object graph:

- Workspace events, sources, timelines, manuscripts, and vocabulary remain canonical workspace records.
- Story Forge events, state facts, timeline markers, and immutable publication snapshots remain Story Forge archive records.
- `StoryWorkspaceTemporalProjection` remains a derived, read-only query projection. It is not copied into the archive by this format.
- The envelope does not infer equivalence between a workspace event and an archive event merely because their identifiers look alike.

This separation avoids silently turning a projection into a second source of truth. Any future combined query view must define explicit identity and collision behavior.

## Current integration boundary

The aggregate codec is now wired into `LocalStoryWorkspaceRepository` through `SaveAuthoringAsync` and `LoadAuthoringAsync`. It writes one atomically replaced `.sbwa` file. The existing workspace-only `.sbws` and verified `.sbmap` formats remain readable; legacy loads are explicitly flagged so a caller can choose to upgrade them. A corrupt preferred `.sbwa` file fails closed rather than falling back to a potentially stale legacy file. The aggregate embeds the source path, source blob SHA, source-to-section map, and a SHA-256 binding to the exact nested `SBW1` bytes. The version 1 reader remains compatible with aggregate snapshots created before this map was added; new writes use version 2.\n\nThe WebDemo `StoryBuilderPersistenceCoordinator` and the opt-in native AnyApp source-mode host both use the aggregate repository API. The native `StoryBuilderDesktopPersistenceStore` saves and loads `SBA1` through `LocalStoryWorkspaceRepository`; it upgrades legacy `StoryBuilder.workspace.bin` (`SBW1`) only after the aggregate is durable, retains the `.migrated` backup, and fails closed on a corrupt preferred `.sbwa`. AnyApp's two-process test verifies timeline, provenance-bearing temporal event, and time-bounded entity-state fact restoration/query with stable IDs, certainty, and provenance. Exact AnyApp development head `b353d5df04915b09bd4785e433e9178de1e10cc6` passed [.NET workflow #48885046921](https://github.com/TrentBest/AnyApp/actions/runs/48885046921), 151 tests total. This is source-mode host persistence evidence, not full native temporal-authoring UI coverage or public package compatibility.

The canonical workspace's `CompositionManifestProvenance` records remain inside the nested `SBW1` payload. The additional `.sbmap` sidecar SHA-256 integrity record used by composition imports is not yet embedded in `SBA1`; do not imply that this separate composition-import integrity record has been subsumed by the aggregate. AnyApp's store preserves the repository-returned `StoryBuilderSourceIdentityMap`, but this is distinct from the composition-import sidecar. Remaining host-side work is broader native Story Forge authoring UI coverage and ordinary Experience/FSM_COS package-launch integration—not aggregate persistence.

## Verification

`StoryBuilderAuthoringBinaryDocumentTests` verifies round-trip restoration of both models, temporal query reconstruction, provenance preservation, unsupported envelope versions, truncated nested payloads, and trailing-byte rejection.
