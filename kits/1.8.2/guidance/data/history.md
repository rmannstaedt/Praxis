# Historical records

### External System Identity

External systems often have their own IDs. Treat them as scoped identities, not universal truth.

For each external ID, document or infer:

- which external system owns it;
- whether it is stable across edits, moves, imports, deletion/recreation, account changes, and calendar/file/folder changes;
- whether the local system owns a row mapped to it;
- whether local history can outlive or intentionally diverge from the external object.

### Database And Persistence Expectations

When persistence is database-backed:

- use explicit primary keys, foreign keys, unique constraints, and indexes where the database should enforce identity or relationship rules;
- make required references non-nullable once the workflow needs them;
- do not rely on optional/default ID values such as `0`, empty strings, or nulls in finalized records unless they represent a documented legacy or unknown state;
- align EF Core entity fields, domain models, DTOs, migrations, and repository projections so identities are not lost;
- review generated migrations for identity/lineage loss, not only for destructive operations;
- add migration tests when real durable data must be preserved;
- add collision tests for repository queries that apply status or find related records.

When persistence is file/artifact-backed:

- include stable source IDs in durable machine-readable artifacts when future actions depend on them;
- do not use filenames, display headings, or formatted text as the only durable relationship unless they are documented stable IDs;
- preserve enough lineage in reports/logs to diagnose which exact rows were acted on.

### Review Triggers

Apply this standard whenever a change:

- adds, removes, renames, or maps an ID field;
- changes a database schema, migration, DTO, entity, domain model, read model, or report model;
- creates, issues, finalizes, prints, pays, reconciles, imports, exports, deletes, or locks business records;
- groups, deduplicates, matches, joins, or correlates records;
- syncs with an external system;
- displays historical documents or old generated output;
- changes mutable data underlying historical records;
- introduces fallback matching or "best effort" reconciliation;
- changes tests around persistence or durable state.

### Review Checklist

Before accepting a change involving durable business state, ask:

- What is the exact durable entity being changed, billed, paid, displayed, locked, deleted, imported, exported, or reconciled?
- What stable ID identifies it?
- Is that ID carried through every layer and persisted where needed?
- Are display fields treated as snapshots or live references deliberately?
- Can two different entities share the same name/date/time/title/amount/period?
- If yes, are there tests proving state does not cross between them?
- Does the database enforce relationships that the domain depends on?
- Does the application fail safe when a reference is missing, stale, deleted, or ambiguous?
- Are migrations preserving identities or explicitly documenting accepted data reset/breakage?
- Are external IDs scoped to the external system boundary and mapped to local durable IDs when local audit state matters?
- Does generated output preserve historical truth without depending on current mutable data or settings?
- Would this design still be safe after rename, reschedule, duplicate, delete/recreate, import, sync refresh, retry, crash, or migration?

### Severity Guidance

- **Critical**: state involving irreversible effects, financial consequences, audit, deletion or data ownership can attach to the wrong durable entity, be silently lost, or be reported falsely.
- **High**: important business state relies on mutable or non-unique descriptive matching, but the known impact is not financial/audit critical.
- **Medium**: identity is preserved today but contracts are loose, tests do not cover collisions, or future changes are likely to break lineage.
- **Low**: naming, documentation, or clarity issue around identity that does not currently threaten correctness.

Resolve material identity ambiguity before accepting the change. Establish the actual risk before proposing any restriction on user actions.

A change of external state need not authorise a change to local history. Determine which party owns each fact, which values are snapshots and which may be recalculated. Obtain rules for amounts, rounding, legal records, effective dates, corrections and finality from the owning domain. Keep the agreed historical values and links across edits, replacement, deletion, migration, import and reprocessing. Read the resulting record and its downstream reports. Test two otherwise similar records and a legitimate correction with an audit trail where required.
