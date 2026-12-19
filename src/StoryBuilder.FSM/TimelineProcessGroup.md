# TimelineProcessGroup

![The Singularity Workshop moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

## Purpose

TimelineProcessGroup is the optional FSM_API adapter that turns one canonical TimelineDefinition into an executable Process Group. Every instance retains the canonical timeline ID but receives a unique runtime processing-group name. Multiple adapters may project the same definition without sharing FSM_API updates. Its Events snapshot exposes update requests and runtime callbacks for inspection.

## UML class card

See [TimelineProcessGroup UML](../../docs/UML/TimelineProcessGroupUML.md) for the focused class diagram and use cases.

## Use case

Create one adapter per TimelineDefinition, insert it into a host's StoryProcessGroupDriver (or another host implementing the same contract), and let the host call Update. Each adapter update reaches FSM_API for that runtime instance's isolated processing group.

The adapter owns the FSM_API handle it creates. The host must call Dispose when the adapter is permanently retired. Removing it from StoryProcessGroupDriver only stops future driver passes; removal does not dispose the adapter. Dispose is idempotent and destroys the adapter's uniquely owned FSM_API definition and all associated instances. The definition is unique per adapter, so retiring one projection does not affect another projection of the same canonical timeline.

## Runtime evidence

Events are diagnostic runtime observations (entry, driver-update request, runtime tick, and exit). They are not canonical world events, authored story facts, Foundry run evidence, or durable execution history.

## Boundary

This is a local stepping proof, not the production temporal simulation or FSM_Foundry integration. It records process-group entry, driver update requests, runtime ticks, and exit. Canonical event causality, observer knowledge, timeline branching behavior, narration links, durable binary persistence, and publication editions remain separate concerns. StoryBuilder.Core does not reference FSM_API or FSM_COS.
