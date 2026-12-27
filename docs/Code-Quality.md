# Code quality

The [ordinary build](Verification.md) treats compiler and analyser warnings as errors except for cyclomatic complexity. The [threshold](../CodeMetricsConfig.txt) is 25. [Source quality tests](../tests/Praxis.Tests/Verification/SourceQualityTests.cs) reconcile the source tree with the actual compilation, including otherwise untracked C# and XAML. The checks cover effective analyser configuration, compiler reports, direct and resolved packages, project references, SDK assemblies and approved test infrastructure. Failed measurement leaves verification incomplete.

Review the SARIF and clone reports in `artifacts/quality/<configuration>/`. Rebuild after removing that directory. Reports describe the most recent build at that location. Retain the identity and outcome of each important verification in the plan or versioned review record.

## Responsibilities

- **Authored C# comments.** Review [the mandatory rules](../framework/guidance/standards.md#comments-and-xml-documentation). The Roslyn check in `WholeSolutionIsMeasured` requires a nonempty `//` header on each compiled authored class, interface, enum and record declaration, including partial declarations, nested types, migrations and test helpers. Place it before attributes and XML documentation. The test only checks presence in the active compilation. The reviewer must check purpose, public-method expectations, inline rationale, XML contracts, inactive variants and stale explanations independently.

- **Cyclomatic complexity.** CA1502 is advisory. The implementing and reviewing agents inspect paths that interact, even below 25. Compare an extraction with the original across callers, state, failures and recovery. Keep a cohesive operation when splitting it would make correctness harder to see. Record the reason and a regression check.
- **Dead code.** IDE0051 and the compiler flag apparently unused private members and unreachable code. Check WPF bindings, generated files, reflection, configuration, client discovery, native callbacks and serialization before removing a candidate. Exercise the first reader and the failure case.
- **Repeated implementation.** The Roslyn scan compares runs of at least 50 tokens after normalising local names. Inspect both sites before merging. Distinct test scenarios can legitimately share lengthy setup or expectations.
- **Repeated knowledge.** Trace a rule from catalogue to selection, preview, publication and later readers. Compare boundary inputs even where the code looks different. Keep one decision owner.
- **Intentional repetition.** Check what may change between observations. For example, the writer checks the preview again after acquiring the reservation. Removing that second check would permit a stale write.
- **Dependencies.** Reconcile each proposed package and its transitive closure. The test project resolves its C# compiler libraries from the .NET SDK selected by both Visual Studio and command-line builds. The quality check verifies those two references against the recorded SDK directory. The installed Manager requires the Windows Desktop Runtime. Project guidance introduces no dependency into the customer's application.

See the [review policy](../framework/guidance/policy.md) and [detailed Code Review checklist](../framework/skills/code-review/references/code-review-checks.md). A green automated report establishes only the checks actually run.
