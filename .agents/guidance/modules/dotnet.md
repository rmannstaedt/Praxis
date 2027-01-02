# .NET and C#

For complexity, inspect the effective CA1502 threshold and build severity where configured. Keep advisory measurements separate from mandatory compiler failures. Check unreachable statements and unused members with compiler and analyser evidence such as CS0162 and IDE0051. Confirm build-time code style analysis actually ran. Trace reflection, dependency injection, generated calls and serialisation before deciding a member is dead. Compare the evaluated project references and resolved transitive dependencies with the allowed graph.

**Project requirement.** Apply the project's SDK, target frameworks, language version, nullable context, package source, analyzers and build commands. Check direct and transitive references against the allowed assembly graph.

**Strong default.** Check service lifetimes, deterministic disposal, cancellation propagation and exception observation across async boundaries. Avoid blocking on tasks in a context that must resume them. Distinguish an absent value from an enum default. Make culture, time zone and equality semantics explicit at durable boundaries. Check public XML documentation against return values, cancellation, exceptions and ownership. Exercise a clean build with the intended generators and package versions. Use compiled dependency checks where available.

## Checks for every C# review

Check that comments explain the reason for non-obvious invariants, safety decisions, framework pitfalls and architectural boundaries. Flag stale or misleading explanations and avoid narrating obvious code. Public contracts should have concise XML documentation for non-obvious, safety-relevant or durable guarantees and guarantees relied on by other layers. Verify that every promise matches the implementation.

In every C# review apply **Comments and XML Documentation** in [core standards](../standards.md#comments-and-xml-documentation) even if no review skill is installed. Inspect both inaccurate statements and missing explanations, including contracts callers see in IntelliSense or generated API documentation. Trace the public signature through callers, exceptions, cancellation, effects and ownership. Cite the affected symbol and consequence. Check every authored C# type header for coverage and accuracy, including authored migrations, nested types and test helpers.

Check `HttpClient` lifetime and connection reuse against the project's conventions. Exercise cancellation, timeouts and repeated requests. Check for per-request socket exhaustion.

Where the contract requires verification, keep copy, acceptance, verification and publication distinct. Check a changing source, incomplete metadata, failure before finalisation and restart. Collection hashing establishes no durable proof. Follow the [owner decision](../security/cryptography.md) before any new mechanism or expanded role.

- Read [C# changes](../managed/csharp.md) — C# code or implementation review
- Read [C# types and contracts](../managed/design.md) — type design, API, validation, parsing or lifetimes
- Read [Async and resources](../managed/execution.md) — async, cancellation, concurrent access, resources, files or streams
- Read [Results and durable formats](../managed/outcomes.md) — logging, errors, persistence, serialisation, settings, process or network calls
- Read [Managed UI](../managed/views.md) — managed presentation logic, bindings or UI tests
- Read [Managed tests](../managed/tests.md) — test changes or data access
- Read [Managed verification](../managed/verification.md) — build, test execution or dependency verification
- Read [SDK and builds](../managed/tooling.md) — SDK, framework, tools, build inputs, packages or analysers
- Read [Managed boundary cases](../managed/boundaries.md) — boundary or integration change or review
- Read [Strings, Culture, and Time](../managed/values.md) — text, time, validation, parsing or nullability
