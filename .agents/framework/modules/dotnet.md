# .NET and C#

For complexity, inspect the effective CA1502 threshold and build severity where configured. Keep advisory measurements separate from mandatory compiler failures. Check unreachable statements and unused members with compiler and analyser evidence such as CS0162 and IDE0051. Confirm build-time code style analysis actually ran. Trace reflection, dependency injection, generated calls and serialisation before deciding a member is dead. Compare the evaluated project references and resolved transitive dependencies with the allowed graph.

**Project requirement.** Apply the project's SDK, target frameworks, language version, nullable context, package source, analyzers and build commands. Check direct and transitive references against the allowed assembly graph.

**Strong default.** Check service lifetimes, deterministic disposal, cancellation propagation and exception observation across async boundaries. Avoid blocking on tasks in a context that must resume them. Distinguish an absent value from an enum default. Make culture, time zone and equality semantics explicit at durable boundaries. Check public XML documentation against return values, cancellation, exceptions and ownership. Exercise a clean build with the intended generators and package versions. Use compiled dependency checks where available.

## Checks for every C# review

Check that comments explain the reason for non-obvious invariants, safety decisions, framework pitfalls and architectural boundaries. Flag stale or misleading explanations and avoid narrating obvious code. Public contracts should have concise XML documentation for non-obvious, safety-relevant or durable guarantees and guarantees relied on by other layers. Verify that every promise matches the implementation.

In every C# review apply **Comments and XML Documentation** in the installed Code Review skill's `references/code-review-checks.md`. Inspect both inaccurate statements and missing explanations, including contracts callers see in IntelliSense or generated API documentation. Trace the public signature through callers, exceptions, cancellation, effects and ownership. Cite the affected symbol and consequence. Where the project requires type headers, check their accuracy and coverage, including authored migrations, nested types and test helpers as applicable.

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
