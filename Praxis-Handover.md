# Praxis handover

**Development branch · Praxis by Mannstaedt 1.9.9 with framework 1.7.6**

## Resume Praxis v2

**31 December 2026 · `dev` at `15697e7` · Design review pending.** Ruben settled the guiding principle, the scope of P00 and the deferral of evals. The behaviour specification and matching plan still await agreement. P00 has 56 open coverage gaps. The v2 documents and audit are in the working tree, outside the current commit. Resume in this checkout and preserve the other pending edits.

Read these in order after the [repository instructions](AGENTS.md) and [project profile](.agents/project-profile.md).

1. The requirements put improving engineering quality and reducing human effort first. People provide domain knowledge and settle consequential decisions. Praxis carries out and checks authorised work. [Praxis v2 requirements](docs/Praxis-v2-Requirements.md)
2. Draft 4 lists 133 current and 151 proposed behaviours as observable results on screen or in data. The 87 acceptance scenarios follow the behaviour lists and expand to 96 cases. New or materially revised designs use two independent accounts and reconciliation. The owner reviews the resulting specification and implementation plan together. [Behaviour specification](docs/Praxis-v2-Behaviour.feature.md)
3. P00 adds regression coverage for 56 current Manager, engine and setup behaviours. Extend the checks for 46 partial outcomes and cover the 10 missing ones. S00 uses the resulting baseline and S10 repeats the checks on the upgrade candidate. [P00 in Plan 010](.agents/implementation-plans/active/010-praxis-v2.md#p00--close-the-56-gaps-in-existing-behaviour-tests) · [Coverage audit](docs/reviews/praxis-v2/Existing-Behaviour-Coverage.md)

**First work after agreement and authorisation.** Give an independent test author the project selection behaviours in M02 and their public constraints. Capture the proposed cases before sharing implementation or suggested checks. Use disposable projects A, B and C. Check A and B, hide A with a filter and highlight C. Apply must list A and B, and Remove must list B. After clearing the checks, Roll back must become unavailable. Verify that the tests expose the intended error on a disposable control and pass against the current baseline. Record the results by behaviour ID. [Independent test authorship](.agents/implementation-plans/active/010-praxis-v2.md#independent-test-authorship) · [M02 coverage](docs/reviews/praxis-v2/Existing-Behaviour-Coverage.md#m02--select-projects-and-choose-an-operation)

**Scope.** Skill discovery (B123) and independent software tests remain in scope. Evals for B124–B133 are deferred without a target release. Agent Teams is deferred to v3 for reconsideration. Live desktop work, real client sessions and release activity retain their separate authorisation boundaries. [Scope and open choices](docs/Praxis-v2-Requirements.md#scope-and-open-choices)

**Verification.** On resumption, use only the [routine receipt integrity check](docs/Verification.md#routine-receipt-integrity-check): compare managed-file hashes with the approved receipt. Warn the user about discrepancies or unavailable checks and continue authorised work; a hash difference does not establish a defect. Do not restore packages, build or run tests merely to resume or prepare a handover. The direct check matched all 24 managed files to the approved 1.7.6 receipt. The earlier full receipt test passed when the preceding handover was prepared, with the existing CA1502 advisory in `ReconcileMissing`. The 38 earlier passing cases and 49 additional audit cases are evidence for the current application. They leave the P00 gaps open. [Verification guide](docs/Verification.md) · [Plan 010 execution record](.agents/implementation-plans/active/010-praxis-v2.md#execution-record)

### Prompt for the next thread

> Continue Praxis v2 from `Praxis-Handover.md` in the Praxis checkout. Read the requirements, Draft 4 of the behaviour specification, Plan 010 and the coverage audit. Review the specification and plan with me. Once I authorise P00, start with independent tests for project selection on disposable copies. Keep evals deferred.

## Application and release context

Open [Praxis.slnx](Praxis.slnx). The application is **Praxis by Mannstaedt** in [Praxis.Manager](src/Praxis.Manager/). The file management engine is [Praxis.Engine](src/Praxis.Engine/). The 1.9.9 release includes the illustrated user and administrator guides. See the [application guide](docs/Manager.md) and [Guiding AI coding agents with Praxis](<docs/marketing/Guiding AI Coding Agents with Praxis.md>), also available as a [PDF](<docs/marketing/Guiding AI Coding Agents with Praxis.pdf>).

The [source guides](docs/manuals/) show the new header and describe per-user rollback storage. Manager keeps private history under `%LOCALAPPDATA%\Praxis\Manager\History\v3`. The verified 1.9.8 installation set retains the earlier illustrations. Keep that set together until the next authorised packaging run.

The application installs individually selected skills and all standards supplied by the selected release. The approved development declaration calls for all nine skills. Compiler inputs and the verified release are independent of any previous pilot, lab, external skills pack or historical artifact directory.

Praxis by Mannstaedt 1.9.9 includes the [framework 1.7.6 kit](kits/1.7.6/manifest.json). The development checkout uses the same release with all nine skills and standards.

## Current decisions

- [Plan 007](.agents/implementation-plans/active/007-framework-adoption.md) covers workflow assessment, batch approval and optional first-install replacement of AGENTS.md. The View AGENTS.md action shows the full file in the update preview. Project details provide a comparison and a Framework Adoption merge prompt. Verify preservation, numbered backups, later edits and rollback on a disposable checkout before a live rollout.
- [Plan 008](.agents/implementation-plans/completed/008-praxis-architecture-follow-up.md) records the shared kit authoring checks, checkout-wide assessment hold, framework selection workflow and offscreen desktop cases. Engine separates [frameworks](src/Praxis.Engine/Frameworks/), [installation and recovery](src/Praxis.Engine/Installation/), [client integration](src/Praxis.Engine/Integration/) and [checkout discovery](src/Praxis.Engine/Projects/). Manager keeps its shell at the project root and groups [frameworks](src/Praxis.Manager/Frameworks/), [adoption](src/Praxis.Manager/Adoption/) and [project review](src/Praxis.Manager/Projects/). [Desktop tests](tests/Praxis.Tests/Desktop/) run by scenario.
- [Plan 009](.agents/implementation-plans/completed/009-code-review-corrections.md) records the verified fixes for assessment resumption, held choices and authoring checks. Use 1.9.8 for the pending installed-app assessment trial.
- The repository reorganisation and script retirement are recorded in [the 1.6.2 record](docs/Verification-1.6.2.md). The previous Windows setup and release are archived, with no migration or downgrade path from a prior installation.
- Ruben confirmed that 1.9.9 passed the workstation test. Plan 004 records publication of the installer and checksum and the completed merge to master. The isolated package trial disables registration. [Release record](.agents/implementation-plans/active/004-praxis-manager.md#manager-199--github-release) · [Merge record](.agents/implementation-plans/active/004-praxis-manager.md#manager-199--merge-into-master)
- [Plan 006](.agents/implementation-plans/active/006-praxis-v1.6.0.md#execution-record-and-resume-point) is the original design for reusable profiles, framework library management and project-owned local providers. The design predates 1.6.2. Reconcile remaining stages against the current source before resuming that separate backlog.
- Manager can create and resume framework drafts, add or retire skills, and save a new selectable release. See the [Manager workflow](docs/Manager.md#edit-a-framework-in-manager) and [Plan 006 execution record](.agents/implementation-plans/active/006-praxis-v1.6.0.md#framework-drafts-and-versioned-skill-inventories).
- Preserve managed path ownership, review independence and recovery controls. Installation, scan and release decisions are separate. See [the installation contract](docs/contracts/Installation.md).
- Manager can list and manage the Praxis development checkout. The development check uses the project's verified receipt and declared profile. Archived kits, framework authoring and installer releases are protected from project installation.

## Recovery

Git revision `ee3dc51` is the historical layout. The workstation recovery folder is `D:\Visual Studio\.Praxis-Archive\ee3dc51`. It holds the source snapshot, complete original development set, earlier generated evidence including the Plan 005 rehearsal, and the isolated lab with the uncommitted Ledger experiment. Check SHA256SUMS.txt before restoring. Extract to a separate disposable directory for reference. Keep original history and authorisation boundaries intact. [Historical manuals and reviews](docs/history/README.md) refer to their original versions.
