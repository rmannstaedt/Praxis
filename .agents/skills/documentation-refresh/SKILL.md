---
name: documentation-refresh
description: Refresh engineering or user documentation by comparing requirements, code, tests and observed behaviour in both directions.
---

# Reconcile documentation

Start with the [shared guidance](../../framework/start.md) and this skill’s optional `references/project-guidance.md`.

Identify audience, authoritative requirements, stable rule IDs, decision records, local document roles and status conventions. Separate intended guarantees, current behaviour, proposed work and history. Use the existing canonical document for each claim.

1. For each consequential statement trace the implementation, caller and evidence. Then follow changed behaviour back to the documents a user or maintainer relies on.
2. Classify each claim as implemented, partial, missing, implemented but undocumented, or unclear. For example, a promised retry that loses identity is an implementation gap. Preserve the requirement and ID, record the gap and propose a test. Resolve ambiguous product intent with its owner.
3. Correct stale instructions and examples within scope. Preserve history, local status terms, unrelated edits and explicit exceptions. Keep current status, decision records and handoff consistent without duplicating rule definitions. Inspect changed public comments where applicable.
4. Verify paths, anchors, commands, examples, solution entries and cross-references against the checkout. Flag missing templates and retired locations. Run only authorised examples in a suitable environment.

Report documents changed, claims checked, code gaps, unresolved decisions and verification limits. A documentation task grants no implicit permission to change product behaviour.
