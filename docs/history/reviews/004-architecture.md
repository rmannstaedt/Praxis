# Architecture review · Praxis before Manager

**24 December 2026 · Plan 004, Stage 0 · Full diagnostic · Two blockers**

The current Windows application can preview and apply a release without embedding WPF in the engine. Keep that boundary. Before carrying rollback into Manager, change how the engine chooses a project's history. Two disposable trials demonstrated failures in that decision. Both predate self-adoption.

## A1 · A replacement checkout can inherit someone else's originals

**High impact.** [History and journal lookup](../../installer/Praxis.Engine/Transactions.cs) at lines 10–16, 51–79 and 94–107 treat the uppercase root path and a matching installed lock as evidence that the earlier adoption belongs to the current checkout. [Undo](../../installer/Praxis.Engine/Planning.cs) at lines 209–235 checks current file images, but two distinct projects can have identical installed images. The [project row](../../installer/Praxis.Installer/MainWindow.xaml.cs) offers that rollback at lines 109–135.

**Observed.** Give two disposable Git projects A and B different original Plan Runner bodies and identical surrounding guidance. Adopt the same release and modules in each. Retain A's history, move A away and place a fresh copy of the adopted B files at A's former path. The preview allowed rollback. It returned `Only project A` in the replacement checkout. The control at B's original path returned `Only project B`.

**Consequence.** The operation can succeed, replace correct guidance with another project's originals and report a successful restoration. A matching checksum establishes equal content. It cannot establish who owns the backup.

**Required check.** Bind the portable project and adoption identity to a separate local checkout record. Verify those identities before offering, applying, recovering or extending a chain. A new clone should remain usable with its pinned workflows while restoration stays unavailable until the correct archive is established. Repeat the path substitution above, then cover a same-project clone, worktree, branch change, intentional move and a normal restart. Only the verified original or an explicitly reconciled move may restore those bytes. The [existing reset test](../../installer/Praxis.Tests/InstallerTests.cs) at line 259 covers removal of a lock. Here the lock still matches.

## A2 · A child project's private history can land in its parent repository

**High impact.** [Discovery](../../installer/Praxis.Engine/Projects.cs) at lines 31–57 accepts a directly selected project within a larger checkout. [History placement and publication](../../installer/Praxis.Engine/Transactions.cs) at lines 9–16 and 178–226 choose the immediate parent for both working files and private history. The check for a repository below a destination does not identify a containing worktree above the chosen root.

**Observed.** Initialise a disposable outer Git repository. Add a child containing a project file and an original engineering skill with a unique marker. Select the child explicitly and adopt it. The parent's `git ls-files --others --exclude-standard -- .praxis-history` listed both `previous.json` and `writer`. The journal contained the original marker. No archive was staged, committed or sent anywhere by the trial.

**Consequence.** A routine parent commit could include displaced project instructions. A Git ignore rule would still leave the archive in the tree.

**Required check.** Resolve storage outside every containing worktree before creating any files. Preserve the engine's same-volume requirements for file moves. If there is no suitable location, report that during preview. Exercise direct child roots, nested Git repositories, linked worktrees and a top-level sibling control. Inspect the complete parent directory during interruption, successful publication and recovery. No pending record, backup, writer or private archive should enter a worktree.

## Ownership and control flow

| Component | Current authority and evidence | Implication for Manager |
| --- | --- | --- |
| [WPF application](../../installer/Praxis.Installer/App.xaml) | Startup opens the main window. The window owns the scan roots, selected kit and checklist. A row is a point-in-time view. The dialog confirms eligible previews. | Retain a thin UI. Recompute confirmation facts from the same preview that will be applied. See [C2](004-code.md#c2--a-preview-can-hide-a-missing-verification-adapter). |
| [Engine](../../installer/Praxis.Engine/Planning.cs) | The profile or user selection chooses modules. File ownership, legacy discovery, module resolution and before/after images determine a preview. | Keep one engine responsible for all integrations. Record the shared files and each integration's separate entry points. |
| [Transaction engine](../../installer/Praxis.Engine/Transactions.cs) | A project writer serialises application. Staged replacements and a pending journal precede moves. The installation lock is the final project file. Completion updates history. Recovery reads pending state. | Separate the decision about checkout continuity and private storage from the mechanics of moving files. Verify it before any side effect. |
| [Kit builder](../../src/Bundle.ps1) and [C# reader](../../installer/Praxis.Engine/Bundle.cs) | The builder derives an inventory from the catalogue. The engine allows known layouts and checks the package. Its installed-state reader imposes further requirements. | Require each accepted package to survive its own install, reopen and undo. See [C1](004-code.md#c1--a-kit-can-install-successfully-and-immediately-become-unreadable). |
| [Pinned framework](../../.agents/framework/start.md) | The adopted skills use the project declaration and local verification adapter. The next release is built from a separate source tree. | Keep updates explicit. The installed framework must continue to work if the development kit changes or Manager is removed. |
| [Review contract](../../src/ReviewContract.ps1) | Review routing, evidence consistency and the project's independent decision are separate. The [pilot](../../src/Review.ps1) simulates decisions. The [historical](../../experiments/AegisSync/Review.ps1) and [Submission](../../experiments/Submission/Run-Review.ps1) experiments have distinct protocols. | Keep simulation and historical receipts outside release authority. Map the evidence and role permissions explicitly before any future team experiment. |

The compiled Release references match the declared project graph. The Windows application references the engine and WPF. The engine references YamlDotNet and has no WPF or application reference. Tests reference both projects. One representative path was traced from `PreviewAsync` through `ReviewItem.Prepare`, `Manager.Plan`, `ApplyBatch`, the pending journal, lock publication and rescan. The UI prevents normal closure while busy. Restart recovery and concurrent edits are exercised by the engine tests.

A further design consideration concerns responsiveness. A module click calls `SetOptions`, `Refresh` and a filesystem-backed plan on the dispatcher. The initial scan already runs in the background. Measure the same interaction on a large project before deciding how to schedule refreshes. No desktop delay was measured in this review.

## Decision and limits

Keep A1 and A2 open for Stage 1. Do not rely on the current installer for a replacement checkout or an explicitly nested target. The development pin has its own [source-control rollback procedure](../../.agents/project-profile.md#update-and-rollback). No application migration, team execution or release acceptance follows from this report.

Run `004-0-architecture-1` used the [Stage 0 baseline and test record](../../.agents/implementation-plans/active/004-praxis-manager.md#stage-0-execution-record). The implementing assistant conducted the diagnostic audit. The independent reviewer assessed self-adoption separately. The audit covered the component graph, runtime entry points, verification tooling and representative failure paths. There was no interactive desktop run or external experiment replay.
