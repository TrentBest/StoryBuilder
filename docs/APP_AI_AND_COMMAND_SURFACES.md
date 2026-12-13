# AppAi and Command Surface Architecture

**Status:** Proposed cross-repository architecture; not an implementation claim.  
**Narrative coordinator:** StoryBuilder  
**Protocol owner:** TheSingularityWorkshop.CommandAi  
**Application/module framework:** AppAi (proposed reusable product boundary; not yet formalized as a dedicated repository)  
**Native host and policy:** AnyApp (existing ownership boundary)  
**Execution authority:** The application or host that owns the operation

## Purpose

The Workshop needs a safe, reusable way for an AI model to operate applications without turning an LLM into an unrestricted remote-control mechanism.

The proposed **AppAi** capability is a reusable application/module framework. An application exposes selected modules through AppAi; each module publishes a bounded **CommandAi** surface describing the context it accepts and the operations it can propose. A host such as AnyApp may use AppAi to register modules and route correlated proposals, while retaining host-specific model orchestration, session context, identity, authorization, and native capability policy. A model can reason over declared surfaces and return structured intent. The owning application remains responsible for validating and executing that intent.

This is a proposed architecture derived from the existing CommandAi exchange boundary. It does not assert that an AppAi runtime, registry, or cross-application execution service currently exists.

## The ownership model

```text
Visitor / creator
       |
       v
Experience or application
       |
       | explicitly exposes selected modules
       v
     AppAi
       |
       | discovers module descriptors
       | opens bounded CommandAi exchanges
       v
  CommandAi surface <----> LLM / agent
       |
       | returns structured proposal / response
       v
Owning application validates intent
       |
       | policy + identity + permissions
       | preconditions + domain validation
       v
Application-owned command handler
       |
       v
Actual application state / result
```

Responsibilities must remain distinct:

- **CommandAi** owns provider-neutral command, argument, address-space, exchange, response, correlation, and wire-contract representations. A valid response is intent, not authority.
- **AppAi** (proposed) owns reusable module descriptors, module registration/discovery abstractions, and the module-facing lifecycle for bounded CommandAi exchanges. It must not become the native host, invent domain semantics, authorize operations, or bypass host policy.
- **AnyApp** owns the native host boundary and, consistent with existing AnyApp issue [#62](https://github.com/TrentBest/AnyApp/issues/62), host-specific LLM orchestration, caller/session context authorization, native catalog/materialization, and capability policy. AppAi should be a reusable component AnyApp can host, not a competing authority or parallel orchestration stack.
- **HeadlessAi** is the candidate provider-neutral model-invocation layer; it does not grant access or authorize actions.
- **A module** is an application-owned capability boundary. It declares the commands and context it is willing to expose, including schemas, targets, scope, preconditions, and expected outcomes.
- **The owning application/host** owns identity, authorization, policy, validation, execution, side effects, and durable state. It can reject any proposal.
- **StoryBuilder** owns narrative continuity, creator workflow, and cross-experience handoffs. It does not become AppAi, execute application commands, or redefine another repository's domain.
- **AnyApp** is the native host for local application modules and trusted desktop capabilities. It remains a host, not the owner of every module's semantics.
- **FSM_COS / FSM_Execution** retain their respective composition and execution boundaries. AppAi should consume their published contracts where appropriate rather than duplicate them.
- **GUI** owns semantic human interaction; Renderer and Visualize own their presentation/visualization domains. They may present command state, but do not grant command authority.
- **Profiles** is a candidate identity/persona boundary. Authentication and account policy must be verified against its actual contracts before integration is claimed.
- **CiAi** owns build, test, policy, artifact, and deployment evidence—not runtime user authorization.

## Module contract

A module should publish a versioned descriptor with, at minimum:

- stable module identity and version;
- owning application and owner-defined capability category;
- human-readable purpose and supported use cases;
- CommandAi protocol identity and supported exchange features;
- declared readable context slots and writable response slots;
- command identifiers, typed arguments, target and scope constraints;
- preconditions, idempotency expectations, and expected-outcome descriptions;
- required permissions and whether an operation is read-only, reversible, or side-effecting;
- validation and execution handler identity within the owning application;
- evidence and compatibility metadata.

A descriptor is a declaration, not a grant of access. AppAi must expose only modules the host has explicitly registered and selected for the current session.

## Safe command lifecycle

1. The host registers a module and its declared CommandAi surface.
2. The user or application selects which module and capabilities are available to the current task.
3. AppAi constructs a bounded exchange containing only the declared, necessary context.
4. The model returns a correlated CommandAi response or structured proposal.
5. The owning module validates the response against the current schema, target, scope, preconditions, identity, and authorization.
6. The host applies its approval policy. Destructive, externally visible, financial, publishing, deployment, credential, or otherwise privileged actions require explicit authorization appropriate to that risk.
7. Only the owning application handler executes an accepted command.
8. The application returns an observable result and records provenance. AppAi reports the result; it does not fabricate success.
9. The exchange and any resulting content changes can be inspected, replayed where safe, or audited according to the owning application's retention policy.

Never expose arbitrary shell execution, unrestricted filesystem access, arbitrary assembly loading, ambient credentials, or an unrestricted browser/desktop control surface as a default module. A module may offer powerful operations, but they must be narrow, declared, policy-governed, and revocable.

## The continuity packet: content travels between experiences

The Digital Infinity Pool requires more than navigation links. A visitor should be able to carry a creation from one experience into another without losing its origin or meaning.

StoryBuilder proposes a portable, versioned **Continuation Packet** as a narrative/workflow handoff concept. This is not yet a shared Workshop wire contract.

A packet should contain:

- packet schema and stable packet identity;
- originating repository, experience, source revision, and session;
- content identity and content revision;
- typed artifact references (not executable code or credentials);
- the visitor's stated intent and current task;
- relevant provenance, transformations, and attribution;
- explicitly selected context and relevant domain constraints;
- requested next capability and suggested destination;
- permission/consent scope and expiration where applicable;
- compatibility requirements and an optional return/handoff reference.

Example journey:

```text
StoryBuilder: authored scene / story context
       |
       | selected content + provenance + intent
       v
SingularitySFX: add a sound design layer
       |
       | revised artifact + transformation record
       v
Gestures: define an interaction / animation
       |
       | gesture asset + timing + provenance
       v
Renderer / Visualize: inspect the result in 3D
       |
       | scene evidence + source references
       v
StoryBuilder: continue the authored experience
```

Each destination must explicitly accept, reject, or request a mapping for incoming content. A handoff never silently imports code, grants access to a private repository, or transfers authority. The visitor should be able to inspect what will travel, choose what to include, and return to the originating experience.

## Immersive experience principle

The default Workshop presentation target is a spatial, 3D, diegetic environment. Where locomotion is appropriate, first-person movement (WASD / arrows, look, interact) is the preferred exploration model. Repository-specific instruments can appear as in-world consoles, workbenches, projections, archives, cockpits, or manipulable objects.

A command surface should not force an unnatural walking simulation merely to satisfy a controller checklist. Even a highly technical instrument can live inside a 3D environment, with direct manipulation and accessible projected controls. Every experience must preserve orientation, an immediate skip/exit path, keyboard accessibility, reduced-motion behavior, and a non-audio path to comprehension.

The opening cinematic must demonstrate the repository's real domain, then hand control to the visitor. It is not a substitute for the working application. The experience should quickly progress from spectacle to agency: inspect, experiment, create, save, and carry the result onward.

## Registration and creator progression

Do not put an account wall in front of discovery. A visitor should be able to enter, watch, explore, and try safe local or sandboxed creation as a guest.

Ask for identity when it unlocks a meaningful capability: durable cloud persistence, cross-device continuity, collaboration, publishing, or a protected resource. Explain what identity enables and which data will be associated with it. The host and identity provider own authentication and authorization; a cinematic or StoryBuilder narrative must never imply that a guest is registered.

A healthy progression is:

1. **Discover** — enter an experience without friction.
2. **Experiment** — change safe inputs and create a disposable result.
3. **Keep** — choose local or account-backed persistence.
4. **Extend** — carry the artifact to another capability.
5. **Collaborate** — invite others with explicit sharing permissions.
6. **Publish** — review provenance, rights, and publication approval before release.

## Repository coordination sequence

The proposed work should be divided by ownership:

| Workstream | First responsibility |
|---|---|
| StoryBuilder | Define visitor journey, narrative continuity, repository roster, and Continuation Packet use cases. |
| CommandAi | Confirm the existing protocol is sufficient for module discovery metadata, command declarations, and correlated proposals; identify any protocol gaps without prematurely changing protocol identity. |
| AppAi (proposed) | Define the module registry, session lifecycle, context projection, model adapter, and proposal routing as a separately owned product boundary. |
| AnyApp | Define how a trusted local host registers modules, supplies identity/policy, and presents approvals without absorbing module semantics. |
| GUI | Define semantic controls for module selection, command preview, approval, progress, and result inspection. |
| Profiles | Confirm identity, guest, registration, and permission contracts. |
| FSM_COS / FSM_Execution | Confirm composition and execution contracts that AppAi may consume; keep their responsibilities separate. |
| Experiences / CreatorNetwork / Gestures / SingularitySFX | Identify one small, useful module each could expose, only where its actual domain API supports it. |
| CiAi | Validate builds, tests, manifests, policy, artifact provenance, and deployment gates. |

The first vertical slice should be deliberately small: one host, one application, one read-only module, one bounded CommandAi exchange, one model proposal, one human-visible validation/result path, and a test proving that an undeclared command is rejected. Only after that works should a side-effecting command be introduced.

## Acceptance criteria

- No model response executes by itself.
- Every exposed module is explicitly registered and discoverable.
- Every command has a typed, bounded declaration and an owning handler.
- Authorization is checked by the owning host at execution time, not inferred from model output.
- Responses are correlated to the originating exchange and rejected when stale or mismatched.
- The user can inspect the command, context, and resulting change.
- A module can be disabled or revoked without changing unrelated modules.
- A Continuation Packet preserves artifact identity, provenance, and explicit user-selected scope.
- A destination can reject unsupported content without corrupting the source experience.
- Documentation distinguishes proposed architecture from implemented and verified behavior.

## Decision still required

Before creating a dedicated AppAi repository, confirm whether AppAi should be a standalone reusable module framework consumed by AnyApp and other future hosts, or remain a library within AnyApp. Existing AnyApp issue [#62](https://github.com/TrentBest/AnyApp/issues/62) already assigns host-specific LLM orchestration, context authorization, and native capability policy to AnyApp; this proposal preserves that ownership. Existing CommandAi issue [#3](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/issues/3) is the protocol-completeness workstream and should validate the module-facing contract without turning CommandAi into an application runtime.
