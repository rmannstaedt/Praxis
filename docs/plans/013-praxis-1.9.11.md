# Praxis 1.9.11 · Local edits and rollback

Active · Created and updated 1 January 2027 · Owner Ruben

Ruben authorised the local edits proposal and a new local Windows installer. Start at `35db71f` on dev. Preserve the existing [012](012-selective-framework-guidance.md) and authoring changes, [011 evidence and outstanding acceptance](011-praxis-1.9.10.md), 1.9.10 distribution and development pin. Use the archived 1.7.9 kit. No commit, public distribution, workstation install, or changes to other projects.

## Confirmed decisions and scope

In disposable Codex and Claude Code projects, editing Plan Runner after a 1.7.7 to 1.7.8 update disabled tool and skill changes, blocked rollback and uninstall and made update depend on verified old bytes. Reapplying 1.7.9 restored the supplied file but left rollback at “Already current”. Restoring the original before reapplying enabled rollback.

- LE1. Detect differences at receipt-owned file paths separately from collisions with other people's files, unsafe paths and stale reviews. Keep the version, available update and choices. Preserve unrelated edits on selection changes.
- LE2. Review affected paths once per project for update, reapply, tool or skill change, downgrade, rollback and uninstall. Offer comparison and an optional checked backup under checkout history. If the copy fails, ask whether to continue without it. Retain the copies after removal. Missing or damaged older history warrants a warning and continued choice.
- LE3. Distinguish exact pre-operation bytes for interruption recovery from the earlier supplied files for rollback. Retain old journal readers. Skip only ineffective repair records, including existing ones. Preserve real same-version changes. Recheck under the writer reservation and protect concurrent edits. Retain Windows access handling and previous setup repair scope.

## Execution and verification

1. **Implementation and verification, active.** Engine owns planning, file effects and journal validation. Manager projects that state into rows, comparison, review, results and backup access. Trace LE1–3 through both clients, old and new records, a broken chain, cancellation, stale input, interrupted publication and failed optional copies. Update tests, both manuals, the installation contract, release metadata and handover. Use [verification](../Verification.md), [quality rules](../Code-Quality.md), shared .NET, durable file, UI and WPF standards and Plan Runner. Check declaration inventory, comments, complexity and duplicate logic. Independent Focused code and UI review covers the bounded change and affected readers. No change of architectural ownership. Run audited restore, Release solution build, applicable verification and complete regression suite in isolated locations. Record fixes and retest before advancing.
2. **Local packaging, pending.** Build isolated and normal PackageManager targets. Check upgrades, guide rendering, version, bundled files, installer and checksums. Keep evidence in artifacts/plan013. Remove scratch material. On failure retain the last good distribution, resolve in the owning stage and repeat affected checks. Before publication the old files are recoverable from the pending journal. Use the new reader for recovery. Never downgrade Manager with a pending transaction.

The agent continues through both stages. No unanswered implementation decisions. Registration, workstation testing and release acceptance remain with Ruben.

## Final User Test Instructions

Post-completion user test: mandatory.

Use a disposable project whose history includes a framework upgrade. Run [the normal installer](../../releases/1.9.11/PraxisManager-1.9.11-x64.exe) over 1.9.10. Check that Manager shows **1.9.11** and the bundled framework is **1.7.9**.

1. Add a distinctive line to a supplied `SKILL.md` and save a copy elsewhere for comparison. Choose **Rescan**. Expect **Local edits** alongside the installed version. Check **Updates only**, coding tools and skill choices remain usable.
2. Choose **Roll back**. Find the file under **Local edits affected by this operation** and choose **Compare**. Cancel and check the edit is intact.
3. Repeat with **Back up locally modified files before proceeding** checked. Accept and verify the earlier framework version. Choose **Open backup folder** in project details and compare the saved file with your copy. If saving fails, declining to continue should leave the project unchanged.
4. Edit a supplied skill again and uninstall Praxis from the disposable project with the backup selected. Confirm the saved edits remain accessible. Report the operation, versions, preview or error text and which copy differed if anything goes wrong. Keep any relevant evidence and remove only the disposable project and its test backups afterwards.

## Execution record

1 January 2027. Receipt verified 24/24. Reused the eight disposable checks for the 1.9.10 baseline. No new cryptographic use or dependency. Starting with receipt ownership and the rollback history reader.

**Implementation checkpoint, 1 January.** The current installer inputs are separate from the two later authoring changes in the working tree. Direct kit checks on the development tree reported the existing difference. Isolated proposals copy the matching start and Plan Runner sources from kits/1.7.9 and compare every other file with the checkout. The development pin and authoring are untouched. A concurrent build encountered locked test files. All subsequent builds use separate exports.

Initial proposal 758C8A10C9924CEBB7EC34BB4D680626B7FDDD43AAF70CB88EE66ABD21DF60A7 passed 51/52 focused checks. The independent Focused reviewer requested four corrections. Selection-only changes now compare actual choices, refreshed assessments keep the reviewed option on identical proposals, rollback lists restored local states even after two edits, and separate backups remain marked Incomplete until verified and renamed. The corrected desktop scenario, assessment refresh, checks for both clients, current/older versions and source measurement passed in an 80/80 run on 850947FBE60318823C727706FD279FF8A4DC71547DB82AEE308AAD8D714A470A. Prompt-free client lifecycle passed separately. Rendered and inspected the 12-page user manual and 10-page administrator guide.

The earlier broader run exposed obsolete deletion and formatting expectations. Added coverage for unowned paths, exact line ending restoration, recovery with both coding tools, incomplete copies, format 4 repair, verified matching kit fallback and direct 1.9.10 setup upgrade. Rechecking the candidate and awaiting independent disposition before delivering the local installer.
