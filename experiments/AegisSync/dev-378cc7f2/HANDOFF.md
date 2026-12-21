# AegisSync handover · Endpoint retries and visible waits

**20 December 2026 · Reproduced on `dev` · Product fix pending**

Work in `D:\Visual Studio\AegisSync`. Fix endpoint failures that can hold up healthy transfers, keep an ordinary Mirror source check running, or hide a restricted-root lock from progress readers. The Praxis investigation left the product checkout clean. No product implementation, release or installer changes have been made.

Local and GitHub `dev` matched commit `378cc7f24318e02242aa97658c4808f47a4b80c1` when tested. Recheck the branch, HEAD, status and diff. Preserve other work. If the branch has advanced, compare the affected code, port the tests as needed and report what still reproduces. Keep the current branch history intact.

## Start with the product rules

Read `AGENTS.md` and its service, recovery, progress and UI guidance, especially `.agents/standards/automated-review.md`, `.agents/context/HANDOFF.md`, `.agents/context/progress.md`, ADR-030, `docs/AegisSync-SafetyRequirements.md` lines 200–222 and `docs/AegisSync-ResumeRecoveryDesign.md` section 7. Check the active plans. This is a new follow-up to stages 5 and 6 of the completed `.agents/implementation-plans/completed/2026-12-18-whole-solution-remediation.md`. Its previous acceptance applies to that earlier proposal.

Use AegisSync’s own preflight, planning and independent review rules. Record the responsible component, durable writes, downstream readers and failure cases. Keep this work separate from the historical Praxis experiment, submission refusal changes and RC1 packaging.

## Reproduce before changing product code

Use only the adjacent [dev regression patch](dev-endpoint-tests.patch). It adds test cases and extends the fake filesystem in `tests/AegisSync.Application.Tests/Services/EndpointWorkServiceTests.cs`. **Do not apply** `correction.patch`, `endpoint-regression.patch` or `open-findings.patch`. Those files belong to other experiments.

Run these commands in PowerShell 7 from the AegisSync checkout after inspecting the proposed scope. The patch changes only the test file. If the file contains unrelated changes, merge the cases carefully. Never force the patch.

```powershell
Set-Location -LiteralPath 'D:\Visual Studio\AegisSync'
git status --short --branch
git rev-parse HEAD
git diff --stat
git diff --cached --stat
pwsh -NoProfile -File tools/architecture/Invoke-Gate.ps1 -Mode Preflight
if ($LASTEXITCODE) { throw 'Resolve preflight before editing' }

$patch = 'D:\Visual Studio\Praxis\experiments\AegisSync\dev-378cc7f2\dev-endpoint-tests.patch'
$expected = '6BDB4C1C385280EF6EC96CA2167F5F363F89BF5B2B99690BA6A01BD4B58407A0'
if ((Get-FileHash -LiteralPath $patch -Algorithm SHA256).Hash -ne $expected) {
    throw 'Check the patch identity before use'
}
git apply --check -- $patch
if ($LASTEXITCODE) { throw 'Inspect the current test fixture and port the tests manually' }
git apply -- $patch
if ($LASTEXITCODE) { throw 'Test patch failed' }
```

Run the following test command before the fix and again after each relevant change. Use a fresh results directory each time.

```powershell
$reports = Join-Path $env:TEMP ('AegisSync-endpoint-' + [guid]::NewGuid().ToString('N'))
dotnet test tests/AegisSync.Application.Tests/AegisSync.Application.Tests.csproj -c Release -nodeReuse:false --filter 'FullyQualifiedName~EndpointWorkServiceTests' --logger trx --results-directory $reports
```

**Reference result.** On an unmodified export, 187 of 187 passed. With the patch, 191 passed and 14 failed out of 205. A fresh export reproduced every test name and outcome. All 187 original cases still passed. Four new controls passed. Check the failure names and assertions because a build error can also return a nonzero exit code.

| Added test | Cases | Observed on dev |
| --- | ---: | --- |
| `TwoWayPinFailureLeavesOtherRowsRunnable` | 6 failed | Four persistent cases expected Failed and two transient cases expected Succeeded. All returned Running. |
| `VolumeLookupFailureLeavesOtherRowsRunnable` | 4 failed | On sender and receiver, I/O failure or access denial on the first destination lookup left both healthy files unfinished after four passes. |
| `MirrorSourceRejectsPermanentRootFailure` | 2 failed | A missing or inaccessible ordinary Mirror source returned Running on all four passes. |
| `RestrictedRootPublishesFileWaitOnRetry` | 2 failed | The initial FileWait was empty. The same worker reported sequence 1 on both samples, twelve seconds apart on the test clock. |
| `TwoWayPinWaitDoesNotChargeAnAttempt` | 3 passed | Keep storage and lock waits outside the ordinary retry budget. |
| `TwoWayPinFailureAfterRenamePreservesRecoveryAndDoesNotRepeatTheWrite` | 1 passed | A lost acknowledgement followed by a pin failure reconciled with exactly one rename. |

## Fix and verify three behaviors

Line numbers refer to the tested commit. Unless stated otherwise, the files below are in `src/AegisSync.Application/Services`.

1. **Keep healthy rows moving.** Trace `EndpointWorkService.cs` lines 108–139, 1128, 1249–1262, 1427 and 1524–1548. A pin or volume lookup can escape to whole-claim deferral before the row can account for it. Inspect `EndpointPayloadAccess.cs`, `EndpointPayloadPaths.cs`, `DestinationVolumeStagingPaths.cs` and Infrastructure’s `WindowsVolumeIdentityResolver.cs`. Classify only repeatable pre-publication payload failures at the row boundary. Preserve the three-attempt maximum, allow transient recovery, and complete both healthy siblings without charging them. Keep policy refusals, storage outages, lock waits, process interruption and internal record contention distinct. The destination path check at line 1524 precedes the intent read at 1535. A pending rename may already have committed. Prove that a failed lookup during recovery cannot spend another payload attempt or cause a second write. Avoid a blanket catch around the claim.
2. **Settle permanent Mirror source failures.** Trace `EndpointWorkService.Mirror.cs` line 21 and `EndpointMirrorWork.cs` lines 11–20 through the concrete directory pin. Return a durable terminal non-success for an ordinary source that disappeared, became a file or cannot be accessed. Verify the orchestrator observes the outcome and no destination mutation follows. Preserve the separate two-way missing-root contract and genuine transient lock and storage waits.
3. **Publish and clear root waits.** Trace `ProcessAuthorizedAsync` and `WriteProgressAsync` in `EndpointWorkService.cs` around lines 281–289 and 2187, plus `EndpointWorkService.Locks.cs`. Publish a meaningful `FileWait` with an advancing sequence. Verify the producer and both readers, `src/AegisSync.Infrastructure/Endpoint/FileEndpointRunPreparationWorker.cs` lines 327–341 and `OrchestratorJobReconciliationService.cs` lines 55–62 and 158. Check visibility and clearance on release, cancellation, expiry and restart. A separate probe using a newly constructed service returned no second sample. Restart behavior remains unverified. Exercise the real recovery path and avoid inferring a restart result from the same-worker test.

Keep signed authorization, endpoint path restrictions, source evidence, checksum and identity verification intact. Retain the original lock and recovery deadlines across retries and restarts. After expiry settle from stored evidence only, with no new payload probes, writes or cleanup. Preserve uncertain finalization and acknowledge signed stops. Keep storage classification in Infrastructure and workflow decisions in Application.

## Completion evidence

- Require all 205 named cases to pass, plus appropriate new recovery, progress-reader and integration coverage. Retain the four passing controls. Explain any changed baseline if `dev` moved. Keep tests deterministic and use disposable data.
- Run the solution build and AegisSync’s current working-tree acceptance procedure. At the tested commit the commands are `dotnet build AegisSync.slnx -nodeReuse:false` and `pwsh -NoProfile -File tools/architecture/Invoke-Gate.ps1 -Mode Accept`. Use the applicable suite selection and independent review rules. Verify the new receipt against the actual parent and tree. Report test selection, skips, review disposition, outstanding risks and any unavailable checks.
- Update the product handoff and progress records as required. Keep live two-machine acceptance separate. Do not commit, push, install, rebuild an installer, change user settings or touch live jobs without a separate request.

**Evidence location.** Local reports are under `D:\Visual Studio\Praxis-Lab\dev-check-378cc7f2`. See `baseline`, `retry-probes` and `handover-trx`. The tests used signed requests, simulated filesystem failures and a controlled clock. They establish repeatable delays and missing progress information. Live shares, physical disconnections, actual UI behavior and data loss were not demonstrated. The test-only patch and this handover are sufficient to start without those local reports.
