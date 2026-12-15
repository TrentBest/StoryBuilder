# StoryBuilder Experience Host

Creates and composes a named StoryBuilder experience through FSM_COS. The host creates the authoring capability bundle, a named experience MicroBundle, a runtime manifest, and a catalog limited to those two bundles, then executes composition and verifies that both the requested experience and StoryBuilder authoring capability are present in the resulting RuntimeAssembly.

The returned hosted experience exposes the composed assembly, experience bundle, and authoring surface. The host does not own StoryBuilder's domain records or local persistence; those remain with the session and persistence adapter.

Related: [experience MicroBundle](StoryBuilderExperienceMicroBundle.md), [local experience session](StoryBuilderLocalExperienceSession.md), and the FSM_COS composition boundary.