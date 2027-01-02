# C# types and contracts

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
- Persisted or wire-format enum strings must be parsed strictly. An unknown value cannot grant authority or prove success. Preserve it where possible and keep independent operations available.
- Do not let `null`, empty string, missing fields, or `default(TEnum)` silently mean a valid business state unless the
  contract explicitly defines that meaning.
- If an enum can be default-constructed accidentally, either define an explicit non-user-facing
  `Unspecified`/`Unknown` guard value or require explicit construction and test that default values cannot leak into
  behavior.
- State transitions should be explicit for workflow, job, endpoint, task, and UI state machines.
- UI status aggregation may map detailed typed states into simpler typed presentation states, but that mapping must
  be deliberate and tested.
