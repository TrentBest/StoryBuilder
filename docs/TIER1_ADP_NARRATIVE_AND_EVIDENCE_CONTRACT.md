# Tier 1 ADP Narrative and Evidence Contract

**Status:** coordination contract; not an implementation or admission claim  
**Owner:** StoryBuilder (narrative, scene grammar, destination continuity)  
**Consumers:** the Tier 1 Autonomous Development Pipeline working group  
**Coordination:** [StoryBuilder issue #26](https://github.com/TrentBest/StoryBuilder/issues/26)

## Purpose and scope

StoryBuilder gives the Tier 1 pipeline a coherent, inspectable human-facing story. It explains how a bounded request becomes evidence, how a human makes an authorization decision, how authorized work is carried out, and how the result is subjected to the Gauntlet.

The shared journey is:

**Signal → Evidence → Decision → Execution → Gauntlet**

ADP membership, entitlement, identity, and host authorization are prerequisites and governance facts around that journey—not a sixth stage that a cinematic may imply has been granted.

This contract coordinates presentation and traceability. It does not implement the pipeline, authorize work, grant entitlements, execute commands, or approve publication. Each repository remains authoritative for its own implementation, contracts, tests, and operational claims.

## Tier 1 ownership map

| Repository | Pipeline responsibility | StoryBuilder portrayal |
|---|---|---|
| [CiAi](https://github.com/TrentBest/TheSingularityWorkshop.CiAi) | ADP control plane: pipeline identity, membership, entitlements, repository policy, workflow evidence coordination, and governed integration | The control room that correlates repository signals and evidence without treating a green check as authorization |
| [FSM_Execution](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution) | Execution orchestration, governed lifecycle, leases/authority boundaries, durable execution evidence, and approval handoff | The execution deck: inspect scope and authority before work; expose lifecycle and outcome evidence |
| [ServerApp](https://github.com/TrentBest/TheSingularityWorkshop.ServerApp) | Trusted host boundary for running authorized work | The trusted host / operations environment; distinguish host capability from a browser illustration |
| [HeadlessAi](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi) | Provider-neutral LLM invocation and response adaptation | The signal laboratory: show bounded request/response exchange as untrusted input, never as host authority |
| [CommandAi](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi) | Atomic command/action proposals and bounded command semantics | The action workbench: show proposed operations and their declared scope, not autonomous permission |
| [ProtocolAi](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi) | Communication envelopes, identity/correlation metadata, and protocol contracts | The identity and event observatory: inspect envelopes and provenance without implying delivery, replay, or authorization |
| [GrammarAi](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi) | Structural grammar and typed-shape validation | The structure engine: distinguish syntactic/structural acceptance from semantic truth or execution |
| [Profiles](https://github.com/TrentBest/TheSingularityWorkshop.Profiles) | Stable identity and profile/link semantics | The identity station: show which principal/profile is referenced without claiming entitlement or authority |

The table is an ownership map, not proof that every integration or pipeline stage is operational. A link between destinations is navigation, not a dependency or runtime integration.

## Evidence and decision semantics

Every displayed claim must identify its class:

- **Implemented:** present in a named repository revision.
- **Verified:** supported by a successful exact-source test, workflow, artifact check, or reproducible observation.
- **Illustrative:** a teaching fixture, authored scene, deterministic browser simulation, or conceptual visualization.
- **Planned:** an intended capability not yet implemented.
- **Unverified:** evidence is absent, stale, incomplete, or not independently observed.
- **Authorized:** a separate human/host policy decision explicitly permits a bounded action. CI success alone never establishes this state.

Evidence displays should carry repository, branch/ref, full source SHA, workflow/run/attempt identity, artifact identity where applicable, and observation time/freshness. Unknown, stale, incomplete, failed, and successful are distinct states; never collapse them into a single green/red indicator.

The **Decision** station must visibly separate human approval from automated assessment. An LLM response, structural validation, successful build, green badge, or proposed command is not approval. The host and FSM_Execution retain their authority boundaries.

The **Execution** station may claim work occurred only when the owning runtime/host supplies exact-source execution evidence. A prepared request, queued workflow, local mock, or browser animation is not an execution result.

The **Gauntlet** is a required proving barrier for ecosystem-native publication. Passing a local or CI test suite is not itself Gauntlet acceptance, package publication, release, or Pages deployment. Each consequential operation retains its own authorization and evidence gate.

## Visitor experience contract

The target is a domain-specific spatial instrument, not a generic dashboard or README with science-fiction styling.

1. **Arrival / Signal:** enter a recognizable intake environment; identify the triggering request, repository, branch, and source revision.
2. **Evidence:** move through source-backed build, test, assessment, artifact, and provenance exhibits. Allow visitors to inspect the underlying run and exact source.
3. **Decision:** present the proposed action, scope, risks, authority source, and human approval boundary. No approval is implied by the scene.
4. **Execution:** show the owning host/runtime, lifecycle, observable progress, and resulting evidence. Mark simulations as simulations.
5. **Gauntlet:** inspect required adversarial checks and publication eligibility. End with an explicit outcome and next responsible owner.

Use FPS navigation (WASD/arrows, look, and left-click interaction) when walking through the environment adds learning value. Use a cockpit, evidence wall, node instrument, or direct manipulation when that is more truthful. Provide Skip / Explore now, Replay, keyboard-accessible controls, clear focus/pause/exit behavior, and reduced-motion support. Audio is optional, user-initiated, and never required to understand the pipeline.

A 2D or static Pages artifact may serve as an interim evidence instrument, but it must be labelled honestly and must not be called a completed 3D/FPS experience. Renderer owns rendering representations; Visualize owns visualization/scene execution backends; the host owns device access and presentation. StoryBuilder owns narrative intent, scene/beat identity, continuity, and handoffs—not those implementations.

## StoryBuilder deliverables

For each Tier 1 destination, StoryBuilder maintains:

- a repository-owned experience brief and a concise purpose statement;
- stable scene/beat IDs, ordered transitions, visitor controls, and accessibility behavior;
- an asset inventory with provenance, rights, and intended use;
- a claim-to-source map linking every material capability statement to exact source and verification evidence;
- an explicit ownership/handoff statement and known limitations;
- destination readiness and canonical route state, with a route kept null until authorized deployment and independent public-route observation are verified.

The roster is a coordination index, not a substitute for each repository's own documentation. Refresh an entry only from current owner-provided evidence. Preserve partial/unverified status when exact-source evidence or independent observation is missing.

## Non-goals and authority fences

StoryBuilder does not own CiAi orchestration, FSM_Execution lifecycle, ServerApp host security, model invocation, command semantics, protocol validation, grammar validation, Profiles identity, repository CI, release policy, or publication authorization. It must not create duplicate implementations of those capabilities or introduce package dependencies merely to publish a Pages experience.

No StoryBuilder narrative change authorizes a merge, release, package publication, Pages deployment, credential change, or branch deletion. Those actions remain behind their respective owner and human-approval gates.
