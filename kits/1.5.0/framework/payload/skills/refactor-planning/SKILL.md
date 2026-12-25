---
name: refactor-planning
description: Assess whether restructuring is justified and plan a behaviour-preserving refactor with regression proof and rollback.
---

# Plan a refactor

Start with the [shared guidance](../../framework/start.md) and this skill’s optional `references/project-guidance.md`.

## Is the change justified?

Identify a concrete cost such as conflicting ownership, duplicated policy, repeated defects or an untestable boundary. Trace a representative change through the current responsibilities and clients. Compare leaving it alone, a local simplification and the smallest useful structural change. Explain the trade-off. Stop with a recommendation if no refactor is warranted.

## Define the preservation boundary

Inventory callers, interfaces, identity, data formats, ordering, timing, resources, errors, side effects, UI behaviour and recovery as applicable. Separate desired behaviour changes into explicit decisions. Check that the proposed owner has the information and lifetime it needs. Preserve real substitution points and avoid parallel sources of truth.

## Deliver the plan

Use [implementation planning](../implementation-plan/SKILL.md) to record the proposed owners, before and after dependency flow, characterisation tests, migration sequence, compatibility period, rollback points and removal criteria. Include architecture and other affected reviews, documentation impact and a final comparison with the baseline. Save the plan when warranted. Leave production files untouched in planning mode.
