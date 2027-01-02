# SQLite

Use the [database checks](database.md). In a disposable file-backed database verify the actual connection settings, foreign-key enforcement, journal mode, transaction boundaries and behaviour when another connection holds a write lock. Bound retries and honour cancellation. Check date and precision round trips against the project's mappings. Verify a consistent backup with pending journal data, restore to a fresh location and reopen it. A single in-memory connection cannot establish multi-connection or restart behaviour.

### SQLite guidance

When using SQLite:

- Decide whether the database is user data, cache, test fixture, or internal durable state.
- Store the database under an appropriate application/user data location, not next to build output unless it is a test artifact.
- Be explicit about journal mode, busy timeout, connection pooling, and concurrency expectations when concurrent access is plausible.
- Treat file-level backup, copy, and deletion as database operations with durability implications.
- Do not edit production SQLite files manually as part of normal application behavior.
