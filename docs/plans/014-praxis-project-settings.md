# Plan 014 — Project settings and ownership of AGENTS.md

**Active planning draft · Created and updated 1 January 2027 · Owner Franz Ruben Mannstaedt**

**Runner state.** Planning complete. Ruben requested this as a separate follow-on to [Plan 012](012-selective-framework-guidance.md), which is already in progress. Start S00 once Plan 012 has established its baseline and Ruben authorises this work. Resolve the Manager and framework release numbers at that point. Preserve the accepted behaviour in [Plan 013](013-praxis-1.9.11.md) and its verification evidence.

## Outcome

Use `.agents/framework.json` for project-owned Praxis settings. Retire the separate Markdown profile as a source of current settings and instructions. Keep `AGENTS.md` under the project owner's control. Manager preserves the exact file, or its absence, unless the user expressly approves replacing that specific file. Praxis skills continue to read applicable project instructions. They find their Praxis settings and project guidance through their own startup paths.

## Ownership and migration

| Source | Responsibility |
| --- | --- |
| [Project settings](../../.agents/framework.json) | Project-owned Praxis configuration, including review and verification choices. The existing `verificationGuide` field points to the repository's verification instructions. Manager and shared startup read this file. |
| [Installation receipt](../../.agents/framework.lock.json) | Authoritative installed framework version, selections and managed file hashes. Manager maintains it when the installation changes. |
| Project documentation and skill companions | Durable repository decisions live in their existing authoritative documents. Put guidance specific to a skill in its optional `references/project-guidance.md` companion. Shared startup and the skill entry make these sources reachable for both coding clients. |
| Legacy project profiles | The Praxis checkout now carries its project instructions in [AGENTS.md](../../AGENTS.md). Other repositories may have substantive legacy profiles. Recognise them as migration sources, preserve their instructions and let their owners decide when to retire them. |
| `AGENTS.md` | User-owned repository instructions. Read applicable instructions during a task and inspect routes where needed for preview. Keep Praxis configuration, release information and generated routing in the existing settings, receipt and client-specific guidance files. |

Prefer the current settings schema and existing document links. Move obsolete version text and receipt preflight directions out of the legacy profile. Point to the receipt and [advisory integrity check](../Verification.md#routine-receipt-integrity-check). Keep the pin update and rollback procedure in project verification documentation and the active starting point in the [handover](../../Praxis-Handover.md). Use the existing `verificationGuide` link and skill companions where they cover the task. If S00 identifies genuinely shared project guidance that those paths cannot reach, consider an optional Markdown link in the settings through a compatible schema change. Check older readers before writing a declaration they would reject.

## Current behaviour to change

Planning checkout `dev` at `1215d2b` has Plan 012 and Plan 013 work in progress. The development receipt identifies framework 1.7.9 and all 24 managed files matched. The profile still names 1.7.7 and describes a test preflight that the current repository guidance supersedes. Refresh the actual baseline at S00.

The first-install review currently preselects **Replace AGENTS.md and back up the original as AGENTS.bak**. The engine can also add or rewrite Praxis routing in the file on adoption, tool switches and some updates without that replacement choice. Some rollback, uninstall and recovery paths manage prior routing or backups. Therefore, changing the checkbox default alone would leave other write paths active. [Manager guide](../Manager.md) · [Installation contract](../contracts/Installation.md) · [Planning.cs](../../src/Praxis.Engine/Installation/Planning.cs)

### Intended behaviour

- Ordinary installation, update, reapply, tool or skill changes, downgrade, rollback and uninstall preserve `AGENTS.md` byte for byte. Preserve absence too. Legacy generated sections, edited sections and missing history do not themselves require rewriting or reconciling the file before those operations. If an old route points to a retired entry, explain what was observed and where the installed skill now lives. Keep that information in the preview or result.
- Keep the existing first-install replacement option for a project that has `AGENTS.md`, **unchecked by default**. An affirmative choice applies to the specific project and reviewed file. Show the proposed text and actual available backup path in preview. Revalidate the source and backup destination when applying. If the file changed or Windows refuses the backup, preserve the current file, explain the issue and offer a fresh preview or continued installation with the file kept. For a batch, apply the choice only to the project where the user selected it.
- Treat restoring prior `AGENTS.md` content as a replacement too. When rollback or uninstall can restore an exact saved original, show it as a separate, unchecked choice in the same preview. Preserve the current file and numbered backups when the user keeps them. Explain unavailable restoration without blocking changes to the framework itself. A completed past replacement supplies evidence for the restore choice and the current choice supplies authority.
- Preserve old journals and their readers. A pending transaction that records the user's explicit replacement choice can finish or recover the file changes it already authorised, subject to normal checks of before and after images. If an older record establishes only batch approval, a preselected option or a generated routing change, show any proposed write to `AGENTS.md` and obtain an explicit choice before applying that write. Verify that keeping the file lets the affected transaction settle consistently and independently authorised work continue. Retain the evidence of any action that cannot be safely completed.
- Detect actual conflicts between project instructions and a requested workflow separately from file ownership. Report conflicting instructions where applicable. Keep user-owned guides, settings, skill companions and unrelated files in place. Retain the existing verified-boundary, backup and Windows access behaviour for file writes the user does choose.

## Execution

The implementing agent records the exact proposal, evidence, remaining findings and next action in this plan. Advance when each authorised stage passes. Correct regressions at the stage that introduced them and rerun affected checks. Use disposable fixtures and a dedicated scratch directory under the user's temp folder or an existing project artifacts directory. Clean owned scratch and retain only necessary reports under `artifacts/plan014/`. Record project, archive, bundle and development receipt identities separately.

### S00 — Establish the post-012 baseline · Pending

Capture Git status, the Plan 012 handoff and advisory receipt comparison. Record the approved sources and product identities before editing. Trace all paths that can create, write, remove or restore root `AGENTS.md`, including direct engine callers, adoption, client switches, repair, rollback, uninstall and crash recovery. Inspect [Planning](../../src/Praxis.Engine/Installation/Planning.cs), [Transactions](../../src/Praxis.Engine/Installation/Transactions.cs), [GuidanceBackup](../../src/Praxis.Engine/Installation/GuidanceBackup.cs), [AdoptionEvidence](../../src/Praxis.Engine/Installation/AdoptionEvidence.cs) and [client projection](../../src/Praxis.Engine/Integration/AdapterLayout.cs).

Map the legacy profile line by line to retained instructions, current sources or historical material. Trace live and historical inbound references, including the repository's `AGENTS.md`. Record a preservation control with byte-identical local edits, a project with an absent file and a historical journal that used generated routing. Exit with reproducible baselines and a settings migration map. Use the captured export as the rollback point.

### S01 — Route settings and guidance through Praxis · Pending after S00

Update shared startup, affected skill references and project documentation in the relevant authoring sources. Make settings, the verification guide, applicable local Markdown and the installed receipt independently discoverable from the skill entry. Use the optional companion convention already implemented in both client layouts. Treat missing settings and a missing retired profile as ordinary cases. Existing substantive profiles remain readable while owners migrate.

Check each affected reference, including Domain Analysis and adoption evidence. Keep historical links usable. Verify old settings, current settings, absent settings and missing guidance in disposable Codex, Claude Code and combined layouts. Confirm the current installed version comes from the receipt, the migrated rules remain effective and both clients reach guidance without an added `AGENTS.md` section. If a new setting is needed, document its supported readers, preserve the old declaration format and test unchanged older Manager behaviour before migrating data. Hold only the new field if a compatible rollout needs a separate decision. Restore the S00 documents and recheck routes if a rule is lost.

### S02 — Require an explicit replacement choice in Manager · Pending after S00

Separate project-owned instructions from managed file changes in Engine and [Manager's review window](../../src/Praxis.Manager/Projects/ReviewWindow.xaml). Make the optional replacement and restoration choices unchecked, scoped to the current file and project, and visible in the reviewed changes. Check the same rule for every call path that constructs or applies a plan. Remove implicit generated-section writes from fresh operations, including tool changes and reversals. Keep native discovery via installed skill layouts and existing client-owned configuration surfaces.

Keep historical read and recovery support. Check old and new journals, preview staleness, cancellation, mixed batches, interrupted writes, restart and retries. Confirm the transaction can complete without any `AGENTS.md` or backup write when the user keeps the file. Verify the affirmative path against the exact approved content and original backup. Keep old completed history and report restoration limits truthfully. Exit when the engine and offscreen desktop cases demonstrate both choices through the normal entry points. Revert to the captured implementation in the isolated export if recovery or ownership regresses.

### S03 — Verify migration and update documentation · Pending after S01 and S02

Verify current and previous supported kits, all applicable client layouts, and the scenarios below. Compare exact file bytes and paths, saved selections, receipt, available history and project-owned guides before and after each operation. Inspect previews as well as resulting files. Independently review the exact proposal using **Focused** code and UI review. Cover ownership and dependency changes in architecture review if implementation changes those boundaries. Use the project's C# declaration, comments and XML contract checks. Carry findings through corrections and repeat affected evidence.

Update [Manager documentation](../Manager.md), [user and administrator manuals](../manuals/), the installation contract, verification instructions and handover. Explain the settings source, the profile transition, the default preservation and the separate backup and restore choices. Register this plan in [Praxis.slnx](../../Praxis.slnx) when integrating the work. Preserve Plan 012 and earlier evidence. Exit with a verified candidate, review record and the user's acceptance result recorded separately. Release and development-pin changes follow their own authorisation.

## Verification

| Case | Expected observation |
| --- | --- |
| No root file, custom root file, legacy route and locally edited legacy route | Ordinary install or adoption, update, explicit downgrade, tool or skill change, rollback and uninstall all preserve exact bytes or absence. An existing legacy route remains user-owned. Compare before and after, including the backup paths. |
| Two projects in one preview | Start both choices unchecked. Select replacement on one project and keep the other. Cancel once and verify both trees. Reopen, select the same project and apply. Verify one exact backup and one unchanged file. |
| Approved replacement with a stale preview or a refused backup | Edit the original after preview or induce a real write refusal in isolation. Preserve the original and existing backups. Review a fresh plan or apply with the file kept. |
| Previous replacement, with or without exact restoration evidence | Undo framework changes with the original file restore option left unchecked. In a separate fixture opt in and verify the restored bytes. With missing data, confirm the warning and availability of ordinary rollback and uninstall. |
| Interrupt and restart | Test before and after backup, root-file write and receipt publication. Verify consistent receipts and backups, recovery of approved edits, and explicit handling of older interrupted writes. |
| Settings and skill discovery | Existing declarations, no declaration, a stale profile, the compatibility pointer and declared verification guidance all exercise the intended sources. Test direct invocation and local companions in Codex and Claude Code without generated root routing. |

In a disposable proposal, follow the [verification guide](../Verification.md). Use existing Engine and desktop tests where they express the outcome and add missing cases around the replacement choice. Run the complete applicable non-interactive suite because the change affects the shared transaction and client integration paths. Reuse matching setup or discovery evidence when the relevant inputs agree. Record any unobserved client or desktop case separately.

```powershell
dotnet restore Praxis.slnx
dotnet build Praxis.slnx -c Release --no-restore
dotnet test tests/Praxis.Tests -c Release --no-build --filter FullyQualifiedName~DesktopTests
dotnet test Praxis.slnx -c Release --no-build --list-tests
dotnet test Praxis.slnx -c Release --no-build
```

Use the [isolated client inventory](../Verification.md#standalone-startup-inventory) for native discovery when needed. Use live client sessions for the guidance observation after obtaining the applicable authorisation. Keep client response evaluations outside this plan.

## Decisions

- **Settled by Ruben.** This is a new plan. Use `.agents/framework.json` for Praxis settings, retire the separate project profile, and keep `AGENTS.md` unless the user explicitly chooses to replace it.
- **Migration approach.** A link-only compatibility file preserves existing references without maintaining a second policy or version. Keep it as long as a live or retained entry point needs it. Prefer the existing settings fields. Propose a versioned addition only if required by the S00 migration map.
- **Release.** Assign the release identities after Plan 012 establishes the baseline. This plan records the required behaviour and checks. Implementation, acceptance and distribution have separate states.

## Final user test instructions

**Post-completion user test: mandatory.** Pending. The implementer prepares a disposable Manager profile and three projects. Use a first-install project with a customised `AGENTS.md`, a project with an older installed framework and an edited routing section, and a fresh project without a root instructions file. Record initial bytes and supply a project verification guide referenced by the settings.

1. In Manager use **Add project** and **Apply framework**. Confirm that replacement starts unchecked. Accept for the first and third projects. Check the original file and its absence respectively, and confirm the installed skills are visible. With Manager closed, invoke the agreed Praxis skill in each selected client and verify it uses the declared verification guide.
2. Reset the first-install fixture. Select replacement, inspect the proposed backup and cancel. Confirm nothing changed. Repeat and accept. Verify the backup matches the original. Preview rollback or uninstall with restoration unchecked, then use a reset copy to explicitly choose restoration. Check the actual file and backups after each path.
3. In the older project switch coding tools, then preview and perform rollback or uninstall. Confirm that the edited root file stays unchanged and the requested framework operation completes. Repeat with an incomplete-history fixture and check the warning and available choices.
4. Save the Manager and framework identities, previews, before and after hashes, observed skill paths and acceptance result with the S03 reports. The implementer cleans up the fixtures and disposable profile.

## Execution record

**1 January 2027 · Planning.** Created Plan 014 at Ruben's request. Identified the existing project settings, stale profile and root-file write paths. Plan 012 continues independently. Resume at S00 when implementation is authorised.
