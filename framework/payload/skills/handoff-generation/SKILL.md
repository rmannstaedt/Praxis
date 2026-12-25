---
name: handoff-generation
description: Write or refresh a concise handoff, restart prompt or session checkpoint. Use when pausing, transferring or resuming work, preserving decisions, verification, outstanding obligations and the next safe action.
---

# Hand work over

Start with the [shared guidance](../../framework/start.md). Read this skill’s `references/project-guidance.md` if present and the applicable installed modules.

A future session should be able to resume without chat history. Use this skill for a requested handover, a multi-session transition, a blocked stage or work with an important pending acceptance condition. Avoid unnecessary handoff files for self-contained edits.

## Reconstruct current state

1. Find the requested destination or the current handoff through project guidance, the active plan and any context index. Update the existing record. Use the established context directory for a new file, otherwise `HANDOFF.md` alongside project documentation or at the repository root. For a chat-only request or read-only assignment, return the handoff directly and identify the intended location.
2. Read current goals, relevant prior handoff, plan status, decisions, user amendments, progress and verification evidence. Inspect the actual branch, revision, staged, unstaged and untracked changes, central files and recent commits. For a folder without Git, record the available snapshot and limits.
3. Compare each completion claim with current files and the proposal actually verified. Distinguish user work, changes made in this session and uncertain ownership. Preserve unrelated work and pending edits. Do not clean up the checkout to simplify the handoff.
4. Resolve stale references and completed blockers in the active summary. Preserve historical evidence in its owning record. If two sources disagree, reconcile them from evidence, use `documentation-refresh` within authority or name the conflict and affected action. Keep suggestions distinct from accepted decisions.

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
| Resume | First files to read in order, first executable step, expected result, how to verify it and what to do if it fails |

## Handle common pause points

- **Mid-stage.** State what is already applied and what would be unsafe to repeat. For an interrupted write, identify the authoritative receipt or state to inspect before retry. Record the current owning stage.
- **After a rejection.** Preserve every open finding and the rejected proposal. Link the correction, proof still required and the last accepted coverage. Keep the plan active where a stage remains open.
- **Pending acceptance.** Identify the precise artifact and checks already performed. Keep the required user scenario, prerequisites, expected outcome and dependent release action visible. Never infer acceptance from a build or a lack of response.
- **Work complete.** Point to the completed record and final evidence. Retire obsolete next steps in the live summary. Identify optional work as optional. Do not create a new obligation solely to supply a next step.

## Make the restart prompt safe

When useful, end with a short, copyable prompt. Include the project, authoritative records, safe first action, expected result and the limits that remain in force. A prompt summarises the scope and cannot grant new authority.

> Read the current handoff and active plan. Check the working tree against the recorded revision. Resume stage 3 at the interrupted-write fixture and verify the receipt before replay. Preserve the pending installation test and release hold.

Replace the example with the actual project paths and task. Avoid secrets, private data, connection strings, sensitive logs and irrelevant machine-specific paths. Redact sensitive arguments while retaining safe reproduction steps.

## Verify and report

Reread the handoff as if starting fresh. Check every live path, plan status, evidence reference and proposed command. Confirm the next action is possible from the recorded state and cannot repeat a consequential effect. Check for misleading old blockers, hidden prerequisites, abandoned assumptions and actions the user has already completed. Update any required context or solution index.

Report the handoff path or inline text, current result, remaining blocker or uncertainty, first action and any user step that is genuinely required.
