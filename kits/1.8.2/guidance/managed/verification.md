# Managed verification

### Build and Verification

Use the narrowest useful build/test/verification command for a change.

Find the project’s build, test, format, analysis, migration and verification commands in its instructions or linked documentation.

Examples:

```text
dotnet build <solution-or-project>
dotnet test <solution-or-project>
dotnet format <solution-or-project> --verify-no-changes
```

- For focused work, prefer narrower commands when available, such as project-level builds or filtered tests.
- Documentation-only changes do not require a build unless source or project files changed.
- If source files or project files changed, run the relevant build/test command. If blocked, record the command and outstanding evidence.
- Do not claim build, test, analysis, migration, verification, or manual inspection passed unless that exact
  verification was actually performed.
- If verification cannot be run, report why and state what remains unverified.

### Additional Review Checklist

For safety-relevant changes, reviewers should ask:

- Can this change produce false success, hidden partial failure, misleading state, data loss, or security exposure?
- Are success, partial success, failure, cancellation, skipped work, validation failure, not-found, unauthorized,
  conflict, and retry-exhausted states represented truthfully where they matter?
- Are bounded states typed rather than represented as internal strings?
- Are external inputs parsed, validated, authorized, and converted at the boundary?
- Are resource operations streaming, fallible, bounded, path-safe, transaction-safe, or retry-safe as appropriate?
- Is verification performed at the point required by the workflow contract?
- Are retry, resume, cancellation, timeout, shutdown, and repeated execution semantics explicit?
- Is operation-specific state isolated between calls, jobs, requests, users, tenants, sessions, and tests?
- Are logs and artifacts detailed enough to diagnose failure without leaking secrets or unnecessary personal data?
- Were the narrowest useful build/test/verification commands run or clearly reported as not run?

### Build isolation and desktop verification

Run the required build and non-interactive suites after meaningful changes. Use the local suite map and any mandatory complete run. For .NET command-line builds and tests use `-nodeReuse:false -p:UseSharedCompilation=false` to avoid leaving build workers or compiler servers. If a running app locks output, direct an isolated project build to a fresh `-p:OutDir=<temporary-directory>` and identify the binaries actually tested. Do not close the user’s application. For prose-only work check paths and references. Apply review policy to instructions and generated deliverables.

Before any interactive or performance suite taking control of the desktop, including via an unfiltered command, warn the owner and wait for confirmation the computer is free. After full or UI runs inspect leftover application, .NET, MSBuild, compiler and console processes. Check parentage and command lines. Only clean up processes proven to belong to this run. Record any unverified cleanup. For WPF interaction changes also use the WPF manual checklist.

### Review Expectations

Before finishing, check:

- whether the change stayed within the requested scope
- whether existing behavior was preserved
- whether layer boundaries remain valid
- whether new abstractions are justified
- whether comments remain accurate
- whether verification was run or explicitly skipped with a reason
- whether documentation or `.agents/context/*` should be updated

If the change reveals broader architecture drift, recommend:

- `architecture-review` skill

If the change reveals structural friction that may justify refactoring, recommend:

- `refactor-planning` skill

### Recommended default posture

For .NET projects, unless a stricter project rule or existing toolchain applies, use the following defaults. Other stacks use their own tools for the equivalent checks.

- Use xUnit for unit and integration tests.
- Use FlaUI for WPF UI automation only where real UI behavior must be tested end-to-end.
- Use EditorConfig for formatting and basic style consistency.
- Keep nullable enabled. Follow the coding standard for explicit exceptions.
- Prefer compiler warnings, nullable analysis, targeted analyzers, and meaningful tests over broad style gates.
- Do not require StyleCop, SonarQube, or similar broad analyzer gates by default.
- Treat external analyzers as advisory unless the project’s instructions make them required.

This is intentionally high-signal. Tools should help maintain readability, maintainability, correctness, and performance. They should not turn harmless style preferences into blocking work.
