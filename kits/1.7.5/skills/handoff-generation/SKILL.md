---
name: handoff-generation
description: Prepare or refresh the project handoff after significant work, partial progress, a blocker or a change of task. Preserve evidence, decisions, holds and the exact next action for another session.
---

# Hand work over

Start with the [shared guidance](../../framework/start.md). If `references/project-guidance.md` exists, check its applicability and use the matching local instructions.

A future session should be able to resume without chat history. Honour explicit handover requests and carry forward pending acceptance conditions.

## When to hand over

- Before ending a meaningful implementation or review session.
- After partial progress where another session may continue.
- When work is blocked by a decision, access issue, failing verification, stale plan, or user testing requirement.
- Before running `plan-runner` across sessions.
- After architecture, documentation, project-profile, or standards work that future sessions need to know about.

Skip a tiny self-contained edit unless the user requests a handoff.

## Required standards

Use the [standards index](../../framework/standards.md) and [review policy](../../framework/policy.md) with the matching modules below. Carry applicable standards, declared scope, missing guidance, comment coverage, open violations, verification evidence and required acceptance forward. Keep proposals and independently verified results distinct.

## Supporting modules

Use the guides to check the assumptions the next session will inherit. Resolve the guides in the `modules/` directory beside the shared `start.md`. Apply every matching rule, including dependencies.

- Read `ui.md` for interaction evidence, explicit desktop holds or UI reproduction steps. For Windows Presentation Foundation, also read `wpf.md` and `dotnet.md`.
- Read `dotnet.md` for build configuration, runtime issues or pending tests in managed projects.
- Read `services.md` for running work, interrupted jobs and retry or shutdown obligations. Use `durable-files.md` for staged artifacts, outstanding publication and safe cleanup.
- Read `database.md` for stored state, recovery, pending migrations or transactions. Add `sqlite.md` for SQLite and `sqlserver.md` for SQL Server wherever each is used.

If a matching guide is absent, name the gap and the evidence still needed. Use available project guidance and keep unresolved obligations open.

## Reconstruct current state

For work involving `domain-analysis`, link the project record and affected rule IDs. Carry forward confirmed examples, disputed or unknown facts, per-decision assessments, the owner and evidence needed to resume, and any request to end questioning. Explain which steps remain independent. Omit private interview transcripts and avoid repeating settled questions.

1. Use the requested path or the project's established handoff location. Check the companion, active plan and context index. Otherwise update the existing handoff. For a new handoff without a convention, place `HANDOFF.md` alongside the project documentation. Use the repository root only if there is no documentation directory. For a chat-only request or read-only assignment, return the handoff directly and identify the intended location.
2. Read available project setup instructions, current goals, relevant prior handoff, the active plan and its status, decisions, user amendments, progress and verification evidence. Inspect central files, the actual branch, revision, recent commits, Git status and diff, including staged, unstaged and untracked work. For a folder without Git, record the available snapshot and limits.
3. Compare each completion claim with current files and the proposal actually verified. Distinguish user work, changes made in this session and uncertain ownership. Preserve unrelated work and pending edits. Do not clean up the checkout to simplify the handoff.
4. Resolve stale references and completed blockers in the active summary. Preserve historical evidence in its owning record. If two sources disagree, reconcile them from evidence, use `documentation-refresh` within authority or name the conflict and affected action. Keep suggestions distinct from accepted decisions.

Inspect completed plans when they are the source of the current acceptance or rollout record. Check the actual setup and branch. Verify the last accepted proposal and each outstanding user check against the relevant plan, results and release conditions.

## Write for the next person

Use the local template when present. Put the immediate resume point near the top. Keep enough detail to act and link to the durable evidence for the rest.

| Section | Include |
| --- | --- |
| Current goal and state | Why the work exists, authorised scope, branch, revision, pending edits, current plan and stage, last verified step and what changed since |
| Completed work | Observable results, important files or symbols and effects on callers. Separate implementation, verification, packaging, deployment and acceptance. |
| Decisions and constraints | Accepted choices, rationale, source, rejected alternatives that matter, invariants, explicit holds, prohibited actions and assumptions needing confirmation |
| Verification performed | Exact safe commands or scenarios, working directory, configuration, fixtures, result, relevant counts, revision or proposal and evidence location |
| Verification outstanding | Failed, skipped, unavailable or stale checks, reason, consequence and the smallest check that resolves each gap |
| Reviews and corrections | Scope and purpose, evidence, current and prior blockers by ID, dispositions, required independent decisions and any exact-final obligation |
| Risks and recovery | Last safe checkpoint, partial effects, running work, relevant disposable state, remaining cleanup and how to recover without damaging user work |
| Blockers and actions | Concrete dependency, attempted remedy, person or system that can resolve it, exact action and which work can continue independently |
| Resume | First files to read in order, including required documentation and standards, first executable step, expected result, how to verify it and what to do if it fails |

## Handle common pause points

- **Cryptography decision.** Link the [decision and its scope](../../framework/standards.md#before-introducing-cryptography). If it is open, name the affected step and what can proceed. Preserve limits on experiments so a later session cannot mistake a prototype for approval to ship.
- **Mid-stage.** State what is already applied and what would be unsafe to repeat. For an interrupted write, identify the authoritative receipt or state to inspect before retry. Record the current owning stage.
- **After a rejection.** Preserve every open finding and the rejected proposal. Link the correction, proof still required and the last accepted coverage. Keep the plan active where a stage remains open.
- **Pending acceptance.** Identify the precise artifact and checks already performed. Keep the required user scenario, prerequisites, expected outcome and dependent release action visible. Never infer acceptance from a build or a lack of response.
- **Work complete.** Point to the completed record and final evidence. Retire obsolete next steps in the live summary. Identify optional work as optional. Do not create a new obligation solely to supply a next step.

Where the decisive scenario requires manual testing, preserve its exact reproduction steps, expected evidence and the unverified candidate status until it passes. A successful build alone cannot close that obligation.

## Suggested layout

Use this outline when no local template exists. Put the resume point with the current state and keep each entry short.

```markdown
# Handoff

## Current state

## Current goal

## Completed this session

## Files changed or important files

## Decisions made

## Verification performed

## Verification skipped or still needed

## Known risks and constraints

## Blockers or user actions required

## Recommended next step

## Read next time
```

## Make the restart prompt safe

When useful, end with a short, copyable prompt. Include the project, authoritative records, safe first action, expected result and the limits that remain in force. A prompt summarises the scope and cannot grant new authority.

> Read the current handoff and active plan. Check the working tree against the recorded revision. Resume stage 3 at the interrupted-write fixture and verify the receipt before replay. Preserve the pending installation test and release hold.

Replace the example with the actual project paths and task. Summarise decisions without copying chat transcripts. Never invent progress or infer a pass from a planned command. Avoid secrets, private data, connection strings, sensitive logs and irrelevant machine-specific paths. Redact sensitive arguments while retaining safe reproduction steps.

## Verify and report

Reread the handoff as if starting fresh. Check every live path, plan status, evidence reference and proposed command. Confirm the next action is possible from the recorded state and cannot repeat a consequential effect. Check for misleading old blockers, hidden prerequisites, abandoned assumptions and actions the user has already completed. Update any required context or solution index.

Report the handoff path or inline text, key state, verification performed and outstanding, remaining blocker or uncertainty, first action, any genuinely required user step and anything intentionally omitted.
