# Praxis 1.6.1 compatibility

This kit adds [Domain Analysis](payload/skills/domain-analysis/SKILL.md) to core, reconciles the eight original skills and the Code Review checklist, and makes supporting module selection explicit. Import the verified folder using **Praxis Manager 1.6.1**. Manager 1.5.0 does not recognise the new skill destination. Keep the folder available for later use and start a fresh client session. The project declaration, lock and review formats stay the same.

Before substantial design or refactoring, check the project’s existing rules. A single agent can run Domain Analysis without Agent Teams. To require strategic Domain-Driven Design, include wording such as “This project is domain-aware. Use the domain record at `docs/domain/Domain.md` relative to the project root” in `.agents/project-profile.md`. Use an existing equivalent record where available. Tactical patterns remain optional. No extra JSON field or domain file is required for installation.

The project owns its profile, domain knowledge and optional `references/project-guidance.md` companions. Manager leaves them in place on upgrades, moves, rollback and removal. Reconcile a local skill that competes with `domain-analysis` before installation. It has no predecessor in the legacy adoption inventory. A deliberate downgrade to a pre-1.6.1 kit removes the unmodified managed entry while retaining project decisions.

The project owns its analyzers, thresholds and verification commands. Reviewers report missing measurements and inspect the affected decisions directly. Adoption never installs or executes a project analyser. No project must copy the Praxis development configuration. The project can use its existing rollback history or explicitly preview a downgrade to the included release.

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

Core is implicit and provides eight skills. UI adds the ninth skill. The other modules supply technology references. `explicit` requires desktop permission, `disabled` excludes desktop interaction. Independent implementation review covers corrections and final acceptance too. `requiredForAll` also requires independence for diagnostics. A plan may strengthen the project requirement. Unsupported versions, unknown or duplicate fields, unknown modules and dependency cycles require reconciliation. Keep each project's supported runtime and provider versions there.

## Review evidence

The [version 2 exchange](payload/framework/review.schema.json) follows [policy 1](payload/framework/policy.md). Map a historical lower-case `scope` containing the exact parent-tree pair through `ConvertFrom-PraxisLegacyIdentity`. Its sole output is `proposalId`. Keep older decisions and pilot simulations as history. Never infer breadth, accept a previous receipt or import a conflicting field. Obtain a fresh assignment, test evidence and decision. Retain the original plan obligations during migration.

Use `Read-PraxisProject` and `Get-PraxisAssignment` with verified inputs. Supply the actual binding source for a stage or plan escalation and a specific impact reason for unbounded change. The project controls the current request, policy identity, verified suite inventory and full prior history. The reviewer supplies only the result. Parse incoming JSON with `Read-PraxisJson` before using dictionaries. Check each prior guarantee separately. Retention needs unchanged impact, matching policy and framework, a specific prior run and a justification. Recheck affected or uncertain guarantees and all prior areas for Full. Keep the previous coverage and limitations with the request.

Keep one stable ID per guarantee in current coverage. Each recheck must identify that guarantee in the new report. To prepare later history, preserve the original run, plan, proposal, framework, policy, evidence, both scopes, observed coverage and limitations. Assess the impact of the new delta separately. Supply coverage for every rejected proposal and keep all unresolved findings. A free-text summary alone cannot establish prior coverage.

`Test-PraxisExchange` validates this exchange. Its verdict describes the supplied result. It cannot establish that a reviewer ran independently, an adapter tested the active tree or the supplied history is exhaustive. It issues no acceptance receipt. Binding evidence to live Git state, checking freshness, enforcing permissions and calling reviewers remain integration responsibilities.

## Upgrade boundaries

The Windows project manager previews and applies the release bundle. Preview is read-only. Application requires an explicit request tied to a target, framework version, manifest and preview. The earlier PowerShell fixture installer accepts only its own pilot fixtures.

Before adoption, verify the existing skill locations, obligations, active plans, gate, suite selection and hooks. Review the diff and transfer ownership explicitly even for identical files. Manager records the installed package in project lock format 2 and keeps private history in format 2. It manages the selected files and its own guidance section. Preserve the rest of `AGENTS.md`, the project profile and declaration, project guidance, local standards, tests, commands, plans, hooks and extra skills.

Praxis Manager 1.6.1 starts with the bundled `1.5.0` framework and accepts compatible later 1.x kits. The [Praxis MIT License](../LICENSE) is installed at `.agents/framework/LICENSE` for every module selection. A move between Codex and Claude Code preserves the installed framework version. Keep the matching kit and the private history with the checkout for rollback.

The earlier alpha and RC1 packages, project locks and trial histories are outside this baseline. Keep those trials separate. Use the original application and history to undo a trial before a fresh adoption. Do not delete the lock to force installation.

Compatible corrections use patch releases and compatible additions use minor releases. Breaking contracts need a major release, a reviewed migration and a tested recovery path. Record enforcement changes even if the schema stays stable. Preserve the prior bundle, lock and related project changes together for rollback. An unknown lock, changed managed file, unowned collision or unlisted retirement blocks an update.
