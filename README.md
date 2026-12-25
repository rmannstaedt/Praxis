# Praxis 1.6.1

Praxis is an **applied AI engineering framework for Codex and Claude Code**. It helps you design, evaluate and deploy reusable skills that guide how AI agents plan software changes, review code and report evidence.

Using Codex to fix a defect is **AI-assisted software engineering**. Designing a skill that helps an agent find the same kind of defect in another project, then testing whether it does, is **applied AI engineering**. In the [controlled reviewer experiment](#controlled-reviewer-experiment), eleven checks passed even though a client chose the wrong action. A blind AI review traced the error into the unchanged client and identified the weak test that had let it through.

The Windows project manager lets you preview file changes, select projects, deploy a versioned set of skills and roll back to the previous installation or the original workflows. Each project keeps its own test commands, approval rules and application knowledge.

**Praxis Manager 1.6.1** includes [framework 1.6.1](kits/1.6.1/manifest.json) by default. Core supplies eight skills, including Domain Analysis. Selecting UI directly or through WPF adds UI Review. Installation verification is pending on `dev`. The [Windows setup build](installer/README.md#development-checks) installs a per-user desktop application. Open Manager to add a disposable project and preview its changes. The [project lifecycle guide](installer/README.md#change-versions-or-uninstall-praxis) covers deliberate downgrades and full uninstall. Detection can report multiple tools. Adopt through Codex first. You can then [move a project between Codex and Claude Code](installer/README.md#move-between-codex-and-claude-code) or roll back the move. Manager uses a new project lock and history format. Keep earlier trials separate. The [RC1 verification](.agents/implementation-plans/active/003-praxis-shared-framework.md#praxis-v10-rc1) and published manuals describe the earlier installer.

### Included framework

[Domain Analysis](framework/payload/skills/domain-analysis/SKILL.md) is the ninth skill. It checks which business rules are understood before substantial design and refactoring. The agent reads the project’s decisions first, asks about unresolved cases and traces the answers through planning, review and verification. [Project setup and an example profile](framework/Migrations.md) explain where the project keeps its knowledge. No Agent Teams configuration is needed.

The [1.6.1 framework](framework/Migrations.md) restores checks across the eight original skills, explains when to consult each module and includes explicit review of complexity, duplication and dead code. The [requirements comparison](docs/Skill-Requirements.md) records the changes. See [skill sources and the kit archive](docs/Shared-Source.md#develop-and-retain-a-skill) for how framework versions are built and retained. Run `pwsh -NoProfile -File ./tools/project/Verify-Praxis.ps1 -Suite Quality` for [Praxis-specific checks and review decisions](docs/Code-Quality.md).

## Documentation

| Publication | What you can do | Editions |
| --- | --- | --- |
| [Engineering Case Study](docs/publications/Praxis-Engineering-Case-Study.md) | Follow the design, evaluation and reversible deployment of reusable skills for AI agents. | [PDF](docs/publications/Praxis-Engineering-Case-Study.pdf) / [Word](docs/publications/Praxis-Engineering-Case-Study.docx) |
| Product Brochure | See how a missed defect can inspire a review skill for other projects. | [PDF](docs/publications/Praxis-Product-Brochure.pdf) / [Word](docs/publications/Praxis-Product-Brochure.docx) |
| User Manual | Try the manager, use the skills in Codex and reverse a change. | [PDF](docs/publications/Praxis-User-Manual.pdf) / [Word](docs/publications/Praxis-User-Manual.docx) |
| Administrator’s Guide | Build a package, configure verification and protect rollback history. | [PDF](docs/publications/Praxis-Administrators-Guide.pdf) / [Word](docs/publications/Praxis-Administrators-Guide.docx) |

## License

Praxis is open source under the [MIT License](LICENSE). Copyright (c) 2026 Ruben Mannstaedt.

The framework installs its notice at `.agents/framework/LICENSE`. The Windows installer ships with a separate [YamlDotNet notice](installer/Praxis.Installer/YamlDotNet-LICENSE.txt).

## Build the shared framework

[Plan 003 · Stage 2](.agents/implementation-plans/active/003-praxis-shared-framework.md#stage-2-execution-record) produced the first local framework candidate, `0.1.0-alpha.1`. The [source map](docs/Shared-Source.md) explains the nine skills, shared rules and optional modules. The [migration notes](framework/Migrations.md) record the original contracts. Stage 3 moved the installer interface to WPF. PowerShell remains in the developer tooling and review payload.

Build locally with PowerShell 7.4 or newer. The first command verifies reproducibility in disposable Git repositories. The second keeps a fresh framework kit under `artifacts/`. Neither command changes an application.

```powershell
pwsh -NoProfile -File .\tests\Candidate.ps1
& .\Build-Candidate.ps1 | Format-List
```

## Controlled reviewer experiment

A blind Full review blocked a definite refusal that the client treated as an uncertain write. A Focused review accepted the correction and a separate Full review confirmed it on the identical revision. See [Stage 1 verification](.agents/implementation-plans/active/003-praxis-shared-framework.md#reproduce-stage-1) for the controls and recorded evidence.

Run the example offline with PowerShell 7.4 or newer and Git. This creates a disposable directory and prints its path. It makes no reviewer calls.

```powershell
pwsh -NoProfile -File .\experiments\Submission\Test-Example.ps1
```

## Original pilot

See [Why Praxis works this way](docs/Praxis-Origins.md) for the original design discussion,
review examples and questions for the independent reviewer experiment.

The [historical AegisSync experiment](.agents/implementation-plans/active/002-historical-review.md) records real independent reviews in a disposable clone. Its [reproduction instructions](.agents/implementation-plans/active/002-historical-review.md#final-user-test-instructions) are separate from the offline pilot below.

Run from the Praxis root on Windows with PowerShell 7 (tested with 7.6 and 7.7) and Git for Windows. Use a temporary volume that permits NTFS junctions. No test framework, account, global skill or hook setup is needed.

```powershell
Set-Location -LiteralPath 'D:\Visual Studio\Praxis'
pwsh -NoProfile -File .\tests\Run.ps1
```

Expect 104 passes across 30 supplied cases, 29 installer tests, 27 simulated review tests and 18 history checks. The test runner creates and cleans up its own repositories. Add `-Stage P1`, `-Stage P2`, `-Stage P3` or `-Stage History` for one group. Run the separate read-only source audit with `pwsh -NoProfile -File .\tests\Compare-Sources.ps1` when all four sibling repositories are present. See the [reconciliation](docs/Pilot-Reconciliation.md) and [original evidence](.agents/implementation-plans/active/001-praxis-pilot.md#verification-record).

## Inspect one upgrade by hand

Use the same PowerShell 7 session for the following commands. The helper creates a new Git repository in a uniquely named temporary workspace. The installer refuses other locations. The companion below belongs to the project.

```powershell
$project = .\New-PilotTarget.ps1
$refs = Join-Path $project '.agents/skills/plan-runner/references'
$null = New-Item -ItemType Directory -Path $refs -Force
$local = Join-Path $refs 'project-guidance.md'
Set-Content -LiteralPath $local -Value 'Keep the desktop free for the owner.'
$original = (Get-FileHash -LiteralPath $local).Hash
$lock = Join-Path $project '.agents/framework.lock.json'

$first = .\Framework.ps1 Install -Project $project -Version 1.0.0 -Modules database
$first.Steps | Format-Table action,path
Test-Path -LiteralPath $lock
.\Framework.ps1 Install -Project $project -Version 1.0.0 -Modules database -Apply -PreviewId $first.PreviewId
$oldLock = (Get-FileHash -LiteralPath $lock).Hash
```

Expect three additions in preview and `False` for the lock before apply. The selected database module is pinned. Its skill arrives in the second release. Omit `-Modules database` on both initial commands to inspect the core-only path.

```powershell
$next = .\Framework.ps1 Install -Project $project -Version 1.1.0
$next.Steps | Format-Table action,path
.\Framework.ps1 Install -Project $project -Version 1.1.0 -Apply -PreviewId $next.PreviewId
Get-Content -LiteralPath $lock
git --no-optional-locks -c core.fsmonitor=false -C $project status --short --untracked-files=all
(Get-FileHash -LiteralPath $local).Hash -eq $original
$repeat = .\Framework.ps1 Install -Project $project -Version 1.1.0
(.\Framework.ps1 Install -Project $project -Version 1.1.0 -Apply -PreviewId $repeat.PreviewId).ChangeCount
```

Expect five changes with database or four with core alone. The runner and lock update, `checks.md` retires, and `verification.md` arrives. Git lists untracked files because the pilot never stages or commits. The companion comparison returns `True` and the repeat returns `0`.

```powershell
$undo = .\Framework.ps1 Rollback -Project $project
$undo.Steps | Format-Table action,path
.\Framework.ps1 Rollback -Project $project -Apply -PreviewId $undo.PreviewId
(Get-FileHash -LiteralPath $lock).Hash -eq $oldLock
(Get-FileHash -LiteralPath $local).Hash -eq $original
.\Remove-PilotTarget.ps1 -Project $project
```

Both comparisons should return `True`. The last command removes the entire disposable workspace including its recovery data. Run it only when finished inspecting the target.

## Operating limits

- `Install` handles initial installation and upgrades between the two supplied fixtures. The module selection is fixed on the first install. The manifests list the only managed payloads. Keep both versions available. Managed text is UTF-8 with CRLF normalized to LF for comparisons. Preview IDs also cover the original bytes. A conflict or stale ID requires another inspection.
- `Rollback` reverses the most recent nonempty transaction. `Recover` handles an interrupted transaction. Preview it with `$repair = .\Framework.ps1 Recover -Project $project`, inspect `$repair.Steps` and `$repair.Conflicts`, then use `.\Framework.ps1 Recover -Project $project -Apply -PreviewId $repair.PreviewId`. A divergent edit stays in place. Save it separately and reconcile against the recorded transaction before retrying. Empty directories can remain. Recovery assumes intact private workspace files and a cooperative local filesystem.
- P3 review output is simulated. The fixture runs small PowerShell checks against a model of ownership, retry and prior receipts. Proposal identities use a fixed synthetic parent and a content hash. Each attempt gets a fresh run ID. The P3 session keeps findings and evidence in memory. The offline suite never launches a product build or a reviewer.
