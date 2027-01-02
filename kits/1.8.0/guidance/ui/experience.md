# Help and responsiveness

### Onboarding, Help, and Learnability

Help should be available where confusion happens.

- Prefer clear labels and inline explanation over separate documentation for routine tasks.
- Use onboarding to teach workflow concepts, not to compensate for unclear screens.
- Make advanced features discoverable without overwhelming the primary path.
- Provide examples for unfamiliar formats, filters, queries, expressions, or configuration values.
- Link to logs, diagnostics, or documentation from error and detail surfaces when those resources help the
  user recover.

### Performance and Perceived Performance

UI performance is part of usability.

- Keep input responsive during background work.
- Avoid blocking the UI thread or main interaction loop during I/O, computation, rendering, or network work.
- Virtualize large lists and tables where appropriate.
- Load expensive details on demand, but show placeholders that preserve layout and context.
- Prefer progressive disclosure over freezing the UI until all detail is available.
- Avoid repeated re-rendering that causes flicker, lost focus, lost selection, or scroll jumps.

### Telemetry and product learning

Leave telemetry disabled by default. Only with explicit project authorisation and product permission, identify the question, minimum data and retention before instrumenting workflow outcomes, abandonment, errors or bottlenecks.

- Do not collect sensitive values, secrets, file contents, private messages, or unnecessary raw paths in telemetry.
- Keep event names and properties stable enough to compare over time.
- Treat telemetry as supporting evidence, not as a replacement for user research, accessibility review, or
  correctness testing.
