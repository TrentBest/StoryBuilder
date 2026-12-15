# Place Record

A named story-world location with stable identity, description, kind, optional parent-place identity, canon status, and creation/update timestamps.

Parent links express containment (for example, a district within a city); they are not geographic coordinates or routing instructions. Workspace validation checks referenced identities and detects containment cycles. Scenes may refer to a canonical place while retaining free-form location text for older data and descriptive context.

Related: [Story Domain Contract](../../../docs/STORY_DOMAIN_CONTRACT.md), `SceneRecord`, and `StoryWorkspaceValidator`.