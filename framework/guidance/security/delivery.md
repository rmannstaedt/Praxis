# Dependencies and installation

### Dependency and supply-chain safety

- Do not add production dependencies casually.
- Prefer established packages with clear maintenance, licensing, and security posture.
- Explain why a new dependency is needed and what alternatives were considered.
- Avoid packages for trivial functionality.
- Keep package versions consistent with project policy.
- Run vulnerability checks when the project’s instructions require them.
- Do not ignore package security warnings without documenting the reason and risk.

### Installers and updates

When the project has installers, updates, or deployment automation:

- Define install location, data location, log location, service account, privileges, and rollback behavior.
- Do not overwrite user data during update.
- Verify downloaded updates or packages when updates cross a trust boundary.
- Make elevation prompts and permission changes explicit.
- Preserve diagnostics for failed install/update/uninstall.
- Do not silently weaken file permissions to make installation easier.
