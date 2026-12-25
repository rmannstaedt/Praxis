---
name: code-review
description: Review correctness, regressions, failure paths and test evidence for a proposed change or a requested code audit.
---

# Review behaviour

Start with the [shared guidance](../../framework/start.md) and this skill’s optional `references/project-guidance.md`.

## Establish the assignment

Apply the [review policy](../../framework/policy.md). Read the request, diff against the exact parent, plan, applicable rules, prior findings and test results. Confirm the export matches the proposed tree. In review mode give findings and evidence. Make corrections only in a separately authorised implementation role.

## Trace the outcome

- For each affected entry point, follow success, failure and cancellation through the write, returned value, next decision and lasting observable effect. Check unchanged consumers. Work backwards from each caller's assumption to the guarantee actually offered.
- Apply the [code review checks](references/code-review-checks.md) and selected technology references. Compare actual tests to each consequential branch. Trace a result through a realistic workflow even when unit checks pass.
- Investigate cyclomatic complexity, dead code and all three duplication categories for the affected behaviour. Compare the implementer's decision with a concrete alternative across the caller, helpers and recovery paths. Challenge both unnecessary abstraction and unexplained retention. A score or text match alone cannot justify a blocker.
- Record what tools measured, what you inspected manually, which checks are unavailable and which project requirements remain open. If a checker is missing, report that gap and trace the decision by hand. Keep required verification outstanding until it runs. The implementing agent owns investigation and repairs. Escalate unresolved material decisions to the project owner.
- For a correction, inspect the delta from the rejected proposal and the effects of the remedy. Account for prior coverage and dispositions using the common policy.

## Report

Lead with findings ordered by impact. Give the shortest reproduction and source location that show the consequence. Separate missing proof, observed violations and optional refinements. If no blocker remains, identify what was covered, what remains untested and the exact scope of that conclusion.
