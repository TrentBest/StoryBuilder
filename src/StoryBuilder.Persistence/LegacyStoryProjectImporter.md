# Legacy Story Project Importer

Imports first-generation schemaVersion 1 JSON projects into the current `StoryWorkspace`. It preserves the exact original JSON on the workspace, derives stable IDs for the imported premise, timeline, manuscript, and body section, and maps legacy timeline entries into proposed events.

Legacy timestamps are converted to authored ISO-8601 period text with approximate placement; missing dates remain unresolved. This importer is a compatibility boundary, not the canonical authoring format or a guarantee that every legacy field has a first-class domain projection. Retaining source JSON prevents unmodeled legacy fields from being silently discarded.

Related: [local workspace repository](LocalStoryWorkspaceRepository.md) and [workspace persistence](StoryWorkspaceBinaryDocument.md).