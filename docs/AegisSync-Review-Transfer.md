# Independent review across the code projects

**Transfer assessment · 19 December 2026 · Review policy agreed 20 December 2026**

**Recommendation** — Use AegisSync’s eight workflows as the common starting point for the .NET projects. Keep each product’s rules in its own project profile and short companion files. Extract the independent reviewer and its verification tools separately. Pilot the approach on one CodeWeave graph interaction and one existing ledger workflow.

**Review policy.** Use a **Focused** review for routine implementation and corrections. Reserve a **Full** review for a request, a specific requirement or a documented engineering reason. Choose the automated tests independently. This is the policy proposed for the shared framework. The AegisSync implementation described below reflects the inspected revision.

This assessment uses the committed files in AegisSync `dev` at `15c813a6`, Elena’s Business Ledger `master` at `e49c5f48`, Cadenza `main` at `891b4760` and Project Archiver `main` at `e1a4bc10`. AegisSync’s `master` at `833ab083` lacks the new gate. Links below point to the revisions inspected. The CodeWeave and JAQE examples use earlier design goals. Their current checkouts were unavailable. This was a source and documentation review. No repository was modified and no builds, tests or independent reviews were run.

## Why preserve the independent reviewer?

On 19 December, AegisSync’s closing review withheld acceptance after eight suites reported **1,919 passes and 16 desktop opt-ins**. One stage prevented another desktop from taking ownership. The next stage could return HTTP 409 without making clear whether the submission had definitely been refused. A caller needed to distinguish a refusal from an uncertain write before deciding what to retry.

The implementer reproduced the failure on both submission routes, preserved the priority of a previously committed receipt, and checked a retry and restart. The plan records independent acceptance of the correction. This is a useful test of any replacement process. Can a reviewer follow an apparently correct decision through to the next component that has to act on it?

See the [rejection, reproduction and correction](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/implementation-plans/completed/2026-12-18-whole-solution-remediation.md#L290-L299) and the [earlier example of a focused test selection missing six failures](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/implementation-plans/completed/2026-12-18-whole-solution-remediation.md#L315-L319). These are the project’s recorded results. The local review receipts were outside this assessment.

## What to take from each skill

All three .NET repositories contain these eight entry points. AegisSync has separated every workflow from its local instructions in `references/project-guidance.md`. The ledger has that companion for its plan runner. Cadenza has none. Keep the [bundled code review checklist](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/code-review/references/code-review-checks.md) with the workflow.

| Workflow | Behaviour worth sharing | What each repository supplies |
| --- | --- | --- |
| [implementation-plan](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/implementation-plan/SKILL.md#L95-L113) | Give each stage an owner, an observable outcome, a failure case and an acceptance test. Identify any requirement for Full review and when it applies. | Template, plan location, affected readers, rollback points and verification commands. |
| [plan-runner](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/plan-runner/SKILL.md#L58-L103) | Resolve material decisions up front, record review scope and test selection separately, then reopen the responsible stage and recheck affected behaviour on failure. | Review triggers, allowed test environment, real stop conditions and solution entries. |
| [code-review](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/code-review/SKILL.md#L90-L130) | Use the requested scope. Trace consequential changes from the authoritative write through the next reader, including unchanged code. Record coverage gaps. | Identities, failure modes, state transitions and domain examples. |
| [architecture-review](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/architecture-review/SKILL.md#L62-L108) | Check actual composition and dependencies alongside responsibility, state ownership and the five SOLID principles. | Allowed dependencies, component responsibilities and documented exceptions. |
| [ui-review](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/ui-review/SKILL.md#L119-L174) | Exercise the transition that creates stale state and inspect the next record or selection. Distinguish user intent from framework events. | Actual UI stack, keyboard behaviour, automation and desktop requirements. |
| [refactor-planning](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/refactor-planning/SKILL.md#L39-L72) | Require a reason to restructure. Identify behaviour to preserve, tests and a safe sequence before implementation. | Known trade-offs, performance limits and protected contracts. |
| [documentation-refresh](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/documentation-refresh/SKILL.md#L77-L102) | Compare claims with code and distinguish implemented, partial, planned and uncertain behaviour. | Authoritative documents, rule identifiers and release conventions. |
| [handoff-generation](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/handoff-generation/SKILL.md#L10-L39) | Preserve the reviewed revision, scope, findings, outstanding checks and next action so a new session can resume. | Handoff path, active plan and current operating constraints. |

**Two details to preserve during migration.** The [plan template](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/implementation-plans/template.md#L144-L155) and [planning companion](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/implementation-plan/references/project-guidance.md#L7-L22) put ownership and acceptance evidence into each stage. The generic skills alone cannot supply those obligations. The ledger’s [four levels of guidance](https://github.com/rmannstaedt/elenas-business-ledger/blob/e49c5f486cd8a3a6b089f06a9405bbc097c16be4/AGENTS.md#L53-L62) distinguish hard requirements, project decisions, strong defaults and advice. Carry that distinction back into the common guidance so a preference cannot block a sound change.

## Two review scopes

The scope determines how much of the solution the reviewer examines. **Both scopes apply the same standards of correctness, safety, architecture and evidence.**

| Scope | When to use it | What the reviewer examines |
| --- | --- | --- |
| **Focused** | A named concern, ordinary feature work, bug fixes, local refactoring, implementation stages and corrections. | The behaviour in question, including unchanged callers, contracts, dependencies, failure paths, tests and downstream readers wherever they live. Unrelated existing debt stays outside the review. |
| **Full** | A general request to review the solution, an explicit requirement, or a substantial change whose consequences extend across the solution. | Every applicable component and interaction in the requested discipline. A full architecture review covers the solution’s architecture. A full UI review covers the entire interface. Record existing problems and gaps in coverage. |

“Review the solution, especially playback” calls for a Full review with extra attention to playback. “Review the playback change” calls for a Focused review. In Cadenza that may still mean tracing a selected track through the ViewModel, repository and file selection logic to the file handed to Windows. The reviewer can follow that path across several projects without examining the installer or CSV importer.

### When to expand the review

Start by tracing the consequences of the change. Extend a Focused review to additional consumers as they emerge. Escalate to Full when the evidence shows that the effects cannot be bounded reliably. Examples include a change in who controls transactions across the application, a new identity scheme that alters persistence and recovery, or apparently separate defects that expose a common failure in a safety guarantee.

**Record the reason before each automatic Full review.** Identify the triggering plan or release requirement, or name the affected guarantee and explain why a Focused review cannot establish it. Record the decision with the proposal so the next reviewer can see why the scope was chosen.

A rejection, a correction, a fresh reviewer session, the end of a stage or plan, and a full test run are insufficient reasons on their own. The number of files or projects touched and the location of a change are also insufficient. A null check in shared startup code can remain Focused. Moving transaction ownership for every persistence workflow can justify Full.

### Keep purpose and automated verification separate

The user may request either scope. For ordinary implementation work the runner selects it automatically. The runner records the **purpose** internally as diagnostic analysis, implementation acceptance, correction verification or final acceptance. It selects the automated tests independently, subject to project requirements. A diagnostic request produces findings and coverage limits. It grants no authority to edit code or issue an acceptance receipt.

| Review scope | Automated test scope | Example |
| --- | --- | --- |
| Focused | Focused | Correct a local editor binding and exercise the affected transitions. |
| Focused | Full | Correct a small shared helper and run all suites because many components depend on it. |
| Full | Focused | Assess architecture across the solution and exercise selected boundaries where runtime evidence is needed. |
| Full | Full | Verify a release whose policy requires both on the final revision. |

If test coverage is uncertain, broaden the test selection. Decide review scope separately. A reviewer with access to the entire source tree can still carry out a Focused review.

### Corrections after a Full review

Suppose a Full review identifies a retry defect in the last stage of a plan. The implementer fixes it. The next review starts Focused on the defect, the correction and everything that depends on the changed behaviour.

1. **Preserve the findings.** Give the independent reviewer the prior blockers, the difference between proposals and current evidence. Record each finding as resolved, partially resolved, unresolved, invalidated or superseded, with supporting evidence.
2. **Check for regressions.** Reproduce the original failure and test the corrected behaviour alongside a normal case. If the fix adds a lock, for example, check cancellation and deadlock risks as well as the original retry problem. The implementer owns any further corrections. Resubmitting an unchanged rejected proposal cannot earn a pass.
3. **Reassess coverage.** Retain a record of the earlier revision, components, guarantees, tests, findings and limitations. Identify which conclusions the correction affects, including indirect effects. Recheck those areas and explain why any remaining evidence still applies. Incomplete earlier coverage stays open.
4. **Decide whether another Full review is required.** Repeat it if the approved plan or release policy requires Full on the exact final revision, or if the new evidence justifies escalation. Otherwise, a Focused correction review can complete the outstanding work once all acceptance criteria are met. Record the actual scope and any retained evidence in a fresh receipt for the final revision. Never reuse an earlier receipt or describe a Focused review as a new Full review.

At closure, check the integrated behaviour against the plan, including interactions between stages. Reopen the responsible stage for any blocking defect. Keep outstanding manual and live release checks visible separately.

### Optional independent check of diagnostic findings

For a consequential whole-solution audit, ask a second read-only reviewer to inspect the riskiest workflows before reading the initial findings. Then reconcile the lists. Mark each material claim confirmed, contradicted or unresolved, with a specific code path and a test that could settle it. This would add independent scrutiny to diagnostic work. AegisSync’s [current acceptance policy](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/AGENTS.md#L152-L161) explicitly keeps standalone reviews diagnostic.

## How the inspected AegisSync gate works

1. **Identify the proposal.** [Snapshot.ps1](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/tools/architecture/Snapshot.ps1#L87-L137) distinguishes the working tree from the staged index. Preserve the parent commit, proposed tree and materialised file identity. Check the actual scope before including unrelated work. For a stage being committed with authorisation, use the commit hook once. Otherwise use working-tree acceptance.
2. **Verify before invoking the reviewer.** [Verification.ps1](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/tools/architecture/Verification.ps1#L321-L391) builds in Release, checks analyser evidence and compares the selected test inventory with reported results. Retain the full-suite fallback when test selection is uncertain. Keep mandatory suites and permitted skips explicit.
3. **Give the reviewer a clean copy.** [Invoke-Gate.ps1](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/tools/architecture/Invoke-Gate.ps1#L70-L116) uses separate exports for building and reviewing. The [review brief](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/tools/architecture/Review.ps1#L109-L150) directs a fresh read-only Codex session to inspect Git and the proposed sources. It may inspect supporting evidence. It may neither change the code nor invoke another gate. Independence here means a separate session and separate responsibilities. The [launcher](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/tools/architecture/Review.ps1#L328-L364) does not specify a different model.
4. **Validate the decision.** Keep the [structured verdict](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/tools/architecture/review.schema.json) and [scope and consistency checks](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/tools/architecture/Review.ps1#L81-L107). Block concrete regressions, missing evidence and serious coverage gaps. Keep advice and unchanged debt separate. Require a successful exit and a fresh matching receipt. A timeout or unavailable reviewer leaves acceptance pending.
5. **Test the gate itself.** Retain [offline decision tests](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/tools/architecture/Test-Gate.ps1) and [disposable repository tests](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/tools/architecture/Test-Hook.ps1). Exercise mismatched evidence, missing suites, a changed proposal, partial staging and a prior rejection. Keep review artefacts local. The [Windows CI workflow](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.github/workflows/architecture.yml) runs repeatable checks. Only the local process issues independent acceptance.

## What needs redesign before reuse

- **Separate test breadth from review breadth.** The current [closure trigger](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/tools/architecture/Invoke-Gate.ps1#L65-L78) recognises one dated remediation plan. Its [review instructions](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/tools/architecture/Invoke-Gate.ps1#L95-L109) name 26 findings and two regressions. `-FullSuite` broadens test selection. It does not by itself request a whole-solution review. Replace the dated trigger with a check of the actual plan and release requirements. Record plan identity, purpose, review scope, justification, automated test selection and revision in the receipt. Allow Focused closure when the evidence meets all applicable criteria. Reject it when a Full review of the final revision is required.
- **Start with straightforward test selection.** The [suite map](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/tools/architecture/Verification.ps1#L226-L254), special service retries, version checks and [test-addition exception](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/tools/architecture/Review.ps1#L63-L79) reflect AegisSync. For a small project, run all non-interactive tests initially. Add selection only when timings justify it. Review changes to tests, standards, skills and enforcement rules. Keep ordinary prose edits on a link and consistency check.
- **Keep architecture policy local.** Reuse the idea of build-time enforcement and keep [project edges](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/tools/AegisSync.Architecture/LayerPolicy.cs) and [type and API exceptions](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/tools/AegisSync.Architecture/OwnershipPolicy.cs) specific to each solution. Start with dependency tests. Add a compiler rule when a real boundary needs finer enforcement. Treat the [size and complexity measures](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/standards/automated-review.md#L118-L137) as prompts for investigation. Establish a separate baseline per product.
- **Make cost visible.** The current [local prerequisites and reviewer limits](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/docs/PROJECT-GUIDE.md#L235-L250) include PowerShell 7.4+, Git, .NET 11 and an authenticated Codex CLI with the required isolation capabilities. The [run records and timeout policy](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/docs/PROJECT-GUIDE.md#L283-L303) describe local evidence, allowance use and a ten-minute reviewer limit. Record time spent in tests and review separately. Keep product SDK requirements in the project profile.

## CodeWeave Visualizer pilot

The working assumption is that Visual Code Analyser is the graph navigation project previously called CodeWeave Visualizer. These are proposed acceptance cases for that design. They make no assumption about the UI framework or which parts are already implemented.

**First experiment — can the graph stay on the symbol I chose?**

1. Use a tiny graph with two overloads, `Save(int)` and `Save(string)`, with different callers. Give them distinct identities and the same short display label. Use controllable requests so the test can finish them in either order.
2. Select the integer overload, then select the string overload. Complete the second request first. Check the focus, incoming edges, source target and history. Release the older result. Check all four again. A late result must never replace the newer selection or add another history entry.
3. Navigate back. Verify the original overload and its callers. Repeat with a cancelled first request and with an old result from the previously loaded solution. Include the ordinary in-order case. Use explicit completion signals, avoiding sleeps.
4. Run a Focused independent review. Follow the request through analysis, any cache, graph publication and the action that opens source. A graph may display the correct label while opening the wrong declaration. Require proof of the selected identity at that final step.

**Scope check.** Correcting the order in which the graph accepts two results should stay Focused, even if the full test suite runs. If the investigation reveals that the whole solution uses display labels as symbol identities, document the consequences for analysis, navigation, caching and history. That systemic finding can justify a Full review.

This exercise can begin with a fake graph provider. When semantic analysis is available, repeat it against a small source fixture whose expected declarations and call sites are written down independently of the analyser. A test that obtains its expected graph from the same resolver can reproduce its mistakes.

| Proposed project rule | Specific check |
| --- | --- |
| The graph states what the evidence supports. | A direct call, a possible dispatch target and a call observed at runtime remain distinguishable. An unresolved target stays visibly unresolved. |
| A partial result cannot claim completeness. | An unavailable project, cancelled scan or truncated neighbourhood stays distinguishable from a fully analysed symbol with no callers. |
| Analysis owns semantic facts and the UI owns presentation. | Filtering, centring, grouping and layout may alter what is visible. Reopening the complete view restores the underlying edges. |
| Work scales with the requested view. | Use a cycle and a high fan-out node. Measure time to first useful view, expansion cost and cancellation responsiveness. Agree budgets from measurements. |

## Other projects

**Elena’s Business Ledger** is the strongest existing pilot for independent acceptance. Preserve its [project profile](https://github.com/rmannstaedt/elenas-business-ledger/blob/e49c5f486cd8a3a6b089f06a9405bbc097c16be4/.agents/project-profile.md#L65-L77), [invoice rules](https://github.com/rmannstaedt/elenas-business-ledger/blob/e49c5f486cd8a3a6b089f06a9405bbc097c16be4/.agents/project-profile.md#L112-L139) and [solution bookkeeping](https://github.com/rmannstaedt/elenas-business-ledger/blob/e49c5f486cd8a3a6b089f06a9405bbc097c16be4/.agents/skills/plan-runner/references/project-guidance.md). Its [existing review](https://github.com/rmannstaedt/elenas-business-ledger/blob/e49c5f486cd8a3a6b089f06a9405bbc097c16be4/.agents/skills/code-review/SKILL.md#L98-L135) already follows writes to the next reader. Start with a lesson moved across a month boundary, immediately followed by invoice preview without a refresh. Then simulate interruption after PDF publication but before finalisation. Retry must preserve the invoice number, exact lesson identities and a single issued record. Use a disposable SQLite database and a fake calendar.

**Cadenza Music Library** has the clearest maintenance issue. All eight `SKILL.md` files contain `.ai/` paths, **109 occurrences** in total. The [repository entry point](https://github.com/rmannstaedt/Cadenza-Music-Library/blob/891b47605e1efce44c359031b964330d92e47984/AGENTS.md#L5-L30) uses `.agents/`, and the [runner](https://github.com/rmannstaedt/Cadenza-Music-Library/blob/891b47605e1efce44c359031b964330d92e47984/.agents/skills/plan-runner/SKILL.md#L53-L86) still searches `.ai/implementation-plans/active/`. Check each destination because several referenced standards are absent. Preserve the existing [compiled dependency tests](https://github.com/rmannstaedt/Cadenza-Music-Library/blob/891b47605e1efce44c359031b964330d92e47984/tests/Cadenza.Tests/ArchitectureBoundaryTests.cs#L11-L58) and [desktop availability rule](https://github.com/rmannstaedt/Cadenza-Music-Library/blob/891b47605e1efce44c359031b964330d92e47984/AGENTS.md#L84-L87). Use the [orchestra carry-over incident](https://github.com/rmannstaedt/Cadenza-Music-Library/blob/891b47605e1efce44c359031b964330d92e47984/docs/CADENZA_ENGINEERING_CASE_STUDY.md#L76-L90) as the acceptance case. Save an orchestra on A, open B, discard, reopen B and check both visible and stored values.

**JAQE** can use a document identity test. Detach a modified tab, start a search, edit the document, reattach and deliver the old search result last. Verify text, dirty state, active search results and workspace restoration. Measure the earlier sub-0.5-second startup target separately under defined conditions.

**ChatGPT Project Archiver** is a useful check on portability beyond .NET. Reuse the reviewer protocol with its [TypeScript and Node scripts](https://github.com/rmannstaedt/chatgpt-project-archiver/blob/e1a4bc10d486b730d726c9f033a0c284761233c4/package.json#L6-L12). Force one missing attachment while every transcript succeeds. Check that the [partial archive rule](https://github.com/rmannstaedt/chatgpt-project-archiver/blob/e1a4bc10d486b730d726c9f033a0c284761233c4/README.md#L63-L75) survives from the export through the manifest, index and visible completion message.

## Suggested adoption order

1. **Fix navigation and capture the baseline.** Inventory the current local guidance. Keep a versioned source for the shared workflows, copy only designated shared files into each repository and check for drift. Leave project profiles and companions under local ownership. Check links and plan discovery in every consuming checkout.
2. **Prove the reviewer on one change.** Use the CodeWeave interaction above or the ledger’s immediate preview case. Confirm a known faulty version is rejected for the right reason, the correction passes, and a fresh fault in a later reader is caught. Record false positives, elapsed time and what remains unverified.
3. **Test both closure paths.** Use two stages that pass separately but interact incorrectly. Have a Full review identify the error, reopen the responsible stage and verify the fix with a Focused review. In the first case, confirm that valid retained evidence and fresh checks allow closure without repeating the Full review. In the second, specify that the plan requires Full on the final revision. Confirm that even a full test run with a Focused verdict leaves closure pending until that review succeeds.
4. **Share stable tooling.** Keep one versioned implementation of snapshot creation, reviewer invocation, decision validation and evidence handling. Let each repository pin a version and own its commands, rules, suite list and exclusions. Start with one pilot before creating a separate shared repository or a distribution system.

## Starter request for Codex in the target checkout

> Inspect the current repository and prepare a staged migration plan for independent review. Begin with the existing AGENTS.md, project profile, eight workflows where present, tests, build commands and hooks. Report the exact local paths and any instruction conflicts. Preserve the project’s own rules and developer desktop restrictions.
>
> Offer two review scopes, Focused and Full. Default to Focused for implementation, fixes and corrections. Honour explicit requests and binding plan or release requirements. Document the reason before each automatic Full review. Track purpose internally and select automated tests independently. Show how the runner avoids repeating a Full review solely because a stage ended, a correction was made or the full test suite ran.
>
> For one real workflow, identify the authoritative state, the component that changes it, the next reader, a failing example and a passing control. Specify how to verify every prior blocker, reassess affected coverage, handle unavailable verification and bind fresh acceptance evidence to the exact proposal tested and reviewed. Demonstrate both ordinary closure after a Focused correction and a plan requiring a Full review of the final revision.
>
> List the shared files, local companions, planned checks and rollback points. Keep this first pass to assessment and planning. Leave source, Git configuration and installed hooks unchanged.
