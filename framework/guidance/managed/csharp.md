# C# changes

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

## C# coding standards

The shared Comments and XML Documentation rules are mandatory even when a project has no local coding standard. Apply these additional rules when writing or reviewing C#.

### Applying These Standards

These standards should not be applied mechanically or used to justify unnecessary rewrites.

These standards apply only to projects where they are relevant to the code and project instructions. Do not apply
platform-, UI-, storage-, network-, or domain-specific rules to projects where those concerns are not present.

Correctness, safety, data integrity, truthful durable state, cancellation semantics, security boundaries, and
user-visible behavior take priority over style preferences.

Report a review defect when a change can produce false success, hide partial failure, lose diagnostic information,
corrupt durable artifacts, bypass path or trust boundaries, leak operation state across jobs/users/tests, or
make retry/resume/cancellation dishonest.

Mechanical style issues should be handled by formatting, analyzers, or focused cleanup.
Do not mix broad stylistic rewrites into unrelated correctness changes.

When deviating from a standard, document the reason in the code and/or as an architectural note, when the decision
affects future maintenance. Do not depend upon institutional knowledge or implicit understanding of the codebase
to justify a deviation.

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
- Be careful with persistent identifiers and persisted UI keys.
