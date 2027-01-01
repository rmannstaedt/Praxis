---
name: implementation-plan
description: Create or update a persistent plan before non-trivial implementation, migration, correction or cross-session work. Define stages, decisions, verification, rollback and user acceptance before editing code.
---

# Plan a change

Start with the [shared guidance](../../framework/start.md). If `references/project-guidance.md` exists, check its applicability and use the matching local instructions. Apply the [review policy](../../framework/policy.md) for scope, evidence, independence and corrections.

A request for a plan authorises planning. Leave production changes, execution and release to their own requests. Use `refactor-planning` for structural redesign, moving responsibilities, changing abstractions or dependency direction and investigating design drift. Use `plan-runner` for authorised execution.

Use the [My Thoughts progress log](../../framework/start.md#my-thoughts-progress-log) for longer planning tasks.

## When to plan

- The task crosses multiple files, layers, projects, services, workers, UI surfaces, database objects, artifact formats, or runtime boundaries.
- Implementation may continue across sessions.
- Public behavior, CLI behavior, UI behavior, APIs, durable artifacts, schemas, migrations, configuration, dependencies, security boundaries, or background processing may change.
- Failure modes, cancellation, retry, resume, timeout, shutdown, verification, finalization, partial success, or rollback must be explicit.
- The user asks for a plan before coding.
- The safest path requires characterization tests, staged rollout, or manual acceptance checks before changing behavior.

For a small, low-risk one-file fix, trivial documentation edit, harmless rename or formatting change, skip a persistent plan unless requested.

## Required standards

Use the [standards index](../../framework/standards.md) and [review policy](../../framework/policy.md) with the matching modules below. Map every applicable rule to an owner, change and acceptance check. Include the C# declaration inventory, comments, XML contracts, exceptions and evidence in each relevant stage. Identify integration, isolation and user-only gates.

## Supporting modules

Select guides while defining stage boundaries, fixtures and exit criteria. Resolve the guides in the `modules/` directory beside the shared `start.md`. Apply every matching rule, including dependencies.

- Read `ui.md` for workflow changes, editing, usability and acceptance scenarios. For Windows Presentation Foundation, also read `wpf.md` and `dotnet.md`.
- Read `dotnet.md` for target frameworks, dependencies, builds and runtime tests in managed projects.
- Read `services.md` for service, queue and worker deployment or lifecycle changes. Use `durable-files.md` for formats, import, publication, retention and restore stages.
- Read `database.md` for data ownership, migration, rollback and query changes. Add `sqlite.md` for SQLite and `sqlserver.md` for SQL Server wherever each is used.

If a matching guide is absent, name the gap and the evidence still needed. Use available project guidance and keep unresolved obligations open.

## Establish the outcome

Use `domain-analysis` before substantial design and wherever a business choice changes the plan. Link each affected rule ID and source to the responsible stage, decision owner, examples, acceptance tests and observable outcome. Put unresolved choices and their consequences in Decision Points. Specify the evidence to resume a held decision and identify steps safe under all answers. Reuse earlier confirmations.

Read the request and its amendments. Inspect the active plan list, recorded decisions, relevant requirements and stable rule IDs, architecture, existing behaviour, dependency graph, tests, verification adapters, current branch and uncommitted changes. Follow at least one actual workflow from entry to the last affected consumer. Name affected readers outside the edited project. Distinguish facts, assumptions, proposed policy and unresolved intent.

For a defect capture the shortest reproducer, expected and actual effects, current proof and what would disprove the suspected cause. For a feature state the user-visible outcome and what must remain unchanged. For migration identify supported inputs, retained state, checkpoint and recovery. Confirm whether compatibility is required before designing it.

## Choose a durable home

Use the requested path or the project's active-plan directory, naming rules, numbering and template. Update a plan covering the same outcome. Check for overlaps and superseded decisions. Preserve prior evidence and unrelated work. If a referenced template is missing, record that and use the outline below. Without a local convention, use `implementation-plans/active/YYYY-MM-DD-short-topic.md`. Respect requests for a chat-only plan.

For substantial, risky, multi-stage or cross-session work, create or refresh the persistent plan as part of planning. Check current code, tests, documentation and Git state before reuse. Recommend filing an obsolete plan under the project's superseded plans. In the default layout `completed/` and `superseded/` are siblings of `active/`. Keep a small change in one coherent stage when possible. Decompose by verifiable outcomes and dependency order. A staged plan can deliver every agreed correction in the same authorised run. Avoid speculative rewrites, unrelated cleanup, arbitrary waiting periods and indefinite follow-ups. Prefer small reviewable stages with clear rollback points. Check safety, security, persistence, public contracts, performance and truthful UI feedback.

## Plan contents

Use the following outline, merging related entries for small changes.

- Status (`Active`, `Completed`, `Superseded` or `Abandoned` unless the project specifies its own lifecycle).
- Created date and last updated date.
- Owner/context.
- Related docs, standards, and skills.
- Goal.
- Non-goals.
- Assumptions.
- Current problem/current state.
- Relevant state lifetimes, identities, and mutation paths when the defect involves stale state, unintended edits, reused UI, caches, background work, or deferred callbacks.
- Desired end state.
- Behavior-preserving boundary.
- Intentional behavior changes.
- Affected files, projects, commands, docs, schemas, artifacts, tests, or UI surfaces.
- Risks and mitigations.
- Staged implementation plan.
- Verification strategy.
- Follow-on reviews and documentation refresh.
- Decision points/open questions.
- Final user test instructions.
- Completion log.

When changing a durable artifact or protocol, name its producer and consumers, identify the authoritative state, and define
when readers can use it and when cleanup is safe for recovery and reporting. For independently deployed components, record
the supported version combinations and how incompatible versions are handled. Scope migration to the project’s supported
retained data and deployment requirements.

Add the starting revision and worktree assumptions. Map each requirement to a stage, responsible component, verification and evidence location. Record exclusions and the owner of any outstanding decision. Identify the first executable action and last safe rollback point.

## A stage a later session can execute

Give each stage a stable number, type, status and goal. Identify implementation, test, verification, documentation, review, decision or cleanup work. Include the following details.

- Affected files/classes/schemas/commands/UI surfaces.
- Concrete implementation steps.
- Behavior that must remain unchanged.
- Tests to add or update.
- Verification commands or manual checks.
- Risks.
- Rollback point.
- Stop/review criteria.
- Documentation impact.
- Follow-on actions.

State whether the runner may continue automatically after verification, the dependencies, the exact condition for advancing, who can resolve a failure and where to resume. Include the expected observable result and what must never happen. Name the actor responsible for each checkpoint. Distinguish an agent review from an explicit user hold and from a release obligation. A stage should be independently understandable, buildable and testable where practical.

For a new contract, order consumers, producer, backfill, cutover and retirement according to the actual deployment constraints. For each intermediate state identify the single authority for writes, the compatible readers, the failure response and how to resume. If reversing code cannot restore data, specify a tested restore or forward repair and require appropriate authority before the irreversible step.

### Example stage for a lost acknowledgement

| Element | Plan |
| --- | --- |
| Goal and prerequisite | Repeating the same accepted operation returns its first receipt. Confirm the operation ID is stable across restart. |
| Change | Record the effect and receipt together in the owning store. Have the retry reader resolve the same ID before attempting another write. |
| Invariant | Preserve refusal before commit. Distinct operations with identical descriptive fields remain distinct. |
| Proof | Drop the reply after commit, restart, replay and count effects. Also exercise a new ID, a refused write and a conflicting payload for the original ID. |
| Exit and recovery | Verify one effect and one consistent receipt per accepted ID. On ambiguity stop replay, retain evidence and reconcile the affected record before resuming. |

Replace the example with real paths, commands, fixtures and exit criteria. Plan tests that would fail on a plausible incorrect implementation.

Include each stage's impact on final user test instructions and any follow-on work. Keep the next stage and last update in the plan’s existing runner state. State completion criteria before implementation. For each applicable review discipline, give the reason it is required or can be omitted. A plan describes the transition. Refer to the authoritative project standards and design decisions for the steady-state rules and preserve binding gates.

## Decision points

Resolve routine choices from evidence. Check prior answers before raising a material question. Look across all stages for choices affecting these areas.

- Public behavior, APIs, CLI behavior, or UI behavior.
- Durable artifact formats.
- Database schemas or migrations.
- Security/trust boundaries.
- New or expanded [cryptography and checksum decisions](../../framework/standards.md#before-introducing-cryptography), including prototypes. Put the decision before the first dependent edit. Compare options, explain the cost of changing course and specify tests for valid, missing and incorrect evidence.
- Destructive actions.
- Performance/resource tradeoffs.
- New production dependencies.
- Target frameworks.
- Compatibility.
- Manual/user testing requirements.

Never silently choose a safety, security, public contract, durable format, persistence schema or destructive operation policy. Use an existing explicit answer in the session or authoritative project records. For each open question, include a recommended default when evidence supports one, meaningful alternatives, why it matters, and the exact answer needed.

Give each decision a source, owner, affected stages, status and consequence. Where an outcome depends on future evidence, specify the check and the action for each result. Keep dependent work conditional until material choices are settled. Continue planning independent parts.

## Verification strategy

For each stage, choose the lowest test level that can reproduce the affected failure mode and prove the expected behavior.
Use unit or ViewModel tests for isolated rules and state transitions. Exercise the real boundary when behavior depends on a
filesystem, IPC channel, network connection, or service restart. Use UI automation or manual checks when the relevant
behavior requires actual interaction. Where setup matters, record the environment, test inputs, expected outcome, and where
to capture evidence.

Select checks by the failure they can detect.

- Build commands.
- Unit tests.
- Integration or scenario tests.
- Focused test filters.
- UI automation or manual UI checks.
- Database migration checks.
- Artifact/schema compatibility checks.
- Formatting/analyzer checks when useful and not noisy.
- Performance/resource checks for realistic workloads.

Build success alone is not enough for safety-sensitive, security, persistence/artifact, service/job, database, migration, verification, or UI behavior changes.

For a sequence-dependent regression identify the action that creates the state, the navigation, reuse or restart that exposes it and the subsequent observable outcome. For unintended edits test save, discard and reopen on different records. Compare stored and visible values. Include failure, cancellation, retry and an unaffected control where applicable.

Plan static checks, behavioural tests and direct workflow observation separately. Specify test data, isolation, expected evidence and cleanup. Name any mandatory suite, review discipline, independence or exact-final requirement and its source. Use Focused for bounded work. Record an engineering reason or binding rule for Full. Where test selection is uncertain, use the project's complete applicable inventory. State the reason for an expensive run, consolidate redundant work and preserve desktop and live-data restrictions.

If automation cannot exercise the decisive scenario, require the exact manual check. Specify the starting state, sequence, expected visible and persisted results, cleanup, responsible tester and evidence. Keep implementation, verification and release status separate. Packaging can proceed when authorised, but the result remains an unverified candidate until that check passes. A build or installer cannot establish the behavioural fix.

## Follow-on work

Include the reviews and updates that the change warrants.

- `code-review` for non-trivial, safety-sensitive, cross-layer, contract-sensitive, persistence/artifact, database, service/job, endpoint, verification, security, or UI changes.
- `documentation-refresh` when public behavior, architecture, rules, project state, CLI/API/UI behavior, safety/security guarantees, runtime topology, durable formats, schema, or project structure may change.
- `architecture-review` when layer ownership, dependency direction, runtime topology, or service boundaries may change.
- `ui-review` when UI state, layout, accessibility, view and model boundaries, MVVM command or binding behaviour, or user-visible behavior may change.

Refresh the handoff for a cross-session transition. Preserve the distinction between an agent's own verification and any required independent decision. Identify the evidence to carry into corrections and the condition for reopening a stage.

## Final User Test Instructions

Include this section in each durable plan. A person unfamiliar with the chat should be able to reproduce the outcome.

- Prerequisites and setup.
- Working directory when relevant, and exact user actions or CLI commands.
- Expected successful result.
- Expected failure/safety result when relevant.
- Where to inspect artifacts, reports, logs, database state, or UI state.
- Cleanup and reset instructions.
- Required manual acceptance steps, current status and any separate release conditions.

Use harmless sample inputs, the correct working directory, exact commands or UI actions, evidence locations, expected saved state, limitations and cleanup. If automation covers the outcome, name the checks and what the user can inspect. If manual evidence is decisive, describe the exact sequence and keep that result open until observed. A packaged candidate and a release accepted by the user have distinct statuses.

For a meaningful final manual scenario or an explicit project user-acceptance obligation, include `Post-completion user test: mandatory.` in the plan's test instructions and the final completion report. Name the user action, applicable failure case, required evidence and acceptance still pending. If no meaningful manual scenario exists and the project has no separate user test obligation, state that explicitly and name the exact automated checks and evidence the user can inspect. Classify any manual prerequisite for a later implementation stage separately so it holds only its dependent work.

## Deliver the plan

Trace every agreed outcome to an exit condition. Check that stage order is possible, referenced paths and commands exist or are identified as future work, no gate depends on its own output and rollback protects unrelated state. Update any local solution entries or indexes that track plans. Verify the intended paths and Git changes.

Say whether the plan was created or updated. Give its path or the requested inline plan, goal and non-goals, assumptions, dependencies, key risks, stages in order, verification strategy and final user test path. List outstanding decisions with recommendations and consequences. Recommend the next action, such as answering a decision, running `refactor-planning`, invoking `plan-runner` or making a small direct edit. Do not start implementation without an explicit request or mark planned actions as performed.
