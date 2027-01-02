# Publication and recovery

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

For each import step, state what the reader may do with the result. Check the [cryptography decision](../security/cryptography.md) before adding a digest field or making a match a condition of acceptance. Trace where the expected value comes from. Test a malformed file with a matching digest and a well-formed file that changed after review. Each required check must still catch its own failure.

Do not partially apply imports unless the contract clearly supports partial application and reports it truthfully.

Export deterministic output where practical so users can diff and test it.

Cleanup must be conservative:

- define retention policy before deleting durable artifacts;
- never delete logs, reports, recovery state, failed-work evidence, migrations, database files, or user exports as generic cleanup unless the project’s instructions explicitly allow it;
- preserve ambiguous artifacts for their owner to inspect unless an agreed cleanup rule applies,
- cleanup should be scoped, logged, and reportable;
- do not clean outside configured roots or allowlists.

### Testing checklist

For persistence/artifact changes, test or inspect round-trip serialization, missing/null/duplicate/unknown/malformed/future values, version compatibility, interrupted writes, readers seeing incomplete files, permission-denied and locked-file behavior where relevant, cleanup scoping, privacy/redaction, and report/log consistency with durable state.

### Persistence and artifacts

- Are JSON/JSONL/log/report formats appropriate and inspectable?
- Is there a version field where migration is plausible?
- Are serialization settings treated as part of the contract?
- Are durable references represented by stable identities rather than display text, filenames, dates, names, or amounts?
- Are the required historical values preserved, with stable references wherever exact lineage also matters?
- Can readers mistake incomplete files for complete files?
- Are writes atomic/durable enough for the risk?
- Are failure artifacts preserved?
- Does cleanup avoid deleting recovery/audit/support evidence?
- Are paths and sensitive values redacted where needed?

### Artifact traceability

For lasting effects record enough to identify inputs, intended destination, responsible writer, actual result and safe recovery point. If an operation is disposable and has no external effects, let the user fix the cause and start over. For a publication exercise an interruption on both sides of replacement. Inspect the previous version, new bytes, backup, receipt and next reader. A change to a journal also calls for old readers, migration, restart and rollback checks. Never infer absence from an unavailable root. Preserve local changes and unrelated data until the exact scope of replacement is agreed.

Contrast an ordinary shared copy with a workflow whose owner requires verification. Use the promised comparison at the right boundary and check the exact destination. A changing source or missing proof limits the claim. An advisory mismatch permits review. Follow the [cryptography decision](../security/cryptography.md) before extending a comparison. Retain recovery data for its agreed lifetime, with cleanup scoped to owned files.
