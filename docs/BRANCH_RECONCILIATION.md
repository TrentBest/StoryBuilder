## Live branch and verified campaign checkpoint — 17 December 2026 UTC

Current source refs observed after the campaign documentation alignment:

| Branch | Head | Disposition |
|---|---|---|
| `development` | `149c954b68bd2f13f69783daafe4609824afa0b0` | Active implementation and integration source |
| `master` | `a010c24ea524826b2aa61d2105b333313464d429` | Stable/default publication branch; untouched |

The live branch inventory contains exactly `development` and `master`. The live `master...development` comparison is `diverged`: development is **2,905 commits ahead** and **63 behind**, with shared merge base `3eef29a7b6c8b016db02c6d1acd44170585211c5`. PR [#1](https://github.com/TrentBest/StoryBuilder/pull/1) remains open and unmerged. No branch deletion or cleanup is needed.

### Completed exact-head baseline

All three checks passed on development commit `92344ea9ace811dae66a1fc821c5a3c8b1d2427c`:

- [.NET / browser #49966518872](https://github.com/TrentBest/StoryBuilder/actions/runs/49966518872) — success.
- [StoryBuilder Pages artifact #49966518767](https://github.com/TrentBest/StoryBuilder/actions/runs/49966518767) — success; artifact assembly/validation only, no deployment.
- [Sith Policy #49966518392](https://github.com/TrentBest/StoryBuilder/actions/runs/49966518392) — success.

The baseline includes the Campaign Room browser persistence acceptance scenario. Documentation now records this verified status and distinguishes it from the remaining product-domain gaps.

### Documentation follow-up verification

Three campaign documentation files were aligned with the successful baseline:

- `docs/CAMPAIGN_ADJUDICATION_AND_GM_INTERVENTION_CONTRACT.md`
- `docs/CAMPAIGN_BUILDER_AND_GM_WORKBENCH.md`
- `tests/StoryBuilder.Core.Tests/CampaignAdjudicationTests.md`

The latest documentation commit is `149c954b68bd2f13f69783daafe4609824afa0b0`. Its exact-head .NET run [#49970242767](https://github.com/TrentBest/StoryBuilder/actions/runs/49970242767) is queued, Pages artifact run [#49970242773](https://github.com/TrentBest/StoryBuilder/actions/runs/49970242773) is pending, and Sith Policy run [#49970242416](https://github.com/TrentBest/StoryBuilder/actions/runs/49970242416) is pending. These are not yet passes. Intermediate runs for the preceding docs commits were cancelled by newer commits and are not treated as evidence.

No merge, release, NuGet publication, Pages deployment, force-push, `master` update, or branch deletion was performed.

---

## Live branch and graph checkpoint — 17 December 2026

Exact live refs observed on GitHub:

| Branch | Head | Disposition |
|---|---|---|
| `development` | `4ac380ca2a4259fdf95aa89511e326f4bf9d2038` | Active implementation and integration source |
| `master` | `a010c24ea524826b2aa61d2105b333313464d429` | Stable/default publication branch; not modified by this work |

The live branch listing contains exactly these two canonical branches. No branch cleanup is needed at this checkpoint.

The fresh GitHub comparison `master...development` reports **2,901 commits ahead** on development and **63 commits behind** (master-only), with status `diverged`. The shared merge base remains `3eef29a7b6c8b016db02c6d1acd44170585211c5`. PR [#1](https://github.com/TrentBest/StoryBuilder/pull/1) remains open from `development` to `master`; this graph is not a safe basis for wholesale merge, reset, or force-push. These counts are a point-in-time observation and must be refreshed before any reconciliation decision.

Exact-head evidence for development commit `4ac380ca2a4259fdf95aa89511e326f4bf9d2038`:

- [.NET / browser run #49966216407](https://github.com/TrentBest/StoryBuilder/actions/runs/49966216407) is queued; its jobs have not executed any steps.
- [StoryBuilder Pages run #49966216489](https://github.com/TrentBest/StoryBuilder/actions/runs/49966216489) is pending. No Pages deployment is claimed.
- [Sith Policy run #49966216217](https://github.com/TrentBest/StoryBuilder/actions/runs/49966216217) is pending.
- The immediately preceding documentation-only revision's [Sith Policy run #49966058720](https://github.com/TrentBest/StoryBuilder/actions/runs/49966058720) passed. This does not substitute for the current-head gate.

The current development head includes the Campaign Room browser locator correction for the labelled `Private rationale:` text. The exact-head browser acceptance scenario remains required; queue state is not a pass.

No merge, release, package publication, Pages deployment, force-push, `master` update, or branch deletion was performed.

---

## Live branch and graph checkpoint — 16 December 2026

Exact live refs observed on GitHub:

| Branch | Head | Disposition |
|---|---|---|
| `development` | `48951a396bb99ff3ca6055b5fc9d2852cf781074` | Active implementation and integration source |
| `master` | `a010c24ea524826b2aa61d2105b333313464d429` | Stable/default publication branch; not modified by this work |

The live branch listing contains exactly these two canonical branches. The former `feature/surps-storybuilder-pages` ref is absent. No branch cleanup is needed at this checkpoint.

The fresh GitHub comparison `master...development` reports **2,899 commits ahead** on development and **63 commits behind** (master-only), with status `diverged`. The shared merge base remains `3eef29a7b6c8b016db02c6d1acd44170585211c5`. These counts supersede the 14 December snapshot below and must be refreshed before any reconciliation decision. PR [#1](https://github.com/TrentBest/StoryBuilder/pull/1) remains open from `development` to `master`; the graph is not a safe basis for wholesale merge, reset, or force-push.

The 63 master-only commits are not 63 independent product features. The current compare inventory groups their surviving file deltas into the earlier AnyApp-first / `StoryProject` JSON implementation and tests, the master-only Core workflow, Sith policy evidence, the DataWarehouse browser-experience note, and associated README/Gallery/ledger updates. Preserve those semantics for selective review; do not copy the older `StoryProject` store over the richer canonical `StoryWorkspace` model.

Exact-head evidence for development commit `48951a396bb99ff3ca6055b5fc9d2852cf781074`:

- [StoryBuilder Pages run #49965455949](https://github.com/TrentBest/StoryBuilder/actions/runs/49965455949) passed artifact assembly, validation, and CiAi manifest/progress contracts. The publication branch gate and deployment jobs were skipped; this is not a new Pages deployment.
- [Sith Policy run #49965455672](https://github.com/TrentBest/StoryBuilder/actions/runs/49965455672) passed with the exact canonical two-branch inventory.
- [.NET run #49965455916](https://github.com/TrentBest/StoryBuilder/actions/runs/49965455916) had completed the domain/adapter builds, Quickstart/WebDemo builds, Core tests, and Story Forge tests; the browser-test build and Chromium/persistence acceptance steps were still running when this checkpoint was recorded. Do not call the full exact-head .NET/browser workflow passed until its final conclusion is successful.

The latest development change scopes Campaign Room browser diagnostics correctly after the immediately preceding exact-head browser-test build failed. Keep the new Campaign Room persistence scenario as a required acceptance gate.

No merge, release, package publication, Pages deployment, force-push, `master` update, or branch deletion was performed.

---

# Branch Reconciliation

## Policy

Permanent branches are exactly `master` and `development`.

- `development` is the active source and integration branch. Continue implementation and validation there; Sith branch policy is a **publication gate**, not a development/execution block.
- `master` is the stable/release-aligned branch. Do not update it as part of ordinary development.
- No automation or assistant action deletes branches. The repository owner authorizes any retirement batch.
- Never reconcile divergent histories by blindly merging, resetting, or force-pushing either canonical branch.


## Current branch inventory — 14 December 2026

The live GitHub branch listing now contains exactly the two canonical branches:

| Branch | Head | Disposition |
|---|---|---|
| `development` | `1bb703df89c37960d6eb2c6c0a5fec14382fd239` | Active implementation and integration source |
| `master` | `8d92b72d41080f81d5c1d4c375b3ae3b49e5f0c1` | Stable/default publication branch; unchanged by this audit |

The former `feature/surps-storybuilder-pages` branch is no longer present in the live listing. This inventory records the observed state; it does not authorize or perform branch mutations.

The current live comparison `master...development` reports **2778 commits ahead** on development and **61 commits behind**, with status `diverged`. The histories remain substantially divergent. PR [#1](https://github.com/TrentBest/StoryBuilder/pull/1) is open from `development` to `master`; this graph is not a safe basis for a wholesale merge. Continue selective reconciliation and require current-head CI evidence plus owner review before any merge decision.

At this audit, the current-head .NET workflow and Pages artifact-build workflow passed. Pages deployment remained skipped because publication requires an explicit manual dispatch with `deploy: true`; no deployment was performed. The latest Sith policy run was still queued when this snapshot was captured, so this section records the branch inventory rather than claiming a completed gate run.

---
## Reviewed branch snapshot — 8 December 2026 (live inventory and graph rechecked after commit `da39dfda0f7da602d9428f0e7f1ee0544c72e8fe`)

The live branch listing contains three branches:

| Branch | Head | Disposition |
|---|---|---|
| `development` | `cf86fc0d6a0fc75971d8e0393d1166229590750d` | Active source and integration branch |
| `master` | `972a9f17b12080ca80f24c7062d86af41a8f0495` | Stable/default branch; unchanged by this development work |
| `feature/surps-storybuilder-pages` | `39aab9ec86a0ae86f134f61d0384005397093abe` | Divergent content donor; not a canonical branch and not safe for wholesale merge |

The exact-head Sith Policy workflow [#48005751178](https://github.com/TrentBest/StoryBuilder/actions/runs/48005751178) failed closed because the feature branch remains. The policy requires exactly `master` and `development`. Branch retirement is owner-controlled; no branch was deleted or rewritten.

## Live graph comparison

GitHub compare `master...development`, measured immediately before this documentation refresh commit, reports:

- **2,196 commits ahead** on `development` (live GitHub compare at this audit).
- **52 commits behind** on `development` (52 master-only commits).
- Status: `diverged`.
- Shared merge base: `3eef29a7b6c8b016db02c6d1acd44170585211c5`.

The master-only comparison still identifies the earlier AnyApp desktop-first product decision, the host-neutral `StoryProject` / local JSON store, dedicated Core tests/CI, integration-gap documentation, and Sith policy evidence. These changes are not safely reconciled by copying files over the richer development workspace model.

The two sides express different generations of the product:

- `master` records the AnyApp desktop-first product decision and an earlier `StoryProject` persistence model.
- `development` contains the richer canonical StoryWorkspace domain, binary `FSM_Serialization` persistence, FSM_API/FSM_COS adapters, MicroBundle composition, Story Forge temporal package, and Blazor workbench used as a development/demo surface.

These can coexist without making the WebDemo the required first product host. Preserve AnyApp desktop as the intended first host unless the owner explicitly changes that decision. The WebDemo remains useful for authoring and domain proof.

Do not create two competing editable project/workspace stores. Before adopting the master-side model, map its stable project/event/passage IDs, timestamps, observer IDs, chronology semantics, and JSON schema behavior into the canonical development workspace. If legacy JSON import is warranted, make it explicit and versioned, preserve identities/timestamps, and fail closed on malformed or unsupported input.

AnyApp's real host integration remains a separate requirement: verify the registered Experience/semantic GUI extension point against the current AnyApp contracts. Do not fake host registration inside StoryBuilder or add presentation dependencies to the domain core.

## Feature-branch comparison and selective reconciliation

The live comparison `development...feature/surps-storybuilder-pages`, measured immediately before this documentation refresh commit, reports:

- **16 commits ahead** on the feature branch.
- **576 commits behind** the current `development` head.
- Status: `diverged`.
- Shared merge base: `f5d2aa856af9f94c82e8d3e016ce38b7f96347bc`.
- Eight changed paths: `DOCUMENTATION_INDEX.md`, `README.md`, `assets/sith-policy.json`, `assets/sith-policy.svg`, `docs/ECOSYSTEM_NARRATIVE_CHARTER.md`, `docs/PAGES_EXPERIENCE.md`, `docs/SURPS_INTEGRATION.md`, and `site/index.html`.

The remaining deltas have been reviewed individually:

- The feature README contains an obsolete workspace-format-2 statement and older integration/documentation links. Current development documents the actual SBW1 writer format 9 and reader formats 4–9; do not port the stale persistence claim.
- The feature documentation index has an older SURPS link, while current development already has the richer index and the current cinematic, navigation, roster, brief-template, and Story Forge references.
- The feature Sith JSON is an old evidence snapshot. Its policy SVG and JSON are not a source of current branch-policy truth; current workflow output and the live branch inventory are authoritative.
- The feature narrative charter, Pages contract, and SURPS integration document are older copies. Current development retains the more complete repository ownership, navigation, accessibility, deployment, and SURPS boundaries.
- The feature `site/index.html` is an earlier eight-scene authoring journey. Current development has the expanded ten-scene journey, including Campaign Room and Visual Studio, plus Replay and Skip/Explore controls. The shared Jazz Hands requirement is now implemented as a build-time stamp across every HTML page and enforced by the Pages validator. The preceding exact Pages build stamped and validated four pages; the old feature-branch inline badge is not needed. ProtocolAi is registered in site/destinations.json and visible in the Archive atlas and Project Record, with source-only links and no public route claim.

No remaining feature-branch content has been identified as requiring migration. The feature branch is therefore a retirement candidate after owner review, not a merge candidate. The owner should delete it manually only when satisfied that the comparison and current development state are complete.

## Reconciliation plan

1. Keep development work moving on `development`; the branch-count policy must not block implementation or CI.
2. Preserve the AnyApp-first deployment decision while treating Blazor as a development/demo authoring surface.
3. Map the master-side `StoryProject` identity, chronology, observer, and JSON schema semantics to the canonical `StoryWorkspace`; decide whether a one-way legacy importer is needed.
4. Reconcile host-local persistence guarantees without introducing competing editable stores or silently replacing unreadable data.
5. Verify the StoryBuilder Experience through the actual AnyApp host and current FSM_COS composition contracts.
6. Retain one authoritative Core CI workflow and one Sith policy workflow, with immutable action revisions.
7. Run fresh build/test and Pages artifact validation on the exact proposed development head. Historical green runs validate only the commits they tested.
8. Review the exact resolved diff and obtain explicit owner authorization before updating `master`.
9. After any authorized reconciliation, verify the intended combined implementation and checks on `master`.
10. Keep exactly `master` and `development`; the owner performs any manual branch cleanup in one authorized batch.

## Current PR disposition

PR [#1](https://github.com/TrentBest/StoryBuilder/pull/1) remains open and unmerged. It proposes updating `master` from `development`; the current 2,184/51 divergent graph means it is not a routine fast-forward and still requires explicit owner review and authorization.

At development commit `da39dfda0f7da602d9428f0e7f1ee0544c72e8fe`, .NET workflow [#48005751696](https://github.com/TrentBest/StoryBuilder/actions/runs/48005751696) completed successfully. All six domain/adapter projects, Quickstart, WebDemo, both .NET test suites, browser-test build, and browser reload/host-restart verification passed. Both CiAi repository-manifest and progress-contract jobs also passed. Pages workflow [#48005751799](https://github.com/TrentBest/StoryBuilder/actions/runs/48005751799) completed successfully: the static site was assembled, stamped, validated, and uploaded; CiAi manifest, progress, and AgentOnboarding admission checks passed. The Sith publication gate and deployment jobs were skipped because this was an ordinary push, not an authorized manual deployment. Sith Policy [#48005751178](https://github.com/TrentBest/StoryBuilder/actions/runs/48005751178) failed closed because the feature branch remains. The exact Pages artifact is build evidence, not a live deployment. No deployment is authorized by this work.

## Safety

No merge, release, package publication, deployment, force-push, `master` update, or branch deletion was performed by this audit.


## Latest exact-head validation — 8 December 2026

- Development commit `da39dfda0f7da602d9428f0e7f1ee0544c72e8fe` passed .NET build/test and both CiAi contract jobs in [run #48005751696](https://github.com/TrentBest/StoryBuilder/actions/runs/48005751696).
- The same commit passed Pages assembly, Jazz Hands stamping, destination validation, artifact upload, and CiAi contracts in [run #48005751799](https://github.com/TrentBest/StoryBuilder/actions/runs/48005751799). The branch-pair publication gate and deployment jobs were skipped; this is not a live deployment.
- Sith Policy [run #48005751178](https://github.com/TrentBest/StoryBuilder/actions/runs/48005751178) failed closed because the live branch inventory still contains `feature/surps-storybuilder-pages` alongside `development` and `master`.
- Live GitHub comparisons at this audit: `master...development` = 2,196 ahead / 52 behind; `development...feature/surps-storybuilder-pages` = 16 ahead / 576 behind. These counts change with commits and must be refreshed before any future reconciliation decision.
- PR [#1](https://github.com/TrentBest/StoryBuilder/pull/1) remains open, unmerged, and currently reported as not mergeable. No merge, force-push, deployment, release, package publication, or branch deletion was performed.

## Live branch and validation checkpoint — 9 December 2026

Exact live refs at this checkpoint:

| Branch | Head | Disposition |
|---|---|---|
| `development` | `82bb90c95b87a0b4529b75fa01fd576cc7da2ea0` | Active implementation; Story Forge aggregate and WebDemo temporal workbench implemented. The latest code/test source is `ac02c83186e6e02c8e700bcfb6f489096e38d876`; subsequent commits in this checkpoint are documentation and destination-evidence updates. |
| `master` | `3d312991e0b121869a404b4ce447f93177477323` | Stable/default branch; untouched |
| `feature/surps-storybuilder-pages` | `39aab9ec86a0ae86f134f61d0384005397093abe` | Owner-review retirement candidate; not merged or deleted |

Fresh GitHub comparisons at this checkpoint report:

- `master...development`: **2,360 commits ahead** and **54 behind**; status `diverged`. The two histories remain unsafe for an automatic merge.
- `development...feature/surps-storybuilder-pages`: **16 commits ahead** on the feature branch and **740 behind**; status `diverged`. Its eight changed paths remain the previously reviewed stale README, narrative charter, Pages/SURPS docs, policy snapshot, and earlier site copy. No new content was identified that justifies a wholesale merge.
- PR [#1](https://github.com/TrentBest/StoryBuilder/pull/1) remains open, unmerged, and GitHub reports it as not mergeable. Its base and development histories remain divergent; it is not authorized for merge.

Exact code/test validation for `ac02c83186e6e02c8e700bcfb6f489096e38d876`:

- .NET workflow [#48255507847](https://github.com/TrentBest/StoryBuilder/actions/runs/48255507847) completed successfully. Domain/adapter builds, all 220 Core tests, all 31 Story Forge tests, WebDemo build, browser-test build, and all 3 browser acceptance tests passed. The new Story Forge browser test authors a timeline, event, and state fact, then verifies query results after browser reload and a separate host-process restart. CiAi repository-manifest and progress-contract jobs passed.
- Pages workflow [#48255507910](https://github.com/TrentBest/StoryBuilder/actions/runs/48255507910) completed successfully. Static artifact assembly, Jazz Hands stamping, destination validation, upload, and CiAi contracts passed. The branch-pair gate and deployment jobs were skipped because this was an ordinary push, not an authorized manual deployment. This is artifact evidence, not a live Pages deployment.
- The site destination register was subsequently advanced to reference the exact StoryBuilder code/test revision and the native-host handoff [AnyApp #69](https://github.com/TrentBest/AnyApp/issues/69). The rebuild for the latest docs/site metadata is pending as Pages workflow [#48257865155](https://github.com/TrentBest/StoryBuilder/actions/runs/48257865155); it has not yet completed.
- Sith Policy [#48255507548](https://github.com/TrentBest/StoryBuilder/actions/runs/48255507548) failed closed because the extra feature branch remains. The latest policy rerun [#48257864710](https://github.com/TrentBest/StoryBuilder/actions/runs/48257864710) is queued. The live branch inventory remains exactly `development`, `feature/surps-storybuilder-pages`, and `master`.

No branch deletion, merge, force-push, master update, package publication, release, or Pages deployment was performed.

## Live branch recheck — 13 December 2026

A fresh GitHub branch inventory reports exactly three branches: `development`, `master`, and `feature/surps-storybuilder-pages`. The live `master...development` comparison reports `diverged`, with `development` 2,526 commits ahead and 58 commits behind at the time of the check. The shared merge base remains `3eef29a7b6c8b016db02c6d1acd44170585211c5`. The development-side source is actively receiving domain, documentation, and Pages work; master-only changes still require deliberate semantic reconciliation.

PR [#1](https://github.com/TrentBest/StoryBuilder/pull/1) remains an open development-to-master promotion request. It is not authorized for merge by the current Workshop coordination directive. Keep it open and unmerged while implementation continues on `development`. Sith Policy remains a publication barrier because the third branch exists. No branch deletion, reset, force-push, merge, master update, package publication, or deployment is authorized by this audit.


## Live branch and graph recheck — 13 December 2026 (latest)

The latest GitHub inventory still contains exactly three refs: `development`, `master`, and `feature/surps-storybuilder-pages`. Current heads are:

| Branch | Head | Disposition |
|---|---|---|
| `development` | `55457e76b63090521a6145e83ae5ddb9927d576d` | Active implementation branch; latest change clarifies Archive evidence claims and pending shared Field Guide publication status. |
| `master` | `89e79324a06aa917e4121f103280089072eb9b92` | Stable/default branch; unchanged. |
| `feature/surps-storybuilder-pages` | `39aab9ec86a0ae86f134f61d0384005397093abe` | Divergent owner-review retirement candidate; no wholesale merge. |

Fresh GitHub comparisons at this checkpoint:

- `master...development`: **2,624 commits ahead** on development and **59 behind**; status `diverged`; shared merge base `3eef29a7b6c8b016db02c6d1acd44170585211c5`.
- `development...feature/surps-storybuilder-pages`: **16 commits ahead** on the feature branch and **1,004 behind** development; status `diverged`; shared merge base `f5d2aa856af9f94c82e8d3e016ce38b7f96347bc`. The compare still identifies only the previously reviewed eight paths; the branch is not a safe merge source.

These live values supersede older numerical snapshots above. Sith publication eligibility remains blocked by the extra feature branch. The owner retains responsibility for manually deleting it after review. No branch was deleted, merged, reset, or force-pushed; `master` remains untouched.

## Exact-head implementation and Pages evidence — 13 December 2026 (latest)

The live canonical development head was advanced with a test-only correction:

- `development`: `f352dc0f627c2becefd8f3aef2a9d176dfa0e21b` — adds the explicit xUnit import to `VocabularyIndexTests.cs`. The preceding exact-head .NET workflow failed because this test file used `[Fact]` and `Assert` without importing xUnit; all production projects and the WebDemo had already built successfully.
- Exact-head .NET workflow [#49223213341](https://github.com/TrentBest/StoryBuilder/actions/runs/49223213341) passed after the correction. Domain/adapter builds, Quickstart, WebDemo, Core tests, Story Forge tests, browser-test build, and browser reload/host-restart persistence verification all completed successfully. The CiAi repository manifest, weighted progress, and AgentOnboarding contract checks also passed.
- Exact-head Pages workflow [#49223213323](https://github.com/TrentBest/StoryBuilder/actions/runs/49223213323) passed static artifact assembly, Jazz Hands stamping, destination validation, and CiAi contract checks. Artifact `github-pages`, ID `16722146325`, is 76,378 bytes with SHA-256 `2dc21d46ce15f3166c102acf22b2a49b97d6d032171cb3e175b68fa45e39d233`; it expires at `2026-12-15T05:56:53Z`. This is a validated artifact, not a public deployment. The deployment gate was skipped because this was an ordinary push.
- Sith Policy [#49223213019](https://github.com/TrentBest/StoryBuilder/actions/runs/49223213019) failed closed because the live branch inventory still contains `development`, `master`, and `feature/surps-storybuilder-pages`. The feature branch remains an owner-review retirement candidate; no branch was deleted or rewritten.
- Live graph comparison after the correction: `master...development` remains `diverged`, with development 2,719 commits ahead and 59 behind; shared merge base remains `3eef29a7b6c8b016db02c6d1acd44170585211c5`. `development...feature/surps-storybuilder-pages` remains `diverged`, with the feature branch 16 commits ahead and 1,099 behind; the same eight previously reviewed paths remain the only feature-branch deltas.
- PR [#1](https://github.com/TrentBest/StoryBuilder/pull/1) remains open and unmerged. It is not authorized for merge; keep implementation on `development` and preserve `master`.

The 3D Archive replacement remains tracked separately in [issue #49](https://github.com/TrentBest/StoryBuilder/issues/49). The current Pages front door remains the CSS-led 2D Archive with the ten-scene journey as a separate route; the 3D vertical slice is not yet implemented. Keep the existing route as the accessible fallback until the domain-backed browser scene, chronology mutation, SBA1 persistence proof, and accessibility acceptance pass.

No merge, release, package publication, Pages deployment, force-push, `master` update, or branch deletion was performed.
