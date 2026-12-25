---
name: architecture-review
description: Review responsibility, dependency direction, runtime boundaries and state ownership in a design or implementation.
---

# Review architecture

Start with the [shared guidance](../../framework/start.md) and this skill’s optional `references/project-guidance.md`.

Use the [review policy](../../framework/policy.md). Establish the intended boundary from decisions and project rules. Read the actual composition roots, dependency declarations, runtime entry points and tests. Remain read-only for a review.

1. Map components, permitted dependencies and who owns each decision and state transition. Trace one representative workflow from initiation to durable result and the reader that publishes it. Include cross-process responsibilities, shutdown and recovery where applicable.
2. Compare intended and actual edges. Look for bypasses through shared helpers, callbacks, generated wiring or persistence types. Test the compiled graph where the project supports it. A folder layout alone cannot demonstrate isolation.
3. Examine duplicate policy, lifetime mismatch, stale projections, circular dependencies and failures between owners. Use the [shared standards](../../framework/standards.md) to assess cohesion and identity. Test whether a second implementation can honour the same contract. Explain how a proposed split or consolidation reduces a concrete failure or change cost.
4. Check the effect on earlier decisions, documentation, rollout compatibility and rollback. For each finding identify the boundary, actual dependency or state flow, consumer impact and a test that would enforce the intended rule.

For duplicated knowledge, trace the rule from its authoritative input to every affected decision, including projections and independent readers. Compare boundary outcomes even when there are no matching lines. Where consolidation would cross a necessary boundary, identify the shared contract and the tests that keep the implementations consistent. Preserve intentional repetition when each check protects a distinct state or moment. Assess the cost of splitting or merging across the whole operation, including coordination, failure handling and the number of places that must change.

Return the observed ownership map, findings, evidence and gaps. Separate decisions requiring project authority from routine implementation corrections.
