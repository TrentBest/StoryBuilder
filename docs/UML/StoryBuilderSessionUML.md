# StoryBuilderSession UML

```mermaid
classDiagram
    class StoryBuilderSession {
        +Workspace
        +CreateTimeline(name, description, parentTimelineId) TimelineDefinition
        +CreateOrganization(name, kind, description) OrganizationRecord
        +UpdateOrganization(organization) OrganizationRecord
        +CreateOrganizationRelationship(sourceId, targetId, kind, attribution, notes, sourceIds) OrganizationRelationshipRecord
        +UpdateOrganizationRelationship(relationship) OrganizationRelationshipRecord
        +CreatePlanningPoint(timelineId, label, placement, intent) TimelinePlanningPoint
        +CreateTimelineEvent(timelineId, title, summary, placement) StoryEvent
        +UpdateTimelineEvent(event) StoryEvent
        +LinkEventCausality(causeId, consequenceId, linked)
        +SetPlanningPointAlternatives(pointId, alternatives) TimelinePlanningPoint
        +LinkPlanningPointToScene(pointId, sceneId, linked) TimelinePlanningPoint
        +LinkPlanningPointToEvent(pointId, eventId, linked) TimelinePlanningPoint
        +PublishManuscript(manuscriptId, correctionNotes) PublishedBookEdition
        +CreateAdventure(campaignId, title, summary, sequence) AdventureRecord
        +CreateQuest(campaignId, adventureId, title, summary, sequence) QuestRecord
        +CreateQuestObjective(questId, title, description, sequence) QuestObjectiveRecord
        +UpdateAdventure(adventure) AdventureRecord
        +UpdateQuest(quest) QuestRecord
        +UpdateQuestObjective(objective) QuestObjectiveRecord
        +AddCampaign(campaign) CampaignRecord
        +UpdateCampaign(campaign) CampaignRecord
        +CreateCampaignSession(campaignId, title) CampaignSessionRecord
        +TransitionCampaignSession(sessionId, requestedStatus) CampaignSessionRecord
        +UpdateCampaignSession(session) CampaignSessionRecord
        +LinkSceneToManuscriptSection(manuscriptId, sectionId, sceneId, linked)
        +LinkEventToManuscriptSection(manuscriptId, sectionId, eventId, linked)
        +LinkEventToSceneBeat(sceneId, beatId, eventId, linked) SceneRecord
        +CreateManuscript(title, subtitle, author) ManuscriptEdition
        +Changed
    }
    class StoryWorkspace
    class AdventureRecord
    class QuestRecord
    class QuestObjectiveRecord
    class CampaignSessionRecord
    class SceneRecord
    class SceneBeat
    class TimelinePlanningPoint
    class PublishedBookEdition
    class OrganizationRecord
    class OrganizationRelationshipRecord
    class StoryEvent
    StoryBuilderSession --> StoryWorkspace : owns canonical records
    StoryBuilderSession ..> OrganizationRecord : creates and updates organizations
    StoryBuilderSession ..> OrganizationRelationshipRecord : authors attributed relationship assertions
    OrganizationRelationshipRecord --> OrganizationRecord : directed endpoints
    StoryBuilderSession ..> AdventureRecord : creates and updates campaign structure
    StoryBuilderSession ..> QuestRecord : creates and updates playable intent
    StoryBuilderSession ..> QuestObjectiveRecord : creates and updates objective handles
    StoryBuilderSession ..> CampaignSessionRecord : schedules and transitions actual play
    StoryBuilderSession ..> TimelinePlanningPoint : edits alternatives and impact links
    StoryBuilderSession ..> PublishedBookEdition : freezes Markdown snapshots
    StoryBuilderSession ..> SceneRecord : updates scene beat links
    SceneRecord o-- SceneBeat : contains
    SceneBeat --> StoryEvent : references by stable ID
```

## Use cases

- Coordinate timeline, manuscript, and scene-beat authoring without coupling the core to a host.
- Keep event-to-manuscript and event-to-beat links as relationships to one stable world-event identity.
- Edit cause/consequence edges reciprocally and inspect cycles without silent repairs.
- Explore provisional alternatives without promoting them automatically to story canon.
- Freeze a manuscript publication and link corrected editions without rewriting prior output.
- Author organizations and their directed, attributed, reviewable relationships with direct source provenance.
- Notify living views when records change.
