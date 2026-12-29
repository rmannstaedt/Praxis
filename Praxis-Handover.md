# Praxis handover

**Development branch · Praxis by Mannstaedt 1.9.9 with framework 1.7.6**

Open [Praxis.slnx](Praxis.slnx). The application is **Praxis by Mannstaedt** in [Praxis.Manager](src/Praxis.Manager/). The file management engine is [Praxis.Engine](src/Praxis.Engine/). Start with [the application guide](docs/Manager.md), [verification commands](docs/Verification.md) and the [project profile](.agents/project-profile.md). The 1.9.9 candidate includes the illustrated user and administrator guides. Read [Guiding AI coding agents with Praxis](<docs/marketing/Guiding AI Coding Agents with Praxis.md>) or [download the PDF](<docs/marketing/Guiding AI Coding Agents with Praxis.pdf>). Plan 004 records the installer checks. Plan 007 records the workflow acceptance.

The [source guides](docs/manuals/) show the new header and describe per-user rollback storage. Manager keeps private history under `%LOCALAPPDATA%\Praxis\Manager\History\v3`. The verified 1.9.8 installation set retains the earlier illustrations. Keep that set together until the next authorised packaging run.

The application installs individually selected skills and all standards supplied by the selected release. The approved development declaration calls for all nine skills. Compiler inputs and the verified release are independent of any previous pilot, lab, external skills pack or historical artifact directory.

Praxis by Mannstaedt 1.9.9 includes the [framework 1.7.6 kit](kits/1.7.6/manifest.json). The development checkout uses the same release with all nine skills and standards.

## Current decisions

- [Plan 007](.agents/implementation-plans/active/007-framework-adoption.md) covers workflow assessment, batch approval and optional first-install replacement of AGENTS.md. The View AGENTS.md action shows the full file in the update preview. Project details provide a comparison and a Framework Adoption merge prompt. Verify preservation, numbered backups, later edits and rollback on a disposable checkout before a live rollout.
- [Plan 008](.agents/implementation-plans/completed/008-praxis-architecture-follow-up.md) records the shared kit authoring checks, checkout-wide assessment hold, framework selection workflow and offscreen desktop cases. Engine separates [frameworks](src/Praxis.Engine/Frameworks/), [installation and recovery](src/Praxis.Engine/Installation/), [client integration](src/Praxis.Engine/Integration/) and [checkout discovery](src/Praxis.Engine/Projects/). Manager keeps its shell at the project root and groups [frameworks](src/Praxis.Manager/Frameworks/), [adoption](src/Praxis.Manager/Adoption/) and [project review](src/Praxis.Manager/Projects/). [Desktop tests](tests/Praxis.Tests/Desktop/) run by scenario.
- [Plan 009](.agents/implementation-plans/completed/009-code-review-corrections.md) records the verified fixes for assessment resumption, held choices and authoring checks. Use 1.9.8 for the pending installed-app assessment trial.
- The repository reorganisation and script retirement are recorded in [the 1.6.2 record](docs/Verification-1.6.2.md). The previous Windows setup and release are archived, with no migration or downgrade path from a prior installation.
- [Plan 004](.agents/implementation-plans/active/004-praxis-manager.md) retains the outstanding Windows registration, final user trial and publication work. Ruben tests the installation before a merge to master. The isolated package trial disables registration.
- [Plan 006](.agents/implementation-plans/active/006-praxis-v1.6.0.md#execution-record-and-resume-point) is the original design for reusable profiles, framework library management and project-owned local providers. The design predates 1.6.2. Reconcile remaining stages against the current source before starting feature work. Agent Teams belongs to version 2.
- Manager can create and resume framework drafts, add or retire skills, and save a new selectable release. See the [Manager workflow](docs/Manager.md#edit-a-framework-in-manager) and [Plan 006 execution record](.agents/implementation-plans/active/006-praxis-v1.6.0.md#framework-drafts-and-versioned-skill-inventories).
- Preserve managed path ownership, review independence and recovery controls. Installation, scan and release decisions are separate. See [the installation contract](docs/contracts/Installation.md).
- Manager can list and manage the Praxis development checkout. The development check uses the project's verified receipt and declared profile. Archived kits, framework authoring and installer releases are protected from project installation.

## Recovery

Git revision `ee3dc51` is the historical layout. The workstation recovery folder is `D:\Visual Studio\.Praxis-Archive\ee3dc51`. It holds the source snapshot, complete original development set, earlier generated evidence including the Plan 005 rehearsal, and the isolated lab with the uncommitted Ledger experiment. Check SHA256SUMS.txt before restoring. Extract to a separate disposable directory for reference. Keep original history and authorisation boundaries intact. [Historical manuals and reviews](docs/history/README.md) refer to their original versions.
