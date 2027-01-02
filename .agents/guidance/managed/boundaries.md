# Managed boundary cases

### Boundary cases to verify

Report a review defect when a change can produce false success, hide partial failure, lose diagnostic information, corrupt durable state, bypass path or trust boundaries, leak operation state across jobs/users/tests, expose sensitive data, or make retry/resume/cancellation dishonest.
- Preserve existing patterns unless there is a clear correctness, safety, testability, maintainability, performance, or ownership reason to change them.
- Distinguish success, partial success, failure, cancellation, skipped work, validation failure, unauthorized, conflict, retry-exhausted, and not-found cases where those states matter.
- Failure information should be detailed enough for later diagnosis.
- DTOs used at serialization, UI, database, or transport boundaries should not be mistaken for validated domain models.
- Use enums, discriminated result models, or dedicated value types for bounded signals: status, kind, mode, role, phase, severity, action, direction, policy, and result category.
- Do not compare bounded states using string literals in domain, application, service, or presentation logic.
- Human-readable display text should be derived from typed state, not used as state itself.
- Serialized JSON, logs, CLI text, database rows, and UI labels may contain strings, but parsing/formatting must happen at the boundary.
- Persisted or wire-format enum strings must be parsed intentionally. An unknown value cannot grant authority or prove success. Preserve it where possible and keep independent operations available.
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
- Check the source of the expected digest and the precise claim it supports under [Hashing, Verification, and Finalization](../security/cryptography.md).
- Do not use MD5 or SHA-1 for safety or security decisions.
- Record per-item errors where practical.
- Do not allow one per-item failure to abort an entire job unless the failure is structurally blocking.
- Keep error/result artifacts inspectable when durable operations are involved.
- Use structured logs for operation id, request id, correlation id, user/account/tenant id, resource id, job id, path/URI, operation, phase, attempt, duration, size, algorithm, and result category where relevant.
- Do not log secrets, credentials, access tokens, private keys, recovery codes, or file contents.
- Consider JSON for durable machine-readable state when a stable, inspectable format is needed.
- Consider JSON Lines for appendable event streams or high-volume per-item records.
- Consider Markdown or HTML for human-readable reports, with machine-readable JSON alongside when later automation matters.
- Treat external tool output as untrusted input.
- Public contracts should have XML documentation when the guarantee is non-obvious, safety-relevant, durable, or relied on by other layers.
- XML documentation must not promise behavior the implementation does not provide.
