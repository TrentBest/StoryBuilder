# StoryBuilder Pages experience

## Purpose

The StoryBuilder Pages site is the public front door for understanding the repository. It is an evidence index and guided product narrative, not a hosted StoryBuilder server and not a replacement for the source README, technical documentation, tests, or interactive WebDemo.

The site is built from `site/` and published as one Pages artifact. The repository owns the content and artifact assembly. CiAi's reusable workflow owns only the final artifact deployment step. The published root route is the immersive **Archive of Becoming** (`site/archive-experience.html`), with archive, campaign, and evidence chapters. The ten-scene guided authoring journey is preserved at `/journey.html`, assembled from `site/index.html`. The legacy `/experience.html` route forwards to `/journey.html`; `/archive.html` remains the Workshop atlas. The Pages build checks both experiences so the journey cannot silently disappear behind the root-page copy step.

## Publication path

1. A push to `development` or a pull request targeting `development` runs the Pages build.
2. The build copies `site/` into the output directory, publishes the Archive of Becoming as `index.html`, preserves the ten-scene authoring journey as `journey.html`, writes `build.json` with repository/ref/full SHA/workflow/run/attempt identity, and validates the entry point and provenance record.
3. The build uploads the complete artifact using a pinned GitHub Action.
4. Only a manual dispatch on `development` with the explicit boolean input `deploy=true` is eligible to call CiAi's reusable `deploy-pages.yml` workflow.
5. Before deployment, a separate publication gate queries GitHub Actions for a completed, successful `dotnet` push run whose `head_sha` exactly matches the Pages candidate SHA. That workflow builds the Core, adapters, Quickstart, WebDemo, Story Forge, and browser-test projects, then runs Core, Story Forge, and browser acceptance tests. A green Pages artifact alone is not sufficient publication evidence.
6. The existing Sith gate independently requires exactly the canonical `development` and `master` branches. The deployment job requires the artifact build, CiAi repository/progress contract, exact-source .NET/browser gate, and Sith gate all to succeed.
7. Pull requests and ordinary pushes build and validate but do not deploy. A manual dispatch with `deploy=false` also builds and validates without deploying.

The final artifact deployer remains pinned to CiAi commit `1f47f5b2a3e806ba0ab70fcc2d5ca53e48bdabdf`; this is a separate contract from repository-manifest validation. The deployment workflow is pinned immutably and must be deliberately reviewed before any future change.

StoryBuilder declares `.ciai/repository.json` with the single pre-release `ciai.repository.v1` identity. It preserves six directed relationships with explicit source, target, artifact kind, and authority, and keeps `adp: null` (no ADP enrollment). The .NET and Pages workflows both call CiAi's reusable `ciai-contracts.yml` at reviewed immutable commit `99a28915ce1c9c959f4477e25d0fee9c442bbee7`, passing that same SHA as `ciai-ref`. That validator checks the exact candidate commit's manifest, weighted progress declaration, and `AgentOnboarding.md` admission contract. The seven weighted workstreams remain `not-assessed`, so weighted readiness is intentionally unavailable rather than guessed. Both manifest and progress declarations are copied into the published Pages artifact for inspection.

This is a consumer of CiAi's existing reusable artifact deployer. It is not evidence that the broader CiAi `WithPages` composition API, host adapter, exact deployment evidence, or durable last-known-good retention is complete. Those capabilities are tracked in [CiAi issue #91](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/91).

## Shared cinematic and navigation expectations

Repository-specific opening cinematics and FPS/RPG interaction conventions are coordinated through the [Repository Cinematic and Navigation Contract](REPOSITORY_CINEMATIC_AND_NAVIGATION_CONTRACT.md). This static Pages artifact is not itself proof of a live 3D runtime, pathfinding, pointer capture, CreatorNetwork media playback, or Visualize/Renderer integration. Any such capability must be demonstrated and verified by its owning implementation.

## Campaign decision exhibit

The Archive's Campaign Room chapter includes **The GM's Docket**, a small interactive teaching instrument for the proposal → adjudication → canonical-event distinction. It demonstrates deferred, returned-for-revision, rejected, and accepted-into-canon outcomes, and lets the visitor inspect the explicit participant-summary visibility boundary. It is intentionally static explanatory content: it is not connected to a persisted workspace, does not create a StoryEvent, and does not evaluate SURPS rules. The source-backed implementation lives in the Core workspace/session APIs and the local WebDemo Campaign Room. See the [adjudication contract](CAMPAIGN_ADJUDICATION_AND_GM_INTERVENTION_CONTRACT.md) and [Campaign Room source companion](../samples/StoryBuilder.WebDemo/Components/Pages/Campaigns.razor.md).

## Evidence semantics

The generated `build.json` identifies the exact source commit and Actions run that assembled the Pages artifact. It proves the provenance of this static site build. It does not prove:
- that StoryBuilder's full .NET build or tests passed;
- that every feature described on the site has been independently verified on this exact commit;
- that the interactive WebDemo is hosted by GitHub Pages;
- that a neighboring repository integration is complete;
- that a Pages deployment is authorization for a package release or any other privileged operation.

The repository's .NET workflow remains the source of build/test evidence. Pages build and deployment outcomes are separate provider facts.

## Content rules

- Describe implemented behavior separately from partial, advisory, planned, and unintegrated work.
- Link capability claims to their owning docs, source directories, tests, and Actions workflows.
- Do not present illustrative data as live StoryBuilder state.
- Do not describe the local host-filesystem workspace as cloud storage, account isolation, or collaboration.
- Keep domain authority in StoryBuilder. GUI is a presentation layer; it does not own story mutations or provenance.
- Explain ecosystem dependencies by actual source/project/test evidence, not visual proximity or aspirational architecture.

## Local preview

The site is static HTML and CSS. Open `site/archive-experience.html` for the immersive Archive or `site/index.html` for the ten-scene authoring journey; either can be served from the `site/` directory with any static file server. The interactive authoring workbench remains the .NET WebDemo documented in the [README](../README.md).

## Previous exact-source artifact evidence — 13 December 2026 (before CiAi v1 consumer alignment)

The prior StoryBuilder Pages source [`0ec63b1246cd53f992816821448af6113aa8db48`](https://github.com/TrentBest/StoryBuilder/commit/0ec63b1246cd53f992816821448af6113aa8db48) passed exact-head Pages workflow [#982](https://github.com/TrentBest/StoryBuilder/actions/runs/49180427179). That run remains evidence for static site assembly and artifact validation only. It used the historical CiAi v2 validator pin and does not prove compatibility with the current v1 manifest contract. Site assembly, destination validation, Jazz Hands stamping, HTML validation, and CiAi repository/progress contract validation passed. The workflow uploaded [`github-pages` artifact 16703971315](https://github.com/TrentBest/StoryBuilder/actions/runs/49180427179/artifacts/16703971315). The branch-pair gate and deployment jobs were skipped on the ordinary push; this is artifact validation, not a live Pages deployment.

The ten-scene authoring journey at `/journey.html` is now checked for internal progress consistency: one navigation dot per authored scene, an initial progress denominator matching the scene count, and an initial fill representing exactly the first scene. The current journey is ten scenes, ten controls, `01 / 10`, and a 10% initial fill. The validator caught and now prevents the prior stale `01 / 08` label and mismatched initial fill from returning.

The proposed Laboratories opening manifest and proposal note were included in the same development source line. The proposal is a seven-beat, 65-second authored snapshot with scene status `readyForReview` and beat status `proposed`; it is not accepted canon, a persisted workspace record, a rendered cinematic, or scientific evidence. See [the proposal note](LABORATORIES_OPENING_AUTHORING_PROPOSAL.md) and [manifest](examples/laboratories-from-unknown-to-evidence.v1.json).

StoryBuilder .NET workflow [#2243](https://github.com/TrentBest/StoryBuilder/actions/runs/49180372967) passed on proposal source [`63af1ddc5d5b5705a9f088157c650eb0993721fc`](https://github.com/TrentBest/StoryBuilder/commit/63af1ddc5d5b5705a9f088157c650eb0993721fc). The later exact-head .NET run [#2247](https://github.com/TrentBest/StoryBuilder/actions/runs/49180427185) is queued at `0ec63b1` and is not claimed as passed in this checkpoint.

Sith Policy [#1502](https://github.com/TrentBest/StoryBuilder/actions/runs/49180426942) still fails closed because `feature/surps-storybuilder-pages` remains alongside `development` and `master`. This is an owner-controlled branch-hygiene/publication gate, not a Pages artifact build failure. No branch was deleted, no merge or release occurred, and no Pages deployment was initiated.


## CiAi v1 consumer alignment — 13 December 2026

StoryBuilder's previous manifest declaration and validator pin had drifted from CiAi's single pre-release manifest contract. The development branch now carries the coordinated source migration:

- [Manifest commit a81f4b1](https://github.com/TrentBest/StoryBuilder/commit/a81f4b14ecde61b764f50f5d67ca7a5255c80739) changes the schema identity to `ciai.repository.v1` while preserving all six directed relationships, dependency/badge meaning, and `adp: null`.
- [ .NET workflow commit ce12361](https://github.com/TrentBest/StoryBuilder/commit/ce123615975220c262274afa16331ef5e8d8428d) replaces the older `ciai-repository.yml` call plus separate progress job with the canonical `ciai-contracts.yml` reusable contract.
- [Pages workflow commit 1f95693](https://github.com/TrentBest/StoryBuilder/commit/1f95693bbaa1e65413c8d116d83dc6c613a74e88) uses the same immutable CiAi validator pin and asserts the v1 schema in the packaged artifact.
- Both consumer workflows pin the validator workflow and `ciai-ref` to `99a28915ce1c9c959f4477e25d0fee9c442bbee7`. The separate Pages deployer remains pinned to `1f47f5b2a3e806ba0ab70fcc2d5ca53e48bdabdf`.

The final exact-head .NET and Pages runs triggered by the migration are the required proof. Until those runs complete successfully, this is an implemented source migration, not a verified current-CiAi consumer integration. The earlier #982 artifact remains valid historical site-build evidence but is superseded for manifest-contract compatibility.


## Current Archive and destination-register verification — 14 December 2026 UTC

The current StoryBuilder source snapshot [`9b89e78f0d0fcc50db0a7769aa02221af50e6b09`](https://github.com/TrentBest/StoryBuilder/commit/9b89e78f0d0fcc50db0a7769aa02221af50e6b09) passed Pages artifact assembly and validation in [run #49182668452](https://github.com/TrentBest/StoryBuilder/actions/runs/49182668452). Artifact [16704876976](https://github.com/TrentBest/StoryBuilder/actions/runs/49182668452/artifacts/16704876976) is 74,712 bytes with SHA-256 `cf0b0f5d0e2defb5522b80bfc7277ae9314385a90dd5272eaae14f220541e9ae`. The build validates the static experience, destination register, HTML/assets, and the pinned CiAi v1 manifest/progress/AgentOnboarding contracts. The deployment gate and deploy job were skipped.

The .NET workflow [#49182668544](https://github.com/TrentBest/StoryBuilder/actions/runs/49182668544) is still in progress at the time of this note; its separate CiAi manifest/progress/onboarding validation job has passed, while the Core/WebDemo/browser job has not yet completed. Sith Policy [#49182668303](https://github.com/TrentBest/StoryBuilder/actions/runs/49182668303) fails because `feature/surps-storybuilder-pages` remains alongside `development` and `master`. No branch was deleted. No deployment, public-route observation, merge, release, or package publication is claimed.

The Archive gallery now labels the temporal and evidence-wall SVGs as authored conceptual diagrams. The temporal image is a three-row overview, while the full StoryBuilder temporal contract distinguishes world chronology, causality, manuscript order, and knowledge/disclosure. The evidence-wall image is conceptual: current Core supports provenance-backed `HistoricalClaim` records, distinct StoryEvent participant/causality/source references, and a typed organization-to-organization relationship graph; it does not yet persist generic typed edges across arbitrary record types.

The shared GUI Field Guide has a deployed 35-lesson version from exact source [`6cc61695e51743535861fadbe3d12751d5c59c93`](https://github.com/TrentBest/TheSingularityWorkshop.GUI/commit/6cc61695e51743535861fadbe3d12751d5c59c93); its Pages build and deploy both passed in [run #48904241387](https://github.com/TrentBest/TheSingularityWorkshop.GUI/actions/runs/48904241387). StoryBuilder's source-owner review requested corrections to the temporal-model and evidence-wall chapters; the publication-lineage chapter remains not yet reviewed. See [StoryBuilder issue #46](https://github.com/TrentBest/StoryBuilder/issues/46) for the review and per-SVG matrix. GUI retains tutorial implementation/publication ownership; StoryBuilder retains technical authority over its own domain claims.


## Latest exact-source verification — 13 December 2026 local / 14 December UTC

Development source [`addcf244c74141f408a5c2d467a9f27a4ea225b4`](https://github.com/TrentBest/StoryBuilder/commit/addcf244c74141f408a5c2d467a9f27a4ea225b4) passed the current Pages artifact workflow [#49183300182](https://github.com/TrentBest/StoryBuilder/actions/runs/49183300182). Static assembly, destination validation, Jazz Hands stamping, HTML/assets validation, upload, and CiAi v1 repository/progress/AgentOnboarding contract validation all passed. Artifact [`16705171289`](https://github.com/TrentBest/StoryBuilder/actions/runs/49183300182/artifacts/16705171289) is 74,712 bytes with SHA-256 `d9808b1225dcde83eb693d77a27ded2b3093dd23e9b2a0ae890b8d3a2ac5c627`.

The corresponding .NET workflow [#49183300208](https://github.com/TrentBest/StoryBuilder/actions/runs/49183300208) passed all domain/adapter builds, Core and Story Forge test suites, WebDemo and browser-test builds, and browser reload/host-restart persistence acceptance. Both CiAi contract jobs passed. This is exact-source implementation and artifact evidence.

Sith Policy [#49183299918](https://github.com/TrentBest/StoryBuilder/actions/runs/49183299918) failed closed because the live branch inventory still includes `feature/surps-storybuilder-pages` beside `development` and `master`. The Pages branch-pair gate and deploy job were skipped. The artifact is not a live deployment; the public route has not been updated or independently observed. No branch deletion, merge, release, package publication, or deployment occurred.

The public Archive remains a static 2D narrative/evidence experience. The interactive authoring workbench remains the local .NET WebDemo; spatial 3D presentation and Renderer/Visualize integration are not claimed by this artifact.

## Shared SVG visitor journey

The narrative sequence connecting StoryBuilder's three chapters in the GUI-owned Field Guide is documented in [Shared SVG Visitor Journey](SHARED_SVG_VISITOR_JOURNEY.md). The visitor progression is publication lineage (preserve the edition) → temporal model (separate world chronology, causality, manuscript order, and knowledge/disclosure) → evidence wall (inspect the actual claim, event, and organization-relationship contracts). It also defines a mobile-first discovery priority and return path without prescribing GUI's responsive layout implementation.

StoryBuilder has accepted all three chapters for domain accuracy. GUI retains ownership of the Field Guide, its tutorial implementation, adaptive layout, validation, and Pages publication. The revised chapters are not called publicly updated until GUI verifies the exact deployment.