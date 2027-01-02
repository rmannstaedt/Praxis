# 005 · Praxis code quality and versioned skill delivery

**24 December 2026 · Implementation complete · Local candidate verified.**

## Outcome

Make complexity, dead code and duplication explicit in every applicable Praxis code review. Apply the checks to the **whole maintained Praxis codebase**, resolve the existing issues in this effort and leave repeatable checks in place. Deliver the revised skills as one coherent framework kit that Praxis Manager can install, upgrade and reverse.

Ruben chose one complete introduction. The checkpoints below order the work within **one implementation and acceptance cycle**. No release between checkpoints, changed-lines-only baseline, allowance for old violations, gradual tightening or backlog of known fixes. A genuine outstanding issue keeps this plan open. After authorisation, continue through passing checkpoints without waiting for routine approvals.

This work is independent of Agent Teams. It needs no new agents, test-author role, coordinator or mutation testing. [Plan 004](004-praxis-manager.md) retains its Windows registration, Stage 6, publication and release obligations. Leave its recorded packages and evidence intact. Coordinate any concurrent edits to Manager before starting. Keep all application repositories, user settings, existing installations and global skills untouched. No release, live desktop use, project adoption, commit, tag, push or publication is authorised by this plan.

## Starting evidence

The clean planning checkout was `dev` at `d438f391e00ecae004f6cd2582c3604bdb07d936`. The [project verifier](../../../tools/project/Verify-Praxis.ps1) passed Pin for the separate `1.0.0-rc.1` development installation, 23 files and eight skills. All eight entry points matched the kit source and local 1.5.0 candidate byte for byte. The [catalogue](../../../framework/payload/framework/catalog.json) assigns seven to core, including architecture-review, and one to UI.

The [checklist](../../../framework/payload/skills/code-review/references/code-review-checks.md) already asks about affected behaviour, decision ownership, consumers and proof. [Architecture Review](../../../framework/payload/skills/architecture-review/SKILL.md) examines duplicated policy. The [current build](../../../installer/Directory.Build.props) treats warnings as errors, but the project has no explicit complexity or clone check. A disposable C# control compiled two identical methods of complexity 27 and an unused private method without warnings. A second return after an unconditional return triggered CS0162. Opting into CA1502 and IDE0051 detected both complex methods and the unused member.

### Size of the first pass

An offline Release build of the three projects in a temporary Git export found these **12 distinct CA1502 diagnostics**. Numbers are cyclomatic complexity. They identify work to investigate and do not establish twelve behavioural defects.

| Source under `installer/` | Methods and scores | Behaviour to protect |
| --- | --- | --- |
| [Engine planning](../../../installer/Praxis.Engine/Planning.cs) | Plan 63, Undo 35, Inspect 34 | Preview identity, module choices, downgrade, conflicts, history |
| [Integration routes](../../../installer/Praxis.Engine/IntegrationRoutes.cs) | InspectDirectory 52 | Competing commands, references and ownership across clients |
| [Main window](../../../installer/Praxis.Installer/MainWindow.xaml.cs) | ReadProjectsAsync 50, UpdateDetails 32 | Cancellation, partial scans, selection and pending edits |
| [Review window](../../../installer/Praxis.Installer/ReviewWindow.xaml.cs) | Prepare 36 | Truthful confirmation, recovery target and discard warnings |
| [Bundle](../../../installer/Praxis.Engine/Bundle.cs) | Constructor 34 | Exact allowed contents, module and schema checks |
| [Transactions](../../../installer/Praxis.Engine/Transactions.cs) | Publish 34, ValidateTransition 26 | Ordering, interruptions, recovery, rollback and old locks |
| [Discovery](../../../installer/Praxis.Engine/Projects.cs) and [checkout](../../../installer/Praxis.Engine/Checkout.cs) | Discover 32, Inspect 26 | Directory boundaries, worktree identity and incomplete inventory |

To reproduce the estimate, export the recorded revision to a fresh temporary directory. In that copy alone, set root `.editorconfig` severities for `CA1502` and `IDE0051` to `warning` under `[*.cs]`. Use cached packages with an empty offline package source. Run `dotnet build installer/Praxis.Tests/Praxis.Tests.csproj -c Release -p:EnforceCodeStyleInBuild=true -p:TreatWarningsAsErrors=false`. SDK 11.0.101 targeting .NET 10 reported 12 warnings, no errors and no IDE0051 findings. The temporary override collected diagnostics across all three projects in one run. Keep the normal warnings-as-errors policy for verification. The advisory reporting design below replaces this temporary collection method. This estimate does not cover duplication, all unused paths or PowerShell. No application tests or acceptance review ran for this plan.

## How a skill reaches a project

~~~text
framework/payload/skills/architecture-review/SKILL.md
  + shared standards, modules, tools and catalogue
  → Build-Candidate.ps1 → verified manifest and complete kit
  → retained version → Manager · Choose bundle → Review changes → Apply
  → selected project's managed skills, shared files and lock
~~~

Edit the [shared skill source](../../../framework/payload/skills/architecture-review/SKILL.md). [Praxis’s own installed copy](../../../.agents/skills/architecture-review/SKILL.md) governs development and stays pinned. Follow the [development pin procedure](../../Verification.md#development-framework-pin) for a separately approved replacement. Preserve project companions, guidance, local adapters and declarations. After adoption, a fresh session in the project can use the revised review instructions. Automated checks require that project’s own verification adapter. Manager never runs the adapter. Keep Praxis-specific tools in `tools/project/` outside the kit. Configuring another project’s automated checks is a separate change to that project.

Git retains committed source revisions. The [builder](../../../Build-Candidate.ps1) produces a new ignored `artifacts/candidate-…` folder. [Manager](../../../installer/README.md) registers the local manifest path, version and independently verified digest in `%LOCALAPPDATA%\Praxis\Manager\workspaces.json`. It reopens that path on selection. A registration, a project lock and private rollback history each serve a different purpose. None archives all releases.

**Compatibility risk.** [The engine project](../../../installer/Praxis.Engine/Praxis.Engine.csproj) embeds the editable inputs alongside a fixed manifest. Changing one input can break a rebuilt Manager. [Bundle.SupportedVersion](../../../installer/Praxis.Engine/Bundle.cs) currently takes its lower bound from the embedded version. [Pin.Read](../../../installer/Praxis.Engine/Installation.cs) uses the same bound. Simply rebundling a newer version could strand existing 1.5.0 projects. [KitRegistration](../../../installer/Praxis.Installer/KitRegistration.cs) also rejects a saved registration for the built-in version.

### Proposed decisions for Ruben

- **Release unit.** Retain complete immutable framework kits with per-file hashes. Use the manifests to identify which releases changed a skill or its checklist. Keep the existing module selection and one coherent pin per project. Mixing versions of individual skills would require a separate compatibility design.
- **Version and storage.** Propose `1.6.0` for this compatible addition, subject to availability and [migration rules](../../../framework/Migrations.md). Keep the exact 1.5.0 kit embedded for this work and deliver the new kit via existing import. Retain 1.5.0 and each subsequent approved kit in `kits/<version>/` with a small `kits/index.json` under version control. Keep retired releases available for historical comparison. Inventory earlier verifiable kits separately and distinguish them from releases Manager can install. Record missing historical bytes explicitly. The verified 1.5.0 kit is 33 files, 91,343 bytes. The kit store is outside live discovery and the builder’s input tree. For deployment use a stable local copy independent of branch switches, backed up with its trusted digest. Manager need not acquire a new repository UI.
- **Quality settings.** Ruben requires a configurable advisory threshold. Start with **25** for C# and provisionally for PowerShell, configured separately in Praxis and applied to production and test code. A higher score prompts investigation. A method above the threshold may stay intact when it is the clearest sound design. Keep the numbers out of the shared rules.

Ruben owns the release unit and store for A and D, the version for C and D and the proposed starting values for B and C. The advisory nature of the threshold is settled. The skill and quality work can proceed with the original 1.5.0 kit preserved in an isolated build if a permanent archive location is still undecided. Escalate a change in product behaviour, supported history, compatibility, new enduring dependency or distribution rights before depending on it. Routine method boundaries, test names and report formatting remain engineering decisions.

## How to assess the findings

### Cyclomatic complexity

Compare the existing method with a plausible simplification across the **whole operation**, including the caller and any proposed helpers. Can a reader more easily see who owns each decision, how state changes, what happens on failure and which paths the tests cover? Weigh reduced nesting and clearer responsibilities against extra navigation, flags, shared mutable state and hidden ordering. Examine cancellation, transactions, recovery and conflicting states even below the threshold.

Refactor when the change makes the operation easier to understand, test or change safely. Keep a cohesive method together when extraction would obscure those guarantees. Record the alternative considered, the trade-off, the decision and supporting tests. For example, when reviewing `Plan` at 63, compare isolating the release selection rules with keeping their prerequisites visible beside the move and downgrade decisions. A smaller score alone cannot justify a split.

### Code duplication

Ask which rule would have to change in both places and what could change between executions. A pair of sites can fit more than one category. Assess the rule and the need for each invocation separately.

| Category | How to recognise it | What to do |
| --- | --- | --- |
| **Duplicated implementation** | Substantially identical blocks, including copies with renamed variables. | Compare inputs, effects, failure paths and reasons to change. Extract a shared operation when that clarifies the contract. Keep unrelated behaviours separate when their resemblance is incidental. |
| **Duplicated knowledge** | Multiple places independently decide the same rule, even with no matching lines. Ask whether changing one could leave another enforcing yesterday’s rule. | Prioritise this risk. Trace each decision to its authority and consumers. Centralise the rule where practical. Where implementations must remain separate, use one explicit contract and shared boundary cases to expose drift. |
| **Intentional repetition** | The same rule protects different points in time, trust boundaries or state transitions. | Preserve every necessary check. Share the rule where safe, re-read current state at each boundary and demonstrate what would go wrong if a check were omitted. |

In Praxis, [kit validation](../../../installer/Praxis.Engine/Bundle.cs) and [lock reading](../../../installer/Praxis.Engine/Installation.cs) both use `Bundle.SupportedVersion`. One policy serves two callers. In [`Execute`](../../../installer/Praxis.Engine/Transactions.cs), the checkout may change while waiting for the writer reservation. Validating the preview again after the wait protects against a stale decision. Reusing the earlier result would lose that protection.

## One implementation cycle

### A · Protect existing installations and establish the inventory

**Start after authorisation.** Read the [handover](../../../Praxis-Handover.md), [instructions](../../../AGENTS.md), current plans and profile. Record HEAD, uncommitted inputs and effective rules. Run Pin and the current All suite before edits. Preserve failures and changes since the estimate. Work in Praxis and disposable Git targets only.

1. Rebuild the unmodified 1.5.0 kit from the recorded revision in isolation. Require SHA-256 `5476DAA0326B6F40709A23679C817D98D8FDD9F6A681EBF5BCD143016238EE4B` for its manifest. Verify every file with [Test-PraxisBundle](../../../src/Bundle.ps1). Stop on a mismatch. Preserve the package, its evidence and a matching test installation with history before changing shared inputs.
2. For the proposed store, keep `kits/1.5.0/` canonical with explicit LF preservation in `.gitattributes`. Embed only this verified inventory under the existing logical resource names. Check [Default.manifest.json](../../../installer/Praxis.Engine/Default.manifest.json) against the frozen manifest. Verify a clean build offline with no ignored artefacts. A changed candidate skill must leave the included bytes unchanged. Reject a missing or altered embedded file. Never silently raise the compatibility floor.
3. Inventory all maintained C#, XAML, PowerShell, setup, build, review, verification and test sources, including new files. Cover cross-file and cross-project duplication. Review historical harness code where maintained. Classify generated output, archived kits, the development pin, vendored code and deliberately faulty historical fixtures separately. Verify their identity and purpose. Never rewrite a historical defect to improve a metric. Reconcile every source path against the inventory and fail on an unexplained omission.

**Exit.** A disposable project pinned to 1.5.0 still opens. Attach the inventory, original checks, manifest comparison and clean-build proof. A failed isolation check stops changes to kit inputs.

### B · Add and prove the checks

After A passes, use the existing project-owned adapter, a proposed `tools/project/Test-CodeQuality.ps1` and `tests/CodeQuality.ps1`. Add `-Suite Quality` and include it in `All` after Pin. Keep Pin bootstrap independent of the new tools. Store the rules and tool versions in the repository. Prefer SDK and parser support. Pin any approved extra tools locally with reproducible restore and documented licence. Do not silently install global tools.

| Check | Proposed implementation and proof |
| --- | --- |
| Complexity and lint | Enable IDE0051 and build-time style analysis while preserving compiler, nullable and existing build checks in `installer/.editorconfig` and `installer/Directory.Build.props`. Collect CA1502 as an advisory in the Quality report without promoting it to an error or disabling warnings as errors globally. Parse maintained PowerShell scripts and functions with the PowerShell AST. Document branch counting and nested functions. For each language, report the effective threshold, test 25 and 26, then change the threshold in a fixture and verify the signal moves. Prove a complexity advisory alone leaves the build successful and an unrelated compiler warning still fails it. |
| Dead code | Detect unreachable statements, unused private members, stale branches, orphan functions, resources and redundant configuration. Include a deliberately unused method and unreachable return. Trace XAML, event wiring, reflection, serialisation, entry points, dot-sourcing, exported commands and compatibility readers before removal. Preserve `ReviewItem.HasFiles` because [the view](../../../installer/Praxis.Installer/ReviewWindow.xaml) reads it. Unexecuted code alone proves nothing about reachability. |
| Duplicated implementation | Run a versioned clone detector over maintained C# and PowerShell with language-specific tokenisation. Start at 50 significant tokens. Test both sides of that setting, exact copies, renamed locals and unrelated lookalikes. Report both locations for assessment. A match alone never requires extraction. |
| Duplicated knowledge | Review decision owners and consumers even with zero clone matches. Use a fixture with two differently expressed release eligibility rules. Demonstrate drift at the minimum supported version, then agreement below, at and above it after repair. Record the manual coverage and its limits. |
| Intentional repetition | Exercise an already stale preview, a checkout that changes during the reservation wait and an unchanged checkout. Prove early refusal, refusal before publication after the change, and normal success respectively. A shared implementation must still read fresh state at both checks. |
| Dependencies and coverage | Check direct and resolved transitive dependencies against the declared build and assembly boundaries. Verify a clean restore and build, required checks and actual inputs. Exercise restore separately from the offline suite. Test a forbidden project edge, an omitted source and an unavailable analyser. Cover setup and XAML with applicable build checks and explicit review where no reliable automated check exists. |

First capture the full inventory in a disposable diagnostic run so an early compiler failure cannot conceal later findings. Record rule, location, owner, observed consequence, tool/version, scope, command, status and evidence for each finding. Keep the report outside the scanned sources, for example `artifacts/quality/005/<run>/`. Sort results deterministically. Missing tools, parsing failures, empty inputs, stale reports or skipped required checks leave verification incomplete. For advisory examples, verify the expected signal and location. For enforced checks, prove that defective examples fail for the expected reason and corrected controls pass.

**Exit.** Obtain reproducible findings on old and new code and positive and negative controls for each automated check. Distinguish advisory results from verification failures. The temporary diagnostic mode cannot grant acceptance.

### C · Repair the whole inventory and update the shared framework

Start with the complete report from B. Keep individual fixes traceable to that report.

1. Reproduce each confirmed defect with a failing regression before repairing it. For behaviour-preserving work, capture existing outcomes with characterisation tests first. Cover cancellation, conflicts, mixed batches, stale previews, restart and exact rollback. Keep the two preview checks across the lock wait. Exercise a checkout change between them using [the existing reservation tests](../../../installer/Praxis.Tests/InstallationContractTests.cs).
2. Assess all twelve measured cases and everything the wider scan finds using the criteria above. For each complexity finding, record why the chosen design is clearer or safer. For duplication, record the category or categories, responsible rule and evidence for sharing or retaining each use. Consider separating scanning from selection reconciliation or confirmation text from operation eligibility where that reduces complexity. Preserve execution order and failure behaviour. Resolve confirmed problems in this cycle. Check the original caller, a failure case and a neighbouring success after each repair.
3. Update [standards](../../../framework/payload/framework/standards.md), [Code Review](../../../framework/payload/skills/code-review/SKILL.md) and its checklist. Require Code Review to compare whole-operation clarity, check dead code and assess all three duplication categories. Update Architecture Review to trace competing policy owners and assess the consequences of splitting or consolidating responsibilities. Put .NET and binding guidance in [dotnet.md](../../../framework/payload/framework/modules/dotnet.md) and [wpf.md](../../../framework/payload/framework/modules/wpf.md). Keep core language-neutral. Distinguish tool results, manual inspection, missing evidence and project requirements. A metric alone does not establish a behavioural defect.
4. Update the catalogue, migration notes, [compatibility tests](../../../tests/Compatibility.ps1) and [candidate tests](../../../tests/Candidate.ps1). Exercise a changed `architecture-review/SKILL.md` in an isolated kit to prove that a skill-only edit reaches both integrations without overwriting the companion. Keep the existing eight skills, allowed paths, policy 1, exchange 2, lock 2 and history 2. Test core alone and every optional module. Confirm the new checks survive both client layouts. Demonstrate that a project lacking a checker reports the gap honestly. Preserve the [review policy](../../../framework/payload/framework/policy.md) and independent test routing.

**Exit.** Re-run Quality on the entire final inventory. Require zero open genuine issues and zero unexamined findings. Keep justified advisories visible with the review decision and evidence. Retaining a clearer method above the threshold needs no waiver. Revisit decisions when the affected code, contract or evidence changes. Require regression proof for intentional repetition and dynamic use. No blanket suppressions, threshold changes to hide findings or deferred fixes.

### D · Deliver and verify the combined result

After C passes, build the revised kit twice independently and rebuild from the kit. Compare the complete inventory and manifest IDs. Validate the new candidate with the original 1.5.0 reader as well as the rebuilt engine. Reject changed bytes, an unknown destination, an incompatible contract and a second digest for the same version. Keep `artifacts/` disposable. Reject conflicting existing versions before copying a verified kit into a fresh staging directory, verify again, then expose the complete folder and publish its index entry last. Test interruption and idempotent retry. Record the version, source revision or exact proposal, manifest digest, compatible Manager versions, change notes and verification reference in the proposed index. Keep evidence outside the kit to preserve its exact inventory. Derive skill history by comparing manifests. Demonstrate a lookup for `architecture-review` that lists the releases containing each distinct skill revision and the matching kit path. Include supporting references in the comparison. Test a release where only another skill changed. Use an isolated index for rehearsals. Promote only approved immutable bytes, and never overwrite a release.

Use [installer tests](../../../installer/Praxis.Tests/InstallerTests.cs), [lifecycle tests](../../../installer/Praxis.Tests/LifecycleTests.cs), [integration tests](../../../installer/Praxis.Tests/IntegrationTests.cs), workspace and offscreen desktop tests. Check a fresh installation and an upgrade from 1.5.0 for both client layouts. Keep a second project on 1.5.0. Verify registration persistence, an unavailable kit after restart, local conflicts, an interrupted upgrade, exact recovery, downgrade, rollback and uninstall. Verify project IDs, lock hashes, module choices, local guidance, custom skills and untouched files. Test repeat application with zero changes.

Update [Shared Source](../../../docs/Shared-Source.md), [Manager instructions](../../../installer/README.md), [README](../../../README.md), project profile, handover and [solution entries](../../../Praxis.slnx). Record publication impacts with Plan 004. Keep the current release and its installation trial separate.

**Exit.** Require the complete verification and review evidence below. An unavailable review, unresolved blocker or failed compatibility test leaves this work open. A verified local candidate still needs a release decision. Prepare the development pin comparison and a verified replacement rehearsal in isolation so Praxis can adopt its own revised review instructions promptly if approved. Replacing the development pin and deploying to live projects each require separate authority.

## Verification, review and recovery

Run in PowerShell 7.4 or newer in the 7.x family with Git, a .NET SDK for `net10.0-windows` and the Windows Desktop Runtime. The Quality command is a planned addition. Use the affected suites during repairs. Require All on the integrated revision because the changes span the shared tools, engine, user interface, kit and verification adapter.

~~~powershell
pwsh -NoProfile -File ./tools/project/Verify-Praxis.ps1 -Suite Pin
pwsh -NoProfile -File ./tools/project/Verify-Praxis.ps1 -Suite Quality
pwsh -NoProfile -File ./tools/project/Verify-Praxis.ps1 -Suite All
pwsh -NoProfile -File ./Build-Candidate.ps1
~~~

All must cover Pin, Quality, Installer, Framework, Pilot and Submission. Record actual suite inventories, failed and skipped cases and the before/after report. Run [client discovery](../../../tests/IntegrationClients.ps1) separately where its prerequisites hold. Keep live desktop and packaged release acceptance separate. No simulated review can authorise acceptance.

Use **Focused** independent code review for implementation and corrections. Include architecture review for ownership, dependency and embedded-resource changes, and UI review for affected WPF paths. Follow unchanged consumers into the installed project. Keep the whole-inventory quality scan independent of review scope. Record the engineering reason or binding rule before any automatic **Full** review. Rebind the actual proposal, policy, verification and prior findings for every correction. Carry any outstanding requirement and demand a disposition with evidence for each blocker.

If verification fails, keep the current release available, withhold the candidate and preserve the failing example. Reverse only this work using its recorded starting files, preserving concurrent edits. Restore the embedding configuration and matching resource inputs together. Do not remove a registered kit while a project may need it. In disposable projects recover interrupted transactions first, then verify rollback against the captured lock and file hashes. Preserve unfamiliar history and stop on a mismatch.

### Final user tests after implementation

Use an isolated Windows profile for persistence and two disposable Git projects with a private `references/project-guidance.md` companion. Use trusted copies of both kits and independent manifest digests. Use the project-owned test fixtures for the quality controls. Never introduce broken examples into a live project.

1. Run Quality on the final checkout. Check that each remaining advisory has a review decision. In the complexity fixtures, a score of 26 with a threshold of 25 must produce a visible advisory and allow a successful build. Confirm a cohesive method can be retained with supporting evidence. Verify that a real defect below the threshold still blocks acceptance. Run all three duplication fixtures and check the clone locations, the differing rule outcomes and both preview checks. Removing a required tool must report an incomplete check.
2. Install 1.5.0 on both targets. Under **Choose bundle → Import local release**, select the new `manifest.json` and enter its trusted digest. Review and apply to one project only. Inspect the new checklist and lock. The companion and the other project must retain their original bytes.
3. Restart Manager. Expect the included release selected and the import available. Reselect the import and confirm a clean repeat. Try an altered copy and a locally edited managed file separately. Neither may overwrite a project.
4. Choose the included release and **Preview downgrade** for the upgraded row. Confirm the old skill contents. **Roll back** should restore the newer installation. Uninstall both test adoptions and compare the original files. Forget the test registration, then retire only the verified disposable workspaces after retaining evidence.

## Execution record and resume point

**Planning evidence.** Pin passed. The source snapshot, saved 33-file candidate and embedded manifest matched. The disposable C# estimate above passed compilation with diagnostics collected. No clone count, full dead-code assessment, cleanup, new kit or independent acceptance is claimed. No separate local plan template was present.

**Ruben’s clarification.** Investigate complexity in context and cover all three duplication categories in the same complete pass. These criteria apply to the shared guidance, Praxis checks and acceptance evidence.

### Implementation · A and B

Ruben authorised Plan 005 with the amendments. The implementing agent investigates each finding. The independent reviewer challenges the evidence. Escalate only material product or design trade-offs. Use 25 as separate advisory starting values and 50 tokens for clone candidates. Retain the embedded 1.5.0 kit and use a local 1.6.0 candidate for verification. Keep the live pin, registration, approval and release boundaries unchanged.

**A passed.** Starting revision `d438f391` with the proposed plan, solution entry and handover pointer. Pin and baseline All passed, including 404 installer tests, 105 pilot cases and the expected Submission counterexamples. Evidence under `artifacts/quality/005/` includes `baseline.log`, `original.json`, `installed.json`, `isolation.log` and `characterisation.log`. Verified all 33 archived files at the recorded manifest ID. Embedded resources now use `kits/1.5.0` with LF attributes. A clean offline restore/build with a modified candidate skill reopened the disposable original without changing its lock or history. Eight pre-refactor checks passed for resource bytes, version floor and stale previews.

**B passed.** The adapter, `tools/project/SourceAnalysis.ps1`, `Quality.psd1`, `Test-CodeQuality.ps1`, installer settings and controls in `tests/CodeQuality.ps1` and `QualityTests.cs` cover the inventory, compiler inputs, dependency graph, thresholds, dead code and duplication. Trial runs identified two inventory problems. The verifier now handles empty package lists and recognises the restored Test SDK entry point. Working checkout Quality passed with 95 maintained inputs, 12 C# and eight PowerShell advisories, 184 pairs and no orphan or unreachable script candidates. See `before.log` and `e53922a206e24005b03ec1f0c4db47ec/report.json`. Continue at C, then D and independent review.

**C implemented.** [Quality decisions](../../../docs/Code-Quality.md) record the original findings, alternatives and test coverage. Changes centre on engine planning, bundle and route validation, WPF scanning and review, the shared standards, modules, two review skills, checklist, test fixtures and adapter. The focused run passed 13 tests and the candidate lifecycle run passed three. The first pin rehearsal exposed the difference between the flat RC1 lock and Manager’s package wrapper. The verifier now reads either after checking the exact approved hash. The regression fixture first omitted its declared adapter. It now tests refusal before providing the adapter. See `focused.log`, `pin-fixed.log`, `stage-c.log`, `rehearsal.log` and `pin-delta.txt`. Seven of the 23 managed files differ. No installed pin changed.

**D in verification.** The 1.6.0 candidate manifest is `BBBD0508558F561BDCF93C11403C7B5369971D1B6F2705545A58C8061FF8D266`. Candidate checks passed two independent builds, a kit rebuild and 18 refusals. The archived 1.5.0 reader upgraded and rolled back the isolated project. The isolated archive at `artifacts/quality/005/rehearsal/kits` demonstrated lookup and retry. The checked-in archive is reserved for approved kits. Complete the integrated All run, client discovery and independent review. Keep Manager setup, guides, Windows registration and the live installation trial with Plan 004. Update publication guidance about kit retention, version selection and the scope of project checks when those guides are refreshed.

### First independent review and corrections

The read-only Focused code, architecture and UI reviewers withheld acceptance on `6fa20e29143bfd37fc246205aa9df34cc759d5b8`. The following corrections require independent recheck against the new proposal. All evidence paths are under `artifacts/quality/005/`.

| Finding | Change and regression evidence |
| --- | --- |
| AR-005-01 | Resolve all archive parameters against the PowerShell filesystem location. Distinct process and session folders reproduced the wrong path in `archive-relative-red.log`. Relative write, read and history lookup now stay in the target. |
| AR-005-02 | Preserve timestamp metadata as strings without depending on the PowerShell JSON date mode. `archive-time-red.log` reproduced the rejected index. `archive-fixed.log` covers both corrections, reopen, retry, conflict and interruption. Skill history hashes the same bytes it reads. |
| 005-UI-01 | Exercise the actual saved-release selection command after restart while the manifest is missing. Assert unchanged settings, lock and release, then restore and retry. Also exercise move availability after changing and reverting module choices. All 13 targeted tests passed in `ui-recheck.log`. |
| Q005-1 | Require a successful compiler invocation and effective analyser overrides, the expected metrics file and editor configuration. Negative controls remove each override, omit the threshold input, introduce a nested configuration and simulate failed invocation. |
| Q005-2 | Check every assembly argument passed to the compiler against resolved package assets, approved framework packs and project reference outputs. Reject an unapproved non-Praxis DLL. |
| Q005-3 | Parse C# with the per-project Release symbols. A malformed source passed the old tokenizer. Require parse failure and verify the target-conditional class is now visible. |
| Q005-4 | Exercise both PowerShell thresholds through the actual signal pipeline. Check the method, score, line, both clone sites and C# diagnostic locations. `correction-quality.log` passed all controls. The final offscreen fixture change leaves 63 pairs, all in tests. |

Continue with a clean verification of the corrected tree and a new review decision before closure.

### Second independent review and correction

On `1342eea37887564cbaeab010e1320a7ab1d3ccf3` the independent Focused reviewer resolved AR-005-01, AR-005-02, 005-UI-01 and Q005-2 through Q005-4. Q005-1 remained partially resolved. A compiler summary could still show an active rule when a narrower setting hid three findings in `Planning.cs`. See `review2/scoped-config.log`. Quality now checks effective Roslyn settings for every maintained C# input compiled by each project. `per-file-recheck.log` records the expected refusal for that exact file. `per-file-quality.log` passed on the working checkout with 99 inputs, eight C# and eight PowerShell advisories and 63 test pairs. The next step is a clean All run and an independent Focused recheck against the corrected proposal.

### Completion · Full verification and independent Focused review

The tested proposal is `d438f391e00ecae004f6cd2582c3604bdb07d936-b3fa3e27002fb3eedd39a813627dc3d48391ef3a`. A separate index and offline export verified 242 files without changing the checkout index. The final status and this completion entry are administrative additions after review. Local evidence below is under `artifacts/quality/005/review3/` unless noted.

| Check | Result |
| --- | --- |
| Pin and Quality | `Verify-Praxis.ps1 -Suite Pin` verified 23 managed files and eight skills at `1.0.0-rc.1`. Standalone `-Suite Quality` and the clean `-Suite All` produced identical findings. See `quality-comparison.json` and run `c8b6785323ba45318247d8bb10f194d6` in the export. |
| Whole inventory | 95 → 99 maintained inputs, 12 → 8 C# advisories, eight PowerShell advisories and 184 → 63 matching pairs. Two pairs outside tests fell to zero. No IDE0051, CS0162 or script reachability findings remained. [Decisions](../../../docs/Code-Quality.md) cover each complexity case and all three duplication categories. `duplication.md` records both sites and the decision for each remaining test pair. No open or unexamined findings. |
| Controls | The four extra clean-copy trials rejected an unapproved assembly, a missing threshold input, a nested configuration and a single-file rule override. The clean scan restored all three `Planning.cs` advisories. `markup-checks.log` records 143 solution entries, 164 documentation targets, nine resource keys, 25 event bindings and four installer callbacks. |
| Installer and Framework | `verification.log` records all six suites passing in one clean run. Installer passed 415 tests with zero failures and zero skips. Six pin checks, 77 compatibility checks per run, two independent builds and a kit rebuild passed. Each build had the same 33 files, 27 managed paths and manifest. All 18 required refusals occurred. |
| Pilot and Submission | All 105 pilot cases passed. Submission passed 11 and 17 checks, reproduced both intended historical counterexamples and rejected both altered inputs. No required suite was omitted. Simulations have no approval authority. |
| Client and history checks | `pwsh -NoProfile -File ./tests/IntegrationClients.ps1 -Manifest ./artifacts/quality/005/rehearsal/kits/1.6.0/manifest.json -ExpectedId BBBD0508558F561BDCF93C11403C7B5369971D1B6F2705545A58C8061FF8D266` passed ten checkpoints, including both interruption directions, discovery, undo and uninstall. `architecture-review.json` lists both skill revisions and manifest paths. `kit-comparison.json` covers eight skills and three older local snapshots. Two different RC1 inputs and one alpha matched their own file inventories. Only one RC1 matched the development pin. `retirement.log` records the original reader uninstall and retirement of the empty disposable adoption. |

**Earlier verification exceptions.** The first temporary export had an index without a commit. Porcelain status listed its indexed files as additions. Checking the exact tree, working files and untracked paths established integrity. The second export passed Installer but Windows denied a staging-directory rename during Framework. See `../review2/verification.log`. Framework passed unchanged on retry and Pilot and Submission then passed separately. Holding a staged manifest open reproduced the refusal. The previous index and 1.5.0 stayed intact. Releasing the handle allowed publication and an unchanged repeat. See `move-refusal.log`. The original Windows denial had no confirmed cause. An interrupted, unindexed staging directory can remain for inspection.

**Decision.** Independent Focused code, architecture and UI review `005-review-3` passed. The reviewer verified eight policy hashes, 42 evidence hashes, 242 source hashes and both prior proposals. All six earlier coverage records were rechecked. Q005-1 is resolved and the other six dispositions stand. The reviewer clarified pair 14 in `duplication.md`. Keep the two refusal and unchanged-state assertions separate because an existing licence blocks adoption while a missing published replacement blocks recovery. The original evidence is retained. The installed v2 contract accepted the recorded result in `exchange.json` with no pending Full requirement. Its SHA-256 is `DB17CE560AA8407B5796EA666A2DC8A4D3383A931EA82A9B659C799A963F803D`.

**Next decision.** The 1.6.0 framework is a verified local candidate. The original 1.5.0 kit remains embedded and is the only release in `kits/index.json`. The 1.6.0 rehearsal is disposable. Future promotion requires Ruben’s release decision and a stable, verified copy. Development pin replacement, project adoption, live desktop tests and Plan 004 Windows installation acceptance remain separate. No commit, tag, deployment, publication, global configuration or application changes were made. There is no deferred Plan 005 repair work.

### Resolve test compiler libraries in Visual Studio builds

A Visual Studio Debug rebuild reported four missing Roslyn types or namespaces in `Praxis.Tests`. An isolated rebuild with the same MSBuild reproduced all four errors. Its executable directory belongs to Visual Studio, while SDK resolution points to the installed .NET SDK. Use the resolved SDK for the test references and record that same directory for the dependency audit. Preserve the existing package and assembly restrictions. Verify a Visual Studio Debug rebuild, a command-line Release build and the source quality checks in both outputs.

**Correction.** Resolve the SDK directory from the SDK's imported bundled versions file. This resolves VSQ-01 from the independent review since SDK 10 does not define the newer `NetCoreSdkRoot` property. The test project and quality receipt share the resolved directory, and the audit requires both Roslyn references. SDK 10's restore data uses a platform-qualified target key. The dependency audit finds the declared framework alias and uses its resolved key for the same package and reference checks.

**Verification.** Independent Focused review approved final proposal `b8633828ab6140a5700b63f7202348371a29eb73944cbe2377d1eb6e0ebc4a39` on parent `308797a1d632d351e6596770ced7f858af50f1a4`. All 380 reviewed and tested inputs matched the working tree before this record. Visual Studio MSBuild rebuilt Debug successfully with SDK 11.0.101 and 10.0.116. Command-line Release also built with SDK 11.0.101. Each build reported zero errors and the same 13 existing complexity advisories. All three builds passed the same 24 affected tests with zero skips, including source quality and the offscreen framework review. The development pin verified at 1.7.2. Logs and results are under `artifacts/visual-studio-build/`.

**Resume.** Visual Studio Debug is ready for ordinary development builds. The live Manager verification remains in Plan 006.


### Framework 1.7.6 · Source organisation in Architecture Review

Ruben requested a source-tree check and a requirement to reorganise when folders would materially improve navigation or show who owns related files. Reviewers compare existing folders with what their files do now, require moves that settle a concrete finding and propose destinations. A coherent flat project can keep its layout. The review remains read-only. Work outside the review scope is recorded as follow-up under the existing policy.

- **Source and release** The authoring tree uses the verified 1.7.5 kit as its starting point, including the row-selection changes already in the authoring tree. The 1.7.6 kit changes Architecture Review and catalogue version metadata. Praxis.Build accepts the same format 2 catalogue used by the Manager draft workflow and retains the existing ownership and inventory checks. The command-line candidate and a Manager draft produced identical manifests. A separate format 1 rebuild matched the archived 1.7.3 manifest.
- **Focused review and verification** The independent reviewer accepted the exact 421-input proposal `38918d58ce958a324dfc90d019f96adab33915493e08267a7a0754ef515f4e3e` and verified all 25 declared kit entries. All 14 affected Release tests passed in the isolated export with none skipped. The real kit passed installation, upgrade, repeat, rollback and uninstall for Codex, Claude Code and both in scratch projects. Upgrading changed only the Architecture Review entry points and receipt. Rollback and uninstall restored the respective file inventories byte for byte.
- **Local archive** The [1.7.6 manifest](../../../kits/1.7.6/manifest.json) is `3866F5AED5D1E16B52C4ED0F1CAAE732CB28D128ADDE1BC121D248E46762E987`. All 26 archived files and the index match the verified export. The development pin verified as framework 1.7.5. Evidence is under `artifacts/framework-1.7.6/`.
- **Resume** Add 1.7.6 from its manifest in Manager when ready to try it. Adopting it in Praxis itself and reorganising the production source trees require their own authorised steps.
