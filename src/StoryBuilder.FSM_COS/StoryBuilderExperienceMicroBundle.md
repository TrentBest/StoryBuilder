# StoryBuilder Experience MicroBundle

Represents one named, host-created StoryBuilder experience. Its stable numeric identity is derived from normalized kind and name; its descriptor declares a dependency on the StoryBuilder authoring bundle and a kind-specific provider identity.

Each instance owns one editable `StoryBuilderSession` and its projected `StoryBuilderAuthoringSurface`. The bundle's Load hook validates the supplied load context; its arbitration hook deliberately does not claim arbitration. This is an experience-scoped authoring container, not a portable Experience definition contract or a runtime policy engine.

Related: [experience host](StoryBuilderExperienceHost.md), [local session](StoryBuilderLocalExperienceSession.md), [authoring bundle](../StoryBuilder.MicroBundle/StoryBuilderAuthoringBundle.md).