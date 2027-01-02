# References Versus Snapshots

References and snapshots solve different problems. Do not substitute one for the other.

A reference points to a current durable entity. It is used for ownership, lineage, locking, updates, joins, permission checks, reconciliation, and state application.

A snapshot preserves what was true when an action happened. Derive which facts must stay fixed from the project's contract. A report might keep a record ID so a later command can address the right object and preserve the label originally displayed for historical accuracy. Rename the record and check both uses. A live view should reflect the current name where intended. A purely historical report may need no live link at all.

### Authoritative State Ownership

For each important state, identify the owning entity and write path.

Ask:

- Which durable row or artifact owns this state?
- Which workflow is allowed to change it?
- Which components may only project or display it?
- Which state is copied for history, and which remains live?
- What happens if the source row is edited, deleted, refreshed from an external system, or recreated?

Check consequential transitions, ownership and historical values against the same identity. A descriptive key is suitable only when the domain defines it as stable and the system enforces that property.

### Lineage Through Transformations

Every transformation that carries durable business data should preserve the identifiers needed by later stages.

Review boundaries such as:

- UI display model to command/request model;
- command/request model to domain object;
- draft object to issued/final object;
- domain object to persistence entity;
- persistence entity to query/read model;
- local record to external API payload;
- external API response to local mapping;
- database row to PDF/report/export;
- migration source row to migrated row.

At each boundary, ask:

- Which IDs are required downstream?
- Were any IDs dropped because the display did not need them?
- Can a later component reconstruct identity only by matching descriptive fields?
- Are optional/default IDs allowed to become "unknown but accepted" state?
- Are foreign keys, indexes, uniqueness constraints, and nullability aligned with the domain contract?

If a component drops an ID that a later component needs to apply state safely, that is a data-integrity defect even if the current UI still displays correctly.
