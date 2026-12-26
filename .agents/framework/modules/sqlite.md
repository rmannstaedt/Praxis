# SQLite

Use the [database checks](database.md). In a disposable file-backed database verify the actual connection settings, foreign-key enforcement, journal mode, transaction boundaries and behaviour when another connection holds a write lock. Bound retries and honour cancellation. Check date and precision round trips against the project's mappings. Verify a consistent backup with pending journal data, restore to a fresh location and reopen it. A single in-memory connection cannot establish multi-connection or restart behaviour.
