# StoryBuilder Documentation Index

- [Pages Experience](docs/PAGES_EXPERIENCE.md) — public site architecture, CiAi artifact deployment, source provenance, and evidence semantics.
- [Authored Scene/Beat Contract](docs/AUTHORED_SCENE_BEAT_CONTRACT.md) — canonical revisioned scene/beat authoring, neutral v1 JSON export, media provenance, and consumer boundaries.
- [Laboratories Opening Proposal](docs/LABORATORIES_OPENING_AUTHORING_PROPOSAL.md) — seven proposed beats for “From the Unknown to Evidence,” with review status and scientific/media evidence boundaries.
- [Assembly Hall Authoring Proposal](docs/ASSEMBLY_HALL_AUTHORING_PROPOSAL.md) — nine proposed beats for FSM_COS's `assembly-hall` destination, with the exact v1 manifest, visitor return route, and composition/execution/presentation truth boundaries.
- [Tier 1 ADP Narrative and Evidence Contract](docs/TIER1_ADP_NARRATIVE_AND_EVIDENCE_CONTRACT.md) — Tier 1 repository ownership, Signal → Evidence → Decision → Execution → Gauntlet, and the human-approval/evidence boundaries StoryBuilder must portray.
- [Repository Cinematic and Navigation Contract](docs/REPOSITORY_CINEMATIC_AND_NAVIGATION_CONTRACT.md) — repository-specific cinematic openings, FPS/RPG interaction conventions, media ownership, accessibility, and cross-repository visitor continuity.
- [Repository Experience Roster](docs/REPOSITORY_EXPERIENCE_ROSTER.md) — StoryBuilder's coordination index for repository-specific introductions, navigation pilots, ownership, and evidence-backed readiness.
- [ConstructorBots — The Yard Awakens](docs/CONSTRUCTOR_BOTS_THE_YARD_AWAKENS.md) — proposed opening sequence, verified Ground commissioning evidence, camera/host handoff contract, and live Yard destination.
- [Hermit's First Lap](docs/HERMIT_FIRST_LAP_AUTHORING_PROPOSAL.md) and [v1 scene manifest](docs/examples/hermits-first-lap.v1.json) — six proposed beats for a 25-second, evidence-gated making-of; persisted-workspace save/reopen/export is verified byte-for-byte against the checked-in JSON. Movement remains conditional on Experience session evidence; the production note states the current browser/Physics boundary.
- [Model Railway Table — First Creator Journey](docs/MODEL_RAILWAY_TABLE_AUTHORING_PROPOSAL.md) and [v1 scene manifest](docs/examples/model-railway-table-opening.v1.json) — eight proposed beats for the working HO trainset, Hermit collaboration, visitor design choice, conditional operations, and private making-of handoff.
- [Model Railway Runtime-to-Story Handoff](docs/MODEL_RAILWAY_RUNTIME_HANDOFF.md) — beat-by-beat mapping of the visible kinematic browser player, source-linked Physics trace, pending live host bridge, Hermit collaboration, and creator evidence gates.
- [Campaign Adjudication and GM Intervention Contract](docs/CAMPAIGN_ADJUDICATION_AND_GM_INTERVENTION_CONTRACT.md) — append-only participant-action decisions, independent GM interventions, typed affected-record references, private/public summaries, canonical-event linkage, and binary format 11.
- [SURPS Integration Boundary](docs/SURPS_INTEGRATION.md) — authority boundaries and a traceable campaign/sourcebook handoff between StoryBuilder, SURPS, Experiences, and the Workshop runtime.
- [Repository Experience Brief Template](docs/REPOSITORY_EXPERIENCE_BRIEF_TEMPLATE.md) — owner-reviewed brief for each repository's cinematic, controls, accessibility, technical truth, and Pages evidence.
- [Ecosystem Story Vision](docs/ECOSYSTEM_STORY_VISION.md) — comprehensive review draft for the shared Workshop universe, repository roles, visitor journey, evidence boundaries, and cross-repository coordination.
- [AppAi and Command Surfaces](docs/APP_AI_AND_COMMAND_SURFACES.md) — proposed application-module exposure, bounded CommandAi interactions, host-owned authorization, and portable creator handoffs across experiences.
- [Publication Approval Boundary](docs/PUBLICATION_APPROVAL_BOUNDARY.md) — distinguishes immutable manuscript editions, visual review, author approval, and the approval-attested handoff contract.
- [Ukraine Historical Archive consumer contract](docs/UKRAINE_HISTORICAL_ARCHIVE_CONSUMER_CONTRACT.md) — StoryBuilder's reviewed temporal projection boundary for the proposed source-backed Ukraine archive, including evidence, uncertainty, geography, consent, and MyVR handoff.
- [Ukrainian and English Localization Contract](docs/UKRAINIAN_ENGLISH_LOCALIZATION_CONTRACT.md) — first-class `uk-UA` and `en` content, original-language preservation, translation provenance/review, locale-aware UI, and bilingual publication requirements.
- [Ukraine Archive Concept Note](docs/UKRAINE_ARCHIVE_CONCEPT_NOTE.md) — bilingual English/Ukrainian working concept, pilot scope, evidence and consent principles, and transparent pre-outreach status; Ukrainian text awaits qualified editorial review.
- [Story Forge ownership and migration](docs/STORY_FORGE_OWNERSHIP_AND_MIGRATION.md), [StoryForge package guide](src/StoryBuilder.StoryForge/README.md), [Story Forge binary archive](src/StoryBuilder.Persistence/StoryForgeBinaryDocument.md), [aggregate authoring snapshot](src/StoryBuilder.Persistence/StoryBuilderAuthoringBinaryDocument.md), and [WebDemo Story Forge archive state](samples/StoryBuilder.WebDemo/StoryForgeArchiveState.md) — temporal records, exact-coordinate queries, `SBA1` composition, atomic repository save/load, the interactive WebDemo workbench, and the remaining native AnyApp integration gate.

## Source companion guides added in this domain audit

- Scene authoring/export: [AuthoredSceneBeatManifest](src/StoryBuilder.Core/Models/AuthoredSceneBeatManifest.md), [AuthoredSceneBeatManifestExporter](src/StoryBuilder.Core/Services/AuthoredSceneBeatManifestExporter.md), [PageComposition](src/StoryBuilder.Core/Models/PageComposition.md), and [VisualAssetRecord](src/StoryBuilder.Core/Models/VisualAssetRecord.md).
- Campaign decisions: [Campaign Adjudication Domain](src/StoryBuilder.Core/Models/CampaignAdjudication.md), [CampaignAdjudicationTests](tests/StoryBuilder.Core.Tests/CampaignAdjudicationTests.md), [Campaign Adjudication Contract](docs/CAMPAIGN_ADJUDICATION_AND_GM_INTERVENTION_CONTRACT.md), and [Campaign Room page](samples/StoryBuilder.WebDemo/Components/Pages/Campaigns.razor.md).
- Campaign and world: [CampaignSessionRecord](src/StoryBuilder.Core/Models/CampaignSessionRecord.md), [CampaignSessionJournalEntry](src/StoryBuilder.Core/Models/CampaignSessionJournalEntry.md), [CampaignSessionJournalTests](tests/StoryBuilder.Core.Tests/CampaignSessionJournalTests.md), [PlaceRecord](src/StoryBuilder.Core/Models/PlaceRecord.md), and [SourcebookAttachment](src/StoryBuilder.Core/Models/SourcebookAttachment.md).
- Composition provenance and import: [CompositionManifestProvenance](src/StoryBuilder.Core/Models/CompositionManifestProvenance.md) and [CompositionManifestImporter](src/StoryBuilder.Core/Services/CompositionManifestImporter.md).
- Immutable publication: [PublicationSnapshot](src/StoryBuilder.Core/Models/PublicationSnapshot.md), [PublicationSnapshotExporter](src/StoryBuilder.Core/Services/PublicationSnapshotExporter.md), [PublicationApprovalAttestation](src/StoryBuilder.Core/Models/PublicationApprovalAttestation.md), [PublicationApprovalService](src/StoryBuilder.Core/Services/PublicationApprovalService.md), [PublicationOutlet](src/StoryBuilder.Core/Models/PublicationOutlet.md), and [InWorldPublicationEdition](src/StoryBuilder.Core/Models/InWorldPublicationEdition.md).
- FSM_COS host and local persistence: [StoryBuilderExperienceHost](src/StoryBuilder.FSM_COS/StoryBuilderExperienceHost.md), [StoryBuilderExperienceMicroBundle](src/StoryBuilder.FSM_COS/StoryBuilderExperienceMicroBundle.md), [StoryBuilderLocalExperienceSession](src/StoryBuilder.FSM_COS/StoryBuilderLocalExperienceSession.md), [LocalStoryWorkspaceRepository](src/StoryBuilder.Persistence/LocalStoryWorkspaceRepository.md), and [LegacyStoryProjectImporter](src/StoryBuilder.Persistence/LegacyStoryProjectImporter.md).

| If you want to... | Start here |
|---|---|
| Learn the craft of composing a story, with examples and exercises | [Storycraft Workshop](docs/STORYCRAFT_WORKSHOP.md) |
| Get a concise phone-friendly status review | [Phone Review Guide](docs/PHONE_REVIEW.md) |
| Prepare the first public Alpha responsibly | [Alpha Release Checklist](docs/ALPHA_RELEASE_CHECKLIST.md) |
| Understand the purpose and boundary | [README](README.md) |
| Design a campaign, prepare adventures and quests, and operate a live GM dashboard | [Campaign Builder and GM Workbench](docs/CAMPAIGN_BUILDER_AND_GM_WORKBENCH.md) |
| Meet the Narrator and understand the first-session flow | [Narrator Experience](docs/NARRATOR_EXPERIENCE.md) |
| Understand beat-level narration composition | [SceneComposer](docs/SCENE_COMPOSER.md) |
| Build and validate provider-neutral Narrator requests and optional host proposals | [Request builder](src/StoryBuilder.Core/Services/NarrationDraftRequestBuilder.md), [contracts](src/StoryBuilder.Core/Models/NarrationDraftContracts.md), [provider contract](src/StoryBuilder.FSM_COS/INarrationDraftProvider.md), [coordinator](src/StoryBuilder.FSM_COS/NarrationDraftCoordinator.md), [flow UML](docs/UML/NarrationDraftRequestFlowUML.md), [builder tests](tests/StoryBuilder.Core.Tests/NarrationDraftRequestBuilderTests.md), [coordinator tests](tests/StoryBuilder.Core.Tests/NarrationDraftCoordinatorTests.md) |
| Review causal links and timeline branch consistency in the authoring workbench | [Continuity Review page](samples/StoryBuilder.WebDemo/Components/Pages/Continuity.md), [StoryContinuityAnalyzer](src/StoryBuilder.Core/Services/StoryContinuityAnalyzer.md), [UML and use cases](docs/UML/StoryContinuityAnalyzerUML.md) |
| Understand the package AnyApp consumes | [Composition Package Contract](docs/COMPOSITION_PACKAGE_CONTRACT.md) |
| Understand the manifest/configuration contracts and binary package artifacts | [Package contract UML](docs/UML/CompositionPackageContractsUML.md), [Binary artifacts UML](docs/UML/CompositionPackageBinaryArtifactsUML.md), [Validator UML](docs/UML/CompositionPackageValidatorUML.md) |
| Add an approximate Plot Twist to a timeline | Timeline planning point model [UML](docs/UML/TimelinePlanningPointUML.md) and the WebDemo Timelines page |
| Constrain narration to an observer's knowledge | Observer knowledge ledger and evaluator [UML](docs/UML/ObserverKnowledgeRecordUML.md); [Vesper Reach integrated authored-workspace proof](tests/StoryBuilder.Core.Tests/VesperReachAuthoredWorkspaceTests.md) |
| Produce observer-safe input for narration or portrayal | [ObserverKnowledgeProjection UML](docs/UML/ObserverKnowledgeProjectionUML.md), [projection tests](tests/StoryBuilder.Core.Tests/ObserverKnowledgeProjectionServiceTests.md); NarratorAgent exposes the projection through its observer FSM |
| Inspect or accept an observer's knowledge | [Observer Lens](samples/StoryBuilder.WebDemo/ObserverLens.md), route /observers |
| Understand the Narrator's cooperating FSMs | [NarratorAgent](src/StoryBuilder.FSM/NarratorAgent.md), [Narrator UML](docs/UML/NarratorAgentUML.md) |
| Link key events to the actual book | The GUI.SVG portrayal rail on `/timelines` and event links on `/book`; manuscript sections reference events by stable ID |
| View and author a real manuscript product | WebDemo Book Preview at /book; manuscript model [UML](docs/UML/ManuscriptEditionUML.md) |
| Render deterministic digital book output from a manuscript or restored package | [BookProductRenderer UML](docs/UML/BookProductRendererUML.md), [RenderedBookArtifact UML](docs/UML/RenderedBookArtifactUML.md), [renderer tests](tests/StoryBuilder.Core.Tests/BookProductRendererTests.md) |
| Understand book-first composition, provisional Plot Twist planning, observer constraints, and multi-FSM Narrator | [Timeline Authoring and Observer Model](docs/TIMELINE_AUTHORING_MODEL.md), [Narrator Experience](docs/NARRATOR_EXPERIENCE.md) |
| Understand publication output versus physical printing | [Narrator Experience — Publication Boundary](docs/NARRATOR_EXPERIENCE.md#publication-boundary) |
| Author in-world publications, immutable editions, provenance, and corrections | [In-World Publication Editions](docs/IN_WORLD_PUBLICATION_EDITIONS.md), [domain tests](tests/StoryBuilder.Core.Tests/InWorldPublicationEditionTests.md), [Vesper Reach proof](tests/StoryBuilder.Core.Tests/VesperReachAuthoredWorkspaceTests.md) |
| Explore the casting-room concept | [Character Casting Studio](docs/CHARACTER_CASTING_STUDIO.md) |
| Understand the timeline Process Group foundation | [Timeline Process Groups](docs/TIMELINE_PROCESS_GROUPS.md), [TimelineProcessGroup UML](docs/UML/TimelineProcessGroupUML.md), [Timeline tests](tests/StoryBuilder.Core.Tests/TimelineProcessGroupTests.md) |
| Link timeline events to actual book sections and scene beats | [Timeline renderer UML](docs/UML/StoryBuilderTimelineRendererUML.md), [Scene-beat link tests](tests/StoryBuilder.Core.Tests/SceneBeatEventLinkTests.md) |
| Design timeline console and immutable editions | [Timeline Process Groups](docs/TIMELINE_PROCESS_GROUPS.md), [Timeline Authoring and Observer Model](docs/TIMELINE_AUTHORING_MODEL.md) |
| Design plural timelines, time-travel branches, gestures, and multiverse history | [Timelines, Gestures, and Multiverse History](docs/TIMELINES_GESTURES_MULTIVERSE.md) |
| Inspect character words, context, and pronoun references | [Character Casting Studio — Word and Reference Observability](docs/CHARACTER_CASTING_STUDIO.md#word-and-reference-observability) |
| Run the authoring workbench | [WebDemo guide](samples/StoryBuilder.WebDemo/README.md) |
| Inspect living GUI.SVG views | [WebDemo guide](samples/StoryBuilder.WebDemo/README.md), [WebDemo UML](docs/UML/StoryBuilderWebDemoUML.md) |
| Understand architecture and stack fit | [Architecture](docs/ARCHITECTURE.md) |
| Understand the boundary between FSM_COS composition, FSM_Execution execution, and optional GUI presentation | [Execution Boundary](docs/EXECUTION_BOUNDARY.md) |
| Understand process-group update semantics, non-owning driver membership, and FSM_API handle disposal | [Process Group Lifetime](docs/PROCESS_GROUP_LIFETIME.md) |
| Start a story with one idea | [Narrator Experience](docs/NARRATOR_EXPERIENCE.md) |
| Create and revise characters | [Character Casting Studio](docs/CHARACTER_CASTING_STUDIO.md), [Character Creation](docs/CHARACTER_CREATION.md) |
| Capture action scenes or poses | [Scene Capture](docs/SCENE_CAPTURE.md) |
| Search words, synonyms, and attribution | [Vocabulary and Provenance](docs/VOCABULARY_AND_PROVENANCE.md) |
| Understand world scale and history | [Story Foundation](docs/STORY_FOUNDATION.md), [Historical Scale](docs/HISTORICAL_SCALE.md) |
| Understand diegetic-tool concepts | [Diegetic StoryBuilder](docs/DIEGETIC_STORYBUILDER.md) |
| Inspect UML and use cases | [UML directory](docs/UML/) |
| Understand FSM_API lifecycle | [StoryLifecycleSession UML](docs/UML/StoryLifecycleSessionUML.md), [Lifecycle Registry UML](docs/UML/StoryLifecycleRegistryUML.md) |
| Understand the FSM_COS-composable bundle | [StoryBuilderAuthoringBundle UML](docs/UML/StoryBuilderAuthoringBundleUML.md) |
| Bind host controls to supported authoring operations | [StoryBuilderAuthoringController](src/StoryBuilder.MicroBundle/StoryBuilderAuthoringController.md), [controller UML](docs/UML/StoryBuilderAuthoringControllerUML.md), [controller tests](tests/StoryBuilder.Core.Tests/StoryBuilderAuthoringControllerTests.md) |
| Understand binary workspace and aggregate authoring persistence | [StoryWorkspaceBinaryDocument UML](docs/UML/StoryWorkspaceBinaryDocumentUML.md), [SBW1 persistence guide](src/StoryBuilder.Persistence/StoryWorkspaceBinaryDocument.md), [SBA1 aggregate snapshot guide](src/StoryBuilder.Persistence/StoryBuilderAuthoringBinaryDocument.md) |
| Understand browser-local autosave | [Persistence coordinator guide](samples/StoryBuilder.WebDemo/StoryBuilderPersistenceCoordinator.md) |
| Review implemented work and gaps | [Development Status](docs/DEVELOPMENT_STATUS.md) |
| Review branch preservation and integration | [Branch Reconciliation](docs/BRANCH_RECONCILIATION.md) |
| Build and test | [Development workflow](docs/DEVELOPMENT.md) |

The README is the front door. Source code and tests define current behavior; user guides describe verified behavior and must not promise capabilities that are not available in the running product.
- [Profiles Integration Boundary](docs/PROFILES_INTEGRATION_BOUNDARY.md) — optional trusted host identity/persona mapping and publication disclosure contract.


## Source-grounded UML and use-case diagrams

- [Authored Scene/Beat Manifest](docs/UML/AuthoredSceneBeatManifestUML.md) — scene revision, beat, visual revision, and portable manifest export relationships.
- [Publication Pipeline](docs/UML/StoryBuilderPublicationPipelineUML.md) — source import/provenance, frozen edition, snapshot, visual review, and author-approval handoff.
- [Local Experience Host](docs/UML/StoryBuilderLocalExperienceHostUML.md) — local restore/save, FSM_COS composition, experience bundle, and authoring surface.


## Source companion test guides added in this audit

- [Composition manifest importer tests](tests/StoryBuilder.Core.Tests/CompositionManifestImporterTests.md) · [Local repository tests](tests/StoryBuilder.Core.Tests/LocalStoryWorkspaceRepositoryTests.md) · [Narration draft contract tests](tests/StoryBuilder.Core.Tests/NarrationDraftContractsTests.md)
- [Publication snapshot exporter tests](tests/StoryBuilder.Core.Tests/PublicationSnapshotExporterTests.md) · [Publication approval tests](tests/StoryBuilder.Core.Tests/PublicationApprovalServiceTests.md)
- [Scene beat authoring tests](tests/StoryBuilder.Core.Tests/SceneBeatAuthoringContractTests.md) · [Scene composer tests](tests/StoryBuilder.Core.Tests/SceneComposerBeatTests.md)
- [Experience host tests](tests/StoryBuilder.Core.Tests/StoryBuilderExperienceHostTests.md) · [Local experience session tests](tests/StoryBuilder.Core.Tests/StoryBuilderLocalExperienceSessionTests.md)
- [Workspace validator tests](tests/StoryBuilder.Core.Tests/StoryWorkspaceValidatorTests.md) · [Vocabulary index tests](tests/StoryBuilder.Core.Tests/VocabularyIndexTests.md)
- [StoryBuilder authoring archive tests](tests/StoryBuilder.StoryForge.Tests/StoryBuilderAuthoringBinaryDocumentTests.md) · [Story Forge persistence tests](tests/StoryBuilder.StoryForge.Tests/StoryForgePersistenceTests.md)
- [WebDemo host/browser persistence tests](tests/StoryBuilder.WebDemo.BrowserTests/HostWorkspaceBrowserTests.md)
