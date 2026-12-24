# Working with the pinned Praxis skills

Read the project's `AGENTS.md`, `.agents/project-profile.md`, active decisions and applicable plan. Check the actual branch, pending edits and task boundary. A document can describe a future action without authorising it. Preserve unrelated work. If this checkout has no valid pin or a required source is missing, report the gap before relying on that capability.

## Select the guidance

1. Use the skill for the requested job. Read the selected skill's sibling `references/project-guidance.md` if present. That file belongs to this project. Follow its current links to commands, examples, restrictions, decisions and relevant local standards. Verify old paths before using them.
2. Use [engineering standards](standards.md) and the [review policy](policy.md). The project selects modules in `.agents/framework.json`. The lock records the resolved set. Load `modules/<name>.md` for each applicable installed module other than core, including dependencies. Keep SDK selections, supported provider versions and tool commands local.
3. For each outcome keep the requirement, responsible component, affected readers, verification, limitations and remaining obligations together. Use stable IDs from the project. Carry this evidence between plan, reviews, corrections, documentation and handoff. Link one existing record instead of copying mutable status across documents.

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
