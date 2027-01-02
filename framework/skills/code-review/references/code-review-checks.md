# Checks by consequence

Follow [startup](../../../guidance/start.md), the [standards index](../../../guidance/index.md) and matching prerequisites. Check the five questions for any proposed restriction. Identify the unmet requirement and the existing platform behaviour. Show an authorised success alongside the justified failure. An advisory mismatch or missing history alone limits a claim. It cannot justify a blanket refusal. Choose checks by affected behaviour. Record which guarantee each test demonstrates.

| Area | Ask | Useful counterexample |
| --- | --- | --- |
| Cyclomatic complexity | Which branches interact, and would a different design make the whole operation clearer? Record the trade-off and the test for the chosen design. | Extraction lowers a score but scatters cancellation, state and rollback across helpers. |
| Dead code | Can a direct, configured, generated or dynamic caller still reach this branch, symbol or resource? Trace old inputs and startup paths before removal. | A member with no source references is read through a binding or an old file format. |
| Duplicated implementation | Do similar blocks really have the same inputs, failure effects and reasons to change? Inspect both locations. | Similar setup in unrelated tests needs different recovery behaviour. |
| Duplicated knowledge | Which sites would need to change together if this rule changed? Compare their answers at and around a boundary. | A preview and a writer express the same limit differently and disagree on equality. |
| Intentional repetition | What could change between checks? Verify both the reason to repeat and the observation each call uses. | Reusing an earlier successful check after waiting for a lock accepts a stale preview. |
| Contract | Is success unambiguous? Does the reader demand more than the writer promises? Does the implementation meet its own promise? | A Boolean permits size-only verification, a caller assumes durability on return, or comparison fails yet reports success. These call for different fixes. |
| Identity | Which ID survives retry, import and projection? Which values must stay historical? | Rename the live record, read a past event, then redeliver the same input. |
| Authoritative state | Does every read resolve the state the write actually committed? | Interrupt between the write and a derived update, then reopen or rebuild. |
| Failure | Who decides whether retry is safe? What is known after a timeout? | Compare refusal before any write with loss of acknowledgement after a write. Observe the caller's next action and the final effect count. |
| Timing | Are ordering, deadlines and cancellation independent of machine speed? | Delay the first response until after the second. Cancel during a wait and check cleanup and progress of unrelated work. |
| API and data | Are old inputs interpreted consistently? Are missing fields distinguished from empty or zero? | Round-trip an older file, an unknown version and an interrupted upgrade. |
| Composition | Does each abstraction own a decision? Can a substitute preserve failure semantics? | Exchange an adapter and compare errors, lifetime and cleanup. |
| Dependencies | Which runtime and build dependencies changed? Can a clean checkout reproduce the output? | Compare resolved versions, generated code, required build tools and packaging on a clean build. |
| Execution boundaries | Are environment, working directory, output, timeout and exit status accounted for? | An external job reports partial work, fails or exits while its consumer waits. Confirm that the caller reports the true outcome. |
| Proof | Would the test fail on the original defect? Does it observe the actual reader? | Replace a permissive assertion with the exact result, next action and durable effect. |

## How to use the detailed checks

For each component trace the applicable concerns below and any hazards specific to the project. Some prompts name expected guarantees, others describe defects to look for. Test them against reachable scenarios. Apply every relevant section throughout the requested scope. For each inapplicable section record why it does not apply. Group exclusions with the same reason. Load the installed language, presentation, persistence or runtime guidance for technology-specific checks.

## General Code Review Checks

Look for these failure modes.

- Null handling, invalid-input behavior, missing guards, and incorrect default handling.
- Mismatches between names, contracts, return values, docs, tests, and actual behavior.
- Unclear preconditions, postconditions, invariants, ownership, or lifetime expectations.
- Mismatches between the source a command mutates and the source later used by billing, reporting, audit, permissions, previews, exports, synchronization, destructive actions, or UI refresh.
- Off-by-one, empty collection, duplicate, missing, already-exists, permission-denied, locked, unavailable, malformed, unsupported, unknown, and future-value cases.
- Incorrect state transitions, missing state validation, invalid repeated execution, and hidden lifecycle ordering requirements.
- Idempotency problems where work may be retried, resumed, repeated, cancelled, timed out, crashed, or partially completed.
- Fragile assumptions about ordering, timing, current directory, path casing, culture, environment, clock, timezone, duration, timeout, machine configuration, machine-specific behavior, external service behavior, installed SDKs, operating system version, DPI, or network state.
- Equality, comparison, sorting, hashing, dictionary/set-key, version, and numeric precision mistakes.
- Boundary conversion mistakes between UI, application, domain, infrastructure, persistence, serialization, CLI, database, network, or external API models.
- Configuration/default-value mistakes, especially where missing configuration silently creates unsafe, expensive, or misleading behavior.
- Serialization/deserialization, file format, schema, migration, version-tolerance, or backward/forward compatibility problems.
- Exception handling that hides failure, reports success incorrectly, catches too broadly, or loses diagnostic context.
- Async/await misuse, blocking waits, unobserved tasks, fire-and-forget work, cancellation-token neglect, or conflation of timeout/cancellation/failure.
- Resource lifetime, disposal, stream ownership, database context, transaction, file handle, lock, timer, event subscription, process, or unmanaged-resource leaks.
- Dependency-lifetime problems, including captive scoped services, unintended singletons, or services retaining mutable operation/request/user/test state.
- Unnecessary buffering of large or unbounded data.
- Non-streaming file, network, or database operations where streaming, batching, paging, or limits are required.
- Race conditions around shared state, files, directories, markers, manifests, migrations, persistence, caches, background jobs, queues, finalization, UI selection, or progress refresh.
- Concurrency issues such as unsafe shared mutable state, missing synchronization, deadlocks, lock ordering, unbounded fan-out, and assumptions that code is single-threaded when it may not be.
- Mutable shared state leaking across operations, requests, sessions, tenants, users, tests, or jobs.
- Missing validation before irreversible, destructive, externally visible, privileged, or expensive work.
- Logging, diagnostics, telemetry, or reporting that omit context needed to diagnose failure.
- Secret, credential, token, private data, PII, sensitive path, or file content leakage in logs, errors, reports, UI, or telemetry.
- Tests that assert implementation details instead of observable behavior.
- Tests missing important success, edge, failure, cancellation, retry, resume, authorization, migration, UI, or boundary conditions.
- Code that is hard to read, reason about, or change correctly.
- Code logic that happens to work now but is brittle, under-specified, or likely to cause bugs when the next feature is added.
- Dead code, duplicated logic, confusing control flow, or unnecessary complexity when it affects correctness, readability, maintainability, efficiency, or change safety.
- Brittle logic patterns such as duplicated conditionals, inverted boolean meaning, mixed inclusive/exclusive bounds, fall-through defaults, hidden side effects, stringly typed state, boolean mode flags, or partially updated state.
- Compiler, analyzer, nullable, security, or code-style warnings that indicate real correctness, contract, maintainability, efficiency, or safety issues.

## Platform checks

Follow the applicable routes from the [topic index](../../../guidance/index.md). Check the actual platform and consumers. Keep missing obligations visible when a guide is unavailable.

## Comments and XML Documentation

**Hard requirement.** Inventory all authored C# classes, interfaces, enums and records in scope, including each partial declaration, nested types, authored migrations and test helpers. Verify a meaningful `//` responsibility and purpose header for each. Report missing or stale comments as violations. Include coverage counts, exclusions, file, line, symbol and repair. Check non-trivial public methods, inline reasoning, XML contracts and changed data flow. Apply this requirement even when the project’s instructions are silent on comments.

Apply the [shared standards](../../../guidance/standards.md) even when the .NET module is absent. Compare every authored declaration in the solution for Full review, or each changed and affected declaration for Focused review. A generated designer file may be excluded. Include its authored counterpart. Verify intent manually even after a syntax check. A name repeated in prose, a region label and XML documentation alone all fail the header check.

- Check comments on public methods where a caller needs to understand purpose, preconditions, meaningful side
  effects, or guarantees. A trivial method with a clear name and body can stand on its own.
- Look for useful inline explanations of non-obvious algorithms, transformations, invariants, data ownership,
  and ordering. The explanation should tell a maintainer what constraint to preserve and why.
- Check that concise XML documentation exposes important public contracts and safety guarantees where callers
  need them in editor tooltips or generated API documentation.
- Verify claims about behavior against the implementation and relevant callers, including failure and cancellation
  paths where applicable. When behavior, data ownership, or sequencing changes, trace affected comments and
  data-flow explanations beyond the edited lines. Use the intended contract to determine whether the comment
  or the implementation needs correction.

For a finding, cite the affected declaration or logic and identify the incorrect claim or missing context a reader
needs. Base severity on the consequences of misunderstanding the code.

## Dependency and Build-Tool Checks

Review packages, package sources, build tooling, and target frameworks in scope.

- For additions or changes, check the reason and whether an existing dependency or platform API serves the purpose.
- For production dependencies, review license terms, maintenance status, available security advisories, resolved transitive
  dependencies, and the platform, runtime, and deployment impact.
- Keep test-only dependencies scoped to test projects.
- Check restore, build, and focused verification in the intended configurations. Record unresolved compatibility or advisory
  evidence that affects the finding.

## Timing, Ordering, Scheduling, and Machine-Speed Checks

Apply whenever correctness, completion, stability, retries, UI realization, external readiness, or tests depend on elapsed time or scheduled work.

Locate fixed and configurable timing mechanisms.

- `Thread.Sleep`, finite `Task.Delay`, timers, polling loops, `SpinWait`, `WaitAsync`, `WaitForExit`, and cancellation sources created with a timeout.
- Hard-coded connection, process, network, startup, shutdown, retry, lease, debounce, and command timeouts.
- Bounded retry or stabilization counts, dispatcher/scheduler priorities, render/layout passes, event-loop turns, and one-shot deferred callbacks.
- Clock reads, timestamp-difference sleeps, wall-clock deadlines, and assumptions about timer or filesystem timestamp resolution.
- Tests with fixed sleeps, short observation windows, hard deadlines, or performance thresholds.

Establish the following for each occurrence.

- Whether it is deliberate UX behavior, a performance budget, a safety circuit breaker, or an implicit proof that asynchronous work has completed.
- What observable state, event, predicate, acknowledgement, generation/version, or durable record actually proves completion.
- Whether late or out-of-order work can occur after the code or test has declared success, stability, cancellation, failure, or disposal.
- Whether a slower or busier machine, remote desktop, large dataset, cold service, slow disk/network, virtualization, debugger, or loaded CI runner changes correctness rather than merely latency.
- Whether retries or dispatcher passes are paced by elapsed time or by event-loop opportunities, and whether the bounded count can be exhausted before the required condition becomes true.
- Whether timeout expiry is distinguished truthfully from user cancellation, external failure, retry exhaustion, and partial success.
- Whether stale operations are cancelled, versioned, or prevented from overwriting newer state.
- Whether configured timeouts are appropriate for the deployment environment and remain cancellable.
- Whether performance thresholds are isolated from functional tests and documented against representative hardware.

Report fixed timing as a correctness finding when success depends on “enough time probably passed” or “enough scheduler passes probably ran.” Prefer state/event-driven completion, explicit acknowledgements, generation tokens, or predicate-based waiting. Retain a timeout or attempt cap only as a cancellation, diagnostic, or failure boundary. Require separate proof of success.

Challenge both positive and negative test results.

- A fixed wait before a positive assertion can false-fail on a slower system.
- A fixed observation window before a negative or stability assertion can false-pass when the forbidden or regressive event occurs later.
- Polling with a deadline is more adaptive than a fixed sleep, but its upper bound can still create hardware-dependent failures.
- Replace timing-based proof with observable completion or quiescence signals where feasible.
- Centralize unavoidable test timeouts, use a monotonic clock, make environment scaling explicit, and keep performance regression tests separate from functional correctness.

Do not report ordinary debounce intervals, tooltip durations, intentional simulation delays, or documented performance budgets as correctness bugs merely because they are numeric. Verify their guards, cancellation, stale-result handling, configurability, and classification.

## Contract and API Checks

A contract includes names, signatures, nullability, exceptions, result models, comments, XML docs, tests, and caller assumptions.

Test each point against the actual behaviour and its contract.

- Interface, method, parameter, and result names accurately describe behavior and guarantees.
- Method signatures make invalid or unsafe use difficult.
- Preconditions, postconditions, invariants, ownership, and lifetime expectations are clear.
- Return values distinguish success, partial success, failure, cancellation, timeout, skipped work, validation failure, conflict, unauthorized, forbidden, retry-exhausted, not-found, and no-op cases where those states matter.
- Error handling is consistent across related APIs.
- Failure information is durable and detailed enough for later diagnosis.
- Exceptions versus result objects are used deliberately and consistently.
- Cancellation behavior is explicit, including whether cancellation is best-effort, immediate, leaves partial state, or creates durable cancellation records.
- Retry and idempotency behavior is clear for repeated, resumed, or partially completed work.
- Contracts define behavior for null, empty, missing, duplicate, malformed, unsupported, unauthorized, unknown, or future values.
- Nullable values, empty values, and missing values are handled explicitly.
- Enum/default values are safe and cannot silently become valid business state by accident.
- DTOs and result models preserve information needed by later stages.
- Contracts are too loose for safe implementation.
- Contracts are too narrow or over-specific in ways that force callers to know implementation details.
- Abstractions hide implementation details without hiding necessary guarantees.
- Callers rely on assumptions not expressed by the contract.
- Multiple implementations of the same interface provide compatible behavior.
- Names such as `Verify`, `Ensure`, `Commit`, `Finalize`, `Publish`, `Persist`, `Atomic`, `Safe`, or `Complete` do not overpromise.
- Boolean return values hide important result states.
- Optional parameters, default values, overloads, or mode flags can accidentally select unsafe behavior.
- Returned streams, buffers, contexts, handles, entities, or disposable objects have clear ownership/lifetime.
- Mutable return values allow callers to violate later invariants.
- Returned collections are live views, snapshots, ordered, unordered, distinct, mutable, immutable, or caller-owned as promised.
- Async methods do not hide fire-and-forget work behind a completed task.
- API boundaries do not leak lower-layer concerns into higher layers.
- Serialization, persistence, CLI, UI, database, network, or external API models are not mistaken for validated domain contracts unless intentional.
- Versioning and future extension have been considered for durable or externally visible contracts.

If a contract permits unsafe, ambiguous, misleading, or under-specified implementation, report it as a contract weakness even if the current implementation happens to work.

## Domain identity, lineage and reference integrity

Apply when code touches durable business data, financial records, audit history, external-system synchronization, invoices, payments, imports, exports, reports, PDFs, database-backed state, or any workflow where one row's state must not be applied to another row.

Test each point against the actual behaviour and its contract.

- Every durable business entity has a stable identity where later state or references depend on it.
- Names, titles, dates, times, prices, amounts, filenames, formatted strings, and other descriptive values are not used as identity unless the domain guarantees uniqueness and immutability.
- Natural keys have documented semantics, validation, persistence constraints, and tests for edit/collision cases.
- State such as invoiced, paid, completed, printed, issued, finalized, reconciled, imported, exported, credited, refunded, voided, locked, or deleted is attached to the exact durable entity it belongs to.
- Financial, tax, billing, payment, issued-document, or audit state is never applied through fuzzy matching, "first match", same date/time, same display name, same amount, or same filename.
- References and snapshots are both present when needed. References establish ownership and lineage. Snapshots preserve historical display.
- Identity survives each transformation from UI to request, domain model, draft or final record, storage, read model and report or export.
- Repository queries join/filter by stable identity rather than reconstructing relationships from display fields.
- Persistence entities, domain models, DTOs, migrations, and generated artifacts agree on required identity fields.
- Default, null, empty, or zero IDs cannot silently become accepted finalized state.
- Missing, stale, deleted, or ambiguous references fail safe and visibly instead of falling back to broad matching.
- External-system IDs are scoped to the external system boundary and mapped to local durable IDs when local audit/billing state matters.
- Later external edits cannot rewrite locked or already-issued local business state unless an explicit corrective workflow allows it.
- User-visible successful mutations update the durable/source-of-truth records that later consequential workflows actually read.
- Refresh, reconciliation, cache invalidation, startup repair, cleanup jobs, or background sync are recovery fallbacks and not the sole correctness mechanism for immediately user-triggered mutations.
- Generated reports, PDFs, logs, and exports preserve enough lineage to diagnose exactly which source rows were used.
- Migrations preserve identity/lineage when real durable history exists, or the breaking reset is explicit and approved.
- Tests include duplicate descriptive values, such as same name/date/time/category/amount or same customer/date/amount, where those duplicates are plausible in the domain.
- Tests prove newly created rows cannot inherit billing/payment/completion/audit state from unrelated old rows.

Try to reproduce these failures.

- A draft carries an ID but the issued/final record drops it.
- A repository projects status by date/time/name instead of source ID.
- A UI read model treats a local cached display value as proof of issued/payment state.
- A migration introduces a new identity field but leaves old rows indistinguishable without a documented reset/backfill policy.
- A cleanup or reset removes parent rows while child rows keep stale status markers.
- An external file/account/item is deleted and recreated, causing local state to attach to the new item by description.
- A command updates visible/UI/read-model state and one backing source, but the next billing/report/export/audit/permission/destructive workflow reads a different stale backing source.
- An external item, generated artifact, queue message, cache entry, search index, or read model is treated as updated merely because local state or UI state changed.
- Tests cover the mutating command and downstream reader independently but not the sequence `mutate -> immediately read through downstream workflow`.

Under the default severity scale, classify the finding as Critical when money, tax, invoice, payment, credit, receipt, audit, finalization, destructive action, or user/account ownership can attach to the wrong durable entity.

## Authoritative reads, writes and projections

Apply when the same logical entity or workflow state exists in more than one representation. Check UI state, read models, caches, external systems, databases, queues, generated artifacts, search indexes, reports, exports, previews, or logs.

For high-risk paths, record a row per operation with these columns.

- Command or operation.
- Source(s) it mutates.
- UI/read-model state it changes.
- Source used by the next consequential reader.
- Cleanup, refresh, reconciliation, retry, or recovery path.
- Failure window between mutation, durable write, visible success, and downstream read.

Test each point against the actual behaviour and its contract.

- A successful command updates the source that downstream workflows actually query before returning success.
- A UI row disappearing, status label changing, toast appearing, or command returning success is not used as proof that durable state changed.
- Later preview/report/export/billing/audit/permission/destructive/sync workflows cannot immediately observe stale state after the command.
- Cache/read-model/search-index invalidation is either synchronous enough for the next consequential read or the stale read is blocked/marked stale.
- Generated artifacts and previews are built from the same authoritative source that the mutation updated, or stale artifacts are invalidated.
- External-system mutation failures and local persistence failures cannot leave the UI claiming success while later local readers use old state.
- Reconciliation and cleanup are retained as recovery paths but are not required for ordinary immediate correctness.
- Tests exercise command-then-reader scenarios, including partial failure between sources.

Under the default severity scale, classify the finding as Critical when money, audit, permissions, destructive action, legal/tax output, or finalized artifacts can use stale or contradictory state. Classify it as High when user-visible state can contradict durable state in ways likely to cause wrong decisions.

## Local design and SOLID checks

Translate the project’s actual roles into the examples below. Review decisions, lifetimes and dependencies against project commitments.

Report concrete local consequences. Route wider ownership or dependency questions to `architecture-review` and justified restructuring to `refactor-planning`.

Test each point against the actual behaviour and its contract.

- Classes, methods, and modules have focused responsibilities.
- Classes or services are becoming junk drawers for unrelated behavior.
- Orchestration, validation, persistence, transformation, reporting, UI mechanics, and side effects are mixed in ways that obscure ownership or make testing fragile.
- Dependencies are stable, purposeful, and aligned with the class's responsibility.
- Dependencies are at the appropriate abstraction level for the layer and responsibility.
- Large DI constructors reveal mixed responsibilities, unclear ownership, hidden orchestration, missing collaborators, or difficult testing.
- Interfaces are narrow, meaningful, role-focused, and not created only for ceremony or mocking.
- Abstractions clarify ownership, seams, policy/detail boundaries, or substitution needs.
- High-level policy does not depend on low-level details.
- Low-level infrastructure does not make application/domain policy decisions.
- Domain or application code is not forced to understand infrastructure, UI, serialization, persistence, CLI, database, or framework concerns.
- UI code does not perform backend execution work.
- ViewModels do not accumulate unrelated backend, persistence, orchestration, or infrastructure responsibilities.
- Repositories remain persistence-focused.
- Services remain cohesive and do not become broad `Manager` or `Helper` objects.
- Composition gives a shared capability a clear owner while its callers retain control of their own workflow and state.
- Inheritance expresses a stable “is-a” relationship, each subtype honors the base contract, and the base clearly owns the
  shared behavior or invariants.
- Callers can trace control flow, state, and lifecycle through the chosen design, including any override points.
- A single implementation handles variations limited to data or configuration for the same responsibility.
- Shared helpers preserve domain meaning and avoid combining unrelated use cases.
- Boolean flags, optional parameters, or mode arguments are causing one method to perform several jobs.
- Public methods require hidden call order.
- Side effects are explicit and occur at the expected layer.
- Queries and commands have clear responsibilities and result models stay focused on their contract.
- Duplicated logic encodes subtly different rules in multiple places.
- Local design makes the next likely change safer and easier.

Prefer findings that affect correctness, testability, maintainability, change safety, or clarity of ownership.

## File, Content, Backup, Restore, Publishing, Import/Export, or Verification Systems

Test each point against the actual behaviour and its contract.

- Required proof is weakened or an advisory check becomes a refusal without approval.
- A new checksum or signature requirement changes which inputs are accepted. Check its [authority](../../../guidance/security/cryptography.md) and the impact on supported older inputs.
- Trace who supplied the expected value. Check the outcome for a match, mismatch, missing evidence and a change between verification and use.
- Algorithm choice is explicit and appropriate for the threat model.
- Hash/checksum contracts state what was proven and what was not.
- Work can be reported verified, committed, finalized, published, imported, exported, or complete before required proof occurred.
- Source-changed-during-read, partial-write, interrupted-write, stale-cache, or incomplete payload cases can produce false success.
- Staged payloads, ready markers, manifests, plans, reports, or result artifacts can become inconsistent or visible before required data is durable.
- Each changed durable artifact has a named producer and consumers, a clear role as authority or derived state, and a defined
  point at which readers can rely on it.
- Cleanup preserves the artifacts and evidence that verification, recovery, and reporting still require.
- For independently deployed readers and writers, tests cover the supported version combinations and safe rejection of
  incompatible versions.
- Paths, URIs, resource identifiers, allowlists, symlinks, junctions, reparse points, casing, and relative paths are handled safely.
- Large or unbounded payloads are streamed or batched.
- Destructive behaviors are guarded by explicit approval and correct scope display.
- Per-item/per-action failures are recorded and visible in durable outputs.
- Retry, resume, cancellation, timeout, and crash recovery preserve truthful state.

## Security, Tenant, Account, Workspace, or Privilege-Sensitive Code

Test each point against the actual behaviour and its contract.

- Authentication and authorization are enforced at the correct boundary.
- Callers can access, mutate, delete, export, or infer data outside allowed scope.
- Trust boundaries are explicit for files, network, CLI, plugins, scripts, external processes, users, tenants, workspaces, services, and jobs.
- Secrets, credentials, tokens, private keys, PII, or sensitive paths are exposed in logs, errors, UI, telemetry, artifacts, or exceptions.
- Inputs are validated before use in SQL, command execution, paths, URLs, templates, serialization, deserialization, reflection, dynamic dispatch, or process arguments.
- Privilege changes, destructive operations, external sharing, data export, and permission grants are explicit and auditable.
- Default configuration fails closed where safety or security depends on it.

## Database, Persistence, Cache, Queue, Event, or Migration Code

Test each point against the actual behaviour and its contract.

- Transactions, concurrency tokens, unique constraints, ordering, idempotency, retries, and partial failure are handled correctly.
- Stable business references use explicit IDs or enforced natural keys rather than mutable descriptive fields.
- Queries that apply state join by the exact durable source identity and not by display names, formatted dates, amounts, filenames, or text.
- Write paths and read paths agree on which table, projection, cache, artifact, or queue owns the current state used by consequential workflows.
- Finalized financial/audit rows contain the references needed to prove lineage plus snapshots needed for historical display.
- Migration code can lose data, mishandle existing rows, break rollback assumptions, or silently change durable meaning.
- Change tracking, context lifetime, lazy loading, query composition, and transaction boundaries are intentional.
- Queries can cause N+1 roundtrips, unbounded result sets, client-side evaluation, missing indexes, or avoidable table scans in realistic workloads.
- Outbox/inbox, message acknowledgement, duplicate delivery, poison-message, and retry semantics are explicit.
- Cache invalidation, stale reads, write-through/write-behind, and eventual consistency are represented honestly.
- Durable IDs and ordering are stable across restarts and migrations.

## Services, Workers, Schedulers, Jobs, and Background Processing

Test each point against the actual behaviour and its contract.

- Job ownership, state transitions, retry, resume, cancellation, shutdown, and recovery are explicit.
- Background exceptions are observed and recorded.
- Work is not tied to UI/window/request lifetime unless intended.
- Progress and status are truthful and bounded.
- Jobs can be reconstructed after restart when durability is required.
- Duplicate execution or replay is safe or prevented.
- Queues and scheduled tasks handle poison work, backoff, locking, leases, timeouts, and clock drift where relevant.
- Shutdown leaves state recoverable and honest.
- Per-item failures are visible without unnecessarily aborting unrelated work.

## UI Code

Test each point against the actual behaviour and its contract.

- UI state remains typed, truthful, and stable.
- Every route that can mutate an editable model has been identified. Trace two-way or one-way-to-source bindings and their update triggers, validation/converters, event handlers, commands, behaviors, selection/current-item synchronization, collection-view state, and deferred callbacks.
- Framework-generated or programmatic selection, current-item, focus, validation, `DataContext`, or `ItemsSource` changes are prevented from masquerading as user edits.
- Controls and item sources with different lifetimes do not share mutable selection/current-item state across records, windows, dialogs, sessions, or reused view models.
- Late or out-of-order data can regress visible state or overwrite current selection.
- UI code starts doing backend execution, persistence, verification, migration, or workflow ownership.
- Dangerous, destructive, partial, skipped, failed, cancelled, unauthorized, or unverified states are visible before and after action.
- Command availability, cancellation, progress, disabled reasons, and errors are understandable.
- UI thread remains responsive.

- Deferred dispatcher work captures or validates the exact record/view-model identity it was scheduled for before it writes, restores focus, or commits a value.
- Binding failures, converter behavior, validation errors, and accessibility names are considered.
- Tests cover ViewModel state transitions, stale update handling, command availability, and critical UI workflows.

## External Process, Installer, Network, and IPC Code

Test each point against the actual behaviour and its contract.

- Command arguments are passed structurally rather than through shell concatenation.
- Exit code, stdout/stderr, timeout, cancellation, and diagnostics are captured.
- External process output is bounded and sanitized before logging/display.
- Network calls have timeout, cancellation, retry, idempotency, and result semantics.
- HTTP connection management follows project conventions and avoids per-request socket exhaustion.
- IPC/named pipe/server endpoints authenticate/authorize callers where required.
- Installers/updaters avoid unsafe elevation, path, rollback, and partial-install states.

## Tests and Verification Checks

Check test coverage where the risk arises.

- Observable behavior rather than implementation details.
- Edge, empty, invalid, duplicate, malformed, unknown, authorization, and future-value cases.
- Failure, exception, cancellation, timeout, retry, resume, partial success, and repeated-run paths.
- Boundary tests for serialization, persistence, paths, network, database, CLI, UI, and external APIs.
- Integration or scenario tests when behavior crosses important layers.
- Producer-transition-observer lifecycle scenarios for unintended mutation or state leakage, such as edit and save record A, open record B, verify untouched fields, discard/close, reopen B, and verify again.
- Characterization tests before risky refactoring.
- Tests proving false success, hidden partial failure, and misleading durable state cannot occur.

Do not claim verification passed unless it was actually run. If tests cannot be run, explain why and state what remains unverified.

For safety, security, persistence, artifacts, services, jobs, migrations, verification, or UI changes, ordinary build success is not enough. Identify the behavioral tests or scenario checks still needed.

## Challenge the regression test

- Identify which input, state transition or ordering would break the old behaviour. Check that the test reaches it and fails for the expected reason. Inspect assertions against the actual contract.
- Verify that doubles preserve the semantics under review. A fake that always returns a complete list can hide a partial real provider. Exercise at least one real consumer when a result changes meaning.
- Test both the expected effect and the absence of an unwanted effect. On refusal verify unchanged state, no success receipt and the next retry decision. On success verify the persisted result and the exact effect count.
- Check that parallel runs, earlier fixtures, current culture and residual files cannot change the result. Prove completion before negative assertions. Report what cannot be exercised safely.
