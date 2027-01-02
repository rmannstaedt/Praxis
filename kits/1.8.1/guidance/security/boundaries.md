# Trust boundaries

## Security and Boundary Standards

Use this guidance when changes involve authentication, authorization, secrets, credentials, tokens, keys, file paths, permissions, IPC, named pipes, network calls, uploads/downloads, external processes, installers/updaters, privacy, logging, encryption, trust boundaries, or dependency safety.

These standards apply proportionally to the project risk level. A local utility and a multi-user service have different threat models, but both need safe defaults and honest boundaries.

### Core principles

- Treat external input as untrusted until parsed, validated, and authorized when applicable.
- Keep trust boundaries visible in code, UI, logs, and documentation.
- Preserve required authorisation and describe uncertainty. Missing advisory evidence alone cannot prevent an otherwise valid operation.
- Use least privilege.
- Do not log or persist secrets accidentally.
- Do not rely on UI restrictions as authorization.
- Do not execute arbitrary remote or user-controlled commands.
- Do not report secure, verified, trusted, or authorized state unless the required proof actually exists.

### Threat model

For security-relevant changes, identify assets being protected, trusted and untrusted inputs, users/roles/processes involved, local machine boundaries, network or IPC boundaries, filesystem boundaries, database boundaries, external service boundaries, failure impact, and acceptable recovery behavior.

Document the threat model when the decision affects future maintenance.

### Secrets

Secrets include passwords, API keys, access tokens, refresh tokens, private keys, connection strings with credentials, recovery codes, signing keys, and sensitive certificates.

- Do not commit secrets.
- Do not put secrets in source code, sample config, logs, reports, telemetry, screenshots, or test output.
- Store secrets using the project-approved secret store.
- Mask secrets by default in UI and logs.
- Provide deliberate reveal/copy flows only when needed.
- Avoid passing secrets through broad configuration objects or generic dictionaries.
- Avoid storing secrets in durable artifacts unless the artifact is explicitly protected.
- Redact secrets in exception messages and diagnostics.

### Authentication and authorization

- Authenticate the caller/process/user before accepting sensitive commands across a trust boundary.
- Authorize the specific action, resource, and scope.
- Do not rely on UI hiding or disabled buttons as authorization.
- Distinguish unauthenticated, unauthorized, malformed, unsupported, and failed requests.
- Scope access by account, tenant, workspace, environment, machine, root path, or role where relevant.
- Use secure defaults when configuration is missing or ambiguous.

### Data privacy

- Collect and persist only what the project needs.
- Treat file paths, usernames, machine names, email addresses, document names, and free-text input as potentially sensitive.
- Redact or summarize sensitive values in shareable reports.
- Keep telemetry free of secrets, file contents, private messages, and unnecessary raw paths.
- Make exports, uploads, sharing, publishing, and external links explicit in UI.
- Honor retention and cleanup policies.

- Read [Process and network boundaries](processes.md) — IPC, remote contact, external processes or command execution
- Read [Dependencies and installation](delivery.md) — dependencies, distribution, updates, installation or supply chain
- Read [Security review](review.md) — reviewing a security boundary or changing inputs, logging, diagnostics, builds, dependencies, updates or installation
