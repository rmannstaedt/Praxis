# Durable files and publication

**Hard requirement.** Define what a successful write guarantees. Distinguish staged, verified and published content. Never let a reader trust a completion marker before its required data is ready. Protect unrelated data and retain recovery evidence on uncertainty.

**Strong default.** Trace the intended root, link handling, file identity, content proof, replace order, backup and cleanup owner. Exercise conflicts, missing roots, full storage, held files, cancellation, interruptions between steps and retry after restart. Verify the next reader's view and the actual restored bytes. Record format version, provenance and retention without storing private contents in logs.

## Publication and recovery

For each artifact identify producer, intended reader, owner, operation ID, attempt, input version, destination and proof required before use. Trace temporary files, replacement, journal or marker, report and cleanup in order. Separate evidence of a write from evidence that the final reader can open the expected content.

| Interruption | Inspect after reopening |
| --- | --- |
| During a temporary write | Previous good version remains readable. A partial write cannot masquerade as complete. |
| After replacement, before a receipt | Reconcile the actual destination with the expected version before retry. Account for an intervening edit. |
| During cleanup | Distinguish retained recovery evidence from abandoned files. Unrelated or user-owned files survive. |

Check same-volume assumptions, locked files, changes to the root, aliases, casing, timestamp resolution, collisions, permissions and cross-machine path meaning. Treat an inaccessible root separately from a confirmed deletion. Preserve identity across disappearance and return.

For structured formats check encoding, schema version, missing versus null or default fields, unknown values and duplicate records. For append-only data test a truncated last record and a corrupt interior record. Establish when a partial read can be trusted. Verify restore into a fresh location, including metadata the contract promises.

## Persistence and Artifact Standards

Use this section for changes involving JSON, JSON Lines, logs, reports, import/export files, generated artifacts, durable state, caches, manifests, cleanup, retention, migration, or format changes.

These standards apply broadly because most C#/.NET projects create configuration, logs, diagnostic output, reports, or durable state. Database-specific rules live in `database.md` and apply only when the project has a database component.

### General principles

- Prefer boring, inspectable formats.
- Prefer durable formats that can be diagnosed with ordinary tools.
- Prefer append-friendly output for long-running operations.
- Make artifacts useful for audit, troubleshooting, support, recovery, and repeatability.
- Be conservative about format changes once real users, jobs, data, or integrations depend on them.
- Durable artifacts should reflect what actually happened, not what the code hoped would happen.
- Do not overwrite or discard diagnostic information needed to understand failures.
- Cleanup must be conservative, scoped, and reportable.

### Recommended formats

Use the project profile as the source of truth. In the absence of a project-specific choice:

- Configuration: JSON, environment variables, user secrets, or platform-appropriate settings.
- Durable machine-readable state: JSON.
- Appendable per-event or per-item records: JSON Lines.
- Logs: structured logging sink chosen by project profile; JSON Lines when file logs are intended for tooling.
- Human-readable reports: Markdown or HTML.
- Human-readable plus machine-readable reports: Markdown/HTML plus companion JSON.
- Small deterministic fixtures: JSON.
- Large or streaming manifests: JSON Lines.
- Temporary files: explicit reserved extension/name owned by the application, not generic `.tmp` semantics alone.

Avoid binary formats unless required for compatibility, performance, or size and the trade-off is documented.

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
- fail closed for unknown safety-affecting enum values;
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

Partial success must be reported as partial success. Do not hide failed, skipped, unstable, unverified, or cancelled work inside a success summary.

### Format evolution

If a durable format changes:

- consider a schema/version field;
- document the change;
- update readers before writers when rolling deployment matters;
- for independently deployed producers and consumers, document supported version combinations or the coordinated upgrade
  requirement. Verify supported combinations and safe rejection of incompatible ones.
- consider migration only when real durable history must be preserved;
- preserve backward compatibility unless the breaking change is explicit and accepted;
- do not silently discard artifacts that the current product still needs for recovery, audit, or support.

Format changes should include tests for old, current, malformed, unknown, and future-looking inputs where relevant.

### Import, export, cleanup, and retention

Imported files are external input and must be validated for size, structure, version, encoding, required fields, enum values, and path/resource references.

For each import step, state what the reader may do with the result. Check the [cryptography decision](../standards.md#before-introducing-cryptography) before adding a digest field or making a match a condition of acceptance. Trace where the expected value comes from. Test a malformed file with a matching digest and a well-formed file that changed after review. Each required check must still catch its own failure.

Do not partially apply imports unless the contract clearly supports partial application and reports it truthfully.

Export deterministic output where practical so users can diff and test it.

Cleanup must be conservative:

- define retention policy before deleting durable artifacts;
- never delete logs, reports, recovery state, failed-work evidence, migrations, database files, or user exports as generic cleanup unless the project profile explicitly allows it;
- prefer moving questionable artifacts to a failed/quarantine/archive location over deleting them;
- cleanup should be scoped, logged, and reportable;
- do not clean outside configured roots or allowlists.

### Testing checklist

For persistence/artifact changes, test or inspect round-trip serialization, missing/null/duplicate/unknown/malformed/future values, version compatibility, interrupted writes, readers seeing incomplete files, permission-denied and locked-file behavior where relevant, cleanup scoping, privacy/redaction, and report/log consistency with durable state.

## Recoverable job artifacts

Apply to durable plans, transfers and comparable recovery workflows. Preserve existing format contracts. The recommended representations below are for new artifacts with those lifetimes.

Use this section for changes involving profiles, manifests, plans, job state, endpoint-work results,
reports, staging metadata, baseline state, or format changes.

### General principles

- Prefer boring, inspectable formats.
- Prefer append-friendly output for long-running operations.
- Make artifacts useful for audit, troubleshooting, and resume.
- Be conservative about format changes once real jobs exist.

### Recommended formats

- Profiles: JSON.
- Endpoint configuration: JSON.
- Manifests: JSON Lines where practical.
- Sync plans: JSON.
- Job metadata/current state: JSON.
- Action event log: JSON Lines.
- Endpoint-work requests, progress, item state, source proof, results, and failures: JSON.
- Endpoint-work activity: JSON Lines.
- Failed orchestrator submissions: preserve the claimed `.processing.json` plus `failure.json` under
  a durable `failed-submissions/` folder when no safe failed job artifact can be created.
- Reports: Markdown or HTML plus machine-readable JSON where useful.
- Two-way baseline state: JSON or JSON Lines, with versioning.

### Artifact ownership and lifecycle

For each new or changed durable artifact, record its producer, consumers, and whether it is authoritative or derived.
Define when readers may use it, who owns cleanup, and what verification, recovery, or reporting depends on keeping it.
For example, distinguish a replaceable progress snapshot from the durable source proof or result that recovery needs to retain.

### Artifact traceability

Artifacts should preserve enough information to connect:

- profile;
- folder pair;
- endpoint id;
- operation id;
- run ID;
- job ID;
- action ID;
- relative path;
- planned action;
- execution state;
- endpoint item retry state;
- source proof metadata;
- verification result;
- failure/submission reason when execution could not start;
- final report.

### Format evolution

If a durable format changes:

- consider a schema/version field;
- document the change;
- consider migration only when real durable history must be preserved;
- for independently deployed components, record supported producer and consumer versions or the coordinated upgrade
  requirement. Verify supported combinations and safe rejection of incompatible ones.
- do not silently discard artifacts that the current product still needs for recovery or audit.

### Cleanup

Cleanup of job, staging, failed, endpoint-work, source proof, item state, and report artifacts must
be conservative and reportable. Never treat these artifacts as disposable build output.
