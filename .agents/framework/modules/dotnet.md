# .NET and C#

For complexity, inspect the effective CA1502 threshold and build severity where configured. Keep advisory measurements separate from mandatory compiler failures. Check unreachable statements and unused members with compiler and analyser evidence such as CS0162 and IDE0051. Confirm build-time code style analysis actually ran. Trace reflection, dependency injection, generated calls and serialisation before deciding a member is dead. Compare the evaluated project references and resolved transitive dependencies with the allowed graph.

**Project requirement.** Apply the project's SDK, target frameworks, language version, nullable context, package source, analyzers and build commands. Check direct and transitive references against the allowed assembly graph.

**Strong default.** Check service lifetimes, deterministic disposal, cancellation propagation and exception observation across async boundaries. Avoid blocking on tasks in a context that must resume them. Distinguish an absent value from an enum default. Make culture, time zone and equality semantics explicit at durable boundaries. Check public XML documentation against return values, cancellation, exceptions and ownership. Exercise a clean build with the intended generators and package versions. Use compiled dependency checks where available.

## Checks for every C# review

Check that comments explain the reason for non-obvious invariants, safety decisions, framework pitfalls and architectural boundaries. Flag stale or misleading explanations and avoid narrating obvious code. Public contracts should have concise XML documentation for non-obvious, safety-relevant or durable guarantees and guarantees relied on by other layers. Verify that every promise matches the implementation.

In every C# review apply **Comments and XML Documentation** in the installed Code Review skill's `references/code-review-checks.md`. Inspect both inaccurate statements and missing explanations, including contracts callers see in IntelliSense or generated API documentation. Trace the public signature through callers, exceptions, cancellation, effects and ownership. Cite the affected symbol and consequence. Check every authored C# type header for coverage and accuracy, including authored migrations, nested types and test helpers.

Check `HttpClient` lifetime and connection reuse against the project's conventions. Exercise cancellation, timeouts and repeated requests. Check for per-request socket exhaustion.

## C#/.NET-Specific Checks

Look for these failure modes.

- Nullable annotations that do not match runtime behavior.
- `default` values for enums/structs becoming valid business state accidentally.
- Inappropriate `async void` outside event handlers.
- `.Result`, `.Wait()`, or synchronous blocking on async work.
- Missing `ConfigureAwait` discipline in general-purpose libraries where the project expects it.
- Hidden deferred execution or repeated enumeration of expensive `IEnumerable<T>` sequences.
- LINQ queries that re-run I/O, database, or expensive computation unexpectedly.
- Mutable `static` state or singleton state that leaks between operations/tests/users.
- Incorrect `IDisposable`/`IAsyncDisposable` ownership.
- Event subscriptions that retain ViewModels, services, controls, or background objects longer than intended.
- `CancellationToken` accepted but not passed through.
- `Task.Run` used to hide blocking I/O or CPU work in the wrong layer.
- Culture-sensitive string or number behavior in machine-readable paths, tokens, JSON, IDs, or durable formats.
- `DateTime.Now` or local time used as durable workflow state where UTC/`DateTimeOffset` is required.
- Unbounded `ToList()`, `ReadAllText`, `ReadAllBytes`, buffering, or materialization of user-supplied/large data.
- Incorrect DI lifetimes, especially singleton services capturing scoped services or mutable per-operation state.
- Overly broad NuGet dependencies for a small task.

Trace build settings through shared properties, project overrides and target-specific conditionals. Check nullable and analyser settings for the configuration that ships. Compare a clean restore and build with an incremental one when generators or content change. Verify the packaged output includes required resources, native dependencies and migrations.

For async APIs, inspect both synchronous completion and delayed continuations. Cancel before starting, during a wait and after the first durable effect. Check token ownership, exception propagation and disposal on all exits. Exercise deferred enumeration after leaving the owning scope.

## Data access and tests when applicable

For EF Core, compare entity keys, required references, nullability and defaults with domain types, transfer objects, migrations, generated artifacts and tests. Verify tracking versus no-tracking deliberately. Trace the lifetime and concurrency of each context, tracking mode, identity resolution, loading strategy, transaction ownership and the point a query materialises. Inspect generated SQL and migration operations. Compare the tracked entity with a fresh query from a different context. Test a concurrency conflict, cancellation and a failed save on the project's provider. Check retries around external side effects.

For xUnit or the selected runner, confirm test discovery under the actual SDK, filters, framework targets and build configuration. Inspect shared fixtures and parallel collections for hidden order dependence. Await async assertions, dispose fixtures on failure and use unique temporary resources. Ensure a test fails for the intended defect even when run alone.

## C# coding standards

The shared Comments and XML Documentation rules are mandatory even when a project has no local coding standard. Apply these additional rules when writing or reviewing C#.

### Applying These Standards

These standards should not be applied mechanically or used to justify unnecessary rewrites.

These standards apply only to projects where they are relevant to the code and project profile. Do not apply
platform-, UI-, storage-, network-, or domain-specific rules to projects where those concerns are not present.

Correctness, safety, data integrity, truthful durable state, cancellation semantics, security boundaries, and
user-visible behavior take priority over style preferences.

A change should be blocked when it can produce false success, hide partial failure, lose diagnostic information,
corrupt durable artifacts, bypass path or trust boundaries, leak operation state across jobs/users/tests, or
make retry/resume/cancellation dishonest.

Mechanical style issues should be handled by formatting, analyzers, or focused cleanup.
Do not mix broad stylistic rewrites into unrelated correctness changes.

When deviating from a standard, document the reason in the code and/or as an architectural note, when the decision
affects future maintenance. Do not depend upon institutional knowledge or implicit understanding of the codebase
to justify a deviation.

### Platform and framework

- Use the project profile's approved SDK and target framework.
- Prefer the current approved .NET LTS/STS target for new projects unless the project profile says otherwise.
- Existing projects should keep their approved target unless retargeting is explicitly part of the task.
- Use Windows-specific TFMs such as `netX.0-windows` only for projects that require Windows APIs or Windows UI frameworks.
- Keep reusable libraries on portable TFMs where practical.
- Keep nullable enabled. Document any approved project-specific exception and preserve stricter local rules.
- Treat nullable warnings as meaningful contract signals.
- Do not silence nullable warnings without understanding the underlying contract.
- Prefer current .NET APIs and project conventions.
- Do not add, remove, or upgrade production dependencies without explaining why they are needed and what alternatives were considered.
- If the required SDK is unavailable, report that clearly. Do not retarget or downgrade the project merely to pass a local build.

### General Editing Rules

- Inspect current files before editing.
- Keep changes scoped to the user request.
- Preserve existing behavior unless the user explicitly asks to change it.
- Prefer existing patterns and names.
- Keep classes small and bounded.
- Add abstractions only when they remove real duplication or clarify ownership.
- Prefer composition over inheritance.
- Use structured APIs/parsers instead of ad hoc string manipulation where reasonable.
- Use `rg` for searching.
- Do not modify generated build output.
- Do not change C# code during documentation-only tasks.
- Do not perform broad formatting churn unrelated to the requested change.
- Do not rename symbols, files, views, or categories casually.
- Avoid speculative rewrites.
- Prefer small, reviewable diffs.

### C# Style

- Prefer clear names over clever names.
- Prefer straightforward control flow.
- Prefer explicit types when they improve readability.
- Use `var` where the type is obvious from the right-hand side or existing project style already does so.
- Keep methods focused and reasonably short, but do not split methods mechanically.
- Extract helpers when they clarify intent, isolate repeated logic, or separate responsibilities.
- Avoid hidden side effects.
- Avoid global mutable state unless there is a clear ownership reason.
- Avoid broad base classes unless there is a concrete repeated behavior and a valid “is a” relationship.
- Prefer focused services/collaborators over large utility classes.
- Keep nullable handling explicit and safe.
- Do not silence warnings without understanding why they occur.

### MVVM And WPF Practices

- Keep ViewModels responsible for presentation state, commands, selected state, and coordination.
- Keep WPF code-behind limited to WPF mechanics.
- Do not move business rules into the main window code-behind.
- Do not move WPF controls or UI framework types into Domain or Application.
- Prefer binding-friendly properties and commands over direct view manipulation, unless the work is truly WPF mechanics.
- Treat result-grid mechanics, typed jump, scrolling, keyboard routing, and visual-tree measurement as sharp-edged WPF areas.
- When changing WPF mechanics, preserve current user-visible behavior unless explicitly asked to change it.

### Error Handling And Validation

- Prefer explicit validation where invalid user or import data is expected.
- Do not hide exceptions silently unless there is a deliberate user-facing fallback.
- Keep validation rules in the appropriate layer.
- Do not let persistence exceptions become normal control flow.
- When adding error handling, consider the user-visible result and whether logging or feedback is needed.

### Persistence And Import

- Keep EF Core, SQL Server, migrations, repository implementations, CSV import, and database migration in Infrastructure.
- Keep repositories persistence-focused.
- Do not put UI grouping, display, column layout, or WPF mechanics into repositories.
- Preserve import assumptions unless explicitly changing import requirements.
- Be careful with catalog identifiers and persisted UI keys.

### Code Shape

Apply the review policy and its SOLID criteria to new and modified code.
Keep regression tests with fixes and characterize behavior before structural changes. Review growth in
complexity and repeated logic in context. Do not split a class solely to silence a metric.

- Prefer classes, methods, and modules with one clear reason to change.
- Prefer cohesive design over both god-classes and excessive micro-class fragmentation.
- Keep interfaces narrow, meaningful, and use-case focused.
- Add abstractions only when they clarify ownership, isolate dependencies, protect a policy/detail boundary, create a
  meaningful substitution point, or remove real duplication.
- Do not add interfaces, factories, base classes, or helper layers merely because a pattern suggests them.
- Preserve existing patterns unless there is a clear correctness, safety, testability, maintainability, or ownership
  reason to change them.
- Prefer code that makes the next likely change safer and easier.
- Avoid boolean mode flags, broad optional-parameter sets, or vague “manager/helper” objects when they cause one
  method or class to perform several different jobs.
- Keep orchestration, validation, persistence, transformation, reporting, UI mechanics, and side effects separated
  when mixing them would obscure ownership or make testing fragile.
- Keep code easy to read, reason about, and change correctly.

### Composition and Inheritance

Give shared behavior a clear owner. Choose the simplest design that makes responsibilities, control flow, and the next likely
change easy to understand.

- **Use composition for shared capabilities or independently varying policies.** A focused collaborator can own one operation
  while its callers keep control of their own workflow and state. A scanner and a verification worker can both call the same
  file hasher.
- **Use inheritance for a stable “is-a” family with a meaningful shared implementation.** Each derived type must honor the base
  contract, including its guarantees about outcomes, failures, and lifecycle. A base class can make the design clearer when
  it owns a common workflow or invariant and exposes explicit points for specialization.
- **Use one implementation when only inputs or configuration vary.** Pass the differences as data and keep the shared behavior
  in one place.

Trace a representative call and a likely change to a shared rule. Check who owns state and resource lifetimes, where the
rule is implemented, and how much wiring or override logic a reader must follow. Preserve the existing layer boundaries.

### Dependency Injection and Service Lifetimes

- Use dependency injection as the normal composition mechanism.
- Constructor injection is preferred for required dependencies.
- Large DI constructors are design signals, not automatic findings.
- A large constructor is acceptable when dependencies are coherent, stable, at the right abstraction level, and
  aligned with one clear responsibility.
- A large constructor is suspicious when dependencies span unrelated concerns, reveal hidden orchestration, or make
  the class difficult to test meaningfully.
- Avoid captive scoped services, unintended singletons, or services holding mutable operation state.
- Prefer stateless services unless state is part of the service’s explicit responsibility.
- Operation-specific state must not leak between calls, jobs, sessions, tests, or users.
- Register services with lifetimes that match their state, resource ownership, and intended usage.

### Contracts and Result Models

- Method names, interface names, parameter names, and result names should accurately describe behavior and guarantees.
- Avoid names that overpromise, such as `Verify`, `Ensure`, `Commit`, `Finalize`, `Safe`, `Atomic`, or `Complete`,
  unless the implementation actually provides that guarantee.
- Prefer explicit result models over ambiguous boolean return values when multiple outcomes matter.
- Distinguish success, partial success, failure, cancellation, skipped work, validation failure, and not-found cases
  where those states matter.
- Contracts should define what happens for null, empty, missing, duplicate, malformed, unsupported, unknown, or future
  values.
- Failure information should be durable and detailed enough for later diagnosis.
- DTOs and result models must preserve information needed by later stages.
- Multiple implementations of the same interface must provide compatible behavior.
- Callers should not rely on assumptions that are not expressed by the contract.
- If an operation may be retried, resumed, repeated, cancelled, or partially completed, the contract should make those
  semantics clear.

### Mutability and Public API Shape

- Prefer immutable result models and value objects unless mutation is part of the explicit responsibility.
- Do not expose mutable collections from public contracts unless callers are intended to mutate them. Prefer
  `IReadOnlyList<T>`, `IReadOnlyDictionary<TKey,TValue>`, immutable collections, or defensive copies as appropriate.
- Records are appropriate for immutable data and value-like results. Classes are preferred when identity, lifecycle,
  resource ownership, or controlled mutation matters.
- DTOs used at serialization boundaries should not be mistaken for validated domain models.
- Convert boundary DTOs into validated application/domain types before safety-sensitive use.

### Bounded Signals, Enums, and State

- Use enums or dedicated value types for bounded signals: status, kind, mode, role, phase, severity, action,
  direction, policy, and result categories.
- Do not represent bounded internal signals as strings.
- Do not compare bounded states using string literals in application, presentation, service, or domain logic.
- Human-readable display text should be derived from typed state, not used as the state itself.
- Serialized JSON, logs, CLI text, and UI labels may contain strings, but parsing/formatting must happen at the
  boundary.
- Persisted or wire-format enum strings must be parsed strictly. Unknown safety-affecting values must fail closed.
- Do not let `null`, empty string, missing fields, or `default(TEnum)` silently mean a valid business state unless the
  contract explicitly defines that meaning.
- If an enum can be default-constructed accidentally, either define an explicit non-user-facing
  `Unspecified`/`Unknown` guard value or require explicit construction and test that default values cannot leak into
  behavior.
- State transitions should be explicit for workflow, job, endpoint, task, and UI state machines.
- UI status aggregation may map detailed typed states into simpler typed presentation states, but that mapping must
  be deliberate and tested.

### Strings, Culture, and Time

- Use explicit `StringComparison` or `StringComparer` values for non-trivial string matching, lookup, sorting, and
  prefix/suffix checks.
- Use ordinal comparisons for non-linguistic tokens such as IDs, JSON names, enum text, hashes, protocol values,
  internal keys, and most safety-sensitive boundary checks.
- Use current-culture behavior for user-visible linguistic sorting and display.
- Use invariant culture for durable machine-readable formatting/parsing where applicable.
- Use user culture for UI display.
- Prefer UTC or `DateTimeOffset` for durable timestamps. Do not use local time as durable workflow state unless the
  contract explicitly requires it.
- Use `TimeProvider` or an equivalent abstraction for time-dependent logic that must be tested deterministically.

### Nullability and Validation

- Use nullable annotations honestly.
- Do not silence nullable warnings without understanding the underlying contract.
- Validate external input at boundaries.
- Validate internal invariants where failure would otherwise create misleading state.
- Prefer guard clauses for invalid inputs when they clarify flow.
- Do not use `null`, empty strings, default enum values, or missing values as hidden control signals unless the
  contract explicitly defines them.
- Handle unknown or future enum values safely.
- Do not use strings for bounded internal state. Prefer enums or dedicated typed models.
- Treat raw string status/kind/mode values from JSON, HTTP, CLI, files, or external sources as untrusted until parsed.

### Async, Cancellation, and Long-Running Work

- Async code must preserve truthful completion, failure, cancellation, exception observation, resource disposal, and
  synchronization-context behavior.
- Avoid blocking on asynchronous work with `.Result`, `.Wait()`, or equivalent patterns.
- Avoid fire-and-forget work unless its lifetime, error handling, and cancellation behavior are explicit.
- Use cancellation tokens for long-running I/O, network, database, import/export, scan, hash, copy, verification,
  finalization, service, worker, and endpoint operations.
- Pass cancellation tokens through relevant call chains.
- Cancellation should leave durable state truthful and recoverable where durable state is involved.
- Do not report success for cancelled, partially completed, or unverified work.
- Avoid unobserved tasks and swallowed background exceptions.
- Async methods should return `Task`, `Task<T>`, `ValueTask`, `ValueTask<T>`, or `IAsyncEnumerable<T>` as appropriate.
  Use `async void` only for event handlers.
- Do not use `Task.Run` to hide blocking I/O inside application services. Prefer true async APIs or make the blocking
  behavior explicit at the boundary.
- General-purpose, app-model-agnostic library code should avoid capturing synchronization context unless the contract
  requires it.
- UI code should preserve or explicitly return to the UI context when updating UI state. WPF, WinUI, MAUI, Blazor, web,
  mobile, and other UI frameworks may have different synchronization and dispatching rules; follow the project profile
  and framework conventions.
- Timeout, cancellation, retry, and shutdown are related but distinct concerns. Do not represent all of them as
  generic failure.
- Use `ConfigureAwait(false)` in general-purpose libraries unless the contract requires context capture. Preserve the UI context in application code where needed.

### Concurrency and Thread Safety

- Make thread-safety explicit. A type that is safe for concurrent use should say so in its contract; otherwise callers
  should assume instances are not thread-safe.
- Avoid shared mutable state. Prefer immutable snapshots, per-operation state, channels, queues, or explicit
  synchronization when work crosses threads or tasks.
- Do not use unbounded concurrency for file, network, hashing, verification, UI refresh, or endpoint operations.
  Concurrency limits should reflect resource ownership and failure behavior.
- Do not hold locks across `await`.
- Background work must have explicit ownership, cancellation, exception observation, and shutdown behavior.
- Progress and UI refresh events should be ordered, throttled, or versioned when stale or out-of-order updates could
  regress visible state.

### Resource, File, Path, and Stream Handling

These rules apply when a project reads, writes, transfers, imports, exports, verifies, packages, uploads, downloads,
or otherwise handles external resources.

- Use streaming APIs for file hashing, copying, comparison, and verification.
- Small, explicitly bounded metadata files and test fixtures may be read into memory when doing so is simpler and
  safe.
- Treat external resources as fallible and mutable unless the contract proves otherwise. This includes files,
  streams, network resources, database records, queues, caches, external processes, and user-supplied payloads.
- Handle missing files, missing directories, already-existing paths, permission-denied cases, locked files, long
  paths, and transient I/O failures where relevant.
- Consider casing, symlinks, junctions, reparse points, and network-share behavior where relevant to safety.
- Capture file size and modified timestamp before and after reads where file stability matters.
- Treat files that change during scan, hash, transfer, or verification as unstable and not verified.
- Dispose streams, file handles, locks, timers, and other resources correctly.
- Make ownership of streams and disposable objects clear.

#### File and Path Handling

- Use streaming APIs for file hashing, copying, comparison, and verification.
- Do not load unbounded or user-supplied file payloads into memory in production paths.
- Normalize and validate paths before safety-sensitive use.
- Do not allow path traversal, unsafe relative paths, unexpected root changes, or bypass of allowlists/restricted roots.

### Hashing, Verification, and Finalization

Apply the [cryptography decision](../standards.md#before-introducing-cryptography) before adding a new use of a cryptographic API. The algorithm rules below govern content hashing where required. Ordinary use of `GetHashCode()` for dictionary keys falls outside this decision and provides no durable verification.

- When a workflow distinguishes attempted work, copied work, queued work, verified work, committed work, published work,
  or finalized work, those states must remain distinct.
- Do not report verified, committed, finalized, published, or successful work unless the contractually required proof
  actually happened.
- Copy completion, queue acceptance, API acceptance, database write success, or process exit does not automatically prove
  end-to-end success unless the contract explicitly says so.
- Hash/checksum algorithm choice must be explicit where safety depends on it.
- Hash/checksum contracts must state what was proven.
- Destination-local verification must occur before finalization where required by the workflow.
- Source-changed-during-read cases must not create false success.
- Staged payloads must not be finalized before required payload and metadata are durable.
- Ready markers must not make incomplete work appear complete.
- Finalization must not hide partial failure.
- Retry, resume, and cancellation must preserve truthful durable state.
- A digest match supports a claim about content. For an origin claim, verify how the expected digest is bound to the trusted source.
- If a transfer or verification is safety-relevant, use SHA-256 or stronger for content hashing unless compatibility or the system designer requires otherwise.
  Do not use MD5 or SHA-1 for safety/security decisions.
- When adversarial tampering is in scope, use an authenticity mechanism such as HMAC or digital signatures rather than
  an unkeyed checksum alone.

### Errors, Logging, and Results

- Prefer explicit failure reporting over silent success.
- Do not swallow exceptions in ways that hide failure or produce false success.
- Avoid overly broad catch blocks unless they add useful context and preserve truthful outcome reporting.
- Record per-file and per-action errors where practical.
- Do not allow one per-file failure to abort the entire job unless the failure is structurally blocking.
- Keep error/result artifacts inspectable.
- Include enough diagnostic context to understand what failed, where, and why.
- Logs and reports should not contradict durable result artifacts.
- Partial success must be represented as partial success, not success.

### Logging, Observability, and Privacy

- Use structured logs for relevant identifiers and dimensions, such as operation id, request id, correlation id,
  user/account/tenant id, resource id, job id, endpoint id, path/URI, operation, phase, attempt, duration, size,
  algorithm, and result category.
- Choose identifiers that let a developer or operator correlate logs, durable artifacts, UI messages, telemetry,
  and user reports.
- Logs, durable artifacts, and UI messages should use consistent identifiers so a user or developer can correlate
  what happened.
- Do not log secrets, credentials, access tokens, private keys, or file contents.
- Treat file paths and file names as potentially sensitive. Include them when needed for diagnosis, but avoid
  unnecessary duplication and consider redaction for shareable reports.
- High-volume per-file logging should be bounded, sampled, summarized, or written to appropriate artifacts so normal
  logs remain usable.

### Persistence and Artifacts

- Choose artifact formats by consumer and stability requirement: JSON for durable machine-readable state, JSON Lines
  for appendable/event-style records, and Markdown/HTML for human-readable reports.
- Be careful changing artifact formats once real jobs exist.
- Consider versioning and migration for durable formats.
- Durable artifacts should reflect what actually happened, not what should have happened.
- Do not overwrite or discard diagnostic information needed to understand failures.
- Keep generated artifacts deterministic enough to compare and test where practical.
- Preserve compatibility unless a format change is explicit and documented.

### Serialization and Durable Formats

- Use JSON for durable machine-readable state, JSON Lines for appendable event streams, and Markdown/HTML for
  human-readable reports.
- Durable artifacts should include a schema or format version when future migration is plausible.
- Parsing of durable or external JSON should be strict where ambiguity can affect safety: unknown required fields,
  duplicate properties, malformed values, and unsupported enum values must not silently produce valid business state.
- Serialization settings are part of the contract. Changing naming, enum representation, case sensitivity, null
  handling, duplicate-property handling, or required-field behavior is a format change and should be reviewed as such.

### Network and External Process Boundaries

- Network calls are fallible and must have explicit timeout, cancellation, retry, and result semantics.
- Do not create and dispose `HttpClient` per request. Use typed/named clients, `IHttpClientFactory`, or long-lived
  clients with an appropriate connection lifetime.
- Retries must be safe for the operation. Do not retry non-idempotent operations unless the contract makes replay
  safe.
- External process execution must capture exit code, stdout/stderr as appropriate, cancellation behavior, timeout
  behavior, and diagnostic context. Do not invoke a shell or concatenate command strings when structured argument
  passing is available.

### Configuration and Options

- Configuration is external input and must be validated before use.
- Prefer strongly typed options for related settings. Validate options at startup or before first use when invalid
  settings would cause misleading behavior, data loss, security bypass, or late job failure.
- Do not pass raw configuration objects deep into domain or workflow logic. Convert external configuration into
  validated application models at the boundary.
- Defaults must be explicit. Do not let missing configuration silently imply risky behavior.

### UI Code Boundaries

- When a project has a UI, keep UI code focused on presentation state, user interaction, commands, navigation,
  validation display, and coordination with application abstractions.
- UI code should request, control, and observe work. Application, domain, service, or workflow code should execute
  durable work, backend processing, transfer, hashing, verification, persistence, external calls, and finalization.
- UI state should expose typed state plus display text when needed.
- UI bindings should not force business or workflow state to become strings.
- UI state must not regress because of stale, partial, or out-of-order refresh data unless the contract explicitly
  allows that.

### WPF-Specific Code

- For WPF projects, use MVVM unless the project profile defines another pattern.
- Keep ViewModels focused on UI state, commands, presentation logic, and interaction with application abstractions.
- Code-behind should remain limited to WPF-specific mechanics that are awkward or inappropriate in the ViewModel.
- ViewModels should not perform backend execution work such as transfer, hashing, verification, finalization, durable
  job execution, or endpoint processing.
- Preserve user-visible behavior unless a behavior change is explicitly requested.
- Be careful with threading, dispatching, collection updates, command state, progress updates, and cancellation.
- ViewModels should expose typed state plus display text when needed, for example `Status` as an enum and `StatusText`
  for binding.

### Comments and XML Documentation

- Give each authored C# class, interface, enum, and record a short `//` header explaining its responsibility and why it exists. Include nested types, authored migrations, and test helpers.
- Put a short `//` comment above a public method when its purpose or caller expectations need explanation. Cover meaningful side effects and guarantees. A trivial method with a clear name and body can stand on its own.
- Use inline comments to explain non-obvious algorithms, transformations, invariants, data ownership, and ordering decisions. Explain which constraint a future change needs to preserve and why.
- Use concise XML documentation when IntelliSense or generated API documentation needs to expose an important public contract or safety guarantee.
- Review affected comments and data-flow descriptions whenever behavior, data ownership, or sequencing changes. Update or remove stale explanations in the same change.

### Tests

- Add or update tests for non-trivial behavior changes, bug fixes, parsing, validation, data transformation,
  contracts, safety checks, and architectural seams.
- Prefer tests that assert observable behavior rather than implementation details.
- Include edge cases, failure paths, cancellation paths, retry/resume paths, and boundary conditions where relevant.
- Use characterization tests before refactoring risky behavior.
- Do not rely on build success alone for safety-sensitive changes.
- Keep tests readable and focused.
- Avoid excessive mocking when it hides behavior or makes tests brittle.
- Use integration or scenario tests when behavior crosses important layers or runtime boundaries.

#### Comment accuracy and intent

Add comments that explain:

- why code exists
- non-obvious intent
- non-obvious framework behavior
- WPF mechanics and pitfalls
- architectural boundaries
- domain invariants
- intentional workarounds
- assumptions future changes must preserve

Avoid comments that merely repeat what the code says.

Good comments are especially useful near:

- typed-jump behavior
- WPF scrolling and virtualization
- dynamic `DataGridColumn` rebuilding
- column-width persistence
- tree hit testing
- cross-layer contracts
- import/parsing edge cases
- domain identifiers such as `Disc.Id` versus `Disc.DiscIndex`

Keep comments short and maintain them with code changes.

A stale comment is a bug.

When changing code near an existing comment, verify that the comment is still accurate.

When introducing non-obvious logic, add a short explanatory comment.

Do not add decorative comments, obvious comments, or line-by-line narration.

Use XML documentation comments for important public interfaces, cross-layer contracts, and services whose ownership could otherwise be misunderstood.

Do not add boilerplate XML comments to obvious classes, properties, or methods.

### Boundary cases to verify

A change should be blocked when it can produce false success, hide partial failure, lose diagnostic information, corrupt durable state, bypass path or trust boundaries, leak operation state across jobs/users/tests, expose sensitive data, or make retry/resume/cancellation dishonest.
- Preserve existing patterns unless there is a clear correctness, safety, testability, maintainability, performance, or ownership reason to change them.
- Distinguish success, partial success, failure, cancellation, skipped work, validation failure, unauthorized, conflict, retry-exhausted, and not-found cases where those states matter.
- Failure information should be detailed enough for later diagnosis.
- DTOs used at serialization, UI, database, or transport boundaries should not be mistaken for validated domain models.
- Use enums, discriminated result models, or dedicated value types for bounded signals: status, kind, mode, role, phase, severity, action, direction, policy, and result category.
- Do not compare bounded states using string literals in domain, application, service, or presentation logic.
- Human-readable display text should be derived from typed state, not used as state itself.
- Serialized JSON, logs, CLI text, database rows, and UI labels may contain strings, but parsing/formatting must happen at the boundary.
- Persisted or wire-format enum strings must be parsed intentionally. Unknown safety-affecting values must fail closed.
- If an enum can be default-constructed accidentally, define an explicit `Unspecified`/`Unknown` guard value or require explicit construction and test that default values cannot leak into behavior.
- State transitions should be explicit for workflow, job, task, endpoint, database migration, and UI state machines.
- Use ordinal comparisons for non-linguistic tokens such as IDs, JSON names, enum text, hashes, protocol values, internal keys, and safety-sensitive boundary checks.
- Treat raw string status/kind/mode values from JSON, HTTP, CLI, files, database rows, or external sources as untrusted until parsed.
- Use cancellation tokens for long-running I/O, network, database, import/export, scan, hash, copy, verification, finalization, service, worker, and UI-triggered operations.
- Cancellation should leave durable state truthful and recoverable where durable state exists.
- Do not use `Task.Run` to hide blocking I/O inside application services. Prefer true async APIs or make blocking behavior explicit at the boundary.
- Do not use unbounded concurrency for file, network, hashing, verification, database, UI refresh, or worker operations.
- Use dependency injection as the normal composition mechanism when the project uses DI.
- Operation-specific state must not leak between calls, jobs, sessions, requests, users, tenants, tests, or UI screens.
- Use streaming APIs for large file hashing, copying, comparison, parsing, and verification.
- Handle missing files, missing directories, already-existing paths, permission-denied cases, locked files, long paths, transient I/O failures, and partial writes where relevant.
- Treat files that change during scan, hash, transfer, import, or verification as unstable and not verified.
- Dispose streams, file handles, locks, timers, transactions, and other resources correctly.
- Retry, resume, cancellation, and shutdown must preserve truthful durable state.
- Check the source of the expected digest and the precise claim it supports under [Hashing, Verification, and Finalization](#hashing-verification-and-finalization).
- Do not use MD5 or SHA-1 for safety or security decisions.
- Record per-item errors where practical.
- Do not allow one per-item failure to abort an entire job unless the failure is structurally blocking.
- Keep error/result artifacts inspectable when durable operations are involved.
- Use structured logs for operation id, request id, correlation id, user/account/tenant id, resource id, job id, path/URI, operation, phase, attempt, duration, size, algorithm, and result category where relevant.
- Do not log secrets, credentials, access tokens, private keys, recovery codes, or file contents.
- Use JSON for durable machine-readable state when a stable, inspectable format is needed.
- Use JSON Lines for appendable event streams or high-volume per-item records.
- Use Markdown or HTML for human-readable reports, with machine-readable JSON alongside when later automation matters.
- Treat external tool output as untrusted input.
- Public contracts should have XML documentation when the guarantee is non-obvious, safety-relevant, durable, or relied on by other layers.
- XML documentation must not promise behavior the implementation does not provide.

### Build and Verification

Use the narrowest useful build/test/verification command for a change.

The project profile should define the common build, test, format, analysis, migration,
and verification commands.

Examples:

```text
dotnet build <solution-or-project>
dotnet test <solution-or-project>
dotnet format <solution-or-project> --verify-no-changes
```

- For focused work, prefer narrower commands when available, such as project-level builds or filtered tests.
- Documentation-only changes do not require a build unless source or project files changed.
- If source files or project files changed, run the relevant build/test command. If blocked, record the command and outstanding evidence.
- Do not claim build, test, analysis, migration, verification, or manual inspection passed unless that exact
  verification was actually performed.
- If verification cannot be run, report why and state what remains unverified.

### Additional Review Checklist

For safety-relevant changes, reviewers should ask:

- Can this change produce false success, hidden partial failure, misleading state, data loss, or security exposure?
- Are success, partial success, failure, cancellation, skipped work, validation failure, not-found, unauthorized,
  conflict, and retry-exhausted states represented truthfully where they matter?
- Are bounded states typed rather than represented as internal strings?
- Are external inputs parsed, validated, authorized, and converted at the boundary?
- Are resource operations streaming, fallible, bounded, path-safe, transaction-safe, or retry-safe as appropriate?
- Is verification performed at the point required by the workflow contract?
- Are retry, resume, cancellation, timeout, shutdown, and repeated execution semantics explicit?
- Is operation-specific state isolated between calls, jobs, requests, users, tenants, sessions, and tests?
- Are logs and artifacts detailed enough to diagnose failure without leaking secrets or unnecessary personal data?
- Were the narrowest useful build/test/verification commands run or clearly reported as not run?

### Build isolation and desktop verification

Run the required build and non-interactive suites after meaningful changes. Use the local suite map and any mandatory complete run. For .NET command-line builds and tests use `-nodeReuse:false -p:UseSharedCompilation=false` to avoid leaving build workers or compiler servers. If a running app locks output, direct an isolated project build to a fresh `-p:OutDir=<temporary-directory>` and identify the binaries actually tested. Do not close the user’s application. For prose-only work check paths and references. Apply review policy to instructions and generated deliverables.

Before any interactive or performance suite taking control of the desktop, including via an unfiltered command, warn the owner and wait for confirmation the computer is free. After full or UI runs inspect leftover application, .NET, MSBuild, compiler and console processes. Check parentage and command lines. Only clean up processes proven to belong to this run. Record any unverified cleanup. For WPF interaction changes also use the WPF manual checklist.

### Review Expectations

Before finishing, check:

- whether the change stayed within the requested scope
- whether existing behavior was preserved
- whether layer boundaries remain valid
- whether new abstractions are justified
- whether comments remain accurate
- whether verification was run or explicitly skipped with a reason
- whether documentation or `.agents/context/*` should be updated

If the change reveals broader architecture drift, recommend:

- `architecture-review` skill

If the change reveals structural friction that may justify refactoring, recommend:

- `refactor-planning` skill

## Tooling and Dependency Standards

Use this section when changes involve target frameworks, SDK selection, `global.json`, `.editorconfig`, analyzers, formatting, NuGet packages, build tooling, CI configuration, generated code inputs, source generators, or dependency policy.

The goal is consistency and useful signal, not tooling ceremony.

### Target Framework and SDK Policy

- Use the target framework and SDK declared by `.agents/project-profile.md`, `global.json`, project files, or repository documentation.
- For new projects without a declared choice, prefer the current approved .NET LTS or STS for the organization/project.
- Use Windows-specific TFMs such as `netX.0-windows` only for projects that require Windows APIs, WPF, WinForms, Windows services, COM, registry, named pipes with Windows-specific behavior, or other Windows-only features.
- Keep reusable libraries on non-Windows TFMs when practical.
- Do not retarget or downgrade merely to make a local build pass. If the required SDK is unavailable, report that clearly.

### EditorConfig

- Use `.editorconfig` for formatting and low-noise code-style consistency.
- Prefer rules that improve readability, correctness, or maintainability.
- Do not turn subjective style preferences into blocking issues unless the repository has explicitly chosen them.
- Keep nullable enabled for new C# projects unless the project profile explains why not.

### Analyzers and Quality Gates

- Treat compiler warnings, nullable warnings, and security warnings as meaningful unless proven noisy for the project.
- Prefer focused analyzers that catch real defects over broad noisy rule packs.
- Do not add tools such as StyleCop, SonarQube, Roslynator, or heavy analyzer bundles without a clear project reason and owner approval.
- Suppress warnings narrowly with a reason. Do not use broad suppressions to hide real issues.

### NuGet Dependencies

- Do not add, remove, or upgrade production dependencies without explaining why they are needed and what alternatives were considered.
- Prefer .NET built-in APIs and existing project dependencies when they are adequate.
- Check package license, maintenance posture, transitive dependencies, security advisories, and runtime footprint for production dependencies.
- Keep test-only dependencies out of production projects.
- Avoid dependencies that force a project into a UI, database, hosting, logging, DI, or Windows-specific model unnecessarily.

### Build and CI

- Prefer the narrowest useful build/test/format command for the change.
- CI should catch real regressions without creating excessive local friction.
- Do not make formatting/analyzer gates stricter than the team can realistically maintain.
- Generated code should have a clear source and regeneration command.
- Do not edit generated output directly unless the project explicitly treats it as checked-in source.

### Source Generators and Build-Time Tools

- Add source generators only when they reduce real boilerplate or enforce useful contracts.
- Generated behavior should be understandable from source, tests, or documentation.
- Build-time tools must not require hidden machine-specific state.
- Failures should be diagnosable from command output.

### Review Questions

- Does the tooling choice improve correctness, readability, maintainability, or useful verification?
- Is the signal high enough to justify the friction?
- Can developers run the relevant checks locally?
- Does the dependency or tool create platform, license, security, performance, or maintenance risk?
- Is the decision recorded in `.agents/project-profile.md` or project documentation if it affects future work?
