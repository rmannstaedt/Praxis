---
name: implementation-plan
description: Plan a feature, correction or staged engineering change with observable outcomes and verification. Use for planning before implementation.
---

# Plan a change

Start with the [shared guidance](../../framework/start.md) and this skill’s optional `references/project-guidance.md`.

## Establish the outcome

Read the request, active plans, relevant decisions, implementation, actual consumers, tests and current status. Separate requested behaviour, current behaviour and assumptions. Reuse an existing plan when it covers the same outcome. Follow the local template if it exists. If absent, report that and use the outline below in the project's established plan location. A planning request authorises planning only.

## Make the plan executable

- State the goal, exclusions, starting revision, affected owners, stable requirements, invariants, known risks and rollback boundary. Prefer one verifiable stage when practical. Save substantial, risky or cross-session work as a durable plan.
- For each stage specify prerequisites, affected files and contracts, ordered actions, expected visible result, failure behaviour, regression fixture, checks, evidence and an exit condition. Order foundational changes before readers. Specify intermediate compatibility and recovery for data or format changes.
- Resolve material choices early. Record each decision with its owner, affected steps and consequences. Separate blockers from optional improvements.
- Name follow-up reviews for implementation, responsibility changes or interaction changes. Use the [review policy](../../framework/policy.md). Identify any binding stage or final revision rule and its source. Plan documentation and handoff updates. Keep manual release tests distinct.

## Deliver

Record status, first executable step and how to resume. Include final user tests with prerequisites, sample inputs, actions, expected results, cleanup and known limitations. Check references, local solution entries and the plan's feasibility against the checkout. Return the plan path, decisions needed and proposed first stage.
