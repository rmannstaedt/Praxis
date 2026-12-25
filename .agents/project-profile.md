# Developing Praxis with Praxis

The [development lock](framework.lock.json) pins the MIT release of Praxis `1.0.0-rc.1`. Its eight [local skills](skills/) share the [installed rules](framework/start.md). The [declaration](framework.json) selects durable files and WPF, which bring in core, .NET and UI. Application guidance and authority stay in [AGENTS.md](../AGENTS.md) and the [active plan](implementation-plans/active/004-praxis-manager.md).

## What to edit

| Purpose | Location |
| --- | --- |
| Develop the next kit | [Framework source](../framework/payload/), [builder](../Build-Candidate.ps1) and [shared tools source](../src/) |
| Use the reviewed development workflows | [Installed framework](framework/), [skills](skills/) and [installed tools](../tools/engineering/) |
| Change Praxis-specific rules or checks | This profile, the declaration and [verification adapter](../tools/project/Verify-Praxis.ps1) |

Keep the two copies independent. Build and test a new kit without repointing the active workflows. Leave the installer exclusion for the source checkout in place.

## Verification

From the repository root run `pwsh -NoProfile -File ./tools/project/Verify-Praxis.ps1 -Suite Pin` before using the workflows. The adapter checks the exact lock and all managed bytes before it loads any installed scripts. An omitted suite runs **All**. Choose by affected behaviour and record failures and omissions independently of review scope.

| Suite | Coverage |
| --- | --- |
| Pin | Approved lock, files, declaration, module resolution and review settings |
| Quality | [Source inventory, compiler diagnostics, duplication, dependency checks and controls](../docs/Code-Quality.md) |
| Installer | Windows .NET 10 Release tests for the engine, packaged resources and offscreen WPF behaviour |
| Framework | Development pin regressions, compatibility and candidate builds |
| Pilot | Original disposable installer, decision and review history tests |
| Submission | Offline submission example with original and corrected cases |

Each suite starts with Pin. All includes Quality. Use a Git checkout with the full source inventory for Quality. Each run creates a new report. The implementing and reviewing agents investigate and record advisory decisions. Use PowerShell 7.4 or newer in the 7.x family, Git, Windows and a .NET SDK that builds `net10.0-windows` with its Desktop Runtime. The adapter uses the project files under [installer](../installer/) to select dependencies. It runs no interactive desktop automation, paid reviewer, application adoption or release operation. Obtain explicit authority for live desktop tests. Run installation trials only in disposable targets. Historical review replay requires its original evidence and stays separate.

## Update and rollback

For an approved replacement, verify the release manifest against its recorded identity. Use the matching engine to preview and install the selected modules into a fresh disposable Git project with the declaration and adapter. Verify a no-change repeat and exact rollback. Reinstall there and review the old and new lock inventories. Copy only the listed managed files as ordinary files, preserve local companions, reconcile removed paths explicitly and publish the new lock last. The adapter accepts the current flat pin and the Manager package layout only after validating the exact approved lock hash. Review the adapter's expected lock hash and line endings together with that change. Run **All** and check discovery in a fresh Codex session.

This checkout uses version control for the pin. The disposable consumer owns its own installer history. To revert a pin change, restore the previous reviewed set, declaration, adapter and guidance together, reconcile added paths and rerun verification. To undo first adoption, remove only unchanged additions from the adoption diff and reverse its routing, solution and attribute edits. Preserve plans, unrelated skills and later edits. Stop on a mismatch. The Manager GUI cannot roll back its own source checkout.
