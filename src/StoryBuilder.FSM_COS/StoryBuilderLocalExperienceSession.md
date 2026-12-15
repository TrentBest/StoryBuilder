# StoryBuilder Local Experience Session

Owns one editable local StoryBuilder experience across open, explicit save, and asynchronous disposal. `OpenAsync` derives the named experience identity, attempts to restore its session from `LocalStoryWorkspaceRepository`, and composes the restored or new session through `StoryBuilderExperienceHost`.

A lifecycle semaphore serializes saves and disposal. Disposal saves before marking the session disposed; save failure is surfaced rather than silently discarding edits. This is local working-copy persistence, not immutable publication or remote synchronization.

Related: [experience host](StoryBuilderExperienceHost.md), [experience bundle](StoryBuilderExperienceMicroBundle.md), and [local repository](../StoryBuilder.Persistence/LocalStoryWorkspaceRepository.md).