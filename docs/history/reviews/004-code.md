# Code review · Praxis before Manager

**24 December 2026 · Plan 004, Stage 0 · Full diagnostic · Two blocking findings and one usability finding**

The most consequential issues in the code are the two history failures recorded under [A1 and A2](004-architecture.md). Both reproduced against a fresh Release build. They are tracked once, under architecture. The following three findings concern other decisions in the current solution.

## C1 · A kit can install successfully and immediately become unreadable

**Blocking for affected package imports.** [Bundle.cs](../../installer/Praxis.Engine/Bundle.cs) lines 55–103 check a supplied manifest and its payload. The built-in RC1 version has an exact manifest check at import. The older alpha has a separate exact check only when [Planning.cs](../../installer/Praxis.Engine/Planning.cs) lines 84–102 reads an installed lock. [ApplyBatch](../../installer/Praxis.Engine/Transactions.cs) lines 288–310 can report success before that reader is consulted.

**Reproduction.** Verify the original `0.1.0-alpha.1` kit in a disposable project. It reopens normally. In a separate kit copy append one LF to the end of the manifest, preserving the JSON values and all payloads. Open, preview and install into a fresh disposable project. RC1 reports success. Inspection then reports that the installed lock differs from the previous Praxis alpha. Undo refuses it too.

**Resolution test.** Before publishing anything, prove that the proposed lock can be reopened under the same release policy. Reject unsupported packages during import or preview. Run every accepted version through install, process restart, reinspection, repeat preview and undo. This finding does not require Manager to retain alpha compatibility. Rejecting that format before writes is sufficient. The current development pin uses the exact MIT RC1 identity.

## C2 · A preview can hide a missing verification adapter

**Blocking for confirmation accuracy.** [ProjectRow.cs](../../installer/Praxis.Installer/ProjectRow.cs) lines 32–45 cache project information during discovery. [ReviewWindow.xaml.cs](../../installer/Praxis.Installer/ReviewWindow.xaml.cs) lines 24–42 asks for a fresh plan but reads `row.Info.Configured` from the earlier scan when deciding whether to display the missing-adapter warning. [Planning.cs](../../installer/Praxis.Engine/Planning.cs) lines 147–170 reads the current declaration and falls back to the row's options when the declaration is gone.

**Reproduction.** Create a project with a WPF and durable-files declaration and an adapter. Construct the row, then rename the declaration in the disposable project before opening the preview. The cached row produced a ready preview with no warning. A fresh row with exactly the same module selection warned that no adapter was configured. Both selected the same five modules.

**Consequence.** A missing project control can be invisible at confirmation. The later check for changes since preview cannot detect a change that already occurred before preview. The installer does not execute the adapter.

**Resolution test.** Let the immutable preview carry the configuration state used in its file decisions. If the declaration changes after discovery, refresh the selection and require a fresh decision where necessary. Test removal, addition and replacement between scan and preview, as well as a change between preview and apply. Check both the shown warning and the enabled action.

## C3 · A line-ending change can leave a current project unable to roll back

**Usability and recovery guidance.** [Storage.cs](../../installer/Praxis.Engine/Storage.cs) lines 25–30 distinguish normalised text from exact bytes. [Planning.cs](../../installer/Praxis.Engine/Planning.cs) lines 189 and 202 use normalised text for current status. Undo at lines 218–224 compares the exact archived bytes. [History lookup](../../installer/Praxis.Engine/Transactions.cs) lines 51–79 can still offer an undo target.

**Reproduction.** Install core in a disposable project. Change only the installed Plan Runner line endings from LF to CRLF. Repeat preview reports no changes and no conflict. Undo reports a conflict on that skill. No bytes were lost.

**Resolution test.** Keep exact restoration checks. Explain lost rollback eligibility separately from installed version and normalised content status. Test LF, CRLF, a byte order mark and a genuine content edit. Show the affected file before confirmation and verify that the original bytes still permit rollback when restored deliberately.

## Scope and evidence

Run `004-0-code-1` used the [Stage 0 export and verification record](../../.agents/implementation-plans/active/004-praxis-manager.md#stage-0-execution-record). Review followed the [installed code review checks](../../.agents/skills/code-review/references/code-review-checks.md). The implementing assistant conducted this diagnostic audit. The independent implementation review covered the self-adoption change.

- Traced discovery and explicit folder selection, WPF bindings, module changes, confirmation, cancellation, batch outcomes, rescan, failure, interrupted publication, rollback and recovery. Checked the compiled presenter directly in C2. The desktop suite renders offscreen.
- Compared kit generation and consumption, legacy skill ownership, link and repository boundaries, project declaration validation, archive eligibility, pin verification, history and the first reader of each affected result. Existing tests cover deleted locks, edits after preview and nested repositories below the chosen root. The counterexamples change the checkout, containment or timing of those decisions.
- Examined the project adapter, pilot transaction and decision paths, review requests, disposition checks, the historical experiment adapters and the Submission example. The example reproduced the two expected original failures and passed the corrected checks. Its simulated and archived results do not establish an independent decision on this solution.
- The five observations were repeated on isolated data with the clean export. Initial probes used the verified packaged engine. The local reproduction script and outputs are under `artifacts/self-adoption-004/review1/`. The diagnostic trials supplement the passing automated inventory. No runtime source was corrected, no interactive desktop was driven and no real application or external service was used.
