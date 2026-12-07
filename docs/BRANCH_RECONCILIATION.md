# Branch Reconciliation

## Policy

Permanent branches are exactly `master` and `development`.

- `development` is the active source and integration branch. Continue implementation and validation there; Sith branch policy is a **publication gate**, not a development/execution block.
- `master` is the stable/release-aligned branch. Do not update it as part of ordinary development.
- No automation or assistant action deletes branches. The repository owner authorizes any retirement batch.
- Never reconcile divergent histories by blindly merging, resetting, or force-pushing either canonical branch.

## Current verified snapshot — 7 December 2026

The live branch listing contains three branches:

| Branch | Head | Disposition |
|---|---|---|
| `development` | `1b1ffa64f179c48065704669d344fb933284f7e1` | Active source and integration branch |
| `master` | `972a9f17b12080ca80f24c7062d86af41a8f0495` | Stable/default branch; unchanged by this development work |
| `feature/surps-storybuilder-pages` | `39aab9ec86a0ae86f134f61d0384005397093abe` | Divergent content donor; not a canonical branch and not safe for wholesale merge |

The exact-head Sith Policy workflow [#47946399308](https://github.com/TrentBest/StoryBuilder/actions/runs/47946399308) failed closed because the feature branch remains. The policy requires exactly `master` and `development`. Branch retirement is owner-controlled; no branch was deleted or rewritten.

## Live graph comparison

GitHub compare `master...development` at the snapshot above reports:

- **2,092 commits ahead** on `development`.
- **51 commits behind** on `development` (51 master-only commits).
- Status: `diverged`.
- Shared merge base: `3eef29a7b6c8b016db02c6d1acd44170585211c5`.

The master-only comparison identifies 13 changed paths:

- `.github/workflows/core-tests.yml`, `.github/workflows/sith-policy.yml`
- `README.md`, `assets/sith-policy.json`, `assets/sith-policy.svg`
- `docs/DEPLOYMENT_DECISION.md`, `docs/INTEGRATION_GAPS.md`, `docs/Gallery.md`
- `src/StoryBuilder.Core/StoryBuilder.Core.csproj`
- `src/StoryBuilder.Core/StoryProject.cs`, `src/StoryBuilder.Core/LocalProjectStore.cs`
- `tests/StoryBuilder.Core.Tests/StoryBuilder.Core.Tests.csproj`, `tests/StoryBuilder.Core.Tests/StoryProjectTests.cs`

The master-only history includes the explicit **AnyApp Windows desktop first-host decision**, an earlier host-neutral `StoryProject` / local JSON store with stable project/event/passage identities and chronology, dedicated Core tests/CI, integration-gap documentation, and Sith policy evidence. Later master-only commits also refresh the policy evidence. These changes are not safely reconciled by copying files over the richer development workspace model.

## Architectural reconciliation

The two sides express different generations of the product:

- `master` records the AnyApp desktop-first product decision and an earlier `StoryProject` persistence model.
- `development` contains the richer canonical StoryWorkspace domain, binary `FSM_Serialization` persistence, FSM_API/FSM_COS adapters, MicroBundle composition, and a Blazor workbench used as a development/demo surface.

These can coexist without making the WebDemo the required first product host. Preserve AnyApp desktop as the intended first host unless the owner explicitly changes that decision. The WebDemo remains useful for authoring and domain proof.

Do not create two competing editable project/workspace stores. Before adopting the master-side model, map its stable project/event/passage IDs, timestamps, observer IDs, chronology semantics, and JSON schema behavior into the canonical development workspace. If legacy JSON import is warranted, make it explicit and versioned, preserve identities/timestamps, and fail closed on malformed or unsupported input.

AnyApp's real host integration remains a separate requirement: verify the registered Experience/semantic GUI extension point against the current AnyApp contracts. Do not fake host registration inside StoryBuilder or add presentation dependencies to the domain core.

## Reconciliation plan

1. Keep development work moving on `development`; the satisfied branch-count policy must not block implementation or CI.
2. Preserve the AnyApp-first deployment decision while treating Blazor as a development/demo authoring surface.
3. Map the master-side `StoryProject` identity, chronology, observer, and JSON schema semantics to the canonical `StoryWorkspace`; decide whether a one-way legacy importer is needed.
4. Reconcile host-local persistence guarantees without introducing competing editable stores or silently replacing unreadable data.
5. Verify the StoryBuilder Experience through the actual AnyApp host and current FSM_COS composition contracts.
6. Retain one authoritative Core CI workflow and one Sith policy workflow, with immutable action revisions.
7. Run fresh build/test and policy checks on the exact proposed development head. Historical green runs validate only the commits they tested.
8. Review the exact resolved diff and obtain explicit owner authorization before updating `master`.
9. After any authorized reconciliation, verify the intended combined implementation and checks on `master`.
10. Keep exactly `master` and `development`; the owner performs any manual branch cleanup in one authorized batch.

## Current PR disposition

PR [#1](https://github.com/TrentBest/StoryBuilder/pull/1) remains open and unmerged. It proposes updating `master` from `development`; the 2,092/51 divergent graph means it is not a routine fast-forward and still requires explicit owner review and authorization.

At exact development head `1b1ffa64f179c48065704669d344fb933284f7e1`, the .NET build/test workflow [#47946399795](https://github.com/TrentBest/StoryBuilder/actions/runs/47946399795) passed, and the Pages artifact workflow [#47946399723](https://github.com/TrentBest/StoryBuilder/actions/runs/47946399723) passed site assembly plus both CiAi manifest/progress validators. The Pages artifact was uploaded; deployment and its branch-pair gate were skipped. Sith Policy [#47946399308](https://github.com/TrentBest/StoryBuilder/actions/runs/47946399308) failed for the extra feature branch. These results validate the development head only; they do not authorize or establish PR #1 merge readiness.

The feature branch comparison is also current: `feature/surps-storybuilder-pages` is 16 commits ahead and 472 behind `development`, with eight changed paths from its merge base. Current development already contains the guided Pages journey, project record/archive, provenance workflow, destination roster, brief template, and a more complete SURPS integration boundary. Its remaining README, documentation-index, charter, policy-asset, and site deltas require individual review; the stale feature copies of Pages/SURPS documentation should not replace current development. Do not merge it wholesale.

## Safety

No merge, release, package publication, deployment, force-push, `master` update, or branch deletion was performed by this audit.
