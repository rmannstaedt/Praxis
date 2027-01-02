# Process and network boundaries

### IPC and local process boundaries

For named pipes, sockets, file drops, registry signals, service control, or other IPC:

- Define who is allowed to send commands.
- Authenticate/authorize when crossing user, process, service account, or machine boundaries.
- Keep command sets narrow and explicit.
- Do not expose arbitrary command execution.
- Validate all payloads.
- Include correlation ids for traceability.
- Treat file-drop protocols as untrusted input until validated and claimed safely.
- Avoid leaving malformed or unauthorized requests in active processing locations.

### Network boundaries

- Use TLS for sensitive network communication.
- Validate certificates according to platform defaults unless the project has a documented trust model.
- Do not disable certificate validation to make development easier.
- Use explicit timeouts, cancellation, and retry policy.
- Do not retry non-idempotent operations unless replay is safe.
- Validate response structure and status before using data.
- Treat remote data as untrusted.
- Avoid logging full URLs when query strings may contain secrets.

### External processes

- Prefer structured argument passing over shell invocation.
- Do not concatenate command strings with untrusted input.
- Capture exit code, stdout/stderr as appropriate, timeout, cancellation, and diagnostic context.
- Treat output as untrusted input.
- Use allowlisted executable paths or project-approved tools when possible.
- Do not run external processes elevated unless necessary and approved.
- Do not treat process exit code 0 as full workflow success unless the contract proves the required outcome.
