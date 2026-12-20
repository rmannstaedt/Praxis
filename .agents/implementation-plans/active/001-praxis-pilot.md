# 001 · Prove the Praxis pilot

**Status** — P1–P3 complete on 20 December 2026. Isolated pilot only. Resume at the [independent reviewer experiment](#exact-resume-point) when separately authorised.  
**Working directory** — Praxis root.  
**Inputs** — [Handover](../../../Praxis-Handover.md), [design](../../../docs/Engineering-Framework-Implementation.md), [comparison](../../../docs/Source-Comparison.md) and [fixture](../../../docs/Engineering-Framework-Pilot.json).

## Outcome

Build a small, testable local pilot for one shared plan runner, its project-owned companion and an optional database skill. Prove safe upgrades and independent review routing. A passing pilot establishes readiness for a separate experiment with a real independent reviewer. It does not certify that reviewer or authorise live adoption.

The first thread covers P1 through P3. Continue through these stages as checks pass. Work inside Praxis and disposable directories created for tests. Keep all existing product repositories read-only. Report any missing prerequisite precisely and continue independent work.

## P1 · Extract decisions and test them

- Verify the input counts and compare the three variants of the nine workflow paths. Use the comparison as a starting point. Record important differences, the proposed owner, a reason and a test. Distinguish verified choices from assumptions.
- Implement two independent, deterministic functions. One decides what happens to a path. The other decides review scope, test scope and whether a Full requirement remains outstanding. Keep I/O outside these functions.
- Read the case contracts in the JSON file. Run all 14 file cases and 16 review cases as parameterised tests. Check actual decisions against the expected values. Do not select outcomes by case ID or read the earlier simulation to decide results.
- Track proposal identity separately. Automatic Full decisions require a specific explanation. A diagnostic request never produces an acceptance receipt.

**Exit evidence.** A repeatable test command, all 30 cases accounted for, actionable output for a mismatched expectation and a reconciliation record. List unavailable source comparisons separately.

## P2 · Prove installation and upgrade

- Create two minimal release fixtures and disposable target repositories, including a path with spaces. Use PowerShell 7 as the initial interface. Keep source payloads outside the active Codex skill discovery directories.
- Preview without writes. On explicit apply install a managed plan runner, preserve a local companion and install the optional skill only for the selected module. Write a deterministic manifest lock. A second identical run produces zero changes.
- Exercise local edits, manual deletion, unowned collisions, renamed or retired files, missing payloads, duplicate paths and attempts to leave the target root. Preflight the complete change and recheck before applying. Protect unrelated files at every step.
- Simulate an interrupted write and a change between preview and apply. Demonstrate recovery and rollback, including the lock. Preserve concurrent local edits and avoid broad deletion. Use an isolated test directory with Git status and file comparisons to demonstrate what changed.

**Exit evidence.** Preview and apply agree. A clean update changes only expected paths. A conflict prevents partial installation. Project-owned bytes remain identical. Repeat and rollback checks pass.

## P3 · Prove review and acceptance behaviour

Use a deterministic reviewer fixture. Give it a matching proposal ID, policy and current verification evidence. Exercise the following behaviours separately.

| Scenario | Expected result |
| --- | --- |
| A Full review finds a local defect | Record the blocker. Verify the correction with Focused review. Allow closure when retained evidence is justified and all obligations are met. |
| A plan requires Full on the exact final revision | The correction can still be Focused. Hold final acceptance until the corrected proposal receives the required Full verdict. |
| A small shared change requires all tests | Full tests run with Focused review. |
| A caller explicitly limits the scope to Focused | Honour the limit. Report any outstanding Full obligation. |
| Earlier rejection is resubmitted unchanged | Do not accept the proposal. Require an evidenced disposition of every blocker. |
| Stale receipt, different proposal, missing suite, unavailable reviewer or interrupted run | Keep acceptance pending. Report the specific missing evidence. |

**Exit evidence.** Report review count and scope, test selection, reasons, proposal identities, dispositions and detected failures. Demonstrate that no duplicate Full scan occurs in the ordinary correction path. Keep simulated results clearly identified.

## Handover after P3

Record the files changed, prerequisites, exact commands, test counts and known gaps. Supply a short Windows walkthrough for a fresh temporary target, including expected results, inspection points and cleanup. Update the Visual Studio solution entries for maintained source and test files as appropriate.

The next milestone is a real independent reviewer on a controlled fixture and a comparison with existing AegisSync protections. Publishing releases, activating hooks, creating remote repositories and installing into applications remain future work.

## Progress

| Stage | Status | Evidence or next action |
| --- | --- | --- |
| P1 | Passed | 14 path and 16 routing cases passed. [Reconciliation](../../../docs/Pilot-Reconciliation.md) records all 78 matching identities, 27 workflow inputs, fallback revision and destination gaps. |
| P2 | Passed | 29 tests. Two releases, clean repeat, five-path database upgrade, four-path core upgrade, exact rollback, refused junction and recovery after child exit 73. |
| P3 | Passed in simulation | 27 tests. Ordinary closure took two reviews. The stricter plan took three. Stale, incomplete and interrupted evidence left acceptance pending. |

## Verification record

Run in PowerShell 7 on Windows with Git for Windows and a junction-capable temporary directory. The [walkthrough](../../../README.md#inspect-one-upgrade-by-hand) includes inspection and cleanup. No additional modules are needed.

```powershell
Set-Location -LiteralPath 'D:\Visual Studio\Praxis'
pwsh -NoProfile -File .\tests\Compare-Sources.ps1
pwsh -NoProfile -File .\tests\Run.ps1
& 'C:\Program Files\PowerShell\7\pwsh.exe' -NoProfile -File .\tests\Run.ps1
```

The audit needs the four sibling checkouts. The suite itself runs independently. Append `-Stage P1`, `-Stage P2` or `-Stage P3` to the runner for one stage. Both complete runs passed **86/86**. Observed tools included PowerShell 7.7.0 in the work environment, installed PowerShell 7.6.11 and Git 2.54.0.windows.1. The source count and walkthrough are separate checks.

### P1 evidence

The independent functions consumed the supplied inputs without case IDs or simulation outcomes. Named assertions compared all 14 file actions and all three expected fields in each of the 16 routing examples. The read-only audit found 78 matching identities across four repositories and three different versions for each of nine paths. One early Ledger comparison stopped on a missing profile during a change in the locally visible revision. A repeat matched the pinned Ledger tree. Cadenza used a different local commit with matching blobs for all 15 selected paths. No workflow bodies were missing. Of 109 old Cadenza references, 52 mapped to tracked destinations and 57 lacked a direct replacement. See the reconciliation for owners, rationale, tests and deferred migration decisions.

### P2 evidence

The pilot restricts writes to targets created by its helper. Only the release fixtures live in Praxis. Their Markdown files sit outside skill discovery. A preview ID binds the command, target and before/after hashes. The lock pins the release, schema, selected modules and normalized file hashes. Each publication uses a private same-volume staging area and backups outside the repository. The lock moves last.

- Git status with all untracked files listed 11 paths after initial installation, 12 after the database upgrade and 11 after core-only upgrade. Eight private files, including a binary companion, and existing Git metadata retained exact bytes. The first install added three paths. The upgrade updated the runner and lock, retired `checks.md`, added `verification.md` and added the database skill only for the selected module. A fresh install matched the upgrade. Both repeats produced zero changes.
- Local edits, manual deletion, identical unowned content, altered locks, malformed packages, missing payloads, undeclared retirements, unsafe paths and junctions stopped installation. A CRLF-only change preserved content equivalence while invalidating a stale preview. A late edit after staging stopped publication. A concurrent edit during failure survived with a visible recovery conflict.
- Injected write and rollback failures restored the starting bytes. A separate process exited with code 73 after publishing the lock. The next invocation detected the unfinished transaction. Recovery preview and apply agreed and restored all five paths to their old state, including absence and the original lock. Retrying succeeded. The README walkthrough independently returned three additions, five upgrade changes, zero repeat changes, matching companion and rollback hashes, and a removed temporary workspace.
- The sandbox denied junction creation. The Windows test ran outside it in a disposable workspace and verified rejection. An early test table flattened nested PowerShell arrays. Preserving each scenario as one array fixed the harness and all ten invalid-package cases ran. Focused inspection also caught a recovery preview that described forward steps. The preview now reports the remaining reverse actions and conflicts.

### P3 evidence — all verdicts simulated

Proposal IDs use a fixed synthetic parent and a digest of the submission model. The rejected proposal was `parent-01-97245D10BFE89CC1CC49CF7867F9F6A8714842C195A7D88078257BCB8C6FA5E8`. The corrected proposal was `parent-01-5AA25FE3E6894DEA01DD3A9357CC43BBC612D93A88A92480F64B3FD3E71D869A`. Requests record the plan, effective policy, framework, purpose, run identity, review reason, test selection and verification identity. The trace reports actual reviewer calls.

| Scenario | Reviewer calls | Automated suites | Result |
| --- | --- | --- | --- |
| Explicit Full review followed by bounded correction | Full → Focused | Focused → Focused | The individual Ownership and Client tests passed before R1 exposed a refusal indistinguishable from an uncertain write. The correction returns `NotWritten` and the new client regression observes `Retry`. Unchanged ownership and receipt lookup justified retained coverage. Fresh Focused receipt, no second Full call. |
| Plan requires Full on the exact final proposal | Full → Focused → Full | Focused → Full → Focused | The correction ran Ownership, Client and Receipts. The Full obligation still held. Only the final matching Full verdict closed R1. |
| Bounded shared change needs all suites | Focused | Full | All three suites ran. The review stayed Focused. |
| Explicit Focused limit with final obligation | Focused | Focused | Diagnostic result with Full outstanding and no receipt. A general diagnostic also issued no receipt. |
| Two findings and resubmission | Full, zero additional calls for unchanged proposal, then two Focused attempts and an explicitly requested Full | Focused initially, Full for corrections and final | Missing R2 or empty R1 evidence preserved both findings. The final dispositions verified retry and priority of an existing receipt. |

The gate withheld simulated acceptance for stale receipts, missing retained coverage, inconsistent verdicts, changed proposal or policy, wrong request fields, absent or failed suites, unavailable reviewer and interrupted response. Inspection found that PowerShell could coerce a boolean during comparison. The checker now compares serialized identity fields and requires explicit suite pass strings. An impact-driven Full call requires a concrete reason before dispatch.

## Files and limits

- Added `README.md`, `docs/Pilot-Reconciliation.md`, `Framework.ps1`, `New-PilotTarget.ps1` and `Remove-PilotTarget.ps1`. The implementation is in `src/Decisions.ps1`, `src/Files.ps1`, `src/Transaction.ps1` and `src/Review.ps1`.
- Added two manifests and five Markdown payloads under `fixtures/1.0.0` and `fixtures/1.1.0`. Tests are `tests/Run.ps1`, `Compare-Sources.ps1`, `P1.ps1`, `P2.ps1`, `Interrupt.ps1`, `P3.ps1` and `ReviewerFixture.ps1` in the same folder. Updated this plan and `Praxis.slnx`. All 31 solution entries matched disk. The solution contains files only. The .NET solution reader reported no build projects as expected.
- Praxis began without a Git repository and remains that way. No application write, checkout, staging, commit, publication, global configuration change or hook activation occurred. The pilot assumes intact fixture and recovery data. It verifies process interruption on Windows, with no power-loss durability or hostile filesystem race guarantee. Empty directories can remain after reversal.
- The review session and history are in memory. The model tests decision handling only. Real Git export identity, reviewer independence, persisted history, enforcement parity, real builds, live acceptance and release readiness remain unverified. Only the sample workflows are implemented. The other migration decisions are proposals.

## Exact resume point

**Stop here for this authorisation.** The next separately authorised milestone starts with a controlled independent reviewer experiment. Read this record and `docs/Pilot-Reconciliation.md`, rerun the suite, then use the R1 submission and retry case in an isolated proposal with real parent/tree identity. Compare the read-only export, suite evidence, stale-receipt checks, correction history and both closure policies against AegisSync’s pinned protections. Record parity gaps before considering any adoption. Keep the existing gate in place. No publishing, hook activation or application rollout is implied.
