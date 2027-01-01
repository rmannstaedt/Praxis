---
name: architecture-review
description: Review architecture, ownership, layering, dependencies, runtime topology, drift and change safety. Audit the entire solution by default for a general request. Trace affected boundaries for a bounded change or correction.
---

# Review architecture

For each important operation, establish **who decides, who acts, which state counts and who relies on the result**. Check whether every route through the system honours that agreement, including when work fails partway through.

For example, a user cancels a scheduled delivery. The screen says "Cancelled". Can a worker that already queued the delivery still send it? Trace where cancellation takes effect, what the worker reads before sending and what the user was promised. If the contract permits an in-flight delivery, check that the result communicates that limit.

## Purpose and triggers

Assess whether the system is understandable, coherent, safe, testable, efficient at its expected workload and practical to change. Identify strengths, misplaced policy, unclear ownership and drift. Examine accumulated decisions as well as a proposed design. Use architecture review in these situations.

- After a major feature has been added.
- After several changes may have caused design drift.
- Before implementing a feature that crosses layers, projects, runtimes, services, workers, databases, or UI surfaces.
- When ownership is unclear between Domain/Core, Application, Infrastructure, Presentation, CLI, service, worker, job, controller, handler, repository, adapter, database, or external integration code.
- When a class, service, worker, repository, ViewModel, controller, handler, job, adapter, projector, presenter, or code-behind file is becoming large or difficult to reason about.
- When business logic may be leaking into UI, infrastructure, persistence, transport, or host code.
- When infrastructure or framework concerns may be leaking into Domain/Core or Application code.
- When runtime topology, deployment boundaries, IPC, local/remote execution, background processing, or trust boundaries may be unclear.
- When safety, verification, finalization, retry, resume, cancellation, idempotency, or recovery behavior crosses multiple components.
- When a code review identifies structural friction larger than a local code issue.
- Before running `refactor-planning` for a broad structural change.

Use normal verification or `code-review` for small local edits, bugs, implementation contracts, local design and test gaps. Use this review for structural causes and their effects across boundaries.

## Establish the review boundary

Remain read-only. Start with the [shared guidance](../../framework/start.md), any applicable local instructions in `references/project-guidance.md`, the [engineering standards](../../framework/standards.md) and applicable technology guidance. Apply the [review policy](../../framework/policy.md) for scope, verification, independent review and corrections.

Use the [My Thoughts progress log](../../framework/start.md#my-thoughts-progress-log) for longer architecture reviews.

## Required standards

Use the [standards index](../../framework/standards.md) and [review policy](../../framework/policy.md) with the matching modules below. Apply Architecture Principles and Layer contracts. Name the five SOLID checks, test actual dependencies and trace domain identity, projections, state and recovery to the next reader. Compare responsibility headers and XML guarantees with actual ownership. Report missing mandatory explanations in scope.

## Supporting modules

Check boundaries against actual and intended deployments. Resolve the guides in the `modules/` directory beside the shared `start.md`. Apply every matching rule, including dependencies.

- Read `ui.md` for presentation ownership, shared controls and state. For Windows Presentation Foundation, also read `wpf.md` and `dotnet.md`.
- Read `dotnet.md` for assembly dependencies, composition, lifetimes and runtime contracts in managed projects.
- Read `services.md` for hosts, queues, workers, IPC or remote trust boundaries. Use `durable-files.md` for publication, recovery and file ownership.
- Read `database.md` for authoritative records, transaction ownership and migrations. Add `sqlite.md` for SQLite and `sqlserver.md` for SQL Server wherever each is used.

If a matching guide is absent, name the gap and the evidence still needed. Use available project guidance and keep unresolved obligations open.

## Inputs and scope

Before endorsing a design, run `domain-analysis` for the business decisions it affects. Cite confirmed rules and contrasting cases. In a domain-aware project verify the ubiquitous language, bounded contexts, ownership and translations, including callers that may erase a distinction. Challenge tactical patterns against a simpler option. Separate a conflict with confirmed intent from an unanswered policy question. Report the consequences and hold only conclusions that depend on the missing answer. Keep the review read-only.

Inspect solution and project definitions, source, composition roots, runtime wiring, deployments and tests. Compare Git history with authoritative documentation, decisions and standards to separate intended design, earlier verified behaviour and current implementation.

**Full by default for a general review.** An unqualified request or invocation covers the entire solution and all applicable aspects. “Review the architecture, with particular attention to worker startup” still requires Full. A recent diff, prior report, open file, screenshot or highlighted concern can guide the order and depth of checks. None alone narrows the assignment.

**Focused for a bounded assignment.** “Review only the worker startup and recovery design” limits the assessment to that scope and the connected behaviour needed to judge it. Apply the review policy for implementation checks, corrections, explicit limits and binding obligations. Record the scope and reason. Choose test breadth independently.

- **Focused** — Start from the named concern or change. Follow each affected contract through all relevant callers, alternative entry points and downstream decisions, including unchanged code. Explain where the effect ends.
- **Full** — Inventory the whole solution, including components, entry points, runtime roles, deployment modes, stores and external systems. Cover every significant workflow and applicable check below. Track coverage across passes and identify any gaps before giving a verdict.

Identify the revision or design under review, the intended boundaries and the decisions that establish them. For a proposal, walk through scenarios and mark assumptions that need implementation evidence. For an implementation, compare those decisions with actual dependencies, registrations, configuration, calls and tests. Distinguish the existing design from changes under consideration.

## Select the passes

Use the questions below to locate weak boundaries. In a Focused review apply the detailed checks to all affected parts of the design. In a Full review also use the inventory procedure. A design review can evaluate a proposed guarantee with a counterexample. Record which properties will still need implementation or runtime proof.

## What to check

Use the project's own roles and constraints. For each applicable check, look for a concrete case that would expose a broken assumption.

| Area | Inspect | Challenge the design |
| --- | --- | --- |
| Responsibility and layering | Locate the owner of each business rule and workflow transition. Trace every way to invoke it. | Would a second client or background job have to copy a decision buried in a screen, command handler or storage adapter? |
| Dependency direction | Compare allowed references with direct and transitive dependencies, public types and runtime wiring. Inspect callbacks, generated code and shared helpers. | Can a lower layer call back into a forbidden layer, form a cycle or force a caller to understand a storage format? Check the compiled graph where available. |
| Contracts and substitution | Identify the guarantees callers require from implementations, including ordering, errors, cancellation and ownership of resources. | Could one implementation return success after queuing work while another waits for completion? Which caller would act too soon? |
| Identity and history | Follow identifiers through creation, conversion, storage, import and subsequent lookups. Distinguish live references from historical snapshots. | Rename an item, introduce another with the same label or reuse a location. Can an action or an earlier record become attached to the wrong entity? |
| Authoritative state | Compare what each command changes with what the next decision reads. Trace caches, views, reports and their refresh or rebuild paths. | Act immediately after reported success, before refresh, then repeat after restart. Can the two readers disagree beyond the promised consistency window? |
| Runtime and access boundaries | Map which process, machine or identity can request, authorise, perform and observe an operation. Check where inputs and access rights are validated. | Does a different entry point bypass a required decision? Can a worker see the same resources as the caller? Who can read temporary data, logs and backups? |
| Concurrency and lifetime | Locate the owners of shared state, reservations, subscriptions, cancellation and cleanup. Compare their lifetimes. | Interleave two writers, deliver an old result after a new request or close the initiating session. Can stale work still publish? |
| Failure and recovery | Identify the point where each effect becomes permanent and who can retry, reconcile, undo or resume it. | Interrupt between effects or lose the acknowledgement after a write. Can a retry repeat the effect, discard unrelated changes or report false success? |
| Capacity and isolation | Trace queue limits, waits, timeouts and shared resources against the expected workload. | If one destination stalls, what bounds the backlog and lets unrelated work continue? Check measurements behind capacity claims. |
| Deployment and evolution | Compare supported versions, configuration, stored formats and the order in which producers and consumers change. | During a supported update or rollback, can a reader misinterpret new state? How does an unsupported combination fail before altering data? |
| Cohesion and change cost | Pick a plausible rule change. List the components that must change together and the unrelated responsibilities each carries. | Would splitting or combining them reduce coordination and failure paths, or just move complexity into callers? What real substitution or test does an abstraction enable? |
| Enforcement and drift | Compare documented boundaries with build rules, integration tests, deployment settings and operational evidence. | Which check would fail if a forbidden dependency appeared or an alternate route skipped validation? Can the test exercise the real boundary with the current configuration? |

## Source layout and navigation

Inspect the actual source tree of each project in scope. Follow a representative workflow or maintenance task from its entry point to its implementation, supporting files and tests. Check whether a developer browsing the tree can tell which files belong together, where a new file belongs and which code owns the decision. Include the affected neighbouring folders when reviewing a change that crosses them.

For each existing source folder in scope, compare its intended purpose with the current responsibilities of its files. Use entry points, callers, dependencies and related changes as evidence. Look for files whose role has changed, features spread across unrelated folders and folders that now mix several responsibilities. Identify files that belong elsewhere and name their destination. Propose renaming, merging or splitting folders when that makes their ownership clearer.

**Require useful subfolders when they would clearly improve navigation or make ownership visible.** Compare the current layout with a concrete alternative. Look for independent groups of work mixed in a flat root, related files scattered across generic folders, or a hierarchy that obscures a feature. Choose shallow groupings named for actual features or responsibilities. Keep a simple flat layout when related files and their owners are already easy to find. Base the decision on observed work and dependencies. File counts, naming preferences and folder depth alone are insufficient.

Report a demonstrated improvement as a required finding. Name the affected projects, show the proposed folder tree and map representative files to their destinations. Explain which task becomes easier and where shared code, paired files and entry points belong. If the assignment covers the layout, require the correction before accepting it. Track a pre-existing issue outside the change as required follow-up under the review policy.

Check what the move affects, including build inputs, linked sources, resource paths, tests and documentation. Folder moves can improve navigation while preserving namespaces, project references and behaviour. Any change to those contracts needs its own justification. Verify the proposed layout by repeating the navigation task and checking the affected build and runtime paths after an authorised move.

## Follow the evidence

For each consequential workflow, trace the normal path and relevant failure paths from the entry point to the first reader that acts on the result. Continue through later decisions while the effect propagates. Work backwards from what each reader assumes to what the writer actually guarantees.

When state exists in several places, record a row per operation. This example shows how to test the delivery promise above.

| Operation and promise | Authoritative change | Next decision | Evidence that would settle it |
| --- | --- | --- | --- |
| Cancel before dispatch prevents sending | The scheduler records cancellation against the delivery ID | The worker decides whether it may dispatch an already queued item | Pause after enqueue, cancel, resume the worker and count sends. Repeat with dispatch already started and compare both outcomes with the contract. |

Look for **duplicated knowledge** even when implementations share no text. Trace a rule from its authoritative input to each decision and compare answers just below, at and above a boundary. For **duplicated implementation**, establish whether the two sites have the same reason to change. For **intentional repetition**, identify what could change between checks and verify that each reads fresh state. Where separate owners must implement the same contract, look for shared examples that test both.

## Full review procedure

1. **Inventory the solution before drawing conclusions.** Account for every project and component, including test
   projects and deployment tooling that substantiate architectural guarantees. Identify all entry points, runtime roles,
   external dependencies, data and artifact stores, supported execution and deployment modes, and significant workflows.
   Check the actual wiring and configuration alongside the intended design.
2. **Track coverage before and during the review.** Map each applicable architectural area to the projects, roles,
   modes, and workflows it touches. Start with the areas below and add any others the inventory reveals. For each area,
   record the evidence inspected, the conclusion, and any open check. Give a reason when an area is inapplicable.
   Include areas where the review finds the design sound.
3. **Trace workflows across boundaries.** Follow each significant workflow from its entry point through policy,
   state changes, and durable publication to the downstream reader or worker that acts on the result. Inspect the
   normal path and applicable failure, contention, cancellation, restart, and recovery paths. For distributed systems,
   check the supported combinations of processes, machines, identities, address or filesystem namespaces, and storage
   access. Compare what happens in each supported mode with the guarantees claimed for it.
4. **Finish all applicable passes.** Prioritize safety-critical paths for depth and use multiple passes for large
   solutions. Carry the inventory and coverage record across passes until the full scope is addressed. If an applicable
   area remains unreviewed, continue where evidence is available and label any resulting assessment partial, naming
   the unreviewed area and its blocker. Record open runtime verification separately from source review coverage.

### Minimum coverage areas

- **Structure and dependencies.** Solution and project structure, physical source layout, layer and namespace boundaries, dependency
  direction, composition roots, registrations, interfaces, and ownership.
- **Workflow and safety.** Policy ownership, entry points including UI and CLI, state transitions, preconditions,
  verification, finalization, destructive actions, and user-visible outcomes.
- **Identity and state.** Identifiers, references, snapshots, lineage, authoritative reads and writes, projections,
  persistence formats, versioning, migration, atomicity, reporting, and cleanup.
- **Runtime and operations.** Process roles, communication, deployment, configuration, upgrades, lifecycle, diagnostics,
  logging, observability, and external services.
- **Trust and access.** Caller and worker identities, permissions, authorization, privacy, capability boundaries, and
  validation of data crossing boundaries.
- **Resilience and scale.** Concurrency, resource and capacity limits, performance, timeouts, outage isolation,
  idempotency, interruption, cancellation, retry, resume, and recovery.
- **Change and verification.** SOLID, cohesion, duplicated and overlapping responsibilities, testability, test coverage
  at boundaries, and agreement between code, tests, and documented guarantees.

## Core architecture checks

Map the example roles below to the project's actual architecture. A small project can combine roles. Check the agreed separation of decisions, dependencies and lifetime. Layer names, namespaces and a particular architectural style are examples, never prerequisites.

- The intended architecture is visible in the codebase.
- Project and namespace boundaries reflect real ownership.
- Dependency direction is valid and intentional.
- Domain/Core remains free of infrastructure, UI, framework, persistence, serialization, transport, logging, dependency-injection, and runtime-hosting concerns.
- Application owns use-case orchestration, workflow policy, validation coordination, result models, and application decisions.
- Infrastructure implements technical details without owning business or workflow policy.
- Presentation owns UI state, user interaction, commands, display concerns, view mechanics, and user-facing validation, but not backend execution.
- Host entry points compose and run the system without becoming hidden workflow-policy owners.
- CLI entry points translate user intent into application calls without duplicating application workflow logic.
- Repositories remain persistence-focused and do not become application workflow coordinators.
- Services and workers remain cohesive and do not become broad `Manager` or `Helper` objects.
- ViewModels do not accumulate application, persistence, infrastructure, database, external-process, or backend-execution responsibilities.
- Code-behind remains limited to framework-specific mechanics where applicable.
- Validators, projectors, planners, executors, reporters, repositories, adapters, controllers, handlers, presenters, workers, and jobs have distinct responsibilities where those distinctions matter.
- Abstractions clarify ownership, boundaries, substitution, lifecycle, policy/detail separation, or test seams rather than hiding important guarantees.
- Interfaces are placed in the layer that owns the policy or abstraction, not merely near one implementation.
- Dependency inversion protects policy from details rather than adding ceremony.
- Cross-cutting concerns such as logging, clocks, configuration, telemetry, retry, cancellation, and correlation are handled consistently.
- Durable business state is attached through stable identity/reference paths rather than inferred from mutable or non-unique descriptive fields.
- User-visible successful mutations update the source that downstream workflows actually read, not only a UI projection, external system, cache, or cleanup/reconciliation path.
- Tests exercise important seams rather than requiring fragile end-to-end coverage for every policy.
- Decomposition creates coherent components rather than a proliferation of overlapping miniature services.
- Runtime topology and communication boundaries are explicit, intentional, and safe, including which components may call, command, observe, or mutate which other components.

## Ownership and policy checks

Assign each important workflow or rule to its actual owner. Typical roles include the following.

- Domain/Core rule.
- Application policy.
- Infrastructure implementation detail.
- Presentation/UI behavior.
- CLI parsing or translation concern.
- Runtime-hosting concern.
- Service, worker, job, queue, or scheduler concern.
- Persistence, artifact, database, cache, or migration concern.
- Transport, endpoint, IPC, or external integration concern.
- Reporting or diagnostic concern.

Report unclear or misplaced ownership.

Look for evidence of drift against the intended design.

- Infrastructure deciding workflow outcome, validation policy, business rules, authorization policy, or product behavior.
- UI code invoking low-level backend operations directly.
- Domain/Core models depending on storage, serialization, UI, logging, DI, OS, or runtime services.
- Repositories performing orchestration instead of persistence.
- Application services accumulating unrelated workflows.
- ViewModels coordinating backend execution instead of calling application services or abstractions.
- CLI handlers duplicating application workflow logic.
- Tests needing excessive setup because responsibilities are poorly separated.
- Repeated rule logic appearing in multiple layers.
- Host startup code becoming the only place a workflow can be understood.

## Domain identity, lineage and reference integrity

For systems with durable business data, review the data model as part of architecture, not only as persistence detail.

Answer these questions for each durable business entity.

- Which entity owns each important fact or state?
- Which stable identifier points to that exact entity?
- Which fields are live references, and which fields are issued-time or event-time snapshots?
- Which external-system identifiers are scoped to an adapter boundary?
- Which records may outlive current catalog, customer, account, schedule, profile, or external-system state?
- Which states are financial, audit, billing, tax, payment, import/export, reconciliation, printed, completed, or finalized states?

Look for risks to identity and history.

- Applying state by matching names, dates, times, titles, amounts, filenames, or formatted text instead of stable identities.
- Using a natural key without documented uniqueness, immutability, validation, and persistence constraints.
- Losing identity while moving from draft to issued/final records, domain models to persistence entities, external events to local records, or source rows to reports/PDFs.
- Confusing snapshots with references, so old issued documents or reports depend on current mutable catalog or profile data.
- Allowing external-system edits to rewrite local audit/billing state after that local state should be locked.
- Treating a generated artifact, report row, or UI projection as the owner of business truth.
- Missing migration, recovery, or cleanup policy for identity/lineage changes.
- Lacking collision tests for same-name/same-date/same-time/same-category/same-amount or other plausible descriptive duplicates.

For issued documents and audit records, distinguish a missing identity from a missing snapshot. Restoring a reference to today's customer will not recover yesterday's address. Look for an authoritative historic source, ambiguous matches and an explicit handling path for records that cannot be repaired. Test two distinct entities with the same descriptive fields and one entity whose fields change.

## Authoritative state and consistency across projections

For systems where the same business concept appears in more than one place, review source-of-truth ownership explicitly. Examples include UI grids, read models, external SaaS records, local databases, caches, search indexes, queues, generated files, reports, exports, previews, and audit logs.

Extend the operation table above with these details for each high-risk workflow.

- Operation or command.
- State shown to the user before and after the operation.
- External systems, databases, caches, read models, artifacts, or queues mutated by the operation.
- Source later used by consequential readers such as billing, reporting, deletion, finalization, synchronization, export, audit, permissions, or destructive workflows.
- Cleanup, reconciliation, retry, or recovery paths.
- Failure points between mutation, durable write, UI update, and later read.

Look for these inconsistencies.

- UI or read-model state can say work is gone, saved, completed, issued, deleted, printed, synced, exported, or verified while a later authoritative reader still sees the old state.
- A command mutates an external system but not the local durable state that downstream workflows use.
- A command mutates local state but leaves an external or generated artifact as the apparent user-facing truth.
- Eventual reconciliation, refresh, cache invalidation, or startup cleanup is the only mechanism making immediately user-visible actions safe.
- Generated previews, billing documents, reports, exports, permissions, or destructive actions read from a different source than the one just mutated.
- Stale rows, orphaned records, deleted external IDs, recreated external items, or cache entries can reappear in later workflows.
- Tests cover the command and the reader separately but not the sequence `mutate -> immediately read through downstream workflow`.

Check the promised consistency model. A delayed projection can be acceptable for browsing. If dispatch, deletion, payment or a permissions check uses it, require evidence that the decision sees sufficiently fresh, complete state or safely declines. Check the recovery owner, the permitted delay and what happens if repair never runs.

## Runtime topology and trust

For a [cryptographic design](../../framework/standards.md#before-introducing-cryptography), trace the required guarantee from the source of trust to the decision that relies on it. Identify any added protection beyond what the platform already provides. Check which consumers, stored formats and recovery paths would have to change together. Flag a speculative dependency before it becomes a public contract.

For multiple processes, workers, machines, endpoints, queues, plugins or other runtime roles, test these boundaries.

- Runtime roles are clearly named and documented.
- Each role has a clear responsibility.
- Communication direction is intentional.
- Independently deployed roles have explicit supported version combinations and reject incompatible versions safely.
- Trust boundaries are explicit.
- Authorization, allowlists, capability boundaries, and path boundaries are enforced where required.
- Remote execution boundaries are respected.
- Runtime state is not split ambiguously across roles.
- Failure, retry, resume, cancellation, timeout, shutdown, and recovery semantics are defined at the right layer.
- Durable artifacts truthfully represent what happened across runtime boundaries.
- UI/control-surface responsibilities are separated from backend execution responsibilities.
- Arbitrary remote command execution is absent unless explicitly intended, constrained, authorized, logged, and documented.

For file-sensitive, content-sensitive, security-sensitive, remote-execution, backup, restore, migration, publishing, import/export, synchronization, or verification systems, trace the control surface, coordinator and worker. Identify where planning ends and execution begins, who grants authority, what permits finalisation and where partial failures are durably reported.

## Workflow and safety checks

For staged, durable, long-running, destructive or safety-sensitive workflows, trace each transition. Include a short, single-step save whenever it changes durable state.

- Workflow stages are explicit.
- Each changed durable artifact has a producer, consumers, and an owner for publication, recovery, and cleanup.
- Planning, validation, execution, verification, finalization, cleanup, and reporting remain distinct where they need to be.
- No component can skip required safety stages.
- Success cannot be reported without sufficient proof.
- Finalization cannot happen before required checks complete.
- Later consequential reads cannot observe stale state after a user-visible successful mutation.
- Partial failure is represented truthfully.
- Cancellation and interruption leave the system recoverable and honest.
- Retry and resume behavior is owned by the correct layer.
- Safety rules are enforced by code, not only documented.
- Reconciliation, refresh, cache cleanup, startup repair, or background recovery is a fallback and not the only correctness path for immediately user-triggered state changes.
- Destructive actions require intended authorization, confirmation, or policy approval.
- Durable artifacts reflect actual outcomes rather than desired outcomes.

## Exercise a change of environment

Draw the actual call direction and the allowed dependency direction separately. Include callbacks and runtime registration. Repeat a representative operation across supported boundaries. A local path may have a different meaning for a worker on another machine. Verify which identity resolves it, where data travels and where a failure becomes visible. Trace start, readiness, upgrade, drain, shutdown and restart through the same deployment model.

For each shared resource, identify its lifetime, lock order, capacity, fairness and ownership on cancellation. Hold one destination unavailable and account for queued work, retries and unaffected destinations. On recovery, consider an old worker finishing after ownership moves. Locate the check that prevents it from publishing a stale decision.

## SOLID, decomposition and structural drift

Report SOLID and local design concerns only when they reveal architectural pressure.

| Principle | Practical test |
| --- | --- |
| Single responsibility | Change one policy and then one transport. What must change together, and why? |
| Open/closed | Add a supported variant. Does one extension point suffice or must every caller branch on its type? Avoid designing for imaginary variants. |
| Liskov substitution | Replace an implementation under its actual caller. Compare preconditions, completeness, errors, side effects, ordering, cancellation and ownership. |
| Interface segregation | Which clients must accept capabilities or dependencies they never use? Can a read-only role accidentally acquire write authority? |
| Dependency inversion | Who defines the terms of the contract? Inspect types, configuration and composition for details leaking into policy. |

For example, a list for display may be paged or omit unavailable workers. If a shutdown decision treats an empty page as proof that no jobs are active, test a hidden active job. Decide whether the producer violated a completeness guarantee, the caller demanded a stronger one, or the contract never defined it. Those conclusions lead to different repairs.

Test each point against the actual behaviour and its contract.

- Classes or services have accumulated multiple architectural responsibilities.
- Constructor dependencies suggest mixed ownership across layers.
- Broad abstractions hide important architectural guarantees.
- Composition gives a shared capability or independently varying policy a clear owner across separate workflows.
- Inheritance gives a stable family a clear owner for common behavior and lifecycle, and every subtype honors the base contract.
- Shared helpers erase domain meaning.
- Adapters, repositories, services, jobs, workers, handlers, and ViewModels remain cohesive.
- Dependency inversion protects policy from details.
- Abstractions are stable enough to justify their existence.
- Concrete implementation details are not leaking across boundaries.

Check for signs that splitting the code has obscured ownership.

- Many small classes that are not independently meaningful.
- Several classes with nearly identical responsibilities, names, inputs, outputs, or lifecycle.
- Separate implementations of one responsibility whose differences are limited to configuration.
- Responsibilities fragmented in a way that makes the workflow harder to understand.
- Interfaces created only for ceremony or mocking.
- Miniature services that always change together and cannot be understood independently.
- Orchestration complexity caused mainly by stitching together too many trivial collaborators.
- Code navigation that requires following many indirections before reaching meaningful behavior.
- Interfaces or dependencies form a deeper or wider hierarchy than the workflow requires.
- Seams created for isolated unit tests obscure how the underlying workflow works.

Do not recommend merging classes merely because they are small. Small classes are acceptable when they have clear names, stable responsibilities, useful substitution points, independent tests, or meaningful architectural boundaries.

Identify the cohesive responsibility that was split apart and suggest the smallest safe correction.

Where a base type owns state or cleanup, follow construction, overrides, resource acquisition, disposal and failure paths through the hierarchy. Check whether inheritance hides responsibility or creates conditional lifecycle obligations across hosts or derived types. Check real adapters and test substitutes against the same contract.

## Reconcile documentation and code

Do not assume architecture documentation is automatically correct. Compare documented architecture against current code when practical.

Distinguish these explanations for a mismatch.

- Documentation is stale.
- Code has drifted from accepted architecture.
- Implementation is partial.
- Architecture decision is unclear.
- Planned architecture has not yet been implemented.
- Code implements behavior that is not documented.

If documentation claims guarantees that code does not enforce, report that clearly. If the architecture is acceptable but documentation is stale, recommend `documentation-refresh`.

## Severity

Apply the project’s binding scale when defined. Otherwise use these discipline-specific levels. Cite the source and authority of each rule, weigh impact and likelihood, and distinguish blockers from optional improvements.

- **Critical.** Architecture permits or causes likely data loss, corruption, false success, unsafe destructive behavior, serious security/trust-boundary failure, severe dependency-direction failure that invalidates core guarantees, or financial/audit state being attached to the wrong durable entity.
- **High.** Significant boundary violation, misplaced policy ownership, unsafe runtime topology, serious workflow/safety drift, or structural issue likely to block near-term change.
- **Medium.** Maintainability concern, unclear ownership, responsibility accumulation, weak abstraction, testability problem, or drift that should be planned before it becomes costly.
- **Low.** Minor naming, organization, documentation, or clarity issue that does not currently threaten correctness or change safety.

Weak identity in financial, tax, invoice, payment, receipt, credit, audit or finalisation paths is normally Critical. Keep stable source identities alongside historical snapshots. Apply state through the correct reference even when descriptive values collide. Stale state used for financial, audit, access, destructive or external decisions normally warrants Critical or High. Identify the authoritative writer, require the promised state before success and exercise an immediate downstream read. A later cleanup cannot replace a required write.

## Verification

Trace each material claim to concrete projects, registrations, interfaces, call sites, tests and configuration. Find what would detect a forbidden reference, a bypassed invariant or a broken substitute. For missing enforcement, suggest an executable check at the responsible boundary. Separately identify the configurations and deployment modes that still require proof. A successful single-process test covers only the conditions it exercised.

Group symptoms by root cause. Distinguish a local implementation defect from a broken architectural boundary. Route detailed bug review to `code-review` and a justified structural change to `refactor-planning`. Preserve accepted behaviour and recommend staged, reversible changes where needed.

When the user requests builds or tests and the environment permits, run the applicable checks. Separate source evidence, prior results, checks run successfully and unavailable proof. Name the scenario needed to close each gap, including separate-machine behaviour where relevant. Report failures and skips. Never claim a pass from inspection alone.

List tests and their scope inspected as source evidence, prior results checked against their proposal, and checks actually executed for this review separately. Name untested conditions and tests whose fakes cannot establish the real runtime boundary.

## Report the result

- Lead with findings in order of consequence. For each, give its stable ID, the governing rule, the actual path with source locations, a triggering scenario, the affected consumer and the observable impact. Propose the smallest correction and a check that distinguishes it from the failing behaviour.
- Include a concise map of responsibilities and dependencies. Record the source layout decision and the evidence for requiring a regrouping or retaining the current tree. Show where the design holds as well as where it breaks. Distinguish demonstrated defects, suspected risks, missing evidence and optional improvements. Never invent issues to fill the report. A folder name, method count or preferred pattern alone cannot establish a violation.
- State the scope, evidence inspected, checks actually run and outstanding verification. Explain any unexamined area and limit the conclusion accordingly. On correction, account for prior blockers and coverage under the review policy.
- Resolve routine engineering questions from the evidence. Refer material trade-offs to the project owner with options and consequences.
- Give the reviewed baseline, scope, coverage status and overall verdict. State the architectural strengths. Group findings by severity. Identify each as needing documentation, local code review, refactor planning or immediate repair.
- Account for every component and area in scope. Include reasons for exclusions, blockers, the authoritative write/read matrix for high-risk workflows and mismatches between documentation and code.
- State whether `code-review`, `refactor-planning` and `documentation-refresh` are warranted. Include open questions and next steps. Avoid speculative abstractions. Justify any broad redesign with concrete evidence. Leave files, organisation and behaviour intact unless implementation is explicitly authorised.
