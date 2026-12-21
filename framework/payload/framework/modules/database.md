# Databases

**Hard requirement.** Preserve durable identity and historical values across writes and schema changes. Establish transaction ownership and the visibility of partial effects. Prove a safe recovery path before any irreversible conversion.

**Strong default.** Test an empty database, an earlier supported schema with real relationships, interrupted migration, duplicate delivery, concurrent writers and a failed commit. Inspect generated queries, constraints, null handling, sort order, isolation and transaction boundaries. Use a disposable instance of the actual provider for provider-specific guarantees. Verify rollback or a tested restore and replay path.
