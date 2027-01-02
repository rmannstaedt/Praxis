# Formats and ownership

### General principles

- Prefer boring, inspectable formats.
- Prefer durable formats that can be diagnosed with ordinary tools.
- Prefer append-friendly output for long-running operations.
- Make artifacts useful for audit, troubleshooting, support, recovery, and repeatability.
- Be conservative about format changes once real users, jobs, data, or integrations depend on them.
- Durable artifacts should reflect what actually happened, not what the code hoped would happen.
- Do not overwrite or discard diagnostic information needed to understand failures.
- Cleanup must be conservative, scoped, and reportable.

### Artifact ownership

Every durable artifact should have a clear owner and lifecycle.

Define who creates it, who reads it, who may modify it, whether it is durable state/diagnostic output/cache/report/export/temporary work, whether it may be safely deleted, whether it is part of recovery or audit, whether it contains sensitive information, and whether it has a schema/version contract.

Do not treat recovery, audit, migration, failed-work, or diagnostic artifacts as disposable build output.

### Traceability

Artifacts should preserve enough information to connect relevant pieces of work: operation id, request id, correlation id, user/account/tenant id when applicable, job id, item/action id, source/destination identifiers, relative path or resource key, planned action, execution state, attempt number, verification result, failure reason, and final report location.

Do not duplicate sensitive identifiers unnecessarily. Treat full file paths, usernames, machine names, and personal data as potentially sensitive.

### JSON and JSON Lines contracts

Serialization settings are part of the format contract. Review changes to property naming, enum representation, case sensitivity, null handling, required fields, number handling, duplicate properties, date/time representation, path representation, version fields, and unknown field handling.

For durable or external JSON:

- include a schema or format version when migration is plausible;
- parse strictly where ambiguity can affect safety;
- preserve unknown values without silently granting permission or treating them as successful outcomes,
- preserve unknown fields only when the format explicitly supports forward-compatible round-tripping;
- distinguish missing, null, empty, unknown, and default values when the difference matters;
- reject duplicate properties when duplicates could create ambiguity;
- use invariant culture for machine-readable formatting;
- use UTC or `DateTimeOffset` for durable timestamps.

JSON Lines should be used for appendable records where each line is independently parseable. Do not write multi-line JSON objects into JSONL files.

### Atomicity and durability

When writing durable files:

- write to a temporary/staging file in the target directory or same volume when atomic replacement matters;
- flush/close before publishing readiness when durability matters;
- use atomic replace/move APIs where available and appropriate;
- ensure readers cannot mistake incomplete files for complete files;
- do not rely solely on generic `.part` suffixes when real files may use similar names;
- record enough state to recover or diagnose interruption.

Ready markers, completion files, renamed files, or database flags must not make incomplete work appear complete.

### Logs and reports

Logs are diagnostic evidence, not a replacement for truthful result models.

- Use structured logs for important identifiers and dimensions.
- Include operation, phase, attempt, duration, outcome, and relevant resource identifiers.
- Do not log secrets, credentials, access tokens, private keys, recovery codes, or file contents.
- Treat file paths and file names as potentially sensitive.
- Bound high-volume logs through sampling, summaries, separate artifacts, or log levels.
- Logs should not contradict reports or durable state.

Reports should answer what happened, what did not happen, and what needs attention. A useful report often includes operation identity, start/end timestamps, version/build information, input summary, action/result counts, skipped/cancelled/failed items, warnings, verification results, artifact locations, and next steps.

Report partial success precisely. Separate completed effects from failed, skipped, cancelled or uncertain ones. An ordinary export succeeds when its agreed output is written. If verification was requested, report its result separately. An advisory mismatch permits informed continuation. Required proof must succeed before claiming the guarantee or performing an effect that depends on it.

Prefer formats that match existing readers and data volume. For example, a streaming log needs record boundaries and toleration of a partial tail. Give temporary files a clear owner. A generic extension alone grants no permission to delete them.
