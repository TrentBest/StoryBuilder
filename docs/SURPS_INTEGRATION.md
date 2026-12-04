# SURPS integration boundary

**Status:** Coordinated architecture and visitor handoff; end-to-end runtime integration is not yet verified.  
**Owners:** StoryBuilder owns narrative records and campaigns; SURPS owns shared roleplaying ontology, rules, MicroBundles, and book views.

## Why these systems belong together

StoryBuilder gives a world continuity: its history, places, people, institutions, claims, scenes, campaigns, participant choices, and consequences. SURPS gives roleplaying worlds a reusable way to describe entities, capabilities, attributes, behavior, interactions, environments, and rules.

Together they support a world that is both narratively coherent and governed by explicit, inspectable roleplaying semantics.

## Authority boundaries

| Concern | Authority | What the other system may do |
|---|---|---|
| Historical canon, claims, sources, chronology, and continuity decisions | StoryBuilder | SURPS scenarios may reference accepted facts and campaign context |
| Campaigns, adventures, quests, scenes, participant choices, and manuscript composition | StoryBuilder | SURPS supplies the roleplaying rules and selected domain views used by a campaign |
| Shared roleplaying ontology, entity semantics, capabilities, attributes, behavior, and interaction rules | SURPS | StoryBuilder references these definitions; it does not redefine them |
| MicroBundle identity, ownership, revisions, book/view selection, and LOD semantics | SURPS and each owning domain repository | StoryBuilder records the exact selected source identities/revisions when a campaign uses them |
| Physical laws and simulation | Physics | Both systems consume domain-owned contracts without creating a competing physics model |
| Composition and execution | FSM_COS / FSM_Execution and the chosen host | StoryBuilder and SURPS declare content/capability needs; they do not replace the composition or execution layers |

A StoryBuilder character is a narrative record with a StoryBuilder identity. A SURPS entity/character definition supplies roleplaying semantics. A future integration may link those records explicitly; it must not silently merge their identity namespaces or duplicate canonical rules.

## Intended campaign handoff

1. An author creates the world, its history, places, characters, and campaign in StoryBuilder.
2. The campaign declares whether it uses SURPS and selects the applicable SURPS book views and domain MicroBundles.
3. Those views resolve to canonical, owner-maintained records. StoryBuilder stores references and exact revision/provenance information rather than copying those records into a competing authority.
4. A host composes the required capabilities and content through the Workshop's portable composition contracts.
5. During play, the host presents only the participant-authorized view. The campaign records participant choices and narrative consequences in StoryBuilder; SURPS rules and domain providers govern the roleplaying semantics and outcomes they own.
6. Accepted campaign events can inform later scenes and continuity, while remaining distinguishable from proposals, rumors, observer beliefs, and unresolved claims.

This is a target flow, not a claim that all six steps are currently connected end to end.

## First practical proving ground

Use SURPS's existing [CORE Spying sourcebook](https://github.com/TrentBest/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/blob/development/docs/books/core-spying.md) and [The Missing Ledger experience](https://github.com/TrentBest/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/tree/development/docs/experiences/missing-ledger) as the first shared reference scenario.

The first integration proof should be deliberately small:

- StoryBuilder records a campaign premise, cast, locations, and narrative continuity.
- The campaign references the exact CORE Spying book/view and its source revision.
- A participant choice is recorded as a StoryBuilder campaign event.
- The record clearly distinguishes the authored scenario, the SURPS rule source, the participant's action, and any accepted consequence.
- The Pages experience links visitors between the narrative archive and the SURPS rulebook/play experience.

Initially, a traceable cross-reference is sufficient. Do not claim live runtime composition until a test or running host proves the complete handoff.

## Current implementation truth

- StoryBuilder has implemented character/place authoring, scene and manuscript composition, campaign records, participant-choice proposals, continuity review, and local workspace persistence. Consult the [README](../README.md), [Campaign Builder and GM Workbench](CAMPAIGN_BUILDER_AND_GM_WORKBENCH.md), and [Story Domain Contract](STORY_DOMAIN_CONTRACT.md) for current boundaries.
- SURPS has a playable CORE Spying tabletop module, a Missing Ledger scenario, MicroBundle-owned records, audience-specific book views, and a provenance-bearing projection. Its documentation explicitly identifies cross-repository record federation and complete portable Experience-manifest execution as remaining work.
- No end-to-end StoryBuilder-to-SURPS runtime exchange is asserted by this document. A navigation link is discoverability, not integration evidence.

## Pages and publication boundary

The two Pages destinations have complementary roles:

- [StoryBuilder — The Archive](https://trentbest.github.io/StoryBuilder/) introduces the shared narrative, world history, campaign continuity, and creator journey.
- [SURPS — The Living Game](https://trentbest.github.io/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/) introduces the roleplaying system, sourcebooks, rules, and playable demonstrations.

Each repository owns its own Pages artifact and technical claims. The StoryBuilder site is a public static guide, not its interactive authoring server. SURPS Pages is a public static publication surface, not a trusted runtime. Neither site may expose referee-only facts, private workspace data, credentials, or other secrets to the browser.

The repositories' existing Pages workflows remain authoritative. Both repositories use the same pinned CiAi artifact deployer and require an explicit manual dispatch on `development` with `deploy=true`; ordinary pushes and pull requests build and validate but do not publish. The build job has read-only repository permissions; Pages write/OIDC permissions belong only to the deploy job. This integration proposal does not authorize a merge, release, or deployment.

## Related contracts

- [SURPS architecture](https://github.com/TrentBest/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/blob/development/docs/architecture.md)
- [SURPS MicroBundles and rulebook views](https://github.com/TrentBest/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/blob/development/docs/microbundles-and-views.md)
- [SURPS Experience composition](https://github.com/TrentBest/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/blob/development/docs/experience-composition.md)
- [SURPS immersive scene experiences](https://github.com/TrentBest/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/blob/development/docs/immersive-scene-experiences.md)
- [StoryBuilder ecosystem narrative charter](ECOSYSTEM_NARRATIVE_CHARTER.md)
- [StoryBuilder Pages experience](PAGES_EXPERIENCE.md)
