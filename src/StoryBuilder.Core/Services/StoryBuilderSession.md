# StoryBuilderSession

## Campaign decision APIs

The session exposes append-only `AddParticipantActionAdjudication` and `AddGameMasterIntervention` methods. Each delegates invariant enforcement to the workspace and emits the normal workspace-change notification only after a successful append. Failed validation leaves the session's workspace unchanged.

See [Campaign Adjudication Domain](../Models/CampaignAdjudication.md) and [CampaignAdjudicationTests](../../../tests/StoryBuilder.Core.Tests/CampaignAdjudicationTests.md).
