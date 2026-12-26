# Praxis handover

**Development branch · Manager 1.8.0 with framework 1.7.1**

Open [Praxis.slnx](Praxis.slnx). The application is [Praxis.Manager](src/Praxis.Manager/) and the file management engine is [Praxis.Engine](src/Praxis.Engine/). Start with [the Manager guide](docs/Manager.md), [verification commands](docs/Verification.md) and the [project profile](.agents/project-profile.md). The local Windows setup is `releases/1.8.0/PraxisManager-1.8.0-x64.exe`.

The application installs passive project guidance and the selected skills. UI or WPF supplies UI Review in addition to the eight core workflows. The development checkout uses all nine. Compiler inputs and the verified release are independent of any previous pilot, lab, external skills pack or historical artifact directory.

The existing 1.8.0 setup still contains framework 1.6.2. New builds use the frozen 1.7.1 kit. The development checkout was upgraded separately through the Manager engine. See the [independent skill audit](docs/Skill-Audit-1.7.1.md) and [approval record](.agents/implementation-plans/active/006-praxis-v1.6.0.md#framework-171-skill-audit).

## Current decisions

- The repository reorganisation and script retirement are recorded in [the 1.6.2 record](docs/Verification-1.6.2.md). The previous Windows setup and release are archived, with no migration or downgrade path from a prior installation.
- [Plan 004](.agents/implementation-plans/active/004-praxis-manager.md) retains the outstanding Windows registration, final user trial and publication work. Ruben tests the installation before a merge to master. The isolated package trial disables registration.
- [Plan 006](.agents/implementation-plans/active/006-praxis-v1.6.0.md#execution-record-and-resume-point) is the original design for reusable profiles, framework library management and project-owned local providers. The design predates 1.6.2. Reconcile remaining stages against the current source before starting feature work. Agent Teams belongs to version 2.
- Manager 1.8.0 can create and resume framework drafts, add or retire skills, and save a new selectable release. See the [Manager workflow](docs/Manager.md#edit-a-framework-in-manager) and [Plan 006 execution record](.agents/implementation-plans/active/006-praxis-v1.6.0.md#framework-drafts-and-versioned-skill-inventories).
- Preserve managed path ownership, review independence and recovery controls. Installation, scan and release decisions are separate. See [the installation contract](docs/contracts/Installation.md).
- Manager can list and manage the Praxis development checkout. The development check uses the project's verified receipt and declared profile. Archived kits, framework authoring and installer releases are protected from project installation.

## Recovery

Git revision `ee3dc51` is the historical layout. The workstation recovery folder is `D:\Visual Studio\.Praxis-Archive\ee3dc51`. It holds the source snapshot, complete original development set, earlier generated evidence including the Plan 005 rehearsal, and the isolated lab with the uncommitted Ledger experiment. Check SHA256SUMS.txt before restoring. Extract to a separate disposable directory for reference. Keep original history and authorisation boundaries intact. [Historical manuals and reviews](docs/history/README.md) refer to their original versions.
