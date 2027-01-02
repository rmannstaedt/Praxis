# Test design

### Test levels

Use the lowest test level that proves the behavior.

Use unit tests for domain rules, validation, parsing/formatting, result models, state transitions, error mapping, deterministic calculations, and ViewModel command/state behavior.

Use integration tests for behavior crossing important boundaries: filesystem, database, serialization format, HTTP client/server contract, service/worker coordination, dependency injection composition, migrations, import/export, and artifact generation.

Use scenario/end-to-end tests sparingly for high-value workflows where confidence requires multiple layers to work together.

Use UI automation for critical interactive workflows, navigation and command wiring, accessibility/automation identifiers, and high-risk user-visible regressions. Avoid using UI automation for every ViewModel state transition.

### What to test

Add or update tests for non-trivial behavior changes, bug fixes, parsing and validation, data transformation, serialization and migration, retry/resume/cancellation behavior, failure and partial failure paths, authorization/path/trust boundaries, destructive operation safeguards, state machine transitions, public contracts, concurrency behavior where risk is meaningful, and UI state regressions that have happened before.

Do not rely on build success alone for safety-sensitive changes.

### Test quality

Good tests are readable, focused, and behavior-oriented.

- Prefer observable behavior over implementation details.
- Use clear test names that describe the scenario and expected outcome.
- Keep arrange/act/assert obvious.
- Avoid excessive mocking when it hides behavior or makes tests brittle.
- Prefer fakes or in-memory adapters when they express the behavior more clearly.
- Use real filesystem/database/provider tests when provider behavior matters.
- Use characterization tests before refactoring risky legacy behavior.
- Keep fixtures deterministic and isolated.
- Avoid sleeps in tests; use controllable time, explicit signals, or wait conditions.
- Do not make tests depend on local machine paths, user profile data, clock time, culture, network access, or test order unless explicitly intended.

### Performance verification

Performance work should be evidence-driven.

Avoid premature micro-optimization. Measure realistic workloads when performance is the reason for a change. Watch for unbounded memory use, unbounded concurrency, UI-thread blocking, repeated full scans, N+1 database queries, and unnecessary large allocations. For UI performance, inspect perceived responsiveness, flicker, focus loss, selection loss, and progress smoothness.

### Manual verification

Manual verification is useful when automated tests are too expensive or not yet available, especially for UI, installer, service lifecycle, permissions, and accessibility.

When relying on manual verification, record environment, steps performed, expected behavior, observed behavior, and remaining unverified risks.

Do not describe manual inspection as automated test coverage.

### Verification summary

Every completed coding task should summarize build command run or skipped, test command run or skipped, format/analyzer command run or skipped when relevant, manual verification performed when relevant, why any expected verification could not be run, and what remains unverified.
