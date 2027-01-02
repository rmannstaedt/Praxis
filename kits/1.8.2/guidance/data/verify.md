# Database verification

### Test guidance

- Prefer repository/service tests for data access behavior that cannot be verified with pure unit tests.
- Use realistic database engines for behavior that differs by provider.
- SQLite in-memory tests are not a substitute for SQL Server behavior when provider differences matter.
- Use isolated test databases or unique database names/paths per test run.
- Clean test data safely; never point tests at production or developer user data.
- Test migrations, constraints, transaction rollback, concurrency conflicts, and malformed persisted values where relevant.

### Review checklist

Before accepting a database change, ask:

- Do the project’s instructions or actual dependencies make the database concern relevant?
- Is persistence logic in the owning layer?
- Are durable business relationships represented by stable identities or enforced natural keys?
- Are references and snapshots both stored where history and exact lineage both matter?
- Does the migration preserve real data or explicitly document a breaking/destructive change?
- Are transaction boundaries explicit and appropriate?
- Are queries parameterized and scoped?
- Are large result sets bounded or streamed?
- Are concurrency conflicts handled truthfully?
- Can consequential state attach to the wrong row through descriptive matching?
- Are database errors reported without exposing secrets?
- Were relevant migration/data-access tests run or clearly reported as not run?

### Database

- Is the project actually database-bound?
- Is data access in the owning layer?
- Are durable business relationships represented by stable IDs, foreign keys, unique constraints, or documented/enforced natural keys?
- Can two plausible rows with the same descriptive values remain distinct through queries, migrations, and read models?
- Are migrations reviewed and non-destructive unless approved?
- Are transaction boundaries explicit?
- Are queries parameterized?
- Are result sets bounded or streamed where needed?
- Are concurrency conflicts first-class outcomes?
- Are credentials protected?
- Were migration/data-access tests run or skipped with explanation?
