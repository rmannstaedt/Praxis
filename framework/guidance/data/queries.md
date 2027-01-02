# Queries and relationships

### General principles

- Treat the database as durable state with a compatibility contract.
- Keep business policy out of persistence plumbing.
- Make transaction boundaries explicit.
- Make migrations intentional, reviewable, and reversible or recoverable when practical.
- Prefer correctness and data integrity over clever query abstraction.
- Do not hide partial failure as success.
- Use stable identities and explicit relationships for durable business state; do not rely on mutable descriptive fields for financial, audit, or cross-record references.
- Do not let persistence models leak into UI or domain code unless the project’s instructions explicitly choose an active-record style.

### Ownership

Default Clean/Layered ownership:

- Domain/Core owns business concepts and invariants.
- Application owns use-case workflow and transaction policy at the level of business intent.
- Infrastructure owns concrete database access, EF Core DbContexts, SQL, migrations, connection creation, and low-level persistence details.
- Hosts compose database services and run migrations only according to project policy.

Do not put EF Core, SQL, connection strings, DbContexts, database attributes, or migration logic into Domain/Core unless the project architecture explicitly permits it.

### EF Core guidance

When using EF Core:

- Keep `DbContext` lifetime scoped to a unit of work, request, command, or operation as appropriate.
- Avoid long-lived DbContexts in desktop apps and background services.
- Do not share a DbContext across threads.
- Prefer explicit loading, projections, or includes over accidental lazy loading. Disable lazy loading by default unless the project’s instructions intentionally enable it.
- Do not return `IQueryable<T>` across application boundaries unless the project has an explicit query abstraction policy.
- Prefer projections for read models when only a subset of columns is needed.
- Avoid tracking for read-only queries when tracking is unnecessary.
- Keep migrations in the owning infrastructure project.
- Review generated migrations; do not blindly accept destructive operations.
- Configure required fields, max lengths, indexes, uniqueness, cascade behavior, precision, and conversions intentionally.
- Do not rely on database defaults for business meaning unless the domain/application contract says so.
- Convert EF entities to application/domain models before safety-sensitive behavior when entities are persistence-shaped.

### Identity, lineage, and durable references

Database schemas are part of the domain-data integrity contract. When rows represent durable business data, review whether the schema can prove which exact entity each row refers to.

Preserve stable references across local and external systems, imports, historical relationships and irreversible transitions whenever future operations need them.

Database-backed durable references should normally be represented by primary keys, foreign keys, unique alternate keys, or explicit immutable IDs. A descriptive compound match such as name plus date/time plus amount is not enough unless it is a documented, validated, constrained, immutable natural key.

Keep both of the following when historical accuracy and exact lineage are both required. Otherwise keep what the reader actually needs.

- the stable reference needed for ownership, joins, locking, corrections, and audit lineage;
- the snapshot fields needed to display what was issued or agreed to at the time.

Review database code for:

- status queries that join by exact source identity rather than date/name/text similarity;
- required reference columns that are nullable or default to `0` in finalized records;
- missing indexes for identity-based lookup paths;
- missing uniqueness constraints where the domain depends on uniqueness;
- migrations that add identity columns but leave existing durable rows ambiguous;
- cleanup/reset operations that remove parent records while leaving child rows with misleading stale references;
- EF projections or DTO mappings that drop IDs needed by downstream workflows.

Treat a demonstrated risk of attaching critical state to the wrong entity as a Critical review finding. Establish the affected consequences from actual use.

### SQL guidance

- Use parameterized queries. Do not concatenate untrusted input into SQL.
- Keep SQL readable and close to the repository/service that owns it.
- Treat SQL text as source code: review it, test it, and keep it versioned.
- Avoid hidden cross-cutting filters or triggers unless they are documented and tested.
- Make sorting deterministic when result order matters.
- Avoid `SELECT *` in production queries where schema evolution, performance, or compatibility matters.
- Use appropriate indexes for common filters, joins, uniqueness, and ordering.
- Be explicit about collation and case sensitivity where it affects behavior.
