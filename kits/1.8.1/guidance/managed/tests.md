# Managed tests

## Data access and tests when applicable

For EF Core, compare entity keys, required references, nullability and defaults with domain types, transfer objects, migrations, generated artifacts and tests. Verify tracking versus no-tracking deliberately. Trace the lifetime and concurrency of each context, tracking mode, identity resolution, loading strategy, transaction ownership and the point a query materialises. Inspect generated SQL and migration operations. Compare the tracked entity with a fresh query from a different context. Test a concurrency conflict, cancellation and a failed save on the project's provider. Check retries around external side effects.

For xUnit or the selected runner, confirm test discovery under the actual SDK, filters, framework targets and build configuration. Inspect shared fixtures and parallel collections for hidden order dependence. Await async assertions, dispose fixtures on failure and use unique temporary resources. Ensure a test fails for the intended defect even when run alone.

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

Explain non-obvious ordering constraints, framework event timing, cross-layer contracts, import edge cases and the distinction between durable identity and display order where relevant.

Keep comments short and maintain them with code changes.

A stale comment is a bug.

When changing code near an existing comment, verify that the comment is still accurate.

When introducing non-obvious logic, add a short explanatory comment.

Do not add decorative comments, obvious comments, or line-by-line narration.

Use XML documentation comments for important public interfaces, cross-layer contracts, and services whose ownership could otherwise be misunderstood.

Do not add boilerplate XML comments to obvious classes, properties, or methods.

### xUnit guidance

When using xUnit:

- Keep test classes focused by subject or behavior area.
- Use `Theory` for meaningful input variations, not for hiding unrelated cases.
- Use fixtures for expensive shared setup only when isolation remains clear.
- Avoid sharing mutable state across tests.
- Use temporary directories unique to each test or test class where filesystem tests need files.
- Use `IAsyncLifetime` for async setup/cleanup when appropriate.
- Make assertions specific enough to diagnose failure.
