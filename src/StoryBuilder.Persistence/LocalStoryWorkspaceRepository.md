# Local Story Workspace Repository

Provides durable local working-copy persistence for editable StoryBuilder MicroBundle content. It serializes validated sessions through the bounded FSM_Serialization binary contract and writes files using atomic replacement.

The repository supports simple workspace save/load, composition imports with a source-identity sidecar bound to the exact workspace bytes by SHA-256, and aggregate authoring snapshots that persist the canonical workspace with the Story Forge archive and optional source identity metadata. Map-aware loads fail closed for missing, malformed, stale, or mismatched identity metadata.

This repository stores editable local state. Immutable publication artifacts and their approval handoffs are handled by separate publication adapters. Related: [legacy importer](LegacyStoryProjectImporter.md), [SBW1 document](StoryWorkspaceBinaryDocument.md), and [Story Forge aggregate document](StoryBuilderAuthoringBinaryDocument.md).