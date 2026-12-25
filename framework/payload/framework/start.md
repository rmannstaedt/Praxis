# Working with the pinned Praxis skills

Read the project's `AGENTS.md`, `.agents/project-profile.md`, active decisions and applicable plan. Check the actual branch, pending edits and task boundary. A document can describe a future action without authorising it. Preserve unrelated work. If this checkout has no valid pin or a required source is missing, report the gap before relying on that capability.

## Select the guidance

1. Use the skill for the requested job. Read the selected skill's sibling `references/project-guidance.md` if present. That file belongs to this project. Check its applicability against the current repository and task. Keep examples and instructions for other projects out of the decision. Follow its current links to commands, examples, restrictions, decisions and relevant local standards. Verify old paths before using them.
2. Use [engineering standards](standards.md) and the [review policy](policy.md). The project selects modules in `.agents/framework.json`. The lock records the resolved set. Load `modules/<name>.md` for each applicable installed module other than core, including dependencies. Keep SDK selections, supported provider versions and tool commands local.
3. For each outcome keep the requirement, responsible component, affected readers, verification, limitations and remaining obligations together. Use stable IDs from the project. Carry this evidence between plan, reviews, corrections, documentation and handoff. Link one existing record instead of copying mutable status across documents.

## Choose the right workflow

| Request | Begin with | Pass on |
| --- | --- | --- |
| Assess ownership, dependencies or a design | `architecture-review` | Boundary map, guarantees and counterexamples |
| Find defects or review a correction | `code-review` | Findings, affected readers, evidence and open proof |
| Evaluate an interaction or interface | `ui-review` where installed | Journey, transitions, user impact and reproduction |
| Decide whether to restructure | `refactor-planning` | Justification, alternatives and preservation boundary |
| Turn an outcome into staged work | `implementation-plan` | Durable stages, decisions, checks and rollback |
| Carry out authorised stages | `plan-runner` | Changed proposal, actual verification, dispositions and progress |
| Reconcile claims and current behaviour | `documentation-refresh` | Corrected claims, implementation gaps and evidence |
| Pause or transfer work | `handoff-generation` | Verified state, explicit holds and next safe action |

Use related skills when their decisions are needed. Reuse an existing plan or review record. Avoid starting a second execution loop. Check availability before invoking a skill. Where a needed capability is missing, report its effect on the task and continue work that remains supported.

## Which rules can block work?

| Level | Authority | How to apply it |
| --- | --- | --- |
| Hard requirement | Integrity, safety or evidence obligation | Preserve it. Stop dependent work on a conflict and report the two sources and the consequence. |
| Project requirement | Explicit project decision, contract, user constraint or binding plan | Enforce within its scope, including stricter acceptance and environment rules. Only the responsible authority can change it. |
| Strong default | Recommended way to meet a goal | Use unless concrete evidence justifies an exception. Record the alternative and its consequences. |
| Advice | A useful option or preference | Label as optional. Advice alone never blocks. |

Procedures below describe the normal workflow. Standards label binding invariants and defaults. Resolve routine engineering choices within authority. For an unresolved material choice, collect decisions already made, name the affected stage, give options, costs and a recommendation, and ask the decision owner before dependent changes. Continue independent authorised work.

## Completion

A stage can close when the agreed outcome is demonstrated on the current proposal, required checks and independent reviews are accounted for, blockers have evidenced dispositions, and affected documentation and the plan agree. Record any unmet condition and a precise resume point. Keep release, live-environment and desktop obligations visible under their own milestones.
