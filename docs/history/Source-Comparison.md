# Sources for the first Praxis pilot

**20 December 2026 · Starting comparison for P1**

Each column below links to one of the source revisions used for the assessment. The link text identifies the Git blob. The 27 files were read at these revisions and their blob IDs matched the supplied fixture. These are comparison inputs. The proposed decisions below still need to be tested in the pilot.

| Source | Branch at assessment | Pinned commit |
| --- | --- | --- |
| rmannstaedt/AegisSync | `dev` | [15c813a6463b](https://github.com/rmannstaedt/AegisSync/tree/15c813a6463b5fc0da6a38980951db05da7e012a) |
| rmannstaedt/elenas-business-ledger | `master` | [e49c5f486cd8](https://github.com/rmannstaedt/elenas-business-ledger/tree/e49c5f486cd8a3a6b089f06a9405bbc097c16be4) |
| rmannstaedt/Cadenza-Music-Library | `main` | [891b47605e1e](https://github.com/rmannstaedt/Cadenza-Music-Library/tree/891b47605e1efce44c359031b964330d92e47984) |
| rmannstaedt/chatgpt-project-archiver | `main` | [e1a4bc10d486](https://github.com/rmannstaedt/chatgpt-project-archiver/tree/e1a4bc10d486b730d726c9f033a0c284761233c4) |

## Compare the nine paths

| Workflow input | AegisSync | Ledger | Cadenza | Cadenza `.ai/` mentions |
| --- | --- | --- | --- | ---: |
| Architecture review | [7c74ced6](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/architecture-review/SKILL.md) | [b230d79f](https://github.com/rmannstaedt/elenas-business-ledger/blob/e49c5f486cd8a3a6b089f06a9405bbc097c16be4/.agents/skills/architecture-review/SKILL.md) | [81b4df9e](https://github.com/rmannstaedt/Cadenza-Music-Library/blob/891b47605e1efce44c359031b964330d92e47984/.agents/skills/architecture-review/SKILL.md) | 13 |
| Code review | [6ca75826](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/code-review/SKILL.md) | [ecef0741](https://github.com/rmannstaedt/elenas-business-ledger/blob/e49c5f486cd8a3a6b089f06a9405bbc097c16be4/.agents/skills/code-review/SKILL.md) | [dcfe8a1e](https://github.com/rmannstaedt/Cadenza-Music-Library/blob/891b47605e1efce44c359031b964330d92e47984/.agents/skills/code-review/SKILL.md) | 10 |
| Code review checklist | [099e9d28](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/code-review/references/code-review-checks.md) | [88ae6809](https://github.com/rmannstaedt/elenas-business-ledger/blob/e49c5f486cd8a3a6b089f06a9405bbc097c16be4/.agents/skills/code-review/references/code-review-checks.md) | [54992f62](https://github.com/rmannstaedt/Cadenza-Music-Library/blob/891b47605e1efce44c359031b964330d92e47984/.agents/skills/code-review/references/code-review-checks.md) | 0 |
| Documentation refresh | [27576f5c](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/documentation-refresh/SKILL.md) | [f593f368](https://github.com/rmannstaedt/elenas-business-ledger/blob/e49c5f486cd8a3a6b089f06a9405bbc097c16be4/.agents/skills/documentation-refresh/SKILL.md) | [a05abcc0](https://github.com/rmannstaedt/Cadenza-Music-Library/blob/891b47605e1efce44c359031b964330d92e47984/.agents/skills/documentation-refresh/SKILL.md) | 19 |
| Handoff generation | [23068a53](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/handoff-generation/SKILL.md) | [9dc0bc72](https://github.com/rmannstaedt/elenas-business-ledger/blob/e49c5f486cd8a3a6b089f06a9405bbc097c16be4/.agents/skills/handoff-generation/SKILL.md) | [7eb444dc](https://github.com/rmannstaedt/Cadenza-Music-Library/blob/891b47605e1efce44c359031b964330d92e47984/.agents/skills/handoff-generation/SKILL.md) | 8 |
| Implementation planning | [e9e9cff5](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/implementation-plan/SKILL.md) | [64c1d221](https://github.com/rmannstaedt/elenas-business-ledger/blob/e49c5f486cd8a3a6b089f06a9405bbc097c16be4/.agents/skills/implementation-plan/SKILL.md) | [327f8314](https://github.com/rmannstaedt/Cadenza-Music-Library/blob/891b47605e1efce44c359031b964330d92e47984/.agents/skills/implementation-plan/SKILL.md) | 7 |
| Plan runner | [5c253c0d](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/plan-runner/SKILL.md) | [451e0020](https://github.com/rmannstaedt/elenas-business-ledger/blob/e49c5f486cd8a3a6b089f06a9405bbc097c16be4/.agents/skills/plan-runner/SKILL.md) | [4d73badd](https://github.com/rmannstaedt/Cadenza-Music-Library/blob/891b47605e1efce44c359031b964330d92e47984/.agents/skills/plan-runner/SKILL.md) | 22 |
| Refactor planning | [83dd01b3](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/refactor-planning/SKILL.md) | [6fee953c](https://github.com/rmannstaedt/elenas-business-ledger/blob/e49c5f486cd8a3a6b089f06a9405bbc097c16be4/.agents/skills/refactor-planning/SKILL.md) | [edf414df](https://github.com/rmannstaedt/Cadenza-Music-Library/blob/891b47605e1efce44c359031b964330d92e47984/.agents/skills/refactor-planning/SKILL.md) | 23 |
| UI review | [6468a1ac](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/ui-review/SKILL.md) | [ff9fc697](https://github.com/rmannstaedt/elenas-business-ledger/blob/e49c5f486cd8a3a6b089f06a9405bbc097c16be4/.agents/skills/ui-review/SKILL.md) | [4e4523d3](https://github.com/rmannstaedt/Cadenza-Music-Library/blob/891b47605e1efce44c359031b964330d92e47984/.agents/skills/ui-review/SKILL.md) | 7 |

The checklist is a bundled reference. The other eight rows are the skill entry points. All nine paths differ across the three repositories. The 109 Cadenza mentions are literal occurrences and can include several on one line.

## Proposed allocation

| Workflow input | First decision to check against the source |
| --- | --- |
| Architecture review | Share dependency direction, authority over state and end-to-end coverage. Use the common scope decision. Keep assembly names, topology and boundaries in each project. |
| Code review | Share the write-to-reader check, failure paths and change impact. Move binding, storage and language rules into applicable modules. Preserve local regression examples. |
| Code review checklist | Retain the ledger’s identity and snapshot checks and AegisSync’s dependency and timing checks. Load C# and XML documentation checks for .NET only. |
| Documentation refresh | Share comparison of claims with implementation, stable rule identifiers and link checks. Leave document locations, names and status conventions local. |
| Handoff generation | Keep reviewed revision, decisions, evidence, missing checks and next action. Use the project’s existing handoff location or a clear fallback. |
| Implementation planning | Share stage outcomes, ownership, failure cases, regression proof and explicit closure requirements. Keep template paths and Visual Studio solution entries local. |
| Plan runner | Use the staged correction loop and early decision handling. Select review and test breadth independently. Remove automatic whole-solution closure from the generic procedure. |
| Refactor planning | Require a reason and a behaviour-preserving boundary. Distinguish planning from implementation. Use the project’s plan location and tests. |
| UI review | Share state-transition checks and truthful progress. Load WPF binding, focus, dispatcher and accessibility details when applicable. Retain the A-to-B regression in Cadenza. |

When refining these decisions, record the source, the observed difference, the owner (shared, module, project or retired), the rationale and a test. Preserve stricter local requirements. Put the resulting workflow in one place. A project can add a companion without forking that workflow.

## High-priority conflicts

- **Review triggers.** Compare the [plan runner](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/skills/plan-runner/SKILL.md#L77-L87), [acceptance rules](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/.agents/standards/automated-review.md#L54-L72) and [dated plan trigger](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/tools/architecture/Invoke-Gate.ps1#L65-L109). A normal correction must stay Focused unless a binding rule or a recorded impact decision applies. The final-revision obligation belongs to final acceptance.
- **Evidence identity.** The [review prompt and validator](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/tools/architecture/Review.ps1#L81-L132) and [JSON schema](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/tools/architecture/review.schema.json) already use `scope` for the proposal identity. Keep it distinct from breadth, purpose and test selection. Review the [suite selection](https://github.com/rmannstaedt/AegisSync/blob/15c813a6463b5fc0da6a38980951db05da7e012a/tools/architecture/Verification.ps1#L226-L254) separately.
- **Data ownership.** Preserve the ledger’s [four levels of guidance](https://github.com/rmannstaedt/elenas-business-ledger/blob/e49c5f486cd8a3a6b089f06a9405bbc097c16be4/AGENTS.md#L53-L62), [identity and historical snapshots](https://github.com/rmannstaedt/elenas-business-ledger/blob/e49c5f486cd8a3a6b089f06a9405bbc097c16be4/.agents/standards/domain-data-integrity.md#L33-L104) and [provider-specific testing](https://github.com/rmannstaedt/elenas-business-ledger/blob/e49c5f486cd8a3a6b089f06a9405bbc097c16be4/.agents/standards/database-standards.md#L143-L150). Keep [invoice and calendar guarantees](https://github.com/rmannstaedt/elenas-business-ledger/blob/e49c5f486cd8a3a6b089f06a9405bbc097c16be4/.agents/project-profile.md#L112-L139) local.
- **Desktop use.** Preserve Cadenza’s [interactive test restrictions](https://github.com/rmannstaedt/Cadenza-Music-Library/blob/891b47605e1efce44c359031b964330d92e47984/AGENTS.md#L84-L87), [editor lifecycle test](https://github.com/rmannstaedt/Cadenza-Music-Library/blob/891b47605e1efce44c359031b964330d92e47984/.agents/standards/ui-mechanics.md#L34-L47) and [architecture checks](https://github.com/rmannstaedt/Cadenza-Music-Library/blob/891b47605e1efce44c359031b964330d92e47984/tests/Cadenza.Tests/ArchitectureBoundaryTests.cs). An instruction to run all unattended checks cannot grant control of an occupied desktop.

## Using the inventory

Read [Engineering-Framework-Pilot.json](Engineering-Framework-Pilot.json). The arrays `projects`, `proposedSharedWorkflowPaths`, `fileCases` and `scopeCases` serve different purposes. Use the first two for comparison and the latter two as test vectors. The `modelCheck` section describes a prior simulation. Never treat it as the result of a new run.

For a local checkout, read a pinned blob using Git without switching branches. The following PowerShell example assumes the current directory is the Praxis root. Adjust the checkout location if needed.

```powershell
$fixture = Get-Content -LiteralPath '.\docs\Engineering-Framework-Pilot.json' -Raw | ConvertFrom-Json
$project = $fixture.projects | Where-Object { $_.repo -eq 'rmannstaedt/AegisSync' }
$path = '.agents/skills/plan-runner/SKILL.md'
$expected = ($project.files | Where-Object { $_.path -eq $path }).gitBlob
$checkout = 'D:\Visual Studio\AegisSync'
$object = "$($project.revision):$path"
$actual = git -C $checkout rev-parse --verify $object
if ($LASTEXITCODE -ne 0 -or $actual -cne $expected) { throw 'Pinned source unavailable or mismatched.' }
git -C $checkout cat-file blob $actual
```

If the local object is unavailable, use the pinned links above. Where source access remains unavailable, record the missing comparison and proceed with the independent fixture tests. No checkout, reset or source modification is needed.
