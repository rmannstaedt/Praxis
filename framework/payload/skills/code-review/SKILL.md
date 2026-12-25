---
name: code-review
description: Review code, a diff, a correction or a solution for bugs, contract failures, unsafe state changes, complexity, duplication, dead code and gaps in test evidence. Use for code audits and regression reviews.
---

# Review code and consequences

Start with the [shared guidance](../../framework/start.md). Read this skill’s `references/project-guidance.md` if present and the applicable installed modules. Apply the [review policy](../../framework/policy.md) for scope, evidence, independence and corrections.

## Establish the assignment

Confirm the request, exact parent and proposed content, affected requirements, applicable standards, existing user edits, previous review, tests and stated exclusions. Compare a change against its actual base. For a solution audit fix the baseline even when there is no diff. Identify pre-existing problems separately from regressions.

Remain read-only as reviewer. Give a repair direction and regression check. If separately authorised to fix findings, limit edits to that authority, protect other work, check the agreed behaviour and obtain fresh review where required. Independent reviewers hand findings back to the implementer.

Default to Focused for a bounded change or correction. Include callers, unchanged readers and shared implementations until the consequences are bounded. For Full, inventory the whole solution. Keep review breadth independent of the test inventory.

## Review procedure

1. **Inventory the implementation.** Account for every project and component in scope, including production code,
   tests, entry points, dependencies, and behavior-affecting configuration, scripts, schemas, and migrations. Identify
   supported runtime and deployment variants. Account for generated and external code through the maintained
   inputs, integration contracts, and behavior the system relies on.
2. **Track coverage before and during the review.** Map each project or component to the applicable sections of
   the bundled checklist. Inspect the implementation and tests of each component. Record the code and evidence
   examined, the assessment, and any open check. Include areas with sound results and give reasons for checks that
   are inapplicable.
3. **Check behavior across boundaries.** Follow actual entry points, state transitions, and error handling through
   callers and consumers. Examine normal, edge, and failure paths, including applicable contention, cancellation,
   retry, partial completion, restart, and recovery. Trace identity, authorization, data, and verification through
   each implementation that carries them forward.
4. **Finish all applicable passes.** Prioritize safety-critical and high-impact code for depth and use multiple
   passes for large solutions. Carry the inventory and coverage forward until the requested scope is addressed.
   If an applicable area remains unreviewed, continue where evidence is available and label the assessment partial.
   Name the unreviewed area, its blocker, and the evidence needed to finish it. Record source inspection, prior test
   evidence, checks executed during this review, and remaining runtime verification separately.

Use the [code review checks](references/code-review-checks.md) throughout the review. Read all applicable sections, including comments and contracts. Supplement them with the selected technology modules. For generated code check the generating input, regeneration path and resulting behaviour. Check both the old and new sides of a removal, including configuration and packaging.

## Review connected paths

Follow consequences through callers, implementations, tests, contracts, DTOs, persistence and artifact paths,
DI registrations, UI and CLI entry points, database queries and migrations, service and job paths, verification
and finalization paths, and error reporting. Apply this to explicitly scoped reviews wherever adjacent behavior
is needed to assess the code in scope.

When code mutates state that is also represented in a UI projection, cache, external system, local database, generated artifact, queue, report, or read model, trace both the mutation path and the next consequential read path. Consequential readers include billing/previews, reports, exports, audits, permissions, finalization, cleanup, synchronization, destructive actions, and any UI that claims the operation succeeded.

For a stateful UI or unintended-mutation defect, do not stop after finding one plausible event handler. Inventory every route by which framework or application state can write to the model, including bindings and their update triggers, selection/current-item synchronization, validation and converters, event handlers, commands, behaviors, collection-view state, and deferred callbacks. Compare the lifetime and identity of each source with the lifetime and identity of the record being edited. A programmatic or framework-generated value change is not evidence of user intent.

## Domain identity, lineage and reference integrity

When reviewing durable business data, do an explicit identity pass.

Follow each identifier across the following representations.

- UI/view models, commands, requests, and use-case inputs.
- Domain drafts, final/issued records, snapshots, and result models.
- Repositories, persistence entities, migrations, and query projections.
- External API payloads and local mapping records.
- Generated PDFs, reports, exports, logs, and read models when they support later actions.

Test each point against the actual behaviour and its contract.

- Each state change targets an exact durable entity.
- Each successful state-changing command updates the source that later consequential readers actually query before it reports success.
- IDs needed downstream are preserved rather than dropped because the immediate display does not need them.
- Financial, tax, invoice, payment, receipt, credit, audit, import/export, reconciliation, printed, completed, locked, or finalized state is never inferred from names, dates, times, titles, prices, filenames, formatted text, or other descriptive fields.
- Snapshots are used for historical display while stable references are used for ownership and state application.
- Natural keys are documented, validated, constrained, immutable enough for the domain, and tested against collision/edit cases.
- Missing, stale, deleted, or ambiguous references fail safe instead of falling back to broad matching.
- Cleanup, refresh, reconciliation, cache invalidation, startup repair, or background work is a recovery fallback and not the only path that makes a just-completed user action safe.
- Database schema, persistence entities, domain models, DTOs, and tests agree about required identities and null/default behavior.
- Tests include duplicate descriptive values such as same name/date/time/category/amount where state must remain distinct.

For state held in multiple places, record each operation, authoritative mutation, visible projection, next decision and its source, failure window and repair owner. Try the action immediately, after a failed refresh and again after restart. Observe the actual downstream decision as well as its inputs.

Try to reproduce these failures.

- A command removes or changes one representation and updates visible state, but a later billing/report/export/audit/permission/destructive workflow still reads a stale row, cache entry, queue item, artifact, or projection.
- A command writes local durable state and shows success, but the external item, generated artifact, queue message, cache, search index, or read model used by later workflows was not created or updated.
- Tests cover the mutation and downstream reader independently but not the immediate sequence `mutate -> downstream read`.

## Identify the faulty contract

Work back from the first decision that depends on a result. Compare these possibilities before recommending a repair.

| Failure | Example | What would settle it |
| --- | --- | --- |
| The contract omits a distinction | A single flag covers accepted and completed | Which states cause the next caller to act differently? |
| The caller assumes too much | A display query omits inactive records. Cleanup assumes a complete inventory. | Add a hidden record, invoke cleanup and inspect what survives. |
| An implementation breaks the promise | A verifier returns success when it cannot read the result | Exercise each implementation with the same unreadable result and inspect subsequent publication. |

Check the domain, storage, mapping and presentation boundaries for information loss. Common examples include an unknown value defaulting to zero, a partial result converted to an empty list and an exception translated into success. Check logging, user messages and any destructive action that follows.

## Investigate maintainability

- Examine the effective configuration, included projects and exclusions before trusting analyser output. Record the tool, rule, threshold, scope, location and result. If a checker is missing, report that gap and trace the decision by hand. Keep mandatory checks open.
- For cyclomatic complexity, trace interacting branches and invariants, particularly cancellation, rollback, conflicting states and retry. Compare leaving a cohesive method intact with a specific extraction. Count the new decisions, inputs and failure paths in callers and helpers. Explain which shape is easier to verify. A threshold starts an investigation. It cannot settle the design.
- For dead code, prove reachability or obsolescence across configuration, reflection, bindings, generated references, compatibility inputs, resource lookup and packaging. Distinguish an impossible branch from an untested branch. Identify the proof needed before removal.
- For duplicated implementation compare behaviour and reasons to change. For duplicated knowledge find all decision owners even when text differs. Compare examples just below, on and above the boundary. For intentional repetition identify the intervening event, trust boundary or state change and check that each observation is fresh.
- Record the case, consequence, alternatives, conclusion and regression evidence. The implementing agent investigates and repairs. The reviewer challenges the conclusion. Escalate unresolved material decisions to the project owner.

## Verify the evidence

Read tests for what they observe and what would make them fail. Check the regression against the old behaviour where possible, a neighbouring success, a realistic consumer and effects that must never occur. A state leak requires the earlier interaction that creates it. A race needs controlled ordering. A recovery claim requires the actual durable state after restart.

Compare static diagnostics, executed tests and direct workflow observations. Identify gaps in each. Explicitly record unavailable tools, skipped suites and untested environments. Keep interactive testing within the project's desktop rules. For corrections, compare the rejected and proposed versions, recheck all affected guarantees and carry the full blocker history forward.

## Review Priorities

Use this order to guide investigation. Rank actual findings by consequence.

1. Data loss, corruption, false success, unsafe destructive behavior, stale split-source state reaching a consequential reader, state attached to the wrong durable entity, or security/trust-boundary failures.
2. Authorization, path traversal, external input, process execution, secret/privacy, tenant/user/workspace boundary risks.
3. Verification correctness, proof, finalization, idempotency, and durable state truthfulness.
4. Persistence, database, artifact, migration, queue, cache, identity, lineage, or durable-reference consistency risks.
5. Cancellation, retry, timeout, resume, shutdown, and partial-failure recovery correctness.
6. Timing, ordering, scheduling, clock, and machine-speed assumptions that can cause false success, late regressions, or hardware-dependent correctness.
7. Runtime bugs, exceptions, races, deadlocks, resource leaks, and thread/UI-affinity problems.
8. Contract correctness and interface soundness.
9. Unbounded memory, CPU, I/O, database, network, rendering, or concurrency cost that can hurt realistic workloads.
10. Layer boundaries and local ownership drift.
11. SOLID/design-standard adherence.
12. Test coverage and verification gaps.
13. Simplicity, readability, and maintainability.

Do not inflate minor style issues above correctness or safety.

## Deliver the review

Lead with findings as specified in the policy. Classify each as a bug, contract failure, design issue, standards violation, performance risk, test gap, documentation mismatch or architectural concern. Include the shortest reproducible sequence, expected and actual effects, location and outstanding proof.

Summarise coverage by component and concern, including sound areas, exclusions and remaining checks. Name any needed `architecture-review`, `ui-review`, `refactor-planning` or `documentation-refresh` and explain why. If no blocker remains, state exactly what that conclusion covers.
