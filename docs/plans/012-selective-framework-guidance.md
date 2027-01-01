# Plan 012 — Praxis Manager 1.10.0 and framework 1.8.0 selective guidance

**Active planning draft · Created and revised 1 January 2027 · Owner Franz Ruben Mannstaedt**

**Runner state.** Planning only. **Praxis Manager 1.10.0** will bundle **framework 1.8.0** and support its selective guidance layout. Start at S00 when execution is authorised. Implement Manager compatibility before changing the guidance layout. [Plan 011](011-praxis-1.9.10.md) owns Manager 1.9.10. Leave that candidate and [Plan 010](../../.agents/implementation-plans/active/010-praxis-v2.md) independent of this work.

[Design](#design-decision) · [Compatibility](#compatibility-and-ownership) · [Cases](#acceptance-cases) · [Stages](#execution) · [User test](#final-user-test-instructions) · [Record](#execution-record)

## Outcome

Plan Runner and the other eight skills should read only the rules needed for the current work, including prerequisites, local instructions and exceptions. A developer should be able to see why new guidance became relevant without having to select files. All shared rules stay available offline to Codex and Claude Code with Manager closed, even in a standards-only installation.

Acceptance requires **fewer characters retrieved on bounded work, complete coverage of applicable obligations and safe management of old and new projects**. Adding a subject or moving a topic within the supported format must be possible in a framework release without recompiling Manager.

## What 1.7.9 does today

The initial check on `dev` at `42b5de3` found that the 25 [authoring files](../../framework/) matched [kit 1.7.9](../../kits/1.7.9/manifest.json) after line-ending normalisation. At revision `e38cf18` the [bundle selection](../../Directory.Build.props) and installed receipt still identify 1.7.9. All 24 managed files matched. The [project profile](../../.agents/project-profile.md) still named 1.7.7. Authoring changes to shared startup and Plan Runner are in progress. Reconcile intervening changes at S00 and preserve the original comparison.

The archive is 507,310 bytes across 26 files. The nine skill entries account for 179,050 bytes. [Plan Runner](../../kits/1.7.9/skills/plan-runner/SKILL.md) directs the agent to shared guidance and matching modules. The [standards index](../../kits/1.7.9/guidance/standards.md#standards-index) already describes applicability. A client can still return a whole guide when following a link to one heading.

| Reading example from 1.7.9 | Characters if read in full |
| --- | ---: |
| Plan Runner entry | 26,662 |
| Entry plus start, standards and policy | 131,696 |
| Those four plus .NET, UI and WPF | 252,640 |

These are reproducible text sizes for UTF-8 decoded with LF line endings. Actual client reads, repeated excerpts, context occupancy and token savings have yet to be measured. A read-only trial isolated the WPF **Commands** section in 586 characters from a 31,440-character guide. That section alone cannot establish all the rules for a command change.

## Design decision

**Make the file the unit of reading.** Split shared guidance physically by engineering subject. Keep one authoritative statement of each obligation, including its conditions, exceptions and required evidence. Several skills can use the same file. Links to headings remain useful for navigation. The design must work when the only operation available is reading a whole file. No line ranges, extraction scripts, network service or editor extension are required.

**Separate installation from reading.** The framework defines topics, names, applicability and prerequisites. Manager understands the package format, inventories the declared files and installs them safely. It does not choose which rules apply to a task. The skills make that choice from the request, current stage, project instructions, affected files and downstream effects. A technology elsewhere in the solution alone does not trigger a read.

### How an agent reads a stage

1. Read the selected skill entry and a short `start.md`. Keep authority, local instructions and companions, essential safety rules, progress reporting, scratch cleanup, verification, missing guidance and completion duties visible before they can matter. Preserve the approved **My Thoughts** workflow. Apply stricter project requirements.
2. Follow a compact `index.md` and any relevant subject indexes. Each entry gives an observable trigger, a link to a complete file and its required prerequisites. Keep a single maintained source for these declarations. Distinguish prerequisites from optional further reading. An index must not instruct the agent to open every link.
3. Read the union of matching files and prerequisites in full, once while current and available. Follow WPF dependencies into UI and .NET, and provider-specific dependencies into database guidance. For ambiguous work, include all plausible affected topics. Retry a truncated read. For unavailable guidance follow the [missing-guide procedure](../../framework/guidance/start.md#supporting-modules), identify the gap and continue independent work.
4. Reassess before edits, review, verification and completion. When scope expands, read the added rules before acting. Reacquire applicable files after changes, restart, context loss or reviewer handoff whenever their text is uncertain. Use normal progress updates to explain significant selections and gaps. Keep measurement detail in verification reports.

For example, the new `guidance/technologies/wpf/` directory could contain `commands.md`, `bindings.md` and `accessibility.md`. Changing a checkbox caption calls for wording, layout, accessibility and verification. Changing its saved default also calls for binding, state ownership, persistence and recovery. The latter work should never depend on the agent having happened to read an unrelated section earlier.

## Compatibility and ownership

[KitInventory](../../src/Praxis.Engine/Frameworks/KitContract.cs) currently recognises fixed shared files and a guide per known module. Other Markdown must belong to a skill. Both the [builder](../../build/Praxis.Build/KitBuilder.cs) and the [engine used by Manager](../../src/Praxis.Engine/Frameworks/Bundle.cs) enforce this. A change to the Markdown alone cannot deliver the new layout.

| Producer or consumer | Required behaviour |
| --- | --- |
| Framework author and Manager draft editor | Use a versioned catalogue and manifest. Propose **schema 3** for 1.8.0. List each source, owner, derived destination and digest deterministically. Keep the topic index in the kit as ordinary reviewed content that survives catalogue regeneration. |
| Builder, Engine and Manager | Derive `.agents/framework/<relative-path>` only from valid shared `guidance/<relative-path>` Markdown. Retain the defined entry point, licence, schema files and separate skill paths. Validate unique canonical paths, exact inventory, ownership, contracts, links and digests. No arbitrary destinations, traversal, aliases, collisions, unlisted payloads or claims on project companions. |
| Project installation | Make new shared topics available as core guidance independently of skill and client choices. Keep module and skill selection semantics separate from topic prerequisites. Preserve legacy selections and project-owned files. Show additions, changed files and retirements in preview. Remove only files attributable to the previous installation under the existing change policy. |
| Manager 1.10.0 reading existing data | Dispatch explicitly for schemas 1, 2 and 3. Preserve historical catalogue, manifest, receipt and transaction representations, including omitted fields and original identities. Use the recorded inventory where present and stable historical ownership rules where absent. Keep unrelated contract and outer receipt versions unchanged unless a demonstrated need is documented and tested. |
| Manager 1.9.10 reading framework 1.8.0 | The older reader cannot interpret the new format. Document upgrading to Manager 1.10.0 before applying framework 1.8.0. Use Manager 1.10.0 for rollback or downgrade to an older framework before reverting Manager. Check the old reader's actual response in isolation. |

## Acceptance cases

Derive the expected obligations from 1.7.9 and local fixtures **before** editing the index. The test author records for each case what must be covered, which unrelated text should stay out of a bounded read, and which change would expand coverage. Use these records throughout S01–S05.

| Case | Expected observation and failure control |
| --- | --- |
| A · Plan Runner, instructions-only change in a Python or Java repository | Preserve project guidance, the progress log, applicable checks and scratch cleanup. An unrelated .NET project in the tree adds no C# work. Introducing a C# helper changes the selection. |
| B · Plan Runner, WPF checkbox caption | Follow the WPF, UI and .NET prerequisites. Read the applicable files on wording, keyboard access, layout and verification. The control case adds persistence of the default and requires the extra checks before editing. |
| C · Replace a file and recover after interruption | Follow file identity, paths, backup, publication order, recovery, error reporting and the next reader. A change to a journal format adds compatibility and restart checks. An unrelated database module stays out. |
| D · WPF command queues a SQLite write | Trace the UI, runtime, worker, database and SQLite rules together. Substitute SQL Server and verify the provider changes. Omit the applicable guide in a disposable legacy layout and verify explicit gap handling. |
| E · Minimal selection and local overrides | Test standards alone, Plan Runner alone and each skill directly. A stricter local verification guide and a project-owned companion are effective in both layouts. A missing optional module cannot erase mandatory core C# header and XML obligations. |
| F · Review, retry and resume | A bounded correction keeps its evidence and earlier blockers. An unqualified general review covers its whole discipline. Reopen after changing one relevant rule and check the new text is used. A truncated file must be retrieved completely or reported as a gap. |
| G · Manager extensibility | In a 1.8.0 draft add a nested Python topic, link it, register a fresh fixture version and install it using the same Manager binary. Rename and later remove it in successive fixtures. Check preview, ownership, unrelated files and rollback after each transition. |
| H · Compatibility across a bundle change | Open old module-only and skill-based installations with the new default bundle. Include an old receipt without inventory, modified included guidance and a pending legacy transaction. Check recovery, upgrade, repeat, downgrade and exact restoration with intact history. |
| I · Failure and isolation | Exercise a malformed destination, duplicate path, missing dependency, changed registration, interrupted write and incomplete history separately. Distinguish invalid kit data from recoverable missing history. Preserve the existing warnings, continuation choices and truthful limits on restoration. |

## Execution

All stages are pending. Once authorised, the implementing agent advances through the agreed stages as their checks pass. Record the current proposal, results, unresolved findings and next action here. Correct failures and repeat affected checks. Hold only the dependent outcome for a missing prerequisite or owner decision. Keep other authorised work moving.

### S00 — Baseline and rule mapping · Pending

From the checkout root, check branch, worktree, release identities and the [advisory receipt](../Verification.md#routine-receipt-integrity-check). Record the actual starting files, including uncommitted changes. Register this plan beside Plan 011 in [Praxis.slnx](../../Praxis.slnx) when integrating the work. Check the [kit index](../../kits/index.json) for framework 1.8.0 and the local release folders for Manager 1.10.0. If either identity is already assigned, preserve it and refer the version decision to Ruben. Work from a disposable export containing the agreed inputs.

Map the original 1.7.9 rules and any subsequently approved changes. Cover the nine skills, Code Review reference, three shared guides and eight module guides by source section, trigger, authority, required action, exceptions, evidence, prerequisites, new destination and applicable cases. Include rules in preambles and examples. Trace requirements against the [skill comparison](../Skill-Requirements.md#repeat-the-check), [standards reconciliation](../Standards-Reconciliation.md) and [nine-skill audit](../Skill-Audit-1.7.1.md). Resolve conflicting or historical guidance using the current approved sources. Preserve prior evidence.

Record A–I and a representative direct invocation of every skill. Establish A and B whole-file baselines and collect matched client observations when authorised. Capture historical kits, selections, receipt shapes, pending journals and expected bytes before changing the default bundle. Use disposable fixtures. Exit when a reviewer can reproduce the baseline without relying on candidate routing. Keep this snapshot as the first rollback point.

### S01 — Teach Manager and the builder the new format · Pending after S00

Use a minimal synthetic kit with nested guidance before moving production content. Keep the existing default bundle for this stage.

1. Define the format in the [installation contract](../contracts/Installation.md). Share the version-specific inventory rules between KitBuilder, KitInventory and Bundle. Audit checks against `KitInventory.Version` so schema 2 retains its current validation after the new writer is introduced. Test invalid and unknown formats, malformed paths and byte-for-byte reconstruction of old kits.
2. Decouple legacy interpretation from `Bundle.Baseline` and `Bundle.Owners`. Trace [receipts and selection](../../src/Praxis.Engine/Installation/Installation.cs), [planning](../../src/Praxis.Engine/Installation/Planning.cs), [legacy detection](../../src/Praxis.Engine/Installation/LegacySkills.cs) and [transactions](../../src/Praxis.Engine/Installation/Transactions.cs). Verify historical module defaults, retired files, package identities, preview, adoption evidence, replay and rollback with both old and synthetic defaults.
3. Update [FrameworkDraft](../../src/Praxis.Engine/Frameworks/FrameworkDraft.cs) and [Manager framework management](../../src/Praxis.Manager/Frameworks/). Cover included, locally edited and registered kits, old draft reopen, draft review, catalogue regeneration, registration, rescan, selection and draft deletion. Retain the origin format for old drafts where supported. Preserve unrelated files on cancellation, conflicts and deletion. Explain incompatible formats and the next action in Manager.
4. Exercise [client projection](../../src/Praxis.Engine/Integration/AdapterLayout.cs) and [link handling](../../src/Praxis.Engine/Frameworks/MarkdownAnchors.cs). Share identical guidance bytes between clients, project skill links correctly and preserve the project companion location. Verify nested files survive embedded resources, external folders, installer checks and removal.

Exit with G–I on synthetic kits and existing format tests passing. Demonstrate that adding a subject needs no new Manager table, module identifier or executable. If a reader misidentifies an old project, correct it against the S00 fixture before migrating content. Revert only the affected proposal changes in the export.

### S02 — Establish small files and pilot the routes · Pending after S01

Set [authoring metadata](../../framework/catalog.json) to framework 1.8.0 and the tested format in the export. Build the short [startup guide](../../framework/guidance/start.md), index and first complete topics for A–C. Examples include `policy/review-scope.md` and `security/filesystem.md` beneath `guidance/`. Keep compatibility links or short navigation pages for supported old entry points. Preserve mandatory rules without requiring optional skills.

Define and test a simple index convention with explicit prerequisite links. For example, each row can contain a plain-language trigger, the topic path and a list of prerequisite paths. Validate paths and relationships generically during build and draft review. Manager never interprets the trigger text or needs a list of subjects. Detect missing or unreachable topics, duplicate declarations, broken links and prerequisite cycles. Allow ordinary navigation links in both directions.

Use **4 KiB per startup or index file and 8 KiB per shared topic** as initial targets measured in UTF-8 with LF endings. Report oversize files and require a split or a documented justification in release review. Measure cumulative reading too. These are engineering targets, never restrictions on user actions.

Pilot [Plan Runner](../../framework/skills/plan-runner/SKILL.md) with a reader that returns whole files only. Count all entry, index and prerequisite text. Confirm A and B improve on S00 and A–C retain every expected obligation. Deliberately remove a required link while leaving its target reachable elsewhere. The S00 cases must detect this omission even though every remaining link resolves. Also test an oversized topic and an orphaned file. Rework the pilot before expanding it. Retain the S01 reader and fixtures as the fallback.

### S03 — Move all shared rules and reconcile their meaning · Pending after S02

Split the remaining [shared guidance](../../framework/guidance/) and [modules](../../framework/guidance/modules/) by subject. Carry over preambles, exceptions, examples that impose obligations, evidence requirements and the distinction between mandatory and conditional rules. Keep common policy, review scope, author preflight, independence, continuation, verification and final acceptance effective before the relevant action. Keep technology-specific topics discoverable without a Manager change.

Reconcile every S00 row to a destination and test case. Review each route in reverse for orphaned rules and accidental changes of meaning. A valid link cannot establish that the rule survived. Verify A–F through whole-file selection, including standards alone. Restore any affected rule from the baseline and repeat the comparison before signing off its migration.

### S04 — Adapt all nine skills and both clients · Pending after S03

Finish Plan Runner and revise the other [skills](../../framework/skills/) and [Code Review checks](../../framework/skills/code-review/references/code-review-checks.md). Preserve names, discovery descriptions, the required startup link, companions and each workflow's own decisions. Remove contradictory whole-guide instructions. Move lengthy skill-specific detail into its own references where useful. Keep prerequisites visible from direct invocation without relying on Plan Runner or a second installed skill.

Check domain analysis, implementation and refactor planning, all three review disciplines, documentation and handoff alongside Plan Runner. Test fresh, expanded, retried and resumed stages. Run the routes with no skills, each skill individually and all nine across Codex, Claude Code and combined layouts. Confirm mandatory rules, local overrides and direct links survive every applicable selection. Reopen S03 for missing obligations or S04 for missed routes.

### S05 — Verify the combined release and document adoption · Pending after S04

Use the [verification guide](../Verification.md), [quality rules](../Code-Quality.md) and [framework tests](../../tests/Praxis.Tests/Frameworks/). Exercise the actual candidate through `Bundle.Open` and `Manager.PlanSkills`. First test it as an external kit with the previous bundle selected. Then build Manager 1.10.0 with framework 1.8.0 embedded in the disposable export and repeat G–I. Assertions against `Bundle.BuiltIn` alone test whichever kit was bundled.

- Verify fresh installation, upgrade from 1.7.9 and earlier supported formats, repeat with no changes, skill and client changes, cancellation, interruption, recovery after restart, rollback, explicit downgrade and uninstall. Compare actual files, receipts, hashes, local edits, companions, project guidance and unrelated files. Test one client leaving a combined installation. Shared guidance must survive while still in use.
- Verify archived kits, candidate identity, package contents, installed nested paths and cleanup. Use the [packaging target](../../setup/Package.targets) and [setup](../../setup/Praxis.Manager.iss) to check a clean 1.10.0 install and an upgrade from 1.9.10 with isolated data. Confirm the Manager version, bundled framework identity, saved workspace settings and project status after restart. Record the separate results for client behaviour and Windows setup.
- Update [framework development](../Shared-Source.md), [skill requirements](../Skill-Requirements.md), installation contract, verification guide, [Manager guide](../Manager.md) and current user and administrator manuals. Explain selective reading, authoring a new topic, supported version pairs, update order and rollback. Preserve historical comparisons. Refresh the [handover](../../Praxis-Handover.md) at transition.
- Obtain independent read-only **Focused** architecture and code review of the exact proposal, including rule coverage, compatibility, ownership and recovery. Include UI review for changed interactions. Inventory C# declarations, comments, XML contracts and exceptions. Preserve finding IDs, correct failures and recheck affected evidence. Record the reason before any Full review under the [review policy](../../framework/guidance/policy.md#scope).

Exit with a reproducible candidate, cases A–I reconciled and the [user test](#final-user-test-instructions) recorded separately. Keep missing observations pending. Reopen the responsible stage for any regression. Return the isolated build to its verified previous bundle and use fixture history for rollback.

## Measurement and verification

Count LF-normalised characters for every complete skill entry, startup file, index, topic, prerequisite, reference and follow-on skill. Include repeat reads, searches and retries in the observed total. Report unique text separately. Keep project files, source and other tool output separate. Compare the same task, client version, stage and starting state, both fresh and resumed. Use token measurements only with a documented source and units.

Require a measurable reduction for both A and B against matched 1.7.9 readings on each client, with all obligations covered. Report absolute counts and percentage change. Explain increases for C–F. Broad work may need most of the guidance. Report whole-file simulations separately from observed client reads. If a client conceals reads, mark savings unverified. Small files bound the cost of each individual read. They cannot guarantee which files an agent opens. Never omit an applicable rule to meet a target.

Run from the root of a fresh isolated proposal. Use a unique scratch directory under the user's temporary or existing project artifacts area. Save only necessary reports under `artifacts/plan012/`, including the rule map, cases, measured reads, version identities, test results and review record. Clean owned scratch on success, failure and cancellation. Keep private project contents and credentials out of evidence.

```powershell
dotnet restore Praxis.slnx
dotnet build Praxis.slnx -c Release --no-restore
dotnet run --project build/Praxis.Build -c Release --no-build -- verify-indexed 1.7.9
dotnet run --project build/Praxis.Build -c Release --no-build -- kit artifacts/plan012/candidate
```

Use a fresh candidate destination on each changed attempt. At S05 rehearse `freeze` **only in the disposable export**. Compare the candidate and indexed bytes. Run discovery and the complete applicable non-interactive suite with each bundled default. Changing the shared contract affects all nine workflows and the installation lifecycle. Retain exact identity assertions for each scenario, including the separately selected development receipt.

```powershell
dotnet run --project build/Praxis.Build -c Release --no-build -- freeze
dotnet run --project build/Praxis.Build -c Release --no-build -- verify 1.8.0
dotnet test Praxis.slnx -c Release --no-build --list-tests
dotnet test Praxis.slnx -c Release --no-build
```

Repeat in a fresh copy of the rehearsed export with `Version` set to `1.10.0` and `FrameworkVersion` set to `1.8.0` in that copy's `Directory.Build.props`. Restore and rebuild before rediscovery and testing. Verify the isolated package there. Expect `artifacts/trials/1.10.0/Trial-PraxisManager-1.10.0-x64.exe` and check its matching framework payload.

```powershell
dotnet msbuild src/Praxis.Manager/Praxis.Manager.csproj -t:PackageManager -p:Configuration=Release -p:IsolatedTrial=true
```

Account for discovery, execution, skips and failures. Reuse matching prior evidence for unaffected external checks. Passive layouts and prompt-free client discovery are separate from observing an assistant read during a task. Keep response-quality evaluations deferred under Plan 010.

## Decision points

- **Settled by Ruben.** Manager 1.10.0 bundles framework 1.8.0, which uses standalone shared topics. The release includes the Manager support needed for the new layout.
- **Implementation proposals.** Verify schema 3 and the initial file-size targets at S01–S02. Document any necessary changes against the same compatibility and coverage criteria. Routine design choices belong to the implementer.
- **Release decisions for Ruben.** When authorised for distribution, package the reviewed pair as `releases/1.10.0/PraxisManager-1.10.0-x64.exe`. Execution, live prompts and desktop checks, freezing the actual kit, creating the release installer, changing the development pin, adopting in real projects, publication and Git operations retain separate authority.
- **Release recovery.** On approval follow [the archive procedure](../Shared-Source.md#from-markdown-to-a-project). Reconcile the current worktree with the reviewed bytes. After an interruption inspect staging and resume only an identical candidate. Preserve indexed releases and give corrections a fresh version.

## Final user test instructions

**Post-completion user test: mandatory.** Pending. Ruben or his designated tester uses a disposable Windows profile with the Manager 1.10.0 candidate and bundled framework 1.8.0. The implementer prepares matching 1.7.9 and 1.8.0 fixtures, an approved sample plan, an expected-topic sheet for A, B and F, and separate projects with intact and incomplete history. Include a WPF checkbox, a harmless saved preference, a stricter local companion and an unrelated file.

1. In Manager use **Add project** for the intact 1.7.9 fixture. Select 1.8.0 under **Manage frameworks** and choose **Use as current**. Preview **Apply framework**. Inspect the new and retired paths, cancel once and check that nothing changed. Repeat and accept. Reopen Manager and verify 1.8.0, unchanged skill and client selections, the companion and unrelated file. Use **Roll back** and verify the original 1.7.9 files and receipt. In the incomplete-history copy verify the warning and availability of the applicable continuation choice without a promise of exact restoration.
2. Close Manager. Use fresh Codex sessions at each matched fixture root with identical settings. Invoke Plan Runner for only A's instructions edit, then in separate fixtures for only B's caption change. Repeat with Claude Code. Compare visible reads and progress updates with the sheet. Check the requested result, verification and absence of unrelated technology guides.
3. Authorise the fixture stage that persists the default. Check that the added rules are consulted before writing, the setting survives restart and unrelated settings survive. Resume with one changed fixture rule and verify the new text is used. Repeat with a deliberately missing guide. Expect a reported gap and continued unaffected work.
4. Save client and Manager versions, observed paths, counts, deviations, restoration results and acceptance decision with the S05 reports. Mark unavailable observations explicitly. The implementer cleans up the disposable profiles and fixtures. No assistant-response grading is required.

## Execution record

**1 January 2027 · Initial planning.** Rechecked 1.7.9 sizes, the development receipt, existing standards, release inventory, client projection and verification contracts. The fixed shared inventory led to the initial section-based proposal.

**1 January 2027 · Revised scope.** Ruben selected framework 1.8.0 with Manager support. This supersedes the earlier provisional version and reliance on section reads. A heading link can return a whole guide. The revised plan makes each topic a separate file and tests the new reader against historical installations. No implementation stage, matched client measurement or acceptance has run. Resume at S00 when authorised.

**1 January 2027 · Manager version selected.** Ruben selected Manager 1.10.0 to ship with framework 1.8.0. The planned upgrade baseline is Manager 1.9.10. Execution remains pending at S00.
