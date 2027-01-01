# Plan 012 — Selective guidance for the next Praxis framework release

**Active planning draft · Created and updated 1 January 2027 · Owner Franz Ruben Mannstaedt**

**Runner state.** Planning only. Proposed release **1.7.10**, subject to the next free version in the [kit index](../../kits/index.json). On authorisation start at S00 with the 1.7.9 baseline. [Plan 011](011-praxis-1.9.10.md) owns the ongoing Manager 1.9.10 work. This plan adds no dependency to that candidate or to [Plan 010](../../.agents/implementation-plans/active/010-praxis-v2.md).

[Decision](#design-decision) · [Examples](#acceptance-cases) · [Stages](#execution) · [User test](#final-user-test-instructions) · [Record](#execution-record)

## Outcome

When a developer asks Plan Runner to carry out a stage, it should read the shared rules the work requires, including dependencies and project-specific obligations. If the task expands, it should pick up the additional rules before acting. A developer should be able to see why a guide was used without having to select guides, configure a new tool or repeat a decision. Every rule remains available locally to both Codex and Claude Code with Manager closed.

Ruben requested selective reading with complete rule availability. The design below is a proposal for that outcome. Acceptance needs evidence of **less reading on bounded work and complete coverage of the applicable rules**. A smaller package alone tells us little about either.

## What 1.7.9 does today

Planning baseline on `dev` at `42b5de3e3c2ae10a211b88283435f769711a200f` plus existing work in progress. The [authoring sources](../../framework/) match the 25 source files in [kit 1.7.9](../../kits/1.7.9/manifest.json) after line-ending normalisation. The installed receipt and all 24 managed files match 1.7.9. The project profile's older 1.7.7 label is stale. Use the actual receipt and the latest Plan 011 record. Preserve the existing working changes, including untracked kits, throughout.

The archive is 507,310 bytes across 26 files. The nine skill entries account for 179,050 bytes. Selecting one skill loads its own entry. [Plan Runner](../../kits/1.7.9/skills/plan-runner/SKILL.md) then directs the agent to shared guidance and matching modules. The [standards index](../../kits/1.7.9/guidance/standards.md#standards-index) already describes applicability. The repeated directions to read whole guides and recheck them at each stage leave the amount retrieved unclear.

| Reading example from 1.7.9 | Characters if read in full |
| --- | ---: |
| Plan Runner entry | 26,662 |
| Entry plus start, standards and policy | 131,696 |
| Those four plus .NET, UI and WPF | 252,640 |

These are reproducible text sizes for UTF-8 decoded with LF line endings. Actual client reads, repeated excerpts, context occupancy and token savings have yet to be measured. A read-only trial isolated the WPF **Commands** section in 586 characters from a 31,440-character guide. That section alone cannot establish all the rules for a command change.

## Design decision

**Organise by subject, select by task and stage.** Keep one authoritative statement of each shared obligation. Several skills need the same rules for recovery, state ownership and verification. Grouping copies under individual skills would make them harder to keep consistent and could strand a rule when only one skill is installed.

**Keep the installed layout for this release.** Adding standalone shared topic files would require a compatibility change. [KitInventory](../../src/Praxis.Engine/Frameworks/KitContract.cs) accepts fixed shared paths and a guide per recognised module in schema 2. Additional Markdown belongs to a selected skill. Shared guidance has to work with zero skills. The [builder](../../build/Praxis.Build/KitBuilder.cs) and [Manager reader](../../src/Praxis.Engine/Frameworks/Bundle.cs) both enforce the inventory. Use addressable sections in the existing files. Reconsider new shared paths separately if client evidence shows that bounded reads are impractical.

### How an agent reads a stage

1. **Start small.** Keep the chosen skill's entry and a short `start.md` as the entry point. Cover authority, local instructions and companions, scope, prerequisites, progress logging, verification duties, missing guidance and completion. Preserve the timing and naming of **My Thoughts** and the scratch and cleanup rules. Keep project-required reading, safety decisions and review obligations discoverable before their first possible effect.
2. **Select by observable work.** Put a short table at the front of `standards.md`. Each row says when a subject applies, the complete section to read and further prerequisites. Give long guides a short local contents table. Include all matching subjects from the request, plan, project rules, actual files and downstream effects. Treat the installed module list as availability. An unrelated installed technology alone should never trigger its entire guide.
3. **Retrieve complete sections.** Use unique descriptive Markdown headings and stable anchors. Preserve existing inbound links. Locate the heading in the installed copy, then request the range to the next heading of equal or higher level, including nested material, examples and exceptions. Include introductory and enclosing rules explicitly in the route. Account for fenced examples and duplicate headings. A Markdown fragment by itself cannot limit how much a client returns. Use the client's search and range-reading tools. Avoid fixed line numbers, required scripts, network access and editor-specific extensions.
4. **Follow dependencies once.** Read each applicable rule in full, including the conditions that lead to other rules. Combine overlapping ranges. Keep the WPF dependencies on UI and .NET, and the SQLite and SQL Server dependencies on database guidance. Keep short guides whole where that is simpler. If selection is ambiguous or a tool cannot read a range, widen to the complete affected guide. If a guide is absent, apply the existing [missing-guide procedure](../../framework/guidance/start.md#supporting-modules) and identify the remaining gap.
5. **Recheck at transitions.** Before edits, review, verification and completion, check for changes in scope, file revisions, local rules or downstream effects. Reuse material still present and current. On restart, compaction, changed guidance or a new reviewer, reacquire the applicable sections whenever their contents are unavailable or uncertain. A note that a section was read cannot substitute for its contents. Use existing stage updates to name significant selections, changes and gaps. Keep detailed read measurements in verification evidence only.

For example, a WPF checkbox caption requires language, accessibility, layout and appropriate verification. If the change also alters the saved default, identify the binding and settings write, then read the applicable state, persistence and recovery sections before editing. Check the result through restart. A database elsewhere in the solution gives no reason by itself to read SQL Server migration rules.

## Acceptance cases

Agree the expected obligations from 1.7.9 and local fixtures **before** editing the index. The test author records for each case what must be covered, which unrelated text should stay out of a bounded read, and which change would expand coverage. Use the same records for S01–S04.

| Case | Expected observation and failure control |
| --- | --- |
| A · Plan Runner, instructions-only change in a Python or Java repository | Preserve project guidance, the progress log, applicable checks and scratch cleanup. An unrelated .NET project in the tree adds no C# work. Introducing a C# helper changes the selection. |
| B · Plan Runner, WPF checkbox caption | Follow the WPF, UI and .NET prerequisites. Retrieve the applicable sections on wording, keyboard access, layout and verification. The control case adds persistence of the default and requires the extra checks before editing. |
| C · Replace a file and recover after interruption | Follow file identity, paths, backup, publication order, recovery, error reporting and the next reader. A change to a journal format adds compatibility and restart checks. An unrelated database module stays out. |
| D · WPF command queues a SQLite write | Trace the UI, runtime, worker, database and SQLite rules together. Substitute SQL Server and verify the provider changes. Omit the applicable guide in a disposable legacy layout and verify explicit gap handling. |
| E · Minimal selection and local overrides | Test standards alone, Plan Runner alone and each skill directly. A stricter local verification guide and a project-owned companion are effective in both layouts. A missing optional module cannot erase mandatory core C# header and XML obligations. |
| F · Review, retry and resume | A bounded correction keeps its evidence and earlier blockers. An unqualified general review covers its whole discipline. Reopen after changing one relevant rule and check the new text is used. A truncated read or misleading heading in a code sample must lead to a wider read or an explicit gap. |

## Execution

All stages are pending. Once authorised, the implementing agent advances through the agreed stages as their checks pass. Record the current proposal, results, unresolved findings and next action here. Correct failures and repeat affected checks. Hold only the dependent outcome for a missing prerequisite or owner decision. Keep other authorised work moving.

### S00 — Baseline and rule mapping · Pending

From the checkout root, check branch, worktree, release identities and the [advisory receipt](../Verification.md#routine-receipt-integrity-check). Record the actual starting files, including uncommitted changes. Register this plan beside Plan 011 in [Praxis.slnx](../../Praxis.slnx) when integrating the work. Use a disposable export for candidate work so unfinished authoring cannot interfere with other packaging.

Map the nine skills, Code Review reference, three shared guides and eight module guides by source section, trigger, authority, required action, exceptions, evidence, prerequisites, new destination and applicable cases. Include rules in preambles and examples. Trace requirements against the [skill comparison](../Skill-Requirements.md#repeat-the-check), [standards reconciliation](../Standards-Reconciliation.md) and [nine-skill audit](../Skill-Audit-1.7.1.md). Resolve conflicting or historical guidance using the current approved sources. Preserve prior evidence.

Record cases A–F and a representative direct invocation of every skill. For A and B, measure the complete 1.7.9 files named by the applicable routes and identify where a selective reader could already take a shorter path. Use this repeatable comparison for the pilot. Reserve claims about actual client savings for S04. Exit when a reviewer can identify every obligation and reproduce the baseline without relying on candidate routing. Rework incomplete mapping before moving its rules. Original sources remain the rollback point.

### S01 — Pilot Plan Runner and shared guidance · Pending after S00

In the candidate export, set the proposed free version in [catalog.json](../../framework/catalog.json). Revise [start](../../framework/guidance/start.md), [standards](../../framework/guidance/standards.md), [policy](../../framework/guidance/policy.md), [Plan Runner](../../framework/skills/plan-runner/SKILL.md) and the affected [modules](../../framework/guidance/modules/). Start with cases A–C. Preserve full policy force, authority levels, author preflight, continuation through checkpoints, review independence and final acceptance. Keep shared rules reachable even when Code Review is absent.

Build a disposable kit and inspect bounded reads in both projected layouts. Inject a missing dependency and an ambiguous boundary to demonstrate that verification detects both. Advance when the pilot covers every applicable baseline obligation and the selected text including indexes is smaller than the S00 whole-file comparison for A and B. If the pilot falls short, revise the index or restore the changed sections from S00. Keep the candidate outside the live archive.

### S02 — Cover all entry points · Pending after S01

Update the remaining [skills](../../framework/skills/) and [Code Review checks](../../framework/skills/code-review/references/code-review-checks.md). Replace contradictory whole-guide directions and duplicated selection rules. Keep each workflow's own decisions, names, descriptions, start link, project companion instructions and direct invocation intact. Verify domain decisions, planning and refactoring boundaries, all three review disciplines, documentation and handoff alongside Plan Runner. A skill invoked directly must find its rules without running Plan Runner first.

Complete the remaining module routes. Exercise A–F, including a change discovered during a later stage. Reconcile every baseline row. A missing rule, altered obligation or broken direct route reopens the relevant section. Roll back to the verified pilot if the expansion introduces drift.

### S03 — Verification, documentation and independent review · Pending after S02

Use the [verification guide](../Verification.md) and [quality rules](../Code-Quality.md). Extend [framework tests](../../tests/Praxis.Tests/Frameworks/) only where existing tests miss a regression. Reuse [MarkdownAnchors](../../src/Praxis.Engine/Frameworks/MarkdownAnchors.cs) and [AdapterLayout](../../src/Praxis.Engine/Integration/AdapterLayout.cs) for link and layout checks. Exercise the proposed material through `Bundle.Open` and `Manager.PlanSkills`. Assertions against `Bundle.BuiltIn` alone exercise the separately selected Manager bundle. Include negative controls for omitted rules, orphaned topics, ambiguous anchors, missing prerequisites and incomplete ranges. For any C# changes inventory authored declarations, comments, XML contracts and exceptions.

Check fresh install, 1.7.9 upgrade, repeat with no changes, interrupted update and recovery, rollback and removal in disposable Codex, Claude Code and combined layouts. Verify original managed bytes, receipts, guidance links, local companions, unrelated files and selective installations. Cover earlier module-based receipts. Test each skill by itself, the full selection and standards alone. Preserve the existing ownership and receipt contracts.

Update [framework development](../Shared-Source.md), current navigation in [skill requirements](../Skill-Requirements.md) and the verification guide. Keep historical comparisons dated. Obtain independent read-only **Focused** code and guidance review against the precise proposal, cases and rule map. Verify both reachable instructions and what each instruction requires. Carry prior finding IDs through corrections. Review architecture or UI separately if implementation changes dependencies, ownership or product interaction. The current design needs neither a new Manager workflow nor a new kit contract. Escalate to Full only under the [review policy](../../framework/guidance/policy.md#scope).

Exit with matching evidence, the reviewed candidate identity, and each unverified client observation identified. Restore affected candidate files from the last verified stage on failure. Recheck the changed proposal before relying on review or test evidence.

### S04 — Client observation and release decision · Pending after S03

Use the [user test](#final-user-test-instructions) to establish actual reading behaviour. Record limits per client. If a client routinely retrieves full guides, revisit selection and extraction in S01. Escalate the packaging choice to Ruben only if a different installed layout is needed. A verified kit can remain a candidate pending the client observation.

When Ruben authorises freezing the reviewed candidate, reconcile the source with the current worktree, confirm the version is free and compare the candidate with the reviewed bytes. Follow [framework development](../Shared-Source.md#from-markdown-to-a-project) to freeze and verify the new indexed kit. On interruption inspect the staged kit and index, resume only an identical candidate, and preserve previous releases. An indexed correction gets a fresh version. Roll back a disposable adoption using its own history. Manager bundling, installer replacement, changing the development pin, installing in real projects, publication and Git operations require their own authority.

## Measurement and verification

Count LF-normalised characters returned to the agent for the complete selected skill entries, indexes, dependencies, references, follow-on skills and repeated excerpts. Record unique text and total returned text separately, including search results and fallback reads. Report project files, source and tool output separately. Compare the same task, client, stage and starting state. Capture fresh and resumed cases. Use available client token measurements only with their source and units. Do not equate archive size, a theoretical full read or a test of the index with observed context use.

For A and B require a measurable reduction against matched 1.7.9 reads with all obligations covered. Report both absolute counts and percentage change. For C–F show coverage and explain any increases. Broad work may legitimately need most of the guidance. If a client conceals the requested ranges, report the observed lower and upper bounds or mark savings unverified. No budget can justify dropping a rule.

Run from the root of a fresh isolated proposal. Use a unique scratch directory under the user's temporary or existing project artifacts area. Save only necessary reports under `artifacts/plan012/`, including the rule map, cases, measured reads, version identities, test results and review record. Clean owned scratch on success, failure and cancellation. Keep private project contents and credentials out of evidence.

```powershell
dotnet restore Praxis.slnx
dotnet build Praxis.slnx -c Release --no-restore
dotnet run --project build/Praxis.Build -c Release --no-build -- verify-indexed 1.7.9
dotnet run --project build/Praxis.Build -c Release --no-build -- kit artifacts/plan012/candidate
```

Use a fresh candidate destination on each changed attempt. For S03 rehearse `freeze` **only in the disposable export** before running checks that require an indexed authoring version. Verify that the rehearsed kit matches the candidate. Keep the separately selected Manager version and development receipt checks intact. Use the actual candidate version if it changed.

```powershell
dotnet run --project build/Praxis.Build -c Release --no-build -- freeze
dotnet run --project build/Praxis.Build -c Release --no-build -- verify 1.7.10
dotnet test Praxis.slnx -c Release --no-build --list-tests
dotnet test Praxis.slnx -c Release --no-build
```

Shared instructions affect all nine workflows, so use the complete applicable non-interactive suite. Account for discovery, executed cases, skips and failures. Reuse matching prior evidence for unaffected external checks. Check passive layouts and prompt-free client discovery within the standing isolation rules. Those checks cannot establish what an assistant reads during a task. Keep response-quality evaluations deferred under [Plan 010](../../.agents/implementation-plans/active/010-praxis-v2.md).

## Decision points

- **Ruben · settled goal.** Reduce task-specific reading while retaining every rule. Preserve stricter local decisions and independent acceptance. The agent determines relevance and handles ordinary scope changes.
- **Implementer · proposed design.** Use the existing schema, stable headings and range reads for 1.7.10. If the tests establish that separate shared files are essential, document the affected readers, compatibility cost and migration options for Ruben before widening scope.
- **Ruben · pending authority.** Execution, live client prompts and freezing are distinct decisions. Routine isolated checks have standing permission during authorised work. Record unavailable evidence and continue independent verification.

## Final user test instructions

**Post-completion user test: mandatory.** Pending. Ruben or his designated tester checks actual read behaviour when a candidate is available. The implementer prepares equivalent disposable 1.7.9 and candidate workspaces, the same small approved fixture plan and an expected-topic sheet for cases A, B and F. Include a WPF checkbox, a harmless saved preference and a stricter local companion. Keep live repositories and personal settings outside the trial.

1. With Manager closed, open each fixture root in a fresh Codex or Claude Code session. Use the same client version, settings and task for each pair. Repeat for the other client. Use the client's normal Plan Runner invocation. For A ask it to execute only the instructions edit. In a separate B fixture ask it to execute only the caption change.
2. Inspect visible file reads and the progress log. Compare the actual guides and ranges with the prepared sheet. Confirm the requested edits, the applicable verification and the absence of unrelated technology guidance in the bounded reads. Record whole-file fallbacks separately.
3. Authorise the fixture's next stage to persist the default. Check that the added state and file rules are consulted before writing, the setting survives restart and unrelated settings survive. Resume in a fresh session with one changed fixture rule. Verify the change is recognised. Repeat with a deliberately missing guide and confirm the gap is reported and unaffected work proceeds.
4. Keep the client versions, observed paths and ranges, counts, deviations and acceptance decision with the S03 reports. The implementer removes disposable fixtures after observation. Record any unavailable observation explicitly. No assistant-response grading is required.

## Execution record

**1 January 2027 · Planning.** Rechecked 1.7.9 sizes, the development receipt, existing standards, release inventory, client projection and verification contracts. The fixed shared inventory led to the section-based proposal. Implementation, matched client readings and release acceptance remain pending. Resume at S00 when authorised.
