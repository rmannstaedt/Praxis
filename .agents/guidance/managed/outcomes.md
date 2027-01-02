# Results and durable formats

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

- Consider JSON for durable machine-readable state, JSON Lines for appendable event streams, and Markdown/HTML for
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
