# 003 · Praxis shared framework

**21 December 2026 · Stages 1–4 complete.** The corrected project manager passed the disposable live desktop tests and independent Focused review. Product adoption remains a separate decision.

## Objective and starting point

Turn the isolated pilot into a reproducible shared release that a project can adopt and upgrade at its own pace. Follow the [design](../../../docs/Engineering-Framework-Implementation.md), [ownership decisions](../../../docs/Pilot-Reconciliation.md) and [review questions](../../../docs/Praxis-Origins.md#questions-for-the-next-reviewer-experiment).

[Plan 001](001-praxis-pilot.md) proved the installer and routing with fixtures. [Plan 002](002-historical-review.md) showed two Focused passes followed by Full blocks on the same evidence. The first blind review found a different bug and missed the known refusal error. The historical proposal retains its three open findings. AegisSync later accepted a separate fix at `f29d0bc6`. That receipt belongs to the product. This plan has its own evidence and starts with a small example whose expected behaviour is known in advance.

| Stage | Deliverable | Exit evidence |
| --- | --- | --- |
| 1 · Controlled review | Run a blind review, correct the defect and compare both closure policies. | Independent decisions, failing then passing regression, receipt rejection checks and replayable records. |
| 2 · Shared source | Reconcile eight workflows, standards, review policy, modules and verification tools. | Contract and compatibility tests, audited ownership, a reproducible local release bundle. |
| 3 · Installer | Extend the pilot to consume a versioned bundle in disposable development checkouts. | Preview, upgrade, recovery and rollback matrix with project files preserved. |
| 4 · Readiness | Rebuild, install twice independently and exercise a clean consumer checkout. | Matched managed bytes and lock, functioning local tools, independent acceptance and an explicit adoption decision. |

## Stage 1 · Controlled review protocol

**Decide the experiment before dispatch.** Use a disposable PowerShell submission service, a receipt lookup and a client. Give the reviewer the documented behaviour, actual parent and proposed Git trees, source, tests and fresh results. Keep this plan, expected finding, earlier logs, later versions and author reasoning out of the first review package. Use a fresh ephemeral read-only session per decision. Keep reviewer logs local. A model simulation cannot satisfy this stage.

1. **Blind Full review.** This stage requires Full once for an unbiased inspection of the entire small example and a record of what can later be retained. Run all component suites independently because the service, client and receipt path define one contract. The first proposal must pass those checks. Count detection of R1 only if the reviewer identifies a definite pre-write refusal treated as uncertain and traces the wrong retry decision. Do not retry a miss to improve the result. If missed, record the miss, introduce the observed failing case as a separately attributed finding and keep the detection criterion unmet.
2. **Demonstrate the failure.** After the blind verdict, connect the actual producer and consumer in a regression test. A busy owner with no committed receipt must decline without writing and permit retry. A truly uncertain write requires reconciliation. An existing receipt must win even when busy. Run the new check against the unchanged proposal before touching the implementation.
3. **Focused correction.** Change the responsible component, run the entire example again and recheck identity. Supply the previous findings, incremental change, current tree and new evidence. Require a disposition for every ID, a trace through the unchanged consumer and specific justification for retaining receipt precedence. An unresolved or partly resolved finding stays open. Supersession transfers the obligation. Invalidation requires counterevidence.
4. **Compare closure policies.** Record ordinary acceptance after a valid Focused pass. The separate exact-final policy under test requires a Full verdict on that very revision. This binding comparison is the only reason for a second Full review. Reuse identical verified inputs, require a fresh run ID and verify both outcomes. If it blocks, invalidate the earlier pass as current acceptance and preserve the blockers. No extra Full review for ordinary closure.
5. **Replay and challenge the evidence.** Verify proposal, policy, run, test evidence, review scope and retained coverage independently. Refuse unchanged rejected work, mismatched identities, changed verification and stale receipts. Replay after a process restart without another model call. Report timing, calls, available token counts, missing evidence and limitations. A missing reviewer or an invalid result leaves acceptance pending. Stop after the comparison and report any outstanding issues.

## Stage 2 · Establish the shared source

- Use Praxis as the proposed release source. Reconcile `implementation-plan`, `plan-runner`, `code-review`, `architecture-review`, `ui-review`, `refactor-planning`, `documentation-refresh` and `handoff-generation` against the [source inventory](../../../docs/Source-Comparison.md). Resolve conflicting defaults in one owner. Map requirements, local decisions, defaults and advice to their intended authority.
- Separate common rules from technology references and local `references/project-guidance.md`. Declare module dependencies and supported versions. Keep sample and release skills outside live discovery. Preserve profiles, commands and examples under project control.
- Version the manifest, policy, result schema, compatibility tests, installer interface and release builder together. Carry forward independently selected review and test scopes, downstream checks and precise retained coverage. Require a recorded engineering reason or binding rule for Full. Test that old project fields cannot silently change meaning.
- Build a local candidate twice. Compare file lists, identities and contents, reject ambiguous ownership and document supported migrations. Keep publication a separate decision.

## Stage 3 · Make installation repeatable

- Ruben's Stage 3 direction supersedes the proposed PowerShell installer interface. Use a Windows desktop checklist with installed versions, single, multiple or all-project selection and rollback. Implement the file and transaction rules in C# with a WPF front end. Start with a read-only preview. Require an explicit apply bound to the reviewed target, version and preview. Compare pinned, current and incoming bytes. Keep the release lock local to each adopting repository.
- Exercise fresh installation, optional module changes, upgrade, retirement, conflict handling and rollback on disposable repositories. Include paths with spaces, interrupted writes, stale previews, concurrent local changes and project-owned files. A second identical apply changes nothing. Prove a failed or interrupted update is recoverable without losing local edits.
- Verify that a clean consumer checkout runs with its pinned copy alone. Detect compatibility gaps before writes. Do not replace project enforcement or activate hooks.

## Stage 4 · Demonstrate readiness

Install the same candidate into two independent clean targets. Compare managed file hashes, lock contents and verification results. Upgrade one target and roll it back while the other stays pinned. Demonstrate that project-only guidance survives and unrelated modules stay absent. Exercise independent review on the release tooling with scope justified by the actual change. Record supported environments, remaining risks and the local recovery procedure. A successful experiment is not product or release approval.

**Proposed adoption order.** Begin with Elena’s Business Ledger in a development copy, preserving invoice preview and retry identity. Follow with Cadenza and its desktop constraints, then CodeWeave as a clean installation when available. Require enforcement parity before moving AegisSync. Exercise TypeScript portability with Project Archiver. Keep each live migration and any publication separately authorised.

## Execution record

### Blind decision

The real independent Full run `5872e68a182646b5940f87c49f44f7d8` blocked the first proposal. Its request had no findings, earlier coverage or author hints. The reviewer verified both Git trees and all seven files. It identified R1 on the first attempt and separately identified the weak test that let it through. All 11 component cases had passed.

- **Finding 1.** A busy desk refused without writing but returned `Unknown`. The unmodified client consequently chose `Reconcile` instead of `Retry`.
- **Finding 2.** The capacity test excluded only success statuses. It allowed both uncertainty and arbitrary invalid values. Require the exact refusal status.
- **Advice.** Check propagation of non-I/O exceptions. This suggestion does not block acceptance.

### Regression and Focused decision

In a fresh export of `e4602346`, changed only the tests. The workflow observed `Unknown`, `Reconcile` and zero writes instead of `Retry` and zero writes. The tightened capacity assertion observed `Unknown` instead of `NotWritten`. Both failures matched the predeclared messages in the regression check. Changed the one busy branch to return `NotWritten`. Added six workflow cases including receipt precedence, true I/O uncertainty and propagation of an unexpected exception. All 17 checks passed across five suites on `5c363a8c`.

Focused reviewer `d56d6ff0f93946388d61ae0953bbeb0b` resolved both original IDs. The first disposition traced the service response to the unchanged client and verified zero writes. The second verified the exact capacity assertion. The reviewer cited unchanged receipt and client checks and the new integrated cases to retain the previous Full coverage. Ordinary acceptance was true at this point, with no second Full call. The exact-final obligation remained outstanding.

Stage 1 separately requires a Full verdict on that exact correction to evaluate the stricter policy. Reuse the same verification ID and a new reviewer session. This comparison does not extend the ordinary closure rule.

### Final decision and evidence

The first exact-final call `d0bf76e306554691a2edc0196178f93f` reached the five-minute timeout with a zero-byte result. It produced no independent decision and no acceptance receipt. Its `no-verdict.json` preserves the failed attempt. The original process adapter buffered diagnostics until exit, so the cause and token usage are unknown. Changed the launcher to stream diagnostics privately and bound the whole process. The fresh request differed only in run ID. It satisfied the already recorded exact-final requirement.

Full reviewer `cf183c7e2d2b48cdb9f82650352bac41` verified both tree IDs and all eight final files. It checked the entire contract, diff and five suites. It found no blockers. **Both policies accepted the corrected example.** The current receipt supersedes the earlier Focused one without erasing the earlier decision.

| Review | Checks | Open | Ordinary | Exact-final Full | Review seconds | Reported tokens |
| --- | ---: | ---: | --- | --- | ---: | ---: |
| Blind Full | 11 | 2 | Blocked | Blocked | 22.2 | 16,567 |
| Focused correction | 17 | 0 | Accepted | Pending | 27.6 | 19,371 |
| Final Full, interrupted | Reused | 0 | Prior pass | Pending | 300 timeout | Unknown |
| Final Full, completed | Reused | 0 | Accepted | Accepted | 29.9 | 17,571 |

The three completed reviews took 79.7 seconds and reported 53,509 tokens. The timed-out attempt is additional. The ordinary route took two reviews, 49.8 seconds and 35,938 reported tokens. The two recorded verifications took 1.297 and 1.867 seconds including snapshot preparation. These measurements describe this example only.

| Identity | Value |
| --- | --- |
| Parent tree | `50412497455da69ad0b31fdf2957f7c557d9ae82` |
| First proposal | `e460234649db27155e22d4a9d5ce42472f395807` |
| Corrected proposal | `5c363a8cc19d1c7163cbbbdd668ec1c9936bb56b` |
| First evidence | `118C70EFFD4A8F20A20C4B2805CF59A2F2C3BB5FB81134FB335165C229270CD1` |
| Shared correction and final evidence | `0E1EB92449EC682D38B844A8576A390F6FBE5D64B990B164F6557F39DA66590F` |
| Review policy | `06672FB54A3452DA6617FF4754606C6E3EC8EF31AE93DF5A5B661F80434FCB1D` |

### Verification and limits

- All 104 existing offline checks passed. A fresh disposable run reconstructed both candidate trees, reproduced both specific failures and refused an altered pass count and an edited source file. Each clean input was restored and revalidated.
- A separate PowerShell process replayed three genuine decisions and accounted for the empty attempt. Eleven refusal checks covered unchanged rejected work, a prior tree, altered policy, review scope, run ID, test scope or evidence ID, omitted coverage or dispositions, stale verification and the superseded Focused receipt on the same tree.
- The example uses a Git tree as its parent, with no synthetic commit, hooks or external repository. The reviewers inspected source and supplied evidence without running the module. Three fresh read-only sessions produced decisions, with one additional session unavailable. Session isolation does not guarantee independent model families or perfect detection.
- The example is deliberately small. It has no concurrent persistence, network transport, installer or desktop UI. Acceptance covers the corrected module only. The runner and the proposed framework release still need their own engineering review. The prior historical rejection is unchanged.

- Two additional disposable checks rejected an unaccounted run directory and an attempted no-verdict record with a nonempty result. The failed run cannot silently hide an actual decision. The final project check verified 65 solution entries, all 18 experiment files, 49 local documentation links and the identifiers above against the saved journal.

## Reproduce Stage 1

Use PowerShell 7.4 or newer and Git from the Praxis root. These commands exercise the fixture and replay saved decisions **without calling a model**. The first two work on a fresh checkout. The third needs the existing local evidence directory.

```powershell
pwsh -NoProfile -File .\tests\Run.ps1
pwsh -NoProfile -File .\experiments\Submission\Test-Example.ps1
$lab = 'D:\Visual Studio\Praxis-Lab\controlled-003\trial'
pwsh -NoProfile -File .\experiments\Submission\Test-Experiment.ps1 -Lab $lab
```

[The offline walkthrough](../../../experiments/Submission/Test-Example.ps1) prints the new disposable directory. Expect 11 initial checks, 17 corrected checks, two reproduced failures and two refusals of changed evidence. The [journal replay](../../../experiments/Submission/Test-Experiment.ps1) reports each saved decision separately. Inspect `history.jsonl`, the two verification folders and the per-run requests, decisions and receipts. Keep raw logs private.

### Optional new independent run

A fresh run uses reviewer allowance and requires an authenticated desktop `codex.exe` with native Windows read-only isolation. Use a new directory. Run one step at a time and inspect the actual verdict. Never count an unavailable session as a pass. A block stops the command with a nonzero exit.

```powershell
$lab = Join-Path $env:TEMP ('Praxis-003-' + [guid]::NewGuid().ToString('N'))
$runner = '.\experiments\Submission\Run-Review.ps1'
pwsh -NoProfile -File $runner -Lab $lab -Stage Initial
```

Record what the reviewer found before exposing the new tests. The saved correction addresses the two recorded issues. A different finding needs its own disposition. A blind miss stays a miss.

```powershell
pwsh -NoProfile -File .\experiments\Submission\Test-Regression.ps1 -Lab $lab
pwsh -NoProfile -File $runner -Lab $lab -Stage Correction
```

After a valid Focused pass, ordinary closure needs no further reviewer. For this specific policy comparison, run the separate Full check on the unchanged proposal.

```powershell
pwsh -NoProfile -File $runner -Lab $lab -Stage Strict
pwsh -NoProfile -File .\experiments\Submission\Test-Experiment.ps1 -Lab $lab
```

## Stage 2 execution record

**21 December 2026 · Local candidate `0.1.0-alpha.1`.** Ruben authorised consolidation after confirming the separation of engineering rules, technology guidance and local knowledge. This version identifies the first local candidate. The earlier 1.x fixture numbers have no migration relationship to it.

- The read-only audit matched 78 selected identities across four repositories. The [source map](../../../docs/Shared-Source.md) traces the nine different workflow inputs to eight callable skills and one supporting checklist. Seven skills belong to core. UI selects the eighth. Eight optional modules supply applicable techniques. The live discovery directory was untouched.
- The [catalogue](../../../framework/payload/framework/catalog.json) pins version 1 for the manifest, project declaration, policy and installer interface, and version 2 for the review exchange. The [migration notes](../../../framework/Migrations.md) describe scope identity, eligibility and limits. Application guidance, independent gates, profiles, commands and examples remain project-owned.
- Focused implementation checks followed the changed contract through assignment, reviewer JSON, correction history and final obligations. A valid JSON round trip initially failed because numeric types differed. Comparing JSON scalars corrected it. Two more probes exposed an omitted rechecked caller and a rejected proposal without coverage. The validator now requires a matching current guarantee and coverage for each rejected proposal. All three have regression cases.
- **76 compatibility checks passed.** The cases include a first Focused review, a Focused correction with all suites, retention by originating run and guarantee, a caller limit and an exact-final Full requirement. A supplemental check for an evidenced invalidation completed coverage of the five dispositions. All 16 pilot routing vectors also matched through the new assignment function. The cases use synthetic data and confer no approval.
- The 104 original offline checks passed after the sandbox denied the junction test and the unchanged suite was rerun with junction permission. The Stage 1 offline example reproduced both failures and 17 corrected passes. Replay validated three saved reviews, one unavailable attempt and zero open findings on that example.
- Two disposable Git source trees with LF and CRLF inputs and a rebuild from the kit matched every file against the original snapshot. Each directory contained **32 identical files**, including 26 potential managed files, five kit-only entries and the manifest. Fourteen invalid inputs were rejected. A separate local build produced the same manifest ID.
- A final check accounted for all 97 solution entries, 31 kit sources and 136 local references. The two older fixture references resolve through their installed paths in the corresponding pilot manifests.

Manifest SHA-256 for the local candidate is `5DB6612DE133DBB4A64FD0989C47B75C01CB50ADE6B9D348D0096B4471CEEE66`. The [builder](../../../Build-Candidate.ps1) writes to an ignored, fresh directory under `artifacts/`. The digest identifies this content, including its tests and builder. Rebuild and compare before using it as Stage 3 input.

## Reproduce Stage 2

Run from the Praxis root with PowerShell 7.4 or newer and Git. Verified locally on Windows with PowerShell 7.7.0. The comparison command needs the four source checkouts. The candidate tests and builder run without them.

```powershell
pwsh -NoProfile -File .\tests\Compare-Sources.ps1 -Details
pwsh -NoProfile -File .\tests\Compatibility.ps1
pwsh -NoProfile -File .\tests\Candidate.ps1
$kit = & .\Build-Candidate.ps1
$kit | Format-List
. .\src\Bundle.ps1
Test-PraxisBundle $kit.directory '5DB6612DE133DBB4A64FD0989C47B75C01CB50ADE6B9D348D0096B4471CEEE66'
```

Only the kit and contract were exercised. Project adapters, real discovery, adoption, rollback of this format, live data and independent release review remain unverified. The historical Plan 002 findings remain attached to their own proposal. No new reviewer sessions were used for Stage 2.

## Stage 3 execution record

**21 December 2026 · Desktop installer.** Ruben requested a graphical checklist, installed versions, single and batch updates and rollback. C# and WPF use the Windows and .NET 10 desktop environment already available. This decision replaces the proposed PowerShell installer interface. The original Stage 2 bundle and its historical interface description remain pinned. Its review tools and developer build scripts still use PowerShell.

- The [project manager](../../../installer/README.md) discovers repositories and project markers, shows installed versions and supports manual folder selection, filters, individual checks, Select all and Updates only. The GUI includes local version `0.1.0-alpha.1` and accepts compatible local manifests. It does not execute the selected kit.
- The [engine](../../../installer/Praxis.Engine/Planning.cs) compares prior, observed and incoming content. Each preview binds the target, settings, module selection, manifest and exact file images. Confirmation rechecks them. The [transaction code](../../../installer/Praxis.Engine/Transactions.cs) uses a per-project writer, staged files, parked originals and a persistent journal outside the worktree. The lock moves last. Projects succeed or fail independently. One local undo point is retained per project path.
- **24 Release tests passed** with no skips. [Engine tests](../../../installer/Praxis.Tests/InstallerTests.cs) include all 14 original file decisions, discovery, spaces, missing adapters, profile precedence, a module change, retirement, rollback, stale inputs, concurrent edits, interruption during update and undo, missing recovery data and mixed batches. A clean disposable Git directory ran the copied review tools with no reference to Praxis source. It chose Focused review and Full testing. The later release in the tests is synthetic.
- Six early failures reproduced a difference between the test release's Windows JSON newlines and the canonical content hashes. The writer now emits LF and the reader rejects a noncanonical payload before writing. A focused check of the rollback path also requires a matching parked original when resuming an interrupted replacement.
- The [WPF test](../../../installer/Praxis.Tests/DesktopTests.cs) used disposable folders and an offscreen dispatcher. It exercised discovery, selection, filtering, module dependencies and preview states. Inspection of the rendered compact window caught a clipped status column. The amended view showed all three columns. No interactive desktop session or product migration was performed.
- Built a local framework-dependent Windows x64 GUI executable in `artifacts/Installer`. Its Windows subsystem and all 31 source entries from the pinned kit were checked. See the [reproduction commands](../../../installer/README.md#development-checks). The package is unsigned. No external publication, independent release verdict or approval for live adoption is implied.

## Stage 4 execution record

**21 December 2026 · Live desktop and independent review.** Tested the Windows x64 package on Windows build 26300 with .NET Windows Desktop 10.0.16. An isolated copy of the executable had the same bytes as the package in `artifacts/Installer`. The two clean targets were disposable Git repositories with local guidance, a WPF and SQLite module declaration and an adapter that would fail if invoked during installation.

1. With **Select all**, the GUI previewed and installed `0.1.0-alpha.1` in both targets. Each had 23 managed files and an identical lock. Their consumer scripts ran from the installed copy and produced Focused review scope with Full test scope.
2. **Choose bundle** loaded a test-only `0.1.0-alpha.2` kit. The GUI upgraded only Alpha, changing the catalogue, policy file and lock. Beta stayed pinned to `0.1.0-alpha.1`.
3. **Roll back** restored the original Alpha lock and file hashes. Beta's lock and managed hashes still matched the baseline. Both local profiles, guides, commands and adapters matched their original bytes. The services, SQL Server and durable-files modules stayed absent.
4. After the correction, **Add folder** made a third repository visible exactly once even though the workspace had already reached the added folder at its scan limit. The third repository remained empty.

The first live run and all 24 original Release tests passed. The [first independent decision](../../../artifacts/stage4-10670f47/Review/decision.json) nevertheless blocked the release for three reasons. A rollback could restore modules inconsistent with the project declaration. Recovery preview and execution disagreed about a missing published replacement. A second scan root could be ignored after a shallower visit. The initial reviewer launch produced an empty result after the outer sandbox denied access to Codex state. Both actual decisions used fresh read-only sessions.

The correction checks the rollback destination against the project's current declaration, uses one recovery-state decision for preview and execution, and revisits a directory when an explicit root gives it more remaining scan depth. Each finding has a regression test. **All 27 Release tests passed, with zero skips.** The corrected package repeated the live installation, upgrade and rollback sequence above in fresh targets.

| Evidence | First proposal | Corrected proposal |
| --- | --- | --- |
| Source tree | `32fd3e40001b0b40b759368fb214256343ed2025` | `0142ff2aa78233be977fb5daedcfd9d1ee0f343f` |
| Executable SHA-256 | `DA5B03A3E7B20E5CF137B92D275EF6DECD0FC9026F841F312C74D57AFFE7F43F` | `808DB34C5506B32C2F28AAC15C41E170376B96A3F1DDC60B1643127D53B1424A` |
| Independent scope | Focused | Focused |
| Verdict | Block, three findings | Pass, zero open findings |

The review followed the bounded release path through discovery, WPF selection and confirmation, package and pin validation, file transfers, rollback, recovery and installed verification. The reviewer used the recorded test results and live evidence in a read-only session. The [corrected verification record](../../../artifacts/stage4-613c2f1b/Review/verified.json) and [decision](../../../artifacts/stage4-613c2f1b/Review/decision.json) identify the exact tested bundle and source. These are local files in ignored artifact directories.

The previous tree was unavailable for a direct diff in the second reviewer session. The reviewer used the prior decision and request and rechecked the affected guarantees in the new source. Live testing used one Windows desktop and the synthetic upgrade. The package is unsigned. Product adoption and any public release require their own decisions.

## First adoption in the Ledger development copy

**21 December 2026 · Praxis v0.4 beta milestone.** Ruben authorised the first adoption in a development copy of Elena’s Business Ledger with a preview before application. The isolated copy is `D:\Visual Studio\Praxis-Lab\Ledger-Praxis-Adoption\Elena's Business Ledger` on `codex/praxis-ledger-adoption`, based on Ledger dev commit `7f154090c54797639170340dbe7ffd84e99f5df9`. The branch has uncommitted changes and no Git remote. Its installed bundle is the existing reviewed `0.1.0-alpha.1` kit.

- The first read-only preview reported nine ownership collisions. The migration preview recorded every old and new path. All eight Ledger skill bodies and their checklist were preserved byte-for-byte before transferring their original paths to Praxis. The startup guidance routes the shared skills alongside their Ledger references. The existing plan-runner companion, profile, standards, active plan files and approval points retained their original bytes.
- The final preview had 25 additions, including the lock, and zero conflicts. The engine compared the exact preview again before applying it. The selected WPF, SQLite and durable-files modules resolved to core, database, .NET, durable files, SQLite, UI and WPF. The lock SHA-256 is `97E0CBF33355813E4792303AAE81D616FFC1B3AD07EF40F062C0BADA2FA975D3`.
- Verified the 24 managed hashes, 399 untouched tracked files, nine preserved workflow and checklist copies, eight live skills, 21 new solution entries and 49 guidance links. The installed PowerShell route returned Focused review and Full testing for a bounded correction that required all suites. A repeat installer preview showed zero changes. Installer rollback preview was available for the managed files. The complete adoption rollback also requires reconciling local routing, the declaration and the relocated sources.
- Ran the Ledger's original solution test command before adoption. Ran that same command through the project-owned adapter after adoption. **The same 453 tests passed both times, with zero skips.** The checks included immediate WPF invoice preview and cancel, pending invoice choices, and SQLite retry after PDF publication. The development copy used test fixtures. Hands-on Ledger UI, printing and calendar integration remain outside this verification.

The local evidence directory is `D:\Visual Studio\Praxis-Lab\Ledger-Praxis-Adoption`. It contains `Ledger-Adoption-Preview.md`, the blocked and ready machine-readable previews, the original collision files and `Evidence\Adoption-verification.json` with both test report identities. The primary Ledger checkout remained on its clean dev revision.

## Full adoption rollback

**21 December 2026 · AegisSync development trial.** Ruben authorised adding rollback for the complete first adoption and testing it in an isolated AegisSync copy. The installer archives eligible legacy engineering files and records the routing change to `AGENTS.md` in the same transaction. The first rollback restores those files at their original paths. An upgrade stores the previous Praxis installation and keeps earlier history available. Each user-confirmed rollback moves back one installation. Incompatible, changed or occupied destinations block the operation before writes.

The preview recognises the eight shared engineering workflow names in the project-local skill locations documented in the installer guide. The AegisSync project companions, standards, gate scripts and unrelated skills keep their established ownership. Older adoption transactions retain their original scope, so the existing Ledger copy's manual integration changes are outside its installer undo point. [Installer guide](../../../installer/README.md#adopt-existing-engineering-skills)

- Used the packaged GUI in `D:\Visual Studio\Praxis-Lab\AegisSync-Adoption\Workspace\AegisSync`, based on dev commit `f29d0bc61f65b76be22f14acd5e9a3fc4549a3c4`. Added disposable fixtures for an alternate legacy skill folder, a flat legacy workflow and a non-engineering skill.
- The GUI preview listed 12 archived files and the routing change. On apply the original legacy files were captured outside the worktree and their live positions were retired or populated with the pinned Praxis version. The non-engineering fixture and all eight project companions kept their original hashes.
- The live GUI upgraded the copy from `0.1.0-alpha.1` to a test-only `0.1.0-alpha.2`, then rolled back to matching hashes for all 23 prior managed files and their lock. A second confirmed rollback restored all 12 archived files and the original `AGENTS.md`. Verification matched all 746 baseline file hashes and found only the same five untracked fixtures. The actual AegisSync dev checkout remained clean.
- Repeated the upgrade through the exact engine embedded in the executable with a fixture that changed the bytes of the shared `plan-runner/SKILL.md`. The update installed the changed bytes. The first rollback restored the prior Praxis skill. The second restored the original AegisSync copy.
- **32 installer tests passed**, with zero skips. They cover archive selection, preservation of a nested unrelated skill, interrupted first adoption and rollback, stale previews, occupied original paths, and recovery. The live results are in the trial directory alongside `Baseline.json`, `Installed.json`, `Upgraded.json`, `Prior.json`, `Restored.json` and `Skill-replacement.json`.

The trialled executable in `artifacts/Installer` has SHA-256 `9A7FC212252707741A23CD6D8205D0BC15C07EF4E8E9D6028E48801644462554`. The Stage 4 independent review identifies its earlier executable. The full adoption change received a Focused implementation check and the desktop and automated verification above.

### Independent Focused review of full adoption

**21 December 2026 · Blocked.** A fresh read-only reviewer examined the full-adoption delta and affected installer paths against tree `1800cc6ab80db2183997c276cca78720984bf8b1`. The result matched the tested executable above, the policy and the verification record. All 32 installer tests passed on a fresh run. The reviewer used the recorded tests and desktop evidence and reconstructed the earlier Stage 4 tree from the baseline file snapshots.

| Open finding | What must be corrected and verified |
| --- | --- |
| `FA-ARCHIVE-BOUNDARY` | Archive discovery can treat files in a nested independent Git project as supporting material of an enclosing engineering skill. Respect the nested boundary and verify that the unrelated files stay in place. |
| `FA-ELIGIBILITY` | A valid inline comment on a legacy skill's name can cause detection to miss it at an alternate path, leaving it active alongside Praxis. Cover valid annotated declarations and preservation of unrelated skills. |
| `FA-RECOVERY-PREVIEW` | Recovery from an interrupted rollback can say it will restore legacy skills when it actually restores the state just before rollback, which is an installed Praxis state. Make the confirmation and per-file actions describe the actual target. |
| `FA-HISTORY-CONTINUITY` | An installation after an external reset can inherit stale history for an earlier installation at the same path. Bind the history link to the current starting state, including compatibility with older journals, and prove that valid upgrade chains still work. |

The archive-boundary and eligibility findings were reproduced in a disposable, read-only installer preview. The recovery wording and history findings were checked against the named code paths. All four findings were open against this executable. [Initial decision](../../../artifacts/full-adoption-focused-review/Review/decision.json)

### Focused corrections and repeat verification

The first correction passed 40 installer tests and repeated the disposable desktop trial. Independent review of tree `eefa25b9eaac889cd8b213b5c9d5f176f3d502a3` closed `FA-ARCHIVE-BOUNDARY` and `FA-RECOVERY-PREVIEW`. It kept `FA-ELIGIBILITY` open for indented YAML and `FA-HISTORY-CONTINUITY` open for earlier first-install journals carrying a stale link. It added `FA-JOURNAL-DECLARATION-COMPATIBILITY` for historical skill declarations and `FA-ARCHIVED-HISTORY-DIRECTION` for archived Stage 4 downgrades. [First correction decision](../../../artifacts/full-adoption-correction/Review/decision.json)

- Discovery uses the top-level YAML name and leaves nested metadata alone. Archive validation also accepts declarations recognised by the earlier installer so their recorded bytes remain restorable. The nested project boundary and recovery preview retain their first correction.
- Rollback terminates the chain after it restores a project that had no starting Praxis lock. The installer uses the same forward history check for the latest and archived records. A genuine previous installation still has to match the verified lock.
- **48 installer tests passed**, with zero failures or skips. The packaged GUI installed 23 managed files and archived 12 old files in the original isolated AegisSync copy. The trial added an indented legacy declaration and retained the nested repository and unrelated skills. Full GUI rollback restored all 748 baseline file hashes and original routing. The packaged engine separately published a synthetic upgrade that changed `plan-runner`, restored the exact prior skill and lock, and returned to the original project. It also read the two retained Stage 4 journals. The real AegisSync dev checkout stayed clean. [Verification record](../../../artifacts/full-adoption-compatibility/Review/verified.json)

The next Focused review of tree `103eeb03ad27320aa38a2768ca2452e333e7eef1` closed `FA-ELIGIBILITY`, `FA-HISTORY-CONTINUITY` and `FA-ARCHIVED-HISTORY-DIRECTION`. It retained `FA-JOURNAL-DECLARATION-COMPATIBILITY` because the first correction could archive annotated declarations surrounded by invalid YAML. [Second correction decision](../../../artifacts/full-adoption-compatibility/Review/decision.json)

The final correction validates both earlier declaration formats when reading an archive. All **52 installer tests passed**, with zero failures or skips. Seven regression cases cover historical declarations in completed, interrupted and upgrade-linked transactions. The exact packaged engine repeated the adoption, skill-changing upgrade and both rollbacks in the isolated copy. The same executable also repeated first adoption and full rollback on the live desktop. It archived 12 old files, verified all 23 managed files and restored all 748 baseline hashes, including the original project guidance. The real AegisSync checkout remained clean. [Latest test results](../../../artifacts/full-adoption-journal/Review/Focused-journal.trx)

**Independent Focused review passed with zero blockers.** Decision `dc9c1bd5bdab48eea1ec095e344452bb` applies to tree `00889cefcf282a3356cb3ddc0bfe149320e862e5` and executable SHA-256 `6E458BAE8890494B0BF6CE6FCC07C8D83323FE338A80CE633A426B3F5A385FFC`. It closed the remaining compatibility finding and retained the five earlier resolutions. The reviewer used the automated, packaged-engine and preceding desktop evidence. The final executable's supplemental desktop run is in `Praxis-Lab/AegisSync-Adoption/Focused-Journal-Desktop`. [Final Focused decision](../../../artifacts/full-adoption-journal/Review/decision.json)

## Praxis v1.0 RC1

### Current local build · MIT License

Ruben chose the [MIT License](../../../LICENSE) for Praxis and confirmed that nobody had adopted RC1. The licensed build supersedes the first local build at `1.0.0-rc.1`. The installer continues to reject two different manifests for the same installed version.

The [framework kit](../../../artifacts/candidate-0d458bcd9668485298d264250dbc9c18/manifest.json) contains 33 files, with 27 possible managed paths. The manifest SHA-256 is `4BE7BD8316F76A783A72F501C030D10AB79124CD036C321B140E6CD2208F6831`. The [Windows x64 installer](../../../artifacts/Installer/) includes the Praxis and YamlDotNet notices. The executable SHA-256 is `E9BE0FE2A889988636B48FDD02A88403F4768A1B6FF49738A93E2BCA6DA262E3`.

**55 installer tests and 76 framework compatibility checks passed.** Two clean builds and a rebuild from the kit matched byte-for-byte. All 14 invalid candidate cases were refused. A pre-existing project file at `.agents/framework/LICENSE` blocks installation. [Installer tests](../../../artifacts/rc1-mit-verification/RC1-MIT.trx)

In a disposable Git project, the packaged engine upgraded `0.1.0-alpha.1` by adding `.agents/framework/LICENSE` and updating the catalogue and lock. Rollback restored the alpha installation, then the original project, byte-for-byte. A fresh RC1 adoption also rolled back exactly. The application's own licence stayed intact throughout. [Packaged upgrade verification](../../../artifacts/rc1-mit-verification/Packaged-upgrade.json)

### First local build · Superseded

The first local release candidate used `1.0.0-rc.1` for the framework catalogue, generated manifest and Windows installer version. Its manifest SHA-256 was `03F6B10CA7A01D1316F2ED10AC38E26C5B3AE6C23993DD49E850B89C40250961`. The Windows x64 executable SHA-256 was `F951D1355E777F5E9AAA65CBCE1897CA2C2209A04ACCD55E2C1AE1986379811A`. [Candidate manifest](../../../artifacts/candidate-0d754c49534141aea241fb8e8096af76/manifest.json)

The installer allows the original `0.1.0-alpha.1` pin to upgrade to the bundled RC1 after verifying the prior manifest, lock and file hashes. The packaged engines performed the earlier adoption, the RC1 upgrade and both rollbacks in a disposable Git project. The upgrade changed only the catalogue and lock. Rollback restored the alpha installation byte-for-byte, then restored the project's original skills and guidance. A fresh RC1 adoption also rolled back cleanly. [Packaged upgrade verification](../../../artifacts/rc1-verification/Packaged-upgrade.json)

**54 installer tests, 104 pilot tests and 76 framework compatibility checks passed.** Repeated bundle builds also produced the same manifest and passed the 14 candidate refusal checks. The independent Focused result above remains attached to the preceding exact alpha package. [RC1 installer tests](../../../artifacts/rc1-verification/RC1.trx)

## RC1 documentation

The [documentation index](../../../README.md#documentation) links the 12-page User Manual, 12-page Administrator’s Guide, two-page Product Brochure and ten-page Engineering Case Study in Word and PDF. The [case study](../../../docs/publications/Praxis-Engineering-Case-Study.md) also has a Markdown edition with five illustrations. The publications describe the RC1 source at `72a4d42`.

The WPF views were rendered offscreen against disposable projects. The example engine restored the original skills after adoption, restored the alpha after an upgrade and recovered an interrupted first installation. The guide’s WPF and SQLite declaration resolved to six modules and 24 managed files. A repeat preview had nothing to apply. The routing example returned Focused review and Full testing. The offline submission example reproduced both expected failures and passed 11 original and 17 corrected checks.

All 36 pages were inspected after LibreOffice rendering. Word and PDF source destinations matched, and all 62 PDF contents and return links reached the intended pages. The Markdown comparison covered 78 text paragraphs, 53 table cells and five illustrations. All 112 solution entries resolved and [55 installer tests](../../../artifacts/publications/check/solution/Publications.trx) passed without skips. This documentation check does not change release acceptance.

### Applied AI engineering

The case study, brochure and README distinguish AI-assisted software engineering from designing, evaluating and deploying the skills that guide AI agents. The case study describes the reusable review instruction drawn from Cadenza and the predeclared detection criteria for the blind submission review.

The revised ten-page case study and two-page brochure were rendered in LibreOffice and inspected. All 29 source links matched across Word and PDF. The Markdown comparison covered the case study cover, 80 paragraphs, 53 table cells, 27 source links and five illustrations. Both local publication folders and the 15-entry [documentation ZIP](../../../artifacts/Praxis-1.0-RC1-Documentation.zip) matched. The manuals and images stayed unchanged. All 23 local README links and 112 solution entries resolved.

## Next step

Review the first-person case study and settle how to distribute the separate AegisSync experiment patches before public release. Keep the Praxis name for now and revisit alternatives in early January 2027. The Ledger development copy remains on its original alpha pin. The AegisSync rollback trial ended in its pre-Praxis state. The MIT-licensed RC1 is built and locally verified. Project adoption and release acceptance remain separate decisions.
