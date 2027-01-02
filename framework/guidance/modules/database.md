# Databases

**Hard requirement.** Preserve durable identity and historical values across writes and schema changes. Establish transaction ownership and the visibility of partial effects. Prove a safe recovery path before any irreversible conversion.

**Strong default.** Test an empty database, an earlier supported schema with real relationships, interrupted migration, duplicate delivery, concurrent writers and a failed commit. Inspect generated queries, constraints, null handling, sort order, isolation and transaction boundaries. Use a disposable instance of the actual provider for provider-specific guarantees. Verify rollback or a tested restore and replay path.

## Follow the stored fact

1. Trace the business key, external key and local reference separately. Check scope, uniqueness, relationship cardinality, optional values and delete behaviour against the generated schema. Test two distinct rows with the same label, a parent rename and a deleted parent with retained history.
2. Compare the write transaction with the next consequential query. Inspect joins that can multiply rows, filters that silently omit them, aggregates on empty sets and projections that drop required identity. Specify a stable tie-breaker for paging. Verify precision, rounding, date boundaries and comparison rules on the actual provider.
3. Interleave two writes to the same row. Verify conflict detection and the caller's response. Fail before commit and lose the acknowledgement after commit. Distinguish safe retry from reconciliation. Ensure external publication cannot outrun the committed state.
4. Rehearse upgrades on empty, representative and partially upgraded stores. Include ambiguous legacy matches, missing values and duplicate keys. Compare counts, relationships, invariants and historical reports before and after. Reopen using supported readers. Preserve unresolved rows for explicit reconciliation.
5. Check generated statements, parameter types, bounded result sizes, index use and round trips on representative data. Look for a query per row or per property. Record what the query plan and measurements actually demonstrate. Keep fixture data disposable and diagnostics private.

- Read [Queries and relationships](../data/queries.md) — mapping, reading, writing or changing data
- Read [Transactions and migrations](../data/transactions.md) — stored changes, concurrent use, queries or migration
- Read [Database verification](../data/verify.md) — database changes and reviews
