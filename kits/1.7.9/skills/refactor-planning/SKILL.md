---
name: refactor-planning
description: Evaluate behaviour-preserving changes to ownership, dependencies, abstractions and cohesion before editing. Compare extraction, consolidation and a local fix. Save an executable plan when justified.
---

# Plan a refactor

Start with the [shared guidance](../../framework/start.md). If `references/project-guidance.md` exists, check its applicability and use the matching local instructions. Apply the [review policy](../../framework/policy.md) for scope, evidence, independence and corrections.

Use the [My Thoughts progress log](../../framework/start.md#my-thoughts-progress-log) for longer refactor planning tasks.

## When to investigate structure

- A code review or architecture review found structural drift.
- A class, service, ViewModel, repository, controller, handler, worker, job, adapter, module, or project has unclear responsibility.
- A bug is persistent, recurring, or difficult to fix locally.
- Adding a feature requires changes in too many unrelated places.
- Logic is duplicated across layers, services, handlers, validators, projectors, UI code, database code, or adapters.
- Ownership is unclear between Domain/Core, Application, Infrastructure, Presentation, CLI, service, worker, job, endpoint, database, or adapter code.
- A contract or abstraction is too weak, broad, misleading, or placed in the wrong layer.
- A workflow is hard to test because orchestration and details are tangled.
- Design is over-fragmented into many tiny, overlapping classes.
- Several classes always change together and may represent one missing cohesive concept.
- A class has become too broad and needs responsibility extraction.
- Inheritance, composition, interfaces, or dependency inversion need reconsideration.
- The obvious place to add new behavior feels wrong.
- Changing the code feels unusually risky because side effects are unclear.

Do not refactor merely because code is imperfect, long, unfamiliar, inelegant, or not shaped like a preferred pattern.

## Required standards

Use the [standards index](../../framework/standards.md) and [review policy](../../framework/policy.md) with the matching modules below. Apply layer, SOLID and integrity checks before proposing a split. Compare complexity before and after, identify duplicated knowledge and preserve intentional validation at distinct boundaries. Plan to correct headers, comments and data-flow descriptions wherever responsibilities move.

## Supporting modules

Apply these guides to both sides of the proposed move and any intermediate state. Resolve the guides in the `modules/` directory beside the shared `start.md`. Apply every matching rule, including dependencies.

- Read `ui.md` for state, presentation ownership or user-visible behaviour. For Windows Presentation Foundation, also read `wpf.md` and `dotnet.md`.
- Read `dotnet.md` for assembly direction, registrations, lifetime and build impact in managed projects.
- Read `services.md` for service boundaries, job lifetimes or timing changes. Use `durable-files.md` for compatibility of files, publication order and recovery.
- Read `database.md` for record identity, schema, query and transaction boundaries. Add `sqlite.md` for SQLite and `sqlserver.md` for SQL Server wherever each is used.

If a matching guide is absent, name the gap and the evidence still needed. Use available project guidance and keep unresolved obligations open.

## Decide before designing

Use `domain-analysis` before choosing new boundaries. For each affected rule, compare confirmed intent with observed behaviour. Trace ownership, identity, exceptions and state changes before and after the move. Preserve context-specific meanings even when implementations look alike. Turn examples and counterexamples into preservation tests. Isolate disputed choices, continue work valid under either answer and record any behaviour change for separate approval. An unconfirmed assumption cannot justify merging rules.

Default to planning. Inspect the affected implementation, actual callers and runtime wiring, public contracts, tests, Git changes, known defects, accepted architecture, numbered rules, requirements, standards, decisions and the verification strategies of overlapping plans. State material limits on scope or evidence. Leave source, including tests, project settings and unrelated documents untouched. A justified plan and its normal bookkeeping belong to planning. Do not move files, rename symbols, change formal documentation or run broad automated rewrites. Produce a plan the user can approve, split, reject or execute in another session. Change formal docs or begin implementation only when explicitly requested.

Trace one representative change through the current owners and identify the concrete cost. Find the smallest example of a wrong decision, expensive change, broken substitution, regression or test that cannot be written at the right boundary. Record what you observed and which explanation remains uncertain.

Compare three options against the same criteria. Keep the structure, make a local change, or change ownership. Assess each for correctness, safety, clarity, cohesion, testability, compatibility, realistic performance, coordination cost and the next known change. State which evidence would change the recommendation.

Conclude **justified**, **not justified** or **investigate first**. Assess readability, resource predictability, contract clarity, duplication of rules and alignment with the accepted architecture. Reject changes that create unnecessary behaviour changes, add abstraction without clarity or cost more in risk than they return. A style preference, score, class size or speculative future use is insufficient. A local bug fix, a missing test or better documentation may resolve the problem. If so, explain the smaller action and stop. If uncertain, name the specific measurement or trace that resolves it. Avoid creating a refactor plan for work the evidence cannot justify unless the user requested an investigation or cleanup plan.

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

Name the boundary for each responsibility, including CLI input parsing, transport and IPC, reporting and operational diagnostics when present. Trace decisions and data through that boundary and identify which owner should test and maintain it.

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

Prefer reversible migration steps over a large rewrite. Extract unrelated responsibilities and combine fragments of one decision. Use interfaces for a real role, substitution point or policy boundary. Prefer composition for independent variation by policy or collaborator. Consider inheritance for a stable family only when each variant preserves the base guarantees. Keep a small class with a useful boundary. Consider reuniting fragments that always change together, have no useful independent role and force the reader to reconstruct one decision across many calls.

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

For cryptographic checks compare the evidence, its source, when it is checked and what it permits before and after the move. Turning a diagnostic checksum into a reason to reject a file changes behaviour. Record that as a separate [design decision](../../framework/standards.md#before-introducing-cryptography) and preserve the existing guarantees during the refactor.

Include identity and history, null and default values, ordering, timing, cancellation, retry precedence, partial effects, access checks, resource ownership, progress and observability. Separate intentional behaviour changes from the structural move. If current behaviour contradicts a binding requirement, document the defect and its own expected correction. Avoid enshrining the defect as a guarantee.

## Sequence the change

Use [implementation planning](../implementation-plan/SKILL.md) for a substantial, risky, cross-layer or cross-session refactor. Update an overlapping plan. For a small local change give the same reasoning concisely. Follow the local template, path, status, numbering and indexing rules.

1. Establish characterisation tests at the public boundary before moving logic. Capture representative inputs, observed outputs, ordering, durable state and known exceptions. Record the clean baseline and any pre-existing failures.
2. Define the smallest coherent ownership change. Identify concrete files, types, commands, registrations, schemas and callers. Give the first step, compatibility period if needed, switch point and rollback trigger.
3. Move one responsibility with its tests and wiring. Keep one authority for writes. When comparing old and new implementations, use isolated copies or pure calculations. Never duplicate a live effect to compare results.
4. Switch callers, verify substitutes and error paths, then check every supported route for reliance on the previous owner. Retire a bridge only after its consumers, persisted inputs and rollback obligations have been accounted for.
5. Compare the result against the baseline. Explain every observable difference. Record proof that the original cost decreased and that the replacement has not introduced another source of truth.

Give each stage a goal, type, entry conditions, changed files and types, concrete steps, constraints, risks, expected behaviour and preservation test results, tests, evidence, stop or continue decision, recovery point, documentation impact and downstream actions. If the current behaviour is uncertain, make characterisation an entry condition for the dependent stage and revise the plan once the baseline is known. Prefer reversible, buildable boundaries. When a single change is safer, explain why an intermediate state would be invalid.

Name affected files and classes, risks and follow-on actions in every stage. Identify good commit and rollback points without committing. Prefer independently reversible steps. Require review before dependent stages for any change to public behaviour, durable formats, safety guarantees, dependency direction or runtime topology. Mark where user review is advisable and distinguish explicit holds from agent checks.

## Persistent implementation plans

When refactoring is justified and non-trivial, cross-layer, safety-sensitive, multi-stage or likely to span sessions, automatically create or update a persistent plan unless the user requests an inline or read-only result. Also persist justified refactors that change UI behaviour, databases or persistence. Ask only if scope remains materially ambiguous or the write would overwrite unrelated work. Each stage must support a focused run without chat history.

Use `implementation-plan` with the requested path or the project's plan directory, naming rules and approved template. Otherwise use `implementation-plans/active/YYYY-MM-DD-short-topic.md`. Check an existing plan against current code, tests, documentation and Git status. Update it if still applicable. Preserve evidence and recommend filing replaced plans under `superseded/` and finished ones under `completed/` beside `active/`, or recording terminal status in place without a filing convention. Plans guide execution. They cannot establish architecture or approve behaviour changes.

Record status (`Active`, `Completed`, `Superseded` or `Abandoned`) and include all of the following.

- Created date and last updated date.
- Owner/context.
- Related docs and skills.
- Goal and non-goals.
- Assumptions.
- Current problem.
- Desired end state.
- Behavior-preserving boundary.
- Risks.
- Staged implementation plan.
- Verification strategy.
- Follow-on review and documentation stages.
- Review stop points.
- Open questions.
- Final user test instructions.
- Completion log.

Update and verify any relevant solution entry, manifest, project metadata or documentation index when creating or moving a plan. Check `git status --short --untracked-files=all` where available.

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

If automation cannot exercise the decisive scenario, require the exact manual check. Specify the starting state, sequence, expected visible and persisted results, cleanup, responsible tester and evidence. Keep implementation, verification and release status separate. Packaging can proceed when authorised, but the result remains an unverified candidate until that check passes. A build or installer cannot establish the behavioural fix.

## Follow-on stages

Include the applicable stages or explain each omission.

- `code-review` for non-trivial, safety-sensitive, cross-layer, contract-sensitive, persistence/artifact, service/job, endpoint, verification, or UI-behavior changes.
- `documentation-refresh` when implementation may change durable architecture, rules, public behavior, CLI behavior, UI behavior, safety guarantees, runtime topology, project structure, or important project state.
- `architecture-review` when the refactor may change layer ownership, dependency direction, runtime topology, service boundaries, or major workflow ownership.
- `ui-review` when user-facing UI behavior, accessibility, command state, progress, layout, or framework-specific binding or MVVM behavior may change.
- Additional verification stages when build success alone is not enough.

## Deliver the recommendation

Lead with **justified**, **not justified** or **investigate first**. Describe the current problem, evidence of structural friction, alternatives, trade-offs and smallest safe first step. If unjustified, recommend a smaller action. Include the current and proposed ownership map, affected files, classes, interfaces, registrations, schemas, commands, consumers, tests and documentation. State the preservation boundary and present the stages with the details above.

Identify risks, rollback points, overall verification, follow-on reviews included or omitted and why, any binding independent or final obligations and unresolved user decisions. Name the setup and command guides, architecture, requirements, decisions, engineering standards, progress and handoff records to refresh after implementation. State whether a persistent plan was created, updated, completed, superseded or unwarranted, with its path when applicable.
