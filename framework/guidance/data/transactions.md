# Transactions and migrations

### Migrations and schema evolution

- Migrations are durable format changes and should be reviewed like code.
- Destructive migrations require explicit approval or documented compatibility policy.
- Do not drop columns, tables, indexes, or constraints casually.
- Preserve data or provide a documented migration path when real user data may exist.
- Keep migration order deterministic.
- Do not run automatic migrations at startup unless the project’s instructions explicitly allow it.
- For desktop apps, decide whether migration happens automatically, on first launch, during install/update, or under user/admin control.
- Record schema version where the technology does not already provide it.
- Test migrations from the oldest supported version when real deployments exist.
- For identity/lineage changes, test duplicate descriptive values and stale/missing reference cases, not only happy-path round trips.

### Transactions and consistency

- Define transaction boundaries around business units of work, not around arbitrary repository calls.
- Use transactions when multiple writes must succeed or fail together.
- Do not hold transactions open across user interaction, slow network calls, long file I/O, or unbounded work.
- Avoid mixing database state and filesystem state without an explicit compensation, staging, or reconciliation strategy.
- Distinguish committed, pending, failed, cancelled, and unknown states where the workflow requires it.
- Retries must be safe. Do not retry non-idempotent writes unless the operation has idempotency keys, optimistic concurrency checks, or another replay-safety mechanism.

### Concurrency and performance

- Use optimistic concurrency tokens where lost updates matter.
- Handle concurrency conflicts as first-class outcomes, not generic exceptions.
- Do not silently overwrite another user's or process's changes.
- Make lock/wait behavior explicit for batch jobs and background services.
- Avoid unbounded parallel database access.
- Prefer clear queries first, then optimize based on realistic data and measurement.
- Avoid N+1 query patterns in production paths.
- Use pagination or streaming for large result sets.
- Avoid loading unbounded result sets into memory.
- Use indexes intentionally and verify that they support the actual query shape.
- Add performance tests or query plans when performance risk is meaningful.

### Security and privacy

- Connection strings and credentials are secrets. Do not commit them.
- Store secrets using the project-approved secret store.
- Enforce authorization in application/service layers; do not rely on UI filtering.
- Apply row/account/tenant scoping at the query/application boundary where relevant.
- Do not log raw SQL parameters when they may contain secrets or personal data.
- Encrypt at rest only when the project risk model requires it and the technology supports it correctly.
- For a new [encryption decision](../security/cryptography.md), identify which layer protects which data. Account for key custody and test restoring an older backup after key rotation.
