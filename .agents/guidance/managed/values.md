# Strings, Culture, and Time

- Use explicit `StringComparison` or `StringComparer` values for non-trivial string matching, lookup, sorting, and
  prefix/suffix checks.
- Use ordinal comparisons for non-linguistic tokens such as IDs, JSON names, enum text, hashes, protocol values,
  internal keys, and most safety-sensitive boundary checks.
- Use current-culture behavior for user-visible linguistic sorting and display.
- Use invariant culture for durable machine-readable formatting/parsing where applicable.
- Use user culture for UI display.
- Prefer UTC or `DateTimeOffset` for durable timestamps. Do not use local time as durable workflow state unless the
  contract explicitly requires it.
- Use `TimeProvider` or an equivalent abstraction for time-dependent logic that must be tested deterministically.

### Nullability and Validation

- Use nullable annotations honestly.
- Do not silence nullable warnings without understanding the underlying contract.
- Validate external input at boundaries.
- Validate internal invariants where failure would otherwise create misleading state.
- Prefer guard clauses for invalid inputs when they clarify flow.
- Do not use `null`, empty strings, default enum values, or missing values as hidden control signals unless the
  contract explicitly defines them.
- Handle unknown or future enum values safely.
- Do not use strings for bounded internal state. Prefer enums or dedicated typed models.
- Treat raw string status/kind/mode values from JSON, HTTP, CLI, files, or external sources as untrusted until parsed.
