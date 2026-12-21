# Local candidate and compatibility

The [catalogue](payload/framework/catalog.json) owns the release number, PowerShell minimum, contract versions, module dependencies and skill membership. The builder emits one inventory, including builder, [installer interface](installer.json), migration notes and compatibility checks. A null destination denotes a kit file that must stay outside the application. Select only destinations in the resolved modules. A release must never infer ownership of neighbouring files.

## Supported inputs

Use PowerShell 7.4 or newer in the 7.x family. Paths are relative to the kit or project root as indicated. Managed text uses UTF-8 without a byte order mark and LF. The manifest ID is the SHA-256 of the precise manifest bytes including the last LF. Verify the expected ID from a trusted copy. A matching digest checks identity and consistency only. This candidate has no publisher signature.

The [project declaration](payload/framework/project.schema.json) is version 1. The following illustrates a local choice. The application supplies the adapter, command mapping, mandatory suites and evidence. The tools validate the declaration without executing the adapter.

```json
{
  "schemaVersion": 1,
  "modules": ["wpf", "sqlite"],
  "verificationAdapter": "tools/project/Verify.ps1",
  "interactiveTests": "explicit",
  "independentReview": "requiredForImplementation",
  "finalRequiresFull": false
}
```

Core is implicit. UI adds the eighth skill. The other modules supply technology references. `explicit` requires desktop permission, `disabled` excludes desktop interaction. Independent implementation review covers corrections and final acceptance too. `requiredForAll` also requires independence for diagnostics. A plan may strengthen the project requirement. Unsupported versions, unknown or duplicate fields, unknown modules and dependency cycles require reconciliation. Keep each project's supported runtime and provider versions there.

## Review evidence

The [version 2 exchange](payload/framework/review.schema.json) follows [policy 1](payload/framework/policy.md). Map a historical lower-case `scope` containing the exact parent-tree pair through `ConvertFrom-PraxisLegacyIdentity`. Its sole output is `proposalId`. Keep older decisions and pilot simulations as history. Never infer breadth, accept a previous receipt or import a conflicting field. Obtain a fresh assignment, test evidence and decision. Retain the original plan obligations during migration.

Use `Read-PraxisProject` and `Get-PraxisAssignment` with verified inputs. Supply the actual binding source for a stage or plan escalation and a specific impact reason for unbounded change. The project controls the current request, policy identity, verified suite inventory and full prior history. The reviewer supplies only the result. Parse incoming JSON with `Read-PraxisJson` before using dictionaries. Check each prior guarantee separately. Retention needs unchanged impact, matching policy and framework, a specific prior run and a justification. Recheck affected or uncertain guarantees and all prior areas for Full. Keep the previous coverage and limitations with the request.

Keep one stable ID per guarantee in current coverage. Each recheck must identify that guarantee in the new report. To prepare later history, preserve the original run, plan, proposal, framework, policy, evidence, both scopes, observed coverage and limitations. Assess the impact of the new delta separately. Supply coverage for every rejected proposal and keep all unresolved findings. A free-text summary alone cannot establish prior coverage.

`Test-PraxisExchange` validates this exchange. Its verdict describes the supplied result. It cannot establish that a reviewer ran independently, an adapter tested the active tree or the supplied history is exhaustive. It issues no acceptance receipt. Binding evidence to live Git state, checking freshness, enforcing permissions and calling reviewers remain integration responsibilities.

## Upgrade boundaries

The Windows project manager previews and applies the release bundle. Preview is read-only. Application requires an explicit request tied to a target, framework version, manifest and preview. The earlier PowerShell fixture installer accepts only its own pilot fixtures.

Before a future adoption, verify the existing skill locations, obligations, active plans, gate, suite selection and hooks. Review the diff and transfer ownership explicitly even for identical files. Preserve `AGENTS.md`, the project profile and declaration, project guidance, local standards, tests, commands, plans, hooks and extra skills. The installer will own only its lock. Keep existing enforcement until parity is demonstrated.

The project manager supports upgrading the pinned Praxis `0.1.0-alpha.1` bundle to `1.0.0-rc.1`. The releases share their contract versions. RC1 adds the [Praxis MIT License](../LICENSE) at `.agents/framework/LICENSE` for every module selection. Before applying the reviewed update, the manager verifies the old lock against the recorded alpha manifest and checks the installed files. Rollback restores the prior lock and bytes.

Compatible corrections use patch releases and compatible additions use minor releases. Breaking contracts need a major release, a reviewed migration and a tested recovery path. Record enforcement changes even if the schema stays stable. Preserve the prior bundle, lock and related project changes together for rollback. An unknown lock, changed managed file, unowned collision or unlisted retirement blocks an update.
