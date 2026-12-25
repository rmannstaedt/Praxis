---
name: refactor-planning
description: Decide whether a structural change is justified. Use for proposed extractions, consolidation, ownership moves, excessive complexity, duplicated rules and behaviour-preserving migrations. Plan verification and rollback before editing.
---

# Plan a refactor

Start with the [shared guidance](../../framework/start.md). Read this skill’s `references/project-guidance.md` if present and the applicable installed modules. Apply the [review policy](../../framework/policy.md) for scope, evidence, independence and corrections.

## Decide before designing

Default to planning. Inspect the affected implementation, actual callers and runtime wiring, public contracts, tests, Git changes, known defects, accepted architecture and overlapping plans. Leave production code, project settings and unrelated documents untouched. A justified plan and its normal bookkeeping belong to planning. Execution requires authority.

Trace one representative change through the current owners and identify the concrete cost. Find the smallest example of a wrong decision, expensive change, broken substitution, regression or test that cannot be written at the right boundary. Record what you observed and which explanation remains uncertain.

Compare three options against the same criteria. Keep the structure, make a local change, or change ownership. Assess each for correctness, safety, clarity, cohesion, testability, compatibility, realistic performance, coordination cost and the next known change. State which evidence would change the recommendation.

Conclude **justified**, **unnecessary** or **needs investigation**. A style preference, score, class size or speculative future use is insufficient. A local bug fix, a missing test or better documentation may resolve the problem. If so, explain the smaller action and stop. If uncertain, name the specific measurement or trace that resolves it. Avoid creating a refactor plan for work the evidence cannot justify unless an investigation plan was requested.

## Map ownership before and after

Draw the dependency direction and actual control flow. For each responsibility identify these facts.

- What responsibility is misplaced, duplicated, fragmented, or overloaded.
- Which layer/component should own it.
- Which layer/component currently owns it.
- Which callers depend on current behavior.
- Which contracts need to change.
- Which tests protect behavior.
- Which user-visible behavior must remain unchanged.

Locate the owner that has the necessary facts, lifetime, authority and failure context. Name the policies and technical details that vary independently. Include registrations, callbacks, generated code, tests, shared utilities and consumers outside the changed project. Show what moves, what stays and who will own transitions during the move.

Check the five design principles in context. List independent reasons to change, how a real variant would be added, whether a substitute preserves every caller's assumptions, which unused operations clients must depend on and whether infrastructure dictates business policy. Translate any weakness into a demonstrated consequence.

## Compare structural choices

The following are candidate changes. Use the project's own roles and direction of dependencies.

- Extract cohesive responsibility from a broad class.
- Consolidate over-fragmented miniature classes into a coherent component.
- Move policy from Infrastructure/UI/CLI/endpoint/host code into Application.
- Move technical detail from Application/Core into Infrastructure.
- Split orchestration from execution.
- Split planning from execution.
- Split validation from mutation.
- Split calculation from persistence/side effects.
- Clarify a weak contract or result model.
- Introduce a narrow interface at the owning layer.
- Remove a ceremonial interface or abstraction.
- Replace duplicated conditionals with a shared policy object, strategy, or domain method.
- Replace boolean mode flags with separate methods, options, strategy, or workflow model.
- Introduce an adapter around framework, OS, database, network, or external-process concerns.
- Move UI mechanics out of business/application logic.
- Move backend execution out of Presentation/ViewModels.
- Improve DI registration or lifetime boundaries.
- Add characterization tests before changing structure.

Prefer composition for independent variation. Consider inheritance for a stable family only when each variant preserves the base guarantees. Keep a small class with a useful boundary. Consider reuniting fragments that always change together, have no useful independent role and force the reader to reconstruct one decision across many calls.

| Signal | Investigate | Preserve |
| --- | --- | --- |
| Complex method | Compare the existing control flow with the proposed helpers, flags, callbacks and caller obligations. Trace cancellation between every effect. | Visible ordering, failure handling and recovery. Keep the cohesive form when splitting makes the whole operation harder to verify. |
| Similar blocks | Determine whether the implementations have the same inputs, lifecycle, side effects and reason to change. | Separate policies that happen to look alike. |
| Same rule expressed differently | Find every owner, test just below, on and above the boundary and compare outcomes. | One authoritative decision or common contract tests for independently deployed implementations. |
| Repeated guard | Identify what could change while waiting, after preview or across a trust boundary. | Fresh validation at each boundary. Sharing the rule does not permit sharing a stale result. |
| Apparently unused path | Trace configuration, bindings, generated consumers, stored formats and compatibility commitments. | Supported entry points until there is evidence of retirement. |

For example, consider a reservation checked before queueing and again after acquiring a lock. A shared eligibility function may remove conflicting policy. Calling it once and caching the answer can admit a reservation that expired while waiting. Plan a controlled wait across expiry and verify both refusal and absence of a write.

## Define the preservation boundary

Write a comparison of the baseline and proposed results before planning the move.

- Observable behavior that must remain unchanged.
- Public APIs, CLI behavior, UI behavior, or integration behavior that must remain compatible.
- File formats, artifacts, logs, reports, schemas, migrations, and data behavior that must remain compatible.
- Error handling and failure reporting that must remain equivalent.
- Performance/resource characteristics that must not regress for realistic workloads.
- Tests or scenarios that should pass before and after.
- Behavior intentionally allowed to change.

Include identity and history, null and default values, ordering, timing, cancellation, retry precedence, partial effects, access checks, resource ownership, progress and observability. Separate intentional behaviour changes from the structural move. If current behaviour contradicts a binding requirement, document the defect and its own expected correction. Avoid enshrining the defect as a guarantee.

## Sequence the change

Use [implementation planning](../implementation-plan/SKILL.md) for a substantial, risky, cross-layer or cross-session refactor. Update an overlapping plan. For a small local change give the same reasoning concisely. Follow the local template, path, status, numbering and indexing rules.

1. Establish characterisation tests at the public boundary before moving logic. Capture representative inputs, observed outputs, ordering, durable state and known exceptions. Record the clean baseline and any pre-existing failures.
2. Define the smallest coherent ownership change. Identify concrete files, types, commands, registrations, schemas and callers. Give the first step, compatibility period if needed, switch point and rollback trigger.
3. Move one responsibility with its tests and wiring. Keep one authority for writes. When comparing old and new implementations, use isolated copies or pure calculations. Never duplicate a live effect to compare results.
4. Switch callers, verify substitutes and error paths, then check every supported route for reliance on the previous owner. Retire a bridge only after its consumers, persisted inputs and rollback obligations have been accounted for.
5. Compare the result against the baseline. Explain every observable difference. Record proof that the original cost decreased and that the replacement has not introduced another source of truth.

Give each stage a type, entry conditions, concrete steps, constraints, expected result, tests, evidence, stop or continue decision, recovery point and documentation impact. Prefer reversible, buildable boundaries. When a single change is safer, explain why an intermediate state would be invalid.

## Verification and rollback

For each meaningful step, choose the lowest test level that can observe the behavior at risk. Use characterization tests
where the existing behavior is uncertain. Exercise real provider, service, or UI boundaries when those boundaries determine
the outcome. When relevant, record the fixtures, environment, expected behavior, and evidence to capture.

Consider the following checks.

- Existing tests that should remain green.
- Characterization tests needed before structural change.
- Unit tests for moved/extracted/consolidated logic.
- Integration/scenario tests for workflows crossing layers.
- UI or manual checks where automated tests are impractical.
- Build commands.
- Focused test filters.
- Static analysis, nullable warnings, formatting, migration checks, or compiler warnings when useful.

Do not claim a refactor is safe only because it compiles. For safety, security, persistence, artifact, service/job, endpoint, database, migration, verification, or UI changes, identify behavioral tests or scenario checks.

For each stage identify the following risks and safeguards.

- Highest-risk step.
- Likely regression points.
- Data/artifact/schema compatibility risks.
- Runtime topology or DI risks.
- User-visible behavior risks.
- Tests that catch regressions.
- Rollback strategy.

Name the rollback owner, trigger, last reversible point and how to verify recovery. Distinguish reverting code from reconstructing changed data. Plan a restore rehearsal or forward repair for irreversible conversions. Compare performance with the same data, environment and workload.

## Deliver the recommendation

Lead with the verdict, evidence, trade-offs and smallest safe first step. Include the current and proposed ownership map, preservation boundary, affected consumers, verification and rollback strategy, plan path and unresolved decisions. Name the setup, architecture, requirement, progress and handoff records to refresh.

Include `code-review` for substantive changes, `architecture-review` for ownership or topology, `ui-review` for affected interactions and `documentation-refresh` for changed guarantees. Explain material exclusions. Identify any binding independent or final obligations. A checkpoint asks the agent to reassess the evidence. Reserve user decisions for actual material choices and explicit holds.
