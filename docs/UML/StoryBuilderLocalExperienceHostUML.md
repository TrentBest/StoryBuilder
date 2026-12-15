# StoryBuilder Local Experience Host — UML and Use Cases

## Class model

```mermaid
classDiagram
  class StoryBuilderLocalExperienceSession {
    +OpenAsync(host, repository, kind, name)
    +SaveAsync()
    +DisposeAsync()
  }
  class LocalStoryWorkspaceRepository {
    +LoadAsync(bundleId)
    +SaveAsync(bundleId, session)
  }
  class StoryBuilderExperienceHost {
    +Create(kind, name, session)
  }
  class StoryBuilderExperienceMicroBundle {
    +Kind
    +Name
    +Id
    +Session
    +Surface
  }
  class StoryBuilderAuthoringBundle
  class StoryBuilderAuthoringSurface
  class RuntimeAssembly
  StoryBuilderLocalExperienceSession --> LocalStoryWorkspaceRepository : restore/save
  StoryBuilderLocalExperienceSession --> StoryBuilderExperienceHost : compose
  StoryBuilderExperienceHost --> StoryBuilderExperienceMicroBundle : creates
  StoryBuilderExperienceHost --> StoryBuilderAuthoringBundle : composes capability
  StoryBuilderExperienceMicroBundle --> StoryBuilderAuthoringSurface : projects session
  StoryBuilderExperienceHost --> RuntimeAssembly : returns verified assembly
```

## Use cases

- **Open a local experience:** derive stable experience identity from kind/name, restore the editable session when present, otherwise start a new session, then compose through FSM_COS.
- **Present authoring controls:** expose the composed experience's authoring surface while keeping the domain session inside the experience bundle.
- **Save working state:** persist through the local repository under the experience identity.
- **Close safely:** serialize lifecycle operations; disposal saves before marking the session disposed and surfaces persistence failures.

The host composes capabilities; it does not own StoryBuilder domain semantics. Local persistence is a working-copy mechanism, not remote synchronization or immutable publication.

Sources: `StoryBuilderExperienceHost.cs`, `StoryBuilderExperienceMicroBundle.cs`, `StoryBuilderLocalExperienceSession.cs`, and `LocalStoryWorkspaceRepository.cs`.