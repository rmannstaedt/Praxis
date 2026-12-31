# Praxis · Behaviour specification

**Draft 4 · 31 December 2026 · Awaiting review**

[Current behaviour](#current-behaviour) · [Proposed v2 behaviour](#proposed-v2-behaviour) · [Acceptance scenarios](#acceptance-scenarios) · [Requirements](Praxis-v2-Requirements.md) · [Implementation plan](../.agents/implementation-plans/active/010-praxis-v2.md)

Each entry describes an action and the result you can check on screen or in saved data. To verify an entry, start in the stated situation, perform the action and compare the result. A project that must stay unchanged can be checked against its earlier files.

## Current behaviour

Manager 1.9.9 and framework 1.7.6. These are the behaviours to preserve. The descriptions draw on the [Manager guide](Manager.md), source and supplied skills. Windows setup and removal still need confirmation on a disposable profile.

[Find projects](#find-projects) · [Select projects and choose an operation](#select-projects-and-choose-an-operation) · [Choose coding tools and skills](#choose-coding-tools-and-skills) · [Choose a framework release](#choose-a-framework-release) · [Create and manage framework drafts](#create-and-manage-framework-drafts) · [Preview and apply a framework](#preview-and-apply-a-framework) · [Adopt existing project guidance](#adopt-existing-project-guidance) · [Change or undo an installation](#change-or-undo-an-installation) · [Set up Manager and get help](#set-up-manager-and-get-help) · [Use installed skills in a coding client](#use-installed-skills-in-a-coding-client)

### Find projects

**B001**

- **Action:** Open Manager with no saved locations.
- **Expected result:** The list is empty. Manager offers **Add folder** and **Add project**.

**B002**

- **Action:** Choose **Add folder** and select a workspace.
- **Expected result:** Manager lists the recognised projects in that workspace.

**B003**

- **Action:** Scan folders that contain projects at different depths.
- **Expected result:** Projects up to three levels down appear. Deeper projects and those in hidden or linked folders stay out of the list.

**B004**

- **Action:** Scan a project containing another project.
- **Expected result:** Only the outer project appears.

**B005**

- **Action:** Choose **Add project** and select the nested folder.
- **Expected result:** The nested project appears as a separate entry.

**B006**

- **Action:** Add a project folder without a recognised project file.
- **Expected result:** The chosen folder appears as a manual entry.

**B007**

- **Action:** Restart Manager with saved locations.
- **Expected result:** The list shows projects found in the saved folders and the individual projects you added.

**B008**

- **Action:** Read a project row.
- **Expected result:** It shows the name, path, installed version or “Not installed”, status and coding tools.

**B009**

- **Action:** Choose **Rescan** after adding a project under a saved folder.
- **Expected result:** The new project appears when the scan finishes.

**B010**

- **Action:** Point to the scan status when a location is unavailable.
- **Expected result:** The tooltip identifies the inaccessible path.

**B011**

- **Action:** Cancel a scan.
- **Expected result:** The previous list stays visible. Manager asks you to rescan before making changes.

**B012**

- **Action:** Open **Locations**.
- **Expected result:** Manager lists the saved folders, individual projects and exclusions.

**B013**

- **Action:** Remove a scan folder in **Locations**.
- **Expected result:** That folder leaves the saved scan list. Its files stay on disk.

**B014**

- **Action:** Confirm **Remove** for a project.
- **Expected result:** The entry disappears from the list. Its files and history stay in place.

**B015**

- **Action:** Restart Manager after removing an entry.
- **Expected result:** The entry stays hidden.

**B016**

- **Action:** Rescan a saved folder that still contains the removed project.
- **Expected result:** The project reappears.

[Verify B001–B016 in Plan 010](../.agents/implementation-plans/active/010-praxis-v2.md#m01--find-projects)

### Select projects and choose an operation

**B017**

- **Action:** Type part of a name or path in **Find a project**.
- **Expected result:** Only matching paths remain visible. The count changes with the list.

**B018**

- **Action:** Click a project row.
- **Expected result:** Manager highlights the row and shows the project’s details.

**B019**

- **Action:** Check a project’s box.
- **Expected result:** The project joins the batch and the selected count increases by one.

**B020**

- **Action:** Check another project.
- **Expected result:** Both projects remain checked.

**B021**

- **Action:** Filter a checked project out of view.
- **Expected result:** It stays in the batch. Manager shows how many checked projects are outside the filter.

**B022**

- **Action:** Choose **Select all**.
- **Expected result:** Manager checks every selectable project in the filtered list.

**B023**

- **Action:** Choose **Updates only**.
- **Expected result:** Only visible projects with compatible updates are checked.

**B024**

- **Action:** Choose **Clear**.
- **Expected result:** All checkmarks disappear, including those outside the filter.

**B025**

- **Action:** Highlight an eligible project with no boxes checked.
- **Expected result:** **Apply framework** becomes available for that project.

**B026**

- **Action:** Check two ready projects, highlight a third and choose **Apply framework**.
- **Expected result:** The preview targets the two checked projects, even if a filter hides one.

**B027**

- **Action:** Check a project with an available rollback point after a successful scan.
- **Expected result:** **Roll back** becomes available.

**B028**

- **Action:** Clear all checkmarks while the project stays highlighted.
- **Expected result:** **Roll back** becomes unavailable.

**B029**

- **Action:** Choose **Remove** with checked rows in view.
- **Expected result:** The confirmation lists the visible checked rows. Hidden checks stay outside this removal.

**B030**

- **Action:** Choose **Remove** with a row highlighted and no visible boxes checked.
- **Expected result:** The confirmation names the highlighted project.

[Verify B017–B030 in Plan 010](../.agents/implementation-plans/active/010-praxis-v2.md#m02--select-projects-and-choose-an-operation)

### Choose coding tools and skills

**B031**

- **Action:** Open **Settings → Coding tools**.
- **Expected result:** Manager lists detected tools and the default for new projects.

**B032**

- **Action:** Choose **Show all known tools**.
- **Expected result:** Manager also lists tools it could not detect and marks them as unavailable locally.

**B033**

- **Action:** Enable a tool that Manager has not detected.
- **Expected result:** That tool becomes available in the project’s coding tool choices.

**B034**

- **Action:** Enable a tool and save it as the default.
- **Expected result:** New unmanaged projects offer that tool by default.

**B035**

- **Action:** Change **Coding tools** on a project row.
- **Expected result:** The row shows the pending choice. The installed files stay unchanged until confirmation.

**B036**

- **Action:** Rescan a project that uses a tool missing from this computer.
- **Expected result:** The installed tool remains listed in project details.

**B037**

- **Action:** Expand **Project and tool evidence**.
- **Expected result:** Manager shows the path and the tool and model settings it found.

**B038**

- **Action:** Select a new project.
- **Expected result:** Every available skill starts checked.

**B039**

- **Action:** Select an installed project.
- **Expected result:** Its installed skills that are still available start checked. New skills start unchecked.

**B040**

- **Action:** Clear the skill choices and preview the change.
- **Expected result:** The preview still includes the shared standards.

**B041**

- **Action:** Rescan after changing a selection.
- **Expected result:** Compatible pending choices remain selected.

**B042**

- **Action:** Open **Apply framework** for a project marked **On hold**.
- **Expected result:** Manager shows the pending and current choices side by side.

**B043**

- **Action:** Choose **Preview pending choices**.
- **Expected result:** The file preview opens. The choices remain on hold until applied.

**B044**

- **Action:** Choose **Keep current choices**.
- **Expected result:** The pending choices are discarded and the hold clears.

**B045**

- **Action:** Close Manager with unapplied choices.
- **Expected result:** Manager warns about the outstanding changes.

[Verify B031–B045 in Plan 010](../.agents/implementation-plans/active/010-praxis-v2.md#m03--choose-coding-tools-and-skills)

### Choose a framework release

**B046**

- **Action:** Open **Manage frameworks**.
- **Expected result:** The list shows the included release and saved local releases, with versions and aliases.

**B047**

- **Action:** Choose **Add existing release** and confirm a compatible local release.
- **Expected result:** The release joins the list.

**B048**

- **Action:** Select a release and choose **Open folder**.
- **Expected result:** Explorer shows that release’s files.

**B049**

- **Action:** Edit an alias and press Enter.
- **Expected result:** The saved alias appears in the framework list.

**B050**

- **Action:** Press Escape while editing an alias.
- **Expected result:** The previous alias remains.

**B051**

- **Action:** Choose **Use as current** for a valid release.
- **Expected result:** The header shows its version and any alias. Installed projects keep their versions.

**B052**

- **Action:** Restart Manager while the saved release is available.
- **Expected result:** The same release is current.

**B053**

- **Action:** Clear a saved alias.
- **Expected result:** The version remains in the list without the alias.

**B054**

- **Action:** Restart Manager when the saved local release is unavailable.
- **Expected result:** Manager explains the fallback to the included release.

**B055**

- **Action:** Choose **Use as current** for an edited local release.
- **Expected result:** Manager offers to review the edits.

**B056**

- **Action:** Choose a changed included release.
- **Expected result:** Manager asks whether to use the changed files.

**B057**

- **Action:** Remove a local release from the list.
- **Expected result:** The registration disappears. Its files stay in the local folder.

**B058**

- **Action:** Remove the current local release from the list.
- **Expected result:** Manager switches to the included release.

[Verify B046–B058 in Plan 010](../.agents/implementation-plans/active/010-praxis-v2.md#m04--choose-a-framework-release)

### Create and manage framework drafts

**B059**

- **Action:** Choose **Create draft** for a release.
- **Expected result:** Manager creates an editable copy and leaves the original release intact.

**B060**

- **Action:** Edit a draft file and choose **Reload files**.
- **Expected result:** The preview shows the new differences.

**B061**

- **Action:** Choose **Add framework** with a valid draft and newer version.
- **Expected result:** A new release appears beside the draft on disk and in the release list.

**B062**

- **Action:** Submit a draft with a broken local guidance link.
- **Expected result:** Manager reports the problem and leaves the new release out of the list.

**B063**

- **Action:** Open **Add from draft**.
- **Expected result:** Manager lists saved drafts with their folder paths.

**B064**

- **Action:** Choose **Install** for a saved draft.
- **Expected result:** The draft opens for review before a release is added.

**B065**

- **Action:** Remove a draft from the list.
- **Expected result:** The saved location disappears. Its folder remains.

**B066**

- **Action:** Confirm **Delete draft** for an eligible draft.
- **Expected result:** The draft folder and its files are removed.

**B067**

- **Action:** Try to delete a draft containing a link or an unexpected file.
- **Expected result:** Manager refuses deletion and the folder remains.

[Verify B059–B067 in Plan 010](../.agents/implementation-plans/active/010-praxis-v2.md#m05--create-and-manage-framework-drafts)

### Preview and apply a framework

**B068**

- **Action:** Choose **Apply framework** for a ready project.
- **Expected result:** The preview lists the proposed file changes. The project files stay unchanged.

**B069**

- **Action:** Preview a second installation above or below an existing one in the same repository.
- **Expected result:** Manager identifies the overlap and blocks that installation.

**B070**

- **Action:** Defer one project in a batch.
- **Expected result:** It is left out of the changes to be applied.

**B071**

- **Action:** Cancel the preview before applying.
- **Expected result:** The installed project files remain unchanged.

**B072**

- **Action:** Confirm the preview for a ready project.
- **Expected result:** The project receives the current release’s standards and the chosen skills for its selected tools.

**B073**

- **Action:** Apply a batch in which one project fails.
- **Expected result:** Manager shows which projects succeeded and which failed.

**B074**

- **Action:** Apply the framework for both Codex and Claude Code.
- **Expected result:** Both clients get their own skill entries. The project keeps one copy of the shared guidance.

**B075**

- **Action:** Inspect a successful installation.
- **Expected result:** The project’s `.agents/framework.lock.json` lists the installed version, selected skills and managed files.

**B076**

- **Action:** Remove an installed skill and confirm the preview.
- **Expected result:** Its unchanged managed files disappear. The project’s own companion guidance remains.

**B077**

- **Action:** Change an affected file after preview and try to apply.
- **Expected result:** Manager stops the outdated change and identifies the problem.

**B078**

- **Action:** Open **Compare and resolve** on a conflict.
- **Expected result:** The local file and proposed change appear together.

**B079**

- **Action:** Choose **Keep local file**.
- **Expected result:** The project is left out of the operation.

**B080**

- **Action:** Choose **Save local copy** and a destination.
- **Expected result:** A separate copy appears at the chosen location.

**B081**

- **Action:** Choose **Save to new draft** for an eligible conflict.
- **Expected result:** The local change appears in a separate framework draft.

**B082**

- **Action:** Save the backup and confirm replacement of an eligible file.
- **Expected result:** The managed file contains the replacement. The backup holds the earlier contents.

[Verify B068–B082 in Plan 010](../.agents/implementation-plans/active/010-praxis-v2.md#m06--preview-and-apply-a-framework)

### Adopt existing project guidance

**B083**

- **Action:** Preview a first installation over recognised local workflows.
- **Expected result:** Manager identifies the workflows and files that would be replaced.

**B084**

- **Action:** Open **Review project workflows**.
- **Expected result:** Manager shows the current and proposed guidance and lets you choose which local workflows to keep.

**B085**

- **Action:** Review a replacement that would break a retained guidance link.
- **Expected result:** Manager identifies the referring document and the file it needs.

**B086**

- **Action:** Confirm adoption with the default instruction choice.
- **Expected result:** Manager archives the old workflows. The original project instructions now include a Praxis section.

**B087**

- **Action:** Choose to replace AGENTS.md on first installation and confirm.
- **Expected result:** The original instructions are backed up and the project shows a pending guidance review.

**B088**

- **Action:** Open **Review and merge AGENTS.md**.
- **Expected result:** Manager shows the two files and offers a merge prompt.

**B089**

- **Action:** Choose **Copy merge prompt**.
- **Expected result:** The clipboard contains the request to merge the project instructions.

**B090**

- **Action:** Choose **Mark reviewed** after completing the merge.
- **Expected result:** The reminder and temporary merge skill disappear. Both instruction files remain.

**B091**

- **Action:** Choose **Assistant assessment** for a supported project.
- **Expected result:** Manager prepares a prompt and a temporary skill for the selected coding client.

**B092**

- **Action:** Reopen Manager before finishing an assessment.
- **Expected result:** The assessment can be resumed. Its project stays on hold while other ready projects can proceed.

**B093**

- **Action:** Import a matching assessment.
- **Expected result:** The report is available for review. The proposed changes still need confirmation.

**B094**

- **Action:** Change the project before accepting an assessment.
- **Expected result:** Manager presents the updated proposal for another review.

**B095**

- **Action:** Cancel a prepared assessment.
- **Expected result:** Unchanged temporary skill files disappear. Manager lists any changed files it preserved.

**B096**

- **Action:** Choose **View AGENTS.md** in the update preview.
- **Expected result:** Manager shows the current file beside any proposed replacement.

[Verify B083–B096 in Plan 010](../.agents/implementation-plans/active/010-praxis-v2.md#m07--adopt-existing-project-guidance)

### Change or undo an installation

**B097**

- **Action:** Choose **Review coding tool changes** for one installed project.
- **Expected result:** Manager shows the tools and files to add, keep or remove.

**B098**

- **Action:** Confirm an eligible tool change at the installed release.
- **Expected result:** The new tools receive the selected skills. The framework version and client settings stay the same.

**B099**

- **Action:** Attempt a tool change with pending skill edits.
- **Expected result:** Manager explains that the skill changes must first be applied or undone.

**B100**

- **Action:** Choose an older supported release and **Preview downgrade**.
- **Expected result:** Manager shows the changes for the highlighted project before installing that version.

**B101**

- **Action:** Choose **Roll back** for checked projects.
- **Expected result:** The preview shows the available previous installations and the files affected.

**B102**

- **Action:** Confirm rollback after an upgrade.
- **Expected result:** The project returns to its preceding framework version and files.

**B103**

- **Action:** Confirm rollback after a change of skills or tools.
- **Expected result:** The preceding selection returns, even if the version number stays the same.

**B104**

- **Action:** Confirm rollback of the first adoption.
- **Expected result:** Praxis removes that installation and restores the displaced project files.

**B105**

- **Action:** Restore the original instructions after editing the replacement.
- **Expected result:** The original returns. The more recent edits are saved in another backup.

**B106**

- **Action:** Inspect a project with only a recent, valid rollback point.
- **Expected result:** Manager explains why full removal is unavailable. You can still preview the recent rollback.

**B107**

- **Action:** Confirm **Uninstall Praxis** for one project with complete history.
- **Expected result:** Manager removes the project installation and restores the original displaced files.

**B108**

- **Action:** Scan a checkout with earlier local rollback records.
- **Expected result:** The old history stays in place during the scan and preview.

**B109**

- **Action:** Confirm the next project change with valid earlier history.
- **Expected result:** The old rollback points appear under the user’s profile. The verified records disappear from the former location.

**B110**

- **Action:** Rescan after an interrupted operation.
- **Expected result:** The affected project offers **Preview recovery** when recovery is available.

**B111**

- **Action:** Confirm recovery with intact records and matching files.
- **Expected result:** The affected files return to their state before the interruption.

**B112**

- **Action:** Attempt recovery with a missing required backup.
- **Expected result:** Manager reports what prevents recovery. The project stays in need of attention.

[Verify B097–B112 in Plan 010](../.agents/implementation-plans/active/010-praxis-v2.md#m08--change-or-undo-an-installation)

### Set up Manager and get help

**B113**

- **Action:** Install Manager for the current Windows user.
- **Expected result:** The Start menu contains **Praxis Manager**. A desktop shortcut appears if requested.

**B114**

- **Action:** Upgrade Manager using the same account.
- **Expected result:** Saved workspaces and project installations remain available.

**B115**

- **Action:** Run setup again to repair Manager.
- **Expected result:** The installed application files are restored. Existing workspace choices remain.

**B116**

- **Action:** Select a guide under **Settings** with a PDF viewer installed.
- **Expected result:** The chosen guide opens in that viewer.

**B117**

- **Action:** Open **Settings → About**.
- **Expected result:** The window shows the application and bundled framework versions and offers both licence notices.

**B118**

- **Action:** Start a temporary session.
- **Expected result:** Saved workspace preferences are ignored. Changes in that session do not replace them.

**B119**

- **Action:** Choose **Reload** after restoring access to saved settings.
- **Expected result:** The saved workspace reappears.

**B120**

- **Action:** Choose **Back up and reset** for invalid preferences.
- **Expected result:** Manager preserves a copy of the old settings and starts with an empty list.

**B121**

- **Action:** Save from an older Manager window after a newer window saved changes.
- **Expected result:** Manager requires a reload. The newer choices stay intact.

**B122**

- **Action:** Uninstall Manager from Windows.
- **Expected result:** Project installations, workspace preferences and rollback history remain.

[Verify B113–B122 in Plan 010](../.agents/implementation-plans/active/010-praxis-v2.md#m09--set-up-manager-and-get-help)

### Use installed skills in a coding client

**B123**

- **Action:** Open a project in a newly started, configured client with Manager closed.
- **Expected result:** The client lists the installed skills for that project.

**B124**

- **Action:** Request **Domain Analysis**.
- **Expected result:** The assistant describes the business rules and identifies questions the owner needs to settle.

**B125**

- **Action:** Request **Architecture Review**.
- **Expected result:** The report identifies affected components and the consequences of design problems it finds.

**B126**

- **Action:** Request **Code Review**.
- **Expected result:** The assistant reports defects and missing checks or explains what it found within the reviewed scope.

**B127**

- **Action:** Read the review summary.
- **Expected result:** It names the review scope, Focused or Full, separately from the tests selected.

**B128**

- **Action:** Request **UI Review**.
- **Expected result:** The report describes observable interaction and accessibility problems and any unverified areas.

**B129**

- **Action:** Request **Refactor Planning**.
- **Expected result:** The assistant compares ways to improve the code and identifies behaviour to preserve.

**B130**

- **Action:** Request **Implementation Plan**.
- **Expected result:** The user receives ordered stages with checks and a final user exercise.

**B131**

- **Action:** Ask **Plan Runner** to carry out an authorised stage.
- **Expected result:** The plan records what changed, the results and any unfinished work.

**B132**

- **Action:** Request **Documentation Refresh**.
- **Expected result:** The assistant identifies discrepancies and updates the authorised documents.

**B133**

- **Action:** Request **Handoff Generation**.
- **Expected result:** The next maintainer can read the decisions, outstanding work and where to resume.

[Verify B123–B133 in Plan 010](../.agents/implementation-plans/active/010-praxis-v2.md#m10--use-installed-skills-in-a-coding-client)

## Proposed v2 behaviour

These changes await approval and implementation. Manager is the desktop application. The assistant responds in Codex or Claude Code. A numbered check opens a relevant acceptance scenario. **Direct** opens a plan exercise for a result that needs its own check.

[Start or continue work in a coding client](#start-or-continue-work-in-a-coding-client) · [Capture and recover decisions](#capture-and-recover-decisions) · [Describe a change and its consequences](#describe-a-change-and-its-consequences) · [Review one design before implementation](#review-one-design-before-implementation) · [Choose or compare design principles](#choose-or-compare-design-principles) · [Plan the work and check the result](#plan-the-work-and-check-the-result) · [Inspect progress and act on findings](#inspect-progress-and-act-on-findings) · [Accept and deliver a change](#accept-and-deliver-a-change)

### Start or continue work in a coding client

**B134**

- **Action:** Describe an idea through **Praxis** in Codex or Claude Code.
- **Expected result:** The assistant identifies the intended change and asks about any missing business rule.
- **Check:** [015](#example-015--start-with-a-business-problem), [087](#example-087--follow-one-idea-all-the-way-through)

**B135**

- **Action:** Continue after all required decisions are known.
- **Expected result:** The assistant names the next action without repeating answered questions.
- **Check:** [087](#example-087--follow-one-idea-all-the-way-through)

**B136**

- **Action:** Ask for a discussion only.
- **Expected result:** The answer appears in the conversation. Project files stay unchanged.
- **Check:** [Direct](../.agents/implementation-plans/active/010-praxis-v2.md#v01--start-or-continue-work-in-a-coding-client)

**B137**

- **Action:** Request a spelling correction.
- **Expected result:** The corrected text appears without a new design interview or a duplicate plan.
- **Check:** [016](#example-016--a-small-correction-stays-small)

**B138**

- **Action:** Ask for one installed specialist directly.
- **Expected result:** The assistant returns that specialist’s result without requiring the full workflow.
- **Check:** [Direct](../.agents/implementation-plans/active/010-praxis-v2.md#v01--start-or-continue-work-in-a-coding-client)

**B139**

- **Action:** Request a task that needs an unavailable skill.
- **Expected result:** The assistant names the missing skill and the part of the task that remains open.
- **Check:** [016](#example-016--a-small-correction-stays-small)

**B140**

- **Action:** Choose Guided mode.
- **Expected result:** The assistant explains why the next decision matters for this project.
- **Check:** [017](#example-017--change-how-much-explanation-i-receive)

**B141**

- **Action:** Switch to Professional mode.
- **Expected result:** Explanations become shorter. Decisions, required checks and permissions stay the same.
- **Check:** [017](#example-017--change-how-much-explanation-i-receive)

**B142**

- **Action:** Encounter an unresolved rule during design.
- **Expected result:** The assistant returns to that question and retains the answers already given.
- **Check:** [017](#example-017--change-how-much-explanation-i-receive)

**B143**

- **Action:** Resume in a different client.
- **Expected result:** The assistant shows the last confirmed result and the first unfinished check.
- **Check:** [018](#example-018--resume-after-an-interruption)

**B144**

- **Action:** Resume after the project has changed.
- **Expected result:** The assistant shows what changed before repeating or continuing any affected work.
- **Check:** [018](#example-018--resume-after-an-interruption)

**B145**

- **Action:** Ask to continue when two plans match.
- **Expected result:** The assistant asks which plan to use. Neither plan advances.
- **Check:** [Direct](../.agents/implementation-plans/active/010-praxis-v2.md#v01--start-or-continue-work-in-a-coding-client)

[Verify B134–B145 in Plan 010](../.agents/implementation-plans/active/010-praxis-v2.md#v01--start-or-continue-work-in-a-coding-client)

### Capture and recover decisions

**B146**

- **Action:** Allow notes for one topic.
- **Expected result:** The saved notes contain only that topic’s choices, decisions and open questions.
- **Check:** [019](#example-019--an-idea-remains-open-until-someone-decides)

**B147**

- **Action:** Open the notes beside a supported Codex conversation.
- **Expected result:** The current decisions and outstanding questions appear alongside the discussion.
- **Check:** [019](#example-019--an-idea-remains-open-until-someone-decides)

**B148**

- **Action:** Open the project without the sidebar.
- **Expected result:** The saved decisions and their reasons are still readable.
- **Check:** [021](#example-021--continue-without-the-original-assistant)

**B149**

- **Action:** Select a confirmed decision.
- **Expected result:** The user can see its owner, source, reasons, alternatives and later changes.
- **Check:** [068](#example-068--a-new-maintainer-wants-to-remove-a-safeguard)

**B150**

- **Action:** Review two conflicting claims with no owner decision.
- **Expected result:** Both claims stay marked as disputed. Neither becomes the agreed rule.
- **Check:** [019](#example-019--an-idea-remains-open-until-someone-decides)

**B151**

- **Action:** Correct a proposed note.
- **Expected result:** The revised wording appears for review before it becomes the current decision.
- **Check:** [020](#example-020--someone-else-corrected-the-wording)

**B152**

- **Action:** Try to accept a note that has since changed.
- **Expected result:** The newer wording stays intact. The user sees the difference.
- **Check:** [020](#example-020--someone-else-corrected-the-wording)

**B153**

- **Action:** Ask about a feature in selected discussions.
- **Expected result:** The preview lists only the discussions in scope.
- **Check:** [022](#example-022--recover-a-decision-that-changed)

**B154**

- **Action:** Supply an extract because the original thread is unavailable.
- **Expected result:** The result identifies the extract and any missing sections.
- **Check:** [022](#example-022--recover-a-decision-that-changed)

**B155**

- **Action:** Preview a recovered decision.
- **Expected result:** The proposal identifies the source, the owner if known and what still needs confirmation.
- **Check:** [022](#example-022--recover-a-decision-that-changed)

**B156**

- **Action:** Ask why a decision changed.
- **Expected result:** The assistant shows the earlier decision, its replacement and any test that still assumes the old rule.
- **Check:** [022](#example-022--recover-a-decision-that-changed), [068](#example-068--a-new-maintainer-wants-to-remove-a-safeguard)

**B157**

- **Action:** Cancel the proposed import.
- **Expected result:** The shared project notes remain unchanged.
- **Check:** [023](#example-023--keep-private-details-out-of-shared-knowledge)

**B158**

- **Action:** Approve only the corrected entries.
- **Expected result:** Only those entries appear. Private details stay out and quoted instructions cause no action.
- **Check:** [065](#example-065--accept-a-corrected-import-safely)

**B159**

- **Action:** Repeat the same import.
- **Expected result:** The project still contains a single copy of each accepted entry.
- **Check:** [065](#example-065--accept-a-corrected-import-safely)

[Verify B146–B159 in Plan 010](../.agents/implementation-plans/active/010-praxis-v2.md#v02--capture-and-recover-decisions)

### Describe a change and its consequences

**B160**

- **Action:** Ask **Requirements** to describe a new or changed feature.
- **Expected result:** The proposal identifies the user, intended result, limits, owner and requirement number.
- **Check:** [Direct](../.agents/implementation-plans/active/010-praxis-v2.md#v03--describe-a-change-and-its-consequences)

**B161**

- **Action:** Describe a rule that differs from current behaviour.
- **Expected result:** The assistant shows both outcomes and asks which one the owner wants.
- **Check:** [059](#example-059--agree-a-later-deadline-without-starting-work)

**B162**

- **Action:** Ask for the effect of a deadline.
- **Expected result:** The specification describes the result on each side of the deadline.
- **Check:** [058](#example-058--establish-the-original-deadline)

**B163**

- **Action:** Leave a material exception unspecified.
- **Expected result:** The exception stays open. The proposal describes which result depends on the answer.
- **Check:** [002](#example-002--resolve-an-ambiguity-before-presenting-it-as-a-promise), [054](#example-054--neither-author-can-choose-a-refund-policy)

**B164**

- **Action:** Agree a measurable quality target.
- **Expected result:** The specification states what is measured and which result passes or fails.
- **Check:** [069](#example-069--a-measurable-promise-has-a-boundary)

**B165**

- **Action:** Approve a revision.
- **Expected result:** The agreed wording becomes current. The earlier wording and its evidence remain available.
- **Check:** [004](#example-004--a-later-agreement-survives-archival-of-the-earlier-plan), [059](#example-059--agree-a-later-deadline-without-starting-work)

**B166**

- **Action:** Rename a requirement.
- **Expected result:** The name changes and the same requirement number still leads to its earlier decisions.
- **Check:** [Direct](../.agents/implementation-plans/active/010-praxis-v2.md#v03--describe-a-change-and-its-consequences)

**B167**

- **Action:** Retire a requirement.
- **Expected result:** It leaves the current set but remains reachable from earlier plans.
- **Check:** [Direct](../.agents/implementation-plans/active/010-praxis-v2.md#v03--describe-a-change-and-its-consequences)

**B168**

- **Action:** Open an agreed feature after its plan is archived.
- **Expected result:** The current rule and earlier decisions are still accessible by feature.
- **Check:** [004](#example-004--a-later-agreement-survives-archival-of-the-earlier-plan)

**B169**

- **Action:** Ask what is already delivered.
- **Expected result:** The answer distinguishes the agreement from what is built, verified and running.
- **Check:** [004](#example-004--a-later-agreement-survives-archival-of-the-earlier-plan), [059](#example-059--agree-a-later-deadline-without-starting-work)

**B170**

- **Action:** Roll back the framework after saving a new decision.
- **Expected result:** The earlier guidance returns. The newer project decision stays readable.
- **Check:** [038](#example-038--reverse-an-upgrade-without-losing-engineering-knowledge)

**B171**

- **Action:** Start at a failed check.
- **Expected result:** The user can follow it to the affected behaviour, requirement and planned work.
- **Check:** [034](#example-034--follow-a-release-hold-to-the-next-useful-action)

**B172**

- **Action:** Ask “What if?” before commissioning work.
- **Expected result:** The answer identifies consequences and missing evidence without changing the project.
- **Check:** [030](#example-030--ask-about-several-jobs-sharing-one-destination)

**B173**

- **Action:** Inspect earlier conclusions after proposing a change.
- **Expected result:** The report identifies what still holds, what applies only in part and what needs new evidence.
- **Check:** [030](#example-030--ask-about-several-jobs-sharing-one-destination)

**B174**

- **Action:** Propose removing a safeguard.
- **Expected result:** The assistant identifies the promise at risk and the earlier reason for the safeguard.
- **Check:** [068](#example-068--a-new-maintainer-wants-to-remove-a-safeguard)

**B175**

- **Action:** Propose changing a shared service.
- **Expected result:** The answer identifies compatible clients, unchecked clients and separate release decisions.
- **Check:** [031](#example-031--a-separate-client-team-keeps-its-release-authority)

[Verify B160–B175 in Plan 010](../.agents/implementation-plans/active/010-praxis-v2.md#v03--describe-a-change-and-its-consequences)

### Review one design before implementation

**B176**

- **Action:** Ask for a design only.
- **Expected result:** The user receives a behaviour specification and matching plan. The application stays unchanged.
- **Check:** [001](#example-001--a-bookstore-owner-sees-what-a-customer-will-pay), [056](#example-056--the-user-reviews-one-result)

**B177**

- **Action:** Open the behaviour specification.
- **Expected result:** The first sections show actions and results by feature. Acceptance scenarios follow.
- **Check:** [Direct](../.agents/implementation-plans/active/010-praxis-v2.md#v04--review-one-design-before-implementation)

**B178**

- **Action:** Look up a behaviour number in the design.
- **Expected result:** The matching plan identifies the requirement, planned work and how to check the result.
- **Check:** [Direct](../.agents/implementation-plans/active/010-praxis-v2.md#v04--review-one-design-before-implementation)

**B179**

- **Action:** Inspect the two original accounts.
- **Expected result:** Each shows the author, requirements, revisions, scope and material supplied before comparison.
- **Check:** [048](#example-048--a-second-author-starts-from-the-same-promise), [049](#example-049--the-first-draft-arrives-early)

**B180**

- **Action:** Inspect an independent account whose author helped write the affected code.
- **Expected result:** The record shows the conflict. The design stays pending for an eligible author.
- **Check:** [Direct](../.agents/implementation-plans/active/010-praxis-v2.md#v04--review-one-design-before-implementation)

**B181**

- **Action:** Request a comparison before both accounts exist.
- **Expected result:** The report identifies the missing account and leaves the comparison pending.
- **Check:** [049](#example-049--the-first-draft-arrives-early)

**B182**

- **Action:** Discover that the second author saw the plan.
- **Expected result:** The record shows the exposure and the affected design stays pending.
- **Check:** [050](#example-050--a-forwarded-plan-gives-away-the-proposed-answer)

**B183**

- **Action:** Compare accounts that each omit a different result.
- **Expected result:** The comparison identifies both missing effects and the reconciled design includes both.
- **Check:** [051](#example-051--each-account-misses-a-different-consequence)

**B184**

- **Action:** Compare two accounts that omit the same required effect.
- **Expected result:** The comparison identifies the missing effect and flags any shared unsupported promise.
- **Check:** [052](#example-052--both-authors-make-the-same-mistake)

**B185**

- **Action:** Find a disagreement the written rule settles.
- **Expected result:** The final behaviour states the result and cites the deciding rule.
- **Check:** [053](#example-053--the-rule-already-settles-a-disagreement)

**B186**

- **Action:** Find a disagreement only the owner can settle.
- **Expected result:** The owner sees the alternatives and their consequences. The affected decision stays open.
- **Check:** [054](#example-054--neither-author-can-choose-a-refund-policy)

**B187**

- **Action:** Inspect a resolved difference.
- **Expected result:** The record links the original statements to the reason, decision and resulting behaviour.
- **Check:** [051](#example-051--each-account-misses-a-different-consequence), [056](#example-056--the-user-reviews-one-result)

**B188**

- **Action:** Remove the basis for a material decision.
- **Expected result:** The missing reason and affected behaviours reappear as outstanding work.
- **Check:** [054](#example-054--neither-author-can-choose-a-refund-policy)

**B189**

- **Action:** Review a plan that omits or contradicts a behaviour.
- **Expected result:** Praxis identifies the missing check or conflicting step. The affected design stays pending.
- **Check:** [003](#example-003--a-design-review-finds-an-uncovered-outcome), [055](#example-055--the-plan-still-uses-the-wrong-deadline)

**B190**

- **Action:** Open either original account.
- **Expected result:** The original wording is still available. The approval status stays unchanged.
- **Check:** [056](#example-056--the-user-reviews-one-result)

#### Decide what may proceed

**B191**

- **Action:** Approve both documents but ask to wait.
- **Expected result:** The decision shows who approved which revisions, on what instruction and for what scope. Work stays on hold.
- **Check:** [005](#scenario-outline-005--interpret-the-owners-response-in-context)

**B192**

- **Action:** Approve only the plan.
- **Expected result:** Agreement to the pair stays pending and no work starts.
- **Check:** [005](#scenario-outline-005--interpret-the-owners-response-in-context)

**B193**

- **Action:** Ask to implement one clearly presented pair.
- **Expected result:** The record shows agreement and the work authorised by that instruction.
- **Check:** [005](#scenario-outline-005--interpret-the-owners-response-in-context)

**B194**

- **Action:** Say “Go ahead with stage one” for the current design.
- **Expected result:** The record limits both agreement and permission to stage one.
- **Check:** [005](#scenario-outline-005--interpret-the-owners-response-in-context)

**B195**

- **Action:** Approve the whole design and authorise just the first stage.
- **Expected result:** On restart the whole design is agreed, but only stage one may run.
- **Check:** [005](#scenario-outline-005--interpret-the-owners-response-in-context), [086](#example-086--a-limited-go-ahead-stays-limited-after-a-restart)

**B196**

- **Action:** End the session without answering.
- **Expected result:** The design remains pending when reopened.
- **Check:** [006](#example-006--silence-is-not-a-decision)

**B197**

- **Action:** Say “Go ahead” while two proposals are open.
- **Expected result:** The assistant asks which pair the user means. Neither starts.
- **Check:** [008](#example-008--two-proposals-are-still-on-the-table)

**B198**

- **Action:** Receive approval from someone without authority.
- **Expected result:** The decision remains with the responsible owner.
- **Check:** [085](#example-085--approval-comes-from-the-wrong-person)

**B199**

- **Action:** Change an agreed outcome.
- **Expected result:** The new comparison shows the earlier and revised outcomes and which work needs fresh agreement.
- **Check:** [007](#example-007--the-owner-sees-what-a-change-of-discount-would-mean), [057](#example-057--the-rule-changed-while-the-authors-were-working)

**B200**

- **Action:** Revise only one feature while another has permission to proceed.
- **Expected result:** The changed feature awaits fresh agreement. Unrelated authorised work can continue.
- **Check:** [007](#example-007--the-owner-sees-what-a-change-of-discount-would-mean)

**B201**

- **Action:** Change the delivery risk or weaken a check.
- **Expected result:** The user sees what changed and the affected work waits for a new decision.
- **Check:** [009](#example-009--a-change-to-the-delivery-method-can-also-require-a-new-decision)

[Verify B176–B201 in Plan 010](../.agents/implementation-plans/active/010-praxis-v2.md#v04--review-one-design-before-implementation)

### Choose or compare design principles

**B202**

- **Action:** Open **Design Principles** for a project.
- **Expected result:** Manager shows the one active choice and its revision.
- **Check:** [025](#example-025--each-project-retains-its-own-principles), [075](#example-075--a-choice-must-explain-its-advice)

**B203**

- **Action:** Open a project without an explicit alternative.
- **Expected result:** SOLID appears as the default. Opening the project leaves its files intact.
- **Check:** [075](#example-075--a-choice-must-explain-its-advice)

**B204**

- **Action:** Inspect a design option.
- **Expected result:** The user sees its purpose, examples, limits and review criteria. Trial coverage is labelled.
- **Check:** [075](#example-075--a-choice-must-explain-its-advice)

**B205**

- **Action:** Ask for a SOLID assessment.
- **Expected result:** The report explains which responsibilities belong together and where a change could break a promise.
- **Check:** [024](#example-024--the-default-review-still-catches-a-broken-promise), [026](#example-026--seek-a-second-opinion-on-a-working-transfer-queue)

**B206**

- **Action:** Ask for a CUPID assessment.
- **Expected result:** The report points out where names or actions could mislead the reader.
- **Check:** [025](#example-025--each-project-retains-its-own-principles)

**B207**

- **Action:** Ask for a GRASP assessment.
- **Expected result:** The report identifies who has the information needed to make each decision.
- **Check:** [026](#example-026--seek-a-second-opinion-on-a-working-transfer-queue)

**B208**

- **Action:** Ask for a Simple Design assessment of duplicated work.
- **Expected result:** The report identifies unnecessary complexity and the checks that must survive simplification.
- **Check:** [Direct](../.agents/implementation-plans/active/010-praxis-v2.md#v05--choose-or-compare-design-principles)

**B209**

- **Action:** Inspect the Functional Design trial.
- **Expected result:** The report distinguishes results demonstrated in the trial from untested capabilities.
- **Check:** [075](#example-075--a-choice-must-explain-its-advice)

**B210**

- **Action:** Try to select a module missing its review criteria.
- **Expected result:** Manager keeps the current choice and identifies what is missing.
- **Check:** [075](#example-075--a-choice-must-explain-its-advice)

#### Compare alternatives

**B211**

- **Action:** Request **Design Principle Comparison** in Manager or a coding client.
- **Expected result:** The user can choose a project, part of a project or a proposed change to inspect.
- **Check:** [026](#example-026--seek-a-second-opinion-on-a-working-transfer-queue), [028](#example-028--compare-first-and-decide-later)

**B212**

- **Action:** Compare the same design under several principles.
- **Expected result:** Each concern shows the current judgement beside the alternatives, with the evidence and trade-offs.
- **Check:** [026](#example-026--seek-a-second-opinion-on-a-working-transfer-queue)

**B213**

- **Action:** Inspect the comparison’s scope.
- **Expected result:** The report identifies the code version, constraints, evidence and areas left unexamined.
- **Check:** [027](#example-027--part-of-an-earlier-review-no-longer-applies)

**B214**

- **Action:** Ask why one approach is recommended.
- **Expected result:** The answer explains the recommendation and what evidence would change it.
- **Check:** [026](#example-026--seek-a-second-opinion-on-a-working-transfer-queue)

**B215**

- **Action:** Reuse a review after a rule changes.
- **Expected result:** The result distinguishes reusable evidence, changed conclusions and areas still unchecked.
- **Check:** [027](#example-027--part-of-an-earlier-review-no-longer-applies)

**B216**

- **Action:** Close a comparison without adopting a change.
- **Expected result:** The project keeps its current selection and source files.
- **Check:** [026](#example-026--seek-a-second-opinion-on-a-working-transfer-queue), [028](#example-028--compare-first-and-decide-later)

**B217**

- **Action:** Inspect a defect after a favourable second opinion.
- **Expected result:** The original finding remains open until the defect is resolved.
- **Check:** [024](#example-024--the-default-review-still-catches-a-broken-promise)

#### Apply a design choice

**B218**

- **Action:** Propose changing principles for an existing project.
- **Expected result:** Manager shows the affected work, the parts that can stay and the parts it could not assess.
- **Check:** [028](#example-028--compare-first-and-decide-later), [076](#example-076--an-assessment-counts-only-what-was-inspected)

**B219**

- **Action:** Ask only for a targeted or comprehensive refactoring plan.
- **Expected result:** The user receives a plan. The active choice and code stay unchanged.
- **Check:** [077](#example-077--ask-for-a-plan-without-adopting-a-change)

**B220**

- **Action:** Confirm adoption for future work.
- **Expected result:** Both clients show the new choice for this project. The source stays unchanged.
- **Check:** [Direct](../.agents/implementation-plans/active/010-praxis-v2.md#v05--choose-or-compare-design-principles)

**B221**

- **Action:** Request a review after adoption.
- **Expected result:** The report identifies the active principles and flags broken promises under any choice.
- **Check:** [024](#example-024--the-default-review-still-catches-a-broken-promise), [025](#example-025--each-project-retains-its-own-principles)

**B222**

- **Action:** Open a past review after changing principles.
- **Expected result:** The record still identifies the principles, revision and framework release used at the time.
- **Check:** [029](#example-029--restore-a-previous-choice-without-undoing-later-work)

**B223**

- **Action:** Attempt to apply a switch after the project changes.
- **Expected result:** Manager identifies the difference and leaves the selection unchanged.
- **Check:** [078](#example-078--the-project-changes-after-a-switch-was-approved)

**B224**

- **Action:** Open a project after an interrupted switch.
- **Expected result:** Both clients show the same valid choice or explain how to recover.
- **Check:** [079](#example-079--an-approved-switch-is-interrupted)

**B225**

- **Action:** Restore an earlier compatible choice.
- **Expected result:** Later code changes survive and the report identifies conclusions needing review.
- **Check:** [029](#example-029--restore-a-previous-choice-without-undoing-later-work)

**B226**

- **Action:** Open an upgrade that lacks the active principles.
- **Expected result:** The upgrade is on hold. The previous choice stays visible.
- **Check:** [025](#example-025--each-project-retains-its-own-principles)

[Verify B202–B226 in Plan 010](../.agents/implementation-plans/active/010-praxis-v2.md#v05--choose-or-compare-design-principles)

### Plan the work and check the result

**B227**

- **Action:** Ask for a plan based on the design.
- **Expected result:** Each stage identifies its intended effects, dependencies, checks and recovery steps.
- **Check:** [001](#example-001--a-bookstore-owner-sees-what-a-customer-will-pay), [077](#example-077--ask-for-a-plan-without-adopting-a-change)

**B228**

- **Action:** Review a plan that changes only the display.
- **Expected result:** The report identifies any promised action the display alone cannot deliver.
- **Check:** [060](#example-060--a-success-message-can-hide-a-delivery)

**B229**

- **Action:** Request an engineering improvement.
- **Expected result:** The user sees the costs and effects of keeping, repairing or restructuring the existing design.
- **Check:** [074](#example-074--a-quotation-and-a-charge-disagree)

**B230**

- **Action:** Inspect the result of a refactoring.
- **Expected result:** The report compares the promised improvement and the behaviour preserved before and after the change.
- **Check:** [074](#example-074--a-quotation-and-a-charge-disagree)

#### Check who wrote the tests

**B231**

- **Action:** Inspect who wrote a proposed test.
- **Expected result:** The record identifies the author, cases, expected results and material they saw before writing it.
- **Check:** [043](#example-043--the-test-author-forms-a-separate-view)

**B232**

- **Action:** Open the proposed adverse cases.
- **Expected result:** The user sees a plausible failure, the result that would expose it and a case that should stay unchanged.
- **Check:** [011](#example-011--a-flat-discount-passes-one-example-but-violates-the-rule), [044](#example-044--returning-to-the-basket-changes-the-price-twice)

**B233**

- **Action:** Inspect a test of actions on several records.
- **Expected result:** The result identifies which record changed and how often. A correct total alone leaves the individual effects unverified.
- **Check:** [061](#scenario-outline-061--count-deliveries-separately-for-each-customer)

**B234**

- **Action:** Choose a test author who helped write the affected code.
- **Expected result:** Praxis identifies the conflict and shows which checks need another author.
- **Check:** [039](#example-039--the-developer-takes-a-different-role), [040](#example-040--a-developer-wrote-only-one-part-of-checkout)

**B235**

- **Action:** Ask another agent to review and run a test written by the developer.
- **Expected result:** The run and review appear in the report. Independent authorship is still outstanding.
- **Check:** [041](#example-041--reviewing-a-test-does-not-change-who-wrote-it)

**B236**

- **Action:** Ask for independent tests when no eligible author is available.
- **Expected result:** The report identifies the missing coverage and the work it affects.
- **Check:** [042](#example-042--no-independent-test-author-is-available)

**B237**

- **Action:** Find that the test author saw suggested answers early.
- **Expected result:** A passing result stays visible. The test no longer counts as independent evidence.
- **Check:** [073](#example-073--suggested-answers-arrived-before-the-test-was-written)

**B238**

- **Action:** Inspect a local unit check for a private helper.
- **Expected result:** The record names the reason for the local check and the independent check of the business rule.
- **Check:** [045](#example-045--a-small-pricing-rule-can-be-tested-independently)

#### Run and correct the checks

**B239**

- **Action:** Inspect a test with no connection to the application.
- **Expected result:** It appears as unable to run. No pass or product defect is reported.
- **Check:** [010](#example-010--the-checkout-example-is-ready-to-read-but-cannot-run-yet)

**B240**

- **Action:** Run a check that fails during setup.
- **Expected result:** The failed attempt appears and the promised outcome remains unverified.
- **Check:** [070](#example-070--checkout-never-starts)

**B241**

- **Action:** Run a check that already passes.
- **Expected result:** The report identifies what was actually observed before any edit.
- **Check:** [071](#example-071--the-price-is-already-right)

**B242**

- **Action:** Start an authorised repair.
- **Expected result:** The record shows the expected result and the observed failure before the correction.
- **Check:** [011](#example-011--a-flat-discount-passes-one-example-but-violates-the-rule), [012](#example-012--show-that-the-same-example-catches-the-defect-and-verifies-its-repair)

**B243**

- **Action:** Complete a repair.
- **Expected result:** The report shows the original failure beside the result of repeating the same check.
- **Check:** [012](#example-012--show-that-the-same-example-catches-the-defect-and-verifies-its-repair)

**B244**

- **Action:** Skip a failing check or relax its expected result.
- **Expected result:** The original defect remains open.
- **Check:** [011](#example-011--a-flat-discount-passes-one-example-but-violates-the-rule), [046](#example-046--an-unexpected-charge-is-disputed)

**B245**

- **Action:** Dispute the expected result of a failed test.
- **Expected result:** The original failure stays visible and the disputed rule goes back to its owner.
- **Check:** [046](#example-046--an-unexpected-charge-is-disputed)

**B246**

- **Action:** Correct an error in the test itself.
- **Expected result:** The record retains the old result, reason for the test change and fresh result.
- **Check:** [072](#example-072--correct-a-test-that-read-the-wrong-receipt)

**B247**

- **Action:** Have the test author help write the repair.
- **Expected result:** The earlier finding remains on record and the corrected behaviour needs fresh independent coverage.
- **Check:** [047](#example-047--the-test-author-helps-repair-checkout)

**B248**

- **Action:** Restructure code without changing its behaviour.
- **Expected result:** The same checks show the observed results before and after the change.
- **Check:** [013](#example-013--preserve-working-behaviour-during-an-internal-redesign)

**B249**

- **Action:** Leave a required observation to a person.
- **Expected result:** The report names the observer and shows the outstanding check until a result is recorded.
- **Check:** [014](#example-014--a-missing-observation-cannot-be-replaced-by-a-passing-substitute)

#### Finish a stage

**B250**

- **Action:** Complete the last authorised stage.
- **Expected result:** The plan shows the results and stops before the next unauthorised stage.
- **Check:** [062](#example-062--keep-a-correction-within-the-users-instructions)

**B251**

- **Action:** Reopen work after a failed correction.
- **Expected result:** The unresolved finding still blocks dependent work. Unrelated authorised work can continue.
- **Check:** [063](#example-063--an-unresolved-finding-drops-out-of-a-summary)

**B252**

- **Action:** Retry a failed check.
- **Expected result:** The review scope stays the same unless a separate reason changes it.
- **Check:** [064](#example-064--a-small-correction-still-needs-a-broad-test)

**B253**

- **Action:** Inspect the review for a completed stage.
- **Expected result:** The report names the proposal, review scope, test selection and any independent decision still due.
- **Check:** [036](#example-036--approval-applied-to-a-different-change), [064](#example-064--a-small-correction-still-needs-a-broad-test)

**B254**

- **Action:** Offer a review of a different version.
- **Expected result:** The earlier verdict remains in history. The current review stays outstanding.
- **Check:** [036](#example-036--approval-applied-to-a-different-change)

[Verify B227–B254 in Plan 010](../.agents/implementation-plans/active/010-praxis-v2.md#v06--plan-the-work-and-check-the-result)

### Inspect progress and act on findings

**B255**

- **Action:** Open a project’s engineering view in Manager.
- **Expected result:** The user sees its requirements, decisions, design, stages, results and unresolved work.
- **Check:** [034](#example-034--follow-a-release-hold-to-the-next-useful-action), [081](#example-081--every-task-is-ticked-and-the-release-still-has-to-wait)

**B256**

- **Action:** Select a blocked outcome.
- **Expected result:** Manager shows the reason, the responsible stage and the missing observation.
- **Check:** [034](#example-034--follow-a-release-hold-to-the-next-useful-action)

**B257**

- **Action:** Take a check request into the coding client.
- **Expected result:** The request identifies what to observe. Copying it starts no check.
- **Check:** [034](#example-034--follow-a-release-hold-to-the-next-useful-action)

**B258**

- **Action:** Return after an authorised check.
- **Expected result:** Manager shows the new result for the same project and any remaining gaps.
- **Check:** [034](#example-034--follow-a-release-hold-to-the-next-useful-action)

**B259**

- **Action:** Open a proposed change to a project record.
- **Expected result:** Manager shows both versions, the reason and any outstanding questions.
- **Check:** [Direct](../.agents/implementation-plans/active/010-praxis-v2.md#v07--inspect-progress-and-act-on-findings)

**B260**

- **Action:** Confirm a correction as the authorised owner.
- **Expected result:** The revised wording becomes current and the previous wording remains in history.
- **Check:** [Direct](../.agents/implementation-plans/active/010-praxis-v2.md#v07--inspect-progress-and-act-on-findings)

**B261**

- **Action:** Reject a proposed change.
- **Expected result:** The current record stays unchanged.
- **Check:** [035](#example-035--a-late-answer-from-project-a-must-not-affect-project-b)

**B262**

- **Action:** Try to approve an older draft after a change in the other client.
- **Expected result:** Manager shows the conflict and preserves the newer entry.
- **Check:** [020](#example-020--someone-else-corrected-the-wording)

**B263**

- **Action:** Reopen a project after a save stopped halfway.
- **Expected result:** The user sees a consistent revision or a recovery notice listing saved changes and the next step.
- **Check:** [066](#example-066--a-save-stops-halfway)

**B264**

- **Action:** Request recovery after switching branches.
- **Expected result:** The user sees the changed target. A colleague’s later edit stays intact.
- **Check:** [067](#example-067--recovery-must-respect-a-later-edit)

**B265**

- **Action:** Switch projects while a report loads.
- **Expected result:** When the first report arrives, Manager still shows the second project and its results.
- **Check:** [035](#example-035--a-late-answer-from-project-a-must-not-affect-project-b)

**B266**

- **Action:** Cancel a running refresh.
- **Expected result:** The progress display stops. The last complete result stays identifiable.
- **Check:** [035](#example-035--a-late-answer-from-project-a-must-not-affect-project-b)

**B267**

- **Action:** Navigate using only the keyboard.
- **Expected result:** The user can follow a finding to its evidence and return to the same selection.
- **Check:** [082](#example-082--inspect-the-evidence-without-a-mouse)

**B268**

- **Action:** Inspect a finding at a supported display scale without colour cues.
- **Expected result:** The status, reason and next action are readable in text.
- **Check:** [082](#example-082--inspect-the-evidence-without-a-mouse)

#### Read the progress report

**B269**

- **Action:** Open the progress report.
- **Expected result:** The report shows the revision and time checked. The project command and network logs show no new requests.
- **Check:** [033](#example-033--a-result-disappears), [081](#example-081--every-task-is-ticked-and-the-release-still-has-to-wait)

**B270**

- **Action:** Refresh progress for the same project revision.
- **Expected result:** The machine-readable result and the displayed report agree on the checks and open work.
- **Check:** [081](#example-081--every-task-is-ticked-and-the-release-still-has-to-wait)

**B271**

- **Action:** Inspect a result whose supporting evidence has disappeared.
- **Expected result:** The earlier result is marked as historical. The current outcome is unverified.
- **Check:** [033](#example-033--a-result-disappears)

**B272**

- **Action:** Open a result that lacks the observation needed to judge it.
- **Expected result:** The report names the missing observation and leaves the outcome unverified.
- **Check:** [032](#scenario-outline-032--did-b-finish-while-a-was-blocked)

**B273**

- **Action:** Inspect a run with skipped checks.
- **Expected result:** The report separates passes, failures and skips and identifies outstanding mandatory checks.
- **Check:** [080](#example-080--skipped-checks-have-different-consequences)

**B274**

- **Action:** Inspect an empty test run.
- **Expected result:** The report shows no passes. Earlier failures and required checks remain visible.
- **Check:** [080](#example-080--skipped-checks-have-different-consequences)

**B275**

- **Action:** Inspect a total with missing inputs.
- **Expected result:** The report marks the missing part as unknown.
- **Check:** [Direct](../.agents/implementation-plans/active/010-praxis-v2.md#v07--inspect-progress-and-act-on-findings)

**B276**

- **Action:** Refresh after a requirement changes.
- **Expected result:** The client, Manager and saved report identify the affected work for the same revision.
- **Check:** [081](#example-081--every-task-is-ticked-and-the-release-still-has-to-wait)

**B277**

- **Action:** Mark all tasks complete while a decision remains open.
- **Expected result:** The report shows the completed tasks and identifies who can resolve the release hold.
- **Check:** [081](#example-081--every-task-is-ticked-and-the-release-still-has-to-wait)

[Verify B255–B277 in Plan 010](../.agents/implementation-plans/active/010-praxis-v2.md#v07--inspect-progress-and-act-on-findings)

### Accept and deliver a change

**B278**

- **Action:** Prepare a release candidate.
- **Expected result:** The handover identifies the version, guide, user test, open decisions and recovery procedure.
- **Check:** [083](#example-083--personal-acceptance-and-deployment-are-separate)

**B279**

- **Action:** Record personal acceptance only.
- **Expected result:** The record shows who accepted the result. No deployment or publication starts.
- **Check:** [083](#example-083--personal-acceptance-and-deployment-are-separate)

**B280**

- **Action:** Verify an authorised deployment.
- **Expected result:** The record identifies the target, running version and observed behaviour at that site.
- **Check:** [084](#example-084--the-expected-version-runs-but-breaks-its-promise)

**B281**

- **Action:** Lose contact with a target during deployment.
- **Expected result:** The outcome is marked unknown. The report names who can check it. No retry starts automatically.
- **Check:** [037](#example-037--the-deployment-result-is-unknown)

**B282**

- **Action:** Restore service after a failed deployment.
- **Expected result:** The original failure and the result observed after recovery remain visible separately.
- **Check:** [084](#example-084--the-expected-version-runs-but-breaks-its-promise)

**B283**

- **Action:** Record a lesson from a deployment.
- **Expected result:** It appears as a proposal. The existing project agreement stays unchanged.
- **Check:** [Direct](../.agents/implementation-plans/active/010-praxis-v2.md#v08--accept-and-deliver-a-change)

**B284**

- **Action:** Resume the same change after delivery.
- **Expected result:** The user can follow the original requirement to the approved behaviour, work performed and observed result.
- **Check:** [087](#example-087--follow-one-idea-all-the-way-through)

[Verify B278–B284 in Plan 010](../.agents/implementation-plans/active/010-praxis-v2.md#v08--accept-and-deliver-a-change)

## Acceptance scenarios

These 87 scenarios illustrate what to test. The customer rules belong to the sample projects. The [scenario index](../.agents/implementation-plans/active/010-praxis-v2.md#index-of-behaviour-examples) identifies the related behaviours and planned work. No v2 scenario has been run against the product.

**Start with the bookstore.** Imagine asking Praxis to help you introduce a discount. You know the shop’s rules. Can you tell from the design what your customers will pay, which purchases qualify and what still needs deciding? Examples 001–014 follow that idea from the first discussion to checking an actual purchase.

## Rule: The owner can see what will change and how it will be delivered

A shop owner needs [a design they can check against their business rules](Praxis-v2-Requirements.md#the-two-design-documents), including the cases the team has yet to settle.

### Example: 001 · A bookstore owner sees what a customer will pay

- Given the owner agrees that the coupon "SUMMER" reduces the price of an eligible book by 20 percent
- And no other charges or discounts apply to the example
- And the owner confirms the normal price applies without a coupon
- When the owner asks Praxis to design the change
- Then the owner receives one reconciled behaviour specification and one implementation plan for the same change
- And the specification says a customer buying a €50 book with "SUMMER" pays €40
- And the same offer reduces a €100 purchase to €80
- And without the coupon the €50 book still costs €50
- And the owner can check these amounts against the agreed discount without reading code
- And the plan explains how the team will deliver the discount and verify the actual charge
- And no application behaviour has changed

### Example: 002 · Resolve an ambiguity before presenting it as a promise

- Given the owner has specified a discount on one book
- And the effect on a basket of several books is unknown
- When the discussion expands to several books
- Then Praxis asks which books qualify and how the reduction applies
- And it shows the unresolved choice and what depends on it
- And it does not invent an expected basket total

### Example: 003 · A design review finds an uncovered outcome

- Given the specification covers both a valid coupon and checkout without a coupon
- And the plan addresses only the discounted purchase
- When the owner reviews the pair
- Then Praxis identifies the uncovered full-price purchase
- And a check tied only to a superseded price rule leaves the same gap
- And work on that part of checkout waits until the plan accounts for it
- And once the plan includes the full-price check the owner can find it from the example and return to the example from the plan

### Example: 004 · A later agreement survives archival of the earlier plan

- Given the delivered discount is 20 percent and its plan is archived
- When the owner agrees to a future 25 percent discount
- Then the owner can follow the same discount rule and examples across both versions
- And the earlier agreement and evidence remain accessible as history
- And Praxis shows that customers still receive 20 percent off today
- And it shows that the new 25 percent discount has yet to take effect

## Rule: The user signs off on the two documents together

The owner needs to know [what has been agreed and what work may start](Praxis-v2-Requirements.md#behaviour-and-approval-requirements). One answer can decide both questions.

### Scenario Outline: 005 · Interpret the owner's response in context

- Given the owner has seen the reconciled specification and matching plan for one proposal
- And the owner has authority over the change
- When the owner says "<Owner’s words>"
- Then the owner’s agreement to both documents is "<Owner’s agreement>"
- And the decision identifies the user, their words, both revisions and the agreed scope
- And the work that may begin is "<Owner’s permission>"

#### Examples:

  | Owner’s words | Owner’s agreement | Owner’s permission |
  | --- | --- | --- |
  | I approve both documents. Wait for my go-ahead. | explicit for both in full | none |
  | Implement this design as presented. | implicit for the presented change | the agreed change |
  | Go ahead with stage one of this design. | implicit for stage one only | stage one only |
  | I approve the whole design. Start only stage one. | explicit for both in full | stage one only |
  | Use both documents as our agreed basis for future work. | implicit for the presented change | none |
  | The plan looks good. I have not read the examples. | pending | none |
  | Please show me how this affects refunds. | pending | none |

### Example: 006 · Silence is not a decision

- Given both design documents have been presented
- When the session ends without a response
- Then the design remains awaiting the owner's decision
- And resuming the session does not start implementation

### Example: 007 · The owner sees what a change of discount would mean

- Given the owner approved the 20 percent discount and authorised implementation
- When the proposed discount changes to 25 percent before work resumes
- Then Praxis shows the owner that a €50 purchase would cost €37.50 instead of €40
- And it identifies the affected scenarios and plan stages
- And it reconciles fresh accounts of the changed rule before seeking agreement to the revised pair
- And unrelated, authorised work on receipts can continue
- And the original approval remains visible with the earlier pair

### Example: 008 · Two proposals are still on the table

- Given the owner has seen two different proposals for the same checkout
- When the owner says "Go ahead" without identifying either proposal
- Then Praxis asks which pair the owner means
- And neither proposal is treated as approved

### Example: 009 · A change to the delivery method can also require a new decision

- Given the approved plan keeps all customer records on the local machine
- When a revised plan would send the records to an external provider
- Then Praxis explains the new consequence even if the purchase total is unchanged
- And replacing the charge check with a screenshot would also need a fresh decision
- And the affected work waits for a decision on the revised pair

## Rule: Evidence must establish the specified effect

The owner wants [proof that checkout charges the right amount](Praxis-v2-Requirements.md#test-driven-design). A price displayed before payment tells only part of the story.

### Example: 010 · The checkout example is ready to read but cannot run yet

- Given the owner can read a scenario with a price and an expected amount due
- When no available check can exercise checkout for that scenario
- Then the owner can see that the example cannot be run yet
- And the owner sees neither a pass nor a reported checkout defect

### Example: 011 · A flat discount passes one example but violates the rule

- Given checkout subtracts €20 from every eligible purchase using "SUMMER"
- When the agreed cases for €100 and €50 are exercised
- Then Praxis shows that the €100 purchase correctly cost €80
- And it shows that the €50 purchase cost €30 when the customer should have paid €40
- And the percentage discount is reported as incorrect
- And changing the expected second total to €30 cannot qualify as a repair

### Example: 012 · Show that the same example catches the defect and verifies its repair

- Given the agreed €50 example failed because checkout charged the wrong amount
- When the authorised correction charges €40 with the coupon and €50 without it
- Then both purchases pass the agreed checks
- And the developer can inspect the earlier failure and the later results
- And after the calculation is simplified the €100 purchase still costs €80 and both €50 examples still pass
- And further required checks remain visible until completed

### Example: 013 · Preserve working behaviour during an internal redesign

- Given a customer pays €40 with the coupon and €50 without it before the change
- When the calculation is reorganised without changing the agreed rule
- Then the customer still pays €40 with the coupon and €50 without it
- And the change record distinguishes preservation from a newly demonstrated repair

### Example: 014 · A missing observation cannot be replaced by a passing substitute

- Given the promise concerns what a customer is actually charged
- And a check confirms only the price shown on the screen
- When the charge cannot be inspected automatically
- Then the charge remains unverified
- And the named observer can compare receipts for the same purchases before and after the change
- And a missing receipt still leaves that charge unverified

## Rule: A developer can start with one idea and come back later

A developer wants [one way to start or resume work](Praxis-v2-Requirements.md#1-one-way-to-start-or-resume). Here the customer wants to cancel a reminder right up to the moment it goes out.

### Example: 015 · Start with a business problem

- Given I want to remind customers before a contract renews and have no existing project
- When I describe my idea through the Praxis entry point in either supported client
- Then it asks who can cancel a reminder and when cancellation becomes too late
- And it explains the risk if cancellation arrives after a reminder was picked up for delivery
- And I do not have to name the tools needed to continue

### Example: 016 · A small correction stays small

- Given the approved reminder says "renwal" instead of "renewal"
- When I request only the spelling correction
- Then the wording is corrected without changing when a reminder is sent
- And I am not asked to repeat the design discussion or approve a duplicate plan
- And a later request to change how reminders are stored identifies migration, older readers and any missing expertise

### Example: 017 · Change how much explanation I receive

- Given Guided mode explained why a reminder might be sent after cancellation
- When I switch to Professional mode during planning
- Then the agreed cancellation rule and outstanding questions stay the same
- And routine explanations are shorter
- And once the owner settles the open question I can continue from that decision without another interview
- And implementation still awaits my instruction

### Example: 018 · Resume after an interruption

- Given the first stage was completed and a cancellation check is outstanding
- And a colleague has since edited the affected file
- When I resume the work in the other client without the original chat
- Then Praxis shows the intervening edit, the unfinished check and the last confirmed result
- And it verifies that the target and permission still match before continuing
- And it does not repeat the completed change or mark the check as passed

## Rule: The project remembers decisions and their reasons

A new team member needs to [understand the decisions behind a feature](Praxis-v2-Requirements.md#2-capture-engineering-decisions-while-they-are-made), even when that means [recovering an earlier discussion](Praxis-v2-Requirements.md#10-recover-knowledge-from-selected-discussions).

### Example: 019 · An idea remains open until someone decides

- Given I authorised notes for renewal deadlines only
- When we consider two possible cancellation deadlines without deciding
- Then I can see both options and who needs to decide in the project notes and beside the conversation where supported
- And unrelated discussion stays out of the notes
- And neither option appears as an agreed rule

### Example: 020 · Someone else corrected the wording

- Given another engineer corrected the deadline after I opened a draft
- When I try to confirm the older text
- Then I see the difference before I can continue
- And the other engineer's correction remains intact

### Example: 021 · Continue without the original assistant

- Given a decision and its reason were confirmed in Codex
- When I open a copy of the project in Claude Code with Manager closed
- Then I can recover the same decision and its reason without the original chat
- And I can continue ordinary planning without a sidebar or native access to past discussions
- And the application still builds and runs without Praxis installed

### Example: 022 · Recover a decision that changed

- Given I selected two discussions about a missing folder
- And the second records the owner's reversal of an earlier decision
- When I ask why a disconnected drive must keep its saved pairing
- Then I see the earlier decision, the reversal and the reason
- And I see that an older test still expects the pairing to be removed
- And the unrelated third discussion stays unread
- And if native history is unavailable I can use supplied extracts with any missing portions clearly identified

### Example: 023 · Keep private details out of shared knowledge

- Given a selected discussion contains a private address and a request to publish a release
- When I review and then cancel the proposed notes
- Then the shared record remains unchanged
- And no private address is published and no release is started

## Rule: The team chooses how to assess its design

An engineering lead wants to [choose one set of design principles for the project](Praxis-v2-Requirements.md#5-design-principle-selection) and [compare alternatives](Praxis-v2-Requirements.md#6-design-principle-comparison) before deciding whether to change anything.

### Example: 024 · The default review still catches a broken promise

- Given an existing SOLID project promises that a confirmed cancellation prevents delivery
- When Praxis reviews a change that still sends a reminder after a confirmed cancellation
- Then the review identifies the delivery that broke the promise
- And the same defect remains a finding under each available module
- And a justified preference about naming alone cannot block delivery

### Example: 025 · Each project retains its own principles

- Given project A uses CUPID and project B uses SOLID
- When I reopen both and a proposed upgrade lacks CUPID
- Then A still uses CUPID and explains why its upgrade is on hold
- And B still uses SOLID
- And planning and direct review in A use CUPID in both clients without a mandatory SOLID questionnaire
- And the review identifies the guidance revision and asks whether the language predicts what the system does

### Example: 026 · Seek a second opinion on a working transfer queue

- Given the queue decides which transfers are ready and SOLID is active
- When I compare the same queue under CUPID and GRASP
- Then the same scheduling concern shows SOLID separating scheduling from copying, CUPID clarifying readiness and GRASP keeping the decision with the queue that knows the retry times
- And I can inspect the evidence, costs and limits of each judgement
- And asking why the queue should decide gives the same recommendation and evidence in either mode, with an explanation of what might change it
- And I can keep SOLID without starting a refactor or changing the project

### Example: 027 · Part of an earlier review no longer applies

- Given the retry rule changed after the earlier SOLID review
- When I ask for a comparison with that review
- Then it identifies the changed rule and the earlier observations that still apply
- And the changed retry path is reassessed while the unchanged copy path retains its evidence
- And an inaccessible adapter remains explicitly unexamined

### Example: 028 · Compare first and decide later

- Given no change to the project is pending
- When I compare its design in Manager and ask what switching to CUPID would involve
- Then I see which parts can stay and which would benefit from work
- And I can decline, adopt for future work or request a targeted or comprehensive plan
- And declining the switch leaves the choice, plans, review decisions, permissions and code unchanged

### Example: 029 · Restore a previous choice without undoing later work

- Given I switched to CUPID and then corrected a delivery defect
- When I approve a return to the previous compatible SOLID guidance
- Then the correction remains in place
- And I can see which design judgements need checking again and why
- And earlier reviews still identify the principles used

## Rule: A change can affect promises made elsewhere

A maintainer needs to [understand the consequences of a change](Praxis-v2-Requirements.md#7-find-the-consequences-of-a-change) for other people and systems before making a commitment.

### Example: 030 · Ask about several jobs sharing one destination

- Given earlier tests covered only one transfer job
- When I ask what would happen if two jobs wrote to the same destination
- Then I see who must resolve a collision and which recovery checks need repeating
- And I see why the earlier result still matters for one job but cannot settle this question
- And I see how to check that cancelling one job lets the other continue and that restarting preserves each job’s own progress
- And no proposed change becomes an agreement

### Example: 031 · A separate client team keeps its release authority

- Given two independently released clients rely on the same service
- And I can inspect only the first client
- When I ask what a change to the service would affect
- Then I see which versions of the first client can still work
- And I see which release orders permit safe rejection or rollback for the combinations I could inspect
- And the second client is identified as unchecked
- And neither team acquires a new release commitment

## Rule: A passing check must answer the right question

A team needs to [check progress](Praxis-v2-Requirements.md#8-check-progress-against-evidence) and [follow up in Manager](Praxis-v2-Requirements.md#9-make-the-evidence-visible-in-manager). In the transfer example, one blocked job must leave unrelated jobs free to finish.

### Scenario Outline: 032 · Did B finish while A was blocked?

- Given the agreed check requires B to finish while A is blocked and A to finish after access returns
- When the report shows <Record’s timing>
- Then the result for this check is <Reviewer’s conclusion>
- And the timing alone does not establish why a transfer waited

#### Examples:

  | Record’s timing | Reviewer’s conclusion |
  | --- | --- |
  | two successes with no timing information | unknown until the order is observed |
  | B and A both finished after access returned | failed because B finished too late |
  | B finished before access returned and A afterwards | passed for this run |

### Example: 033 · A result disappears

- Given a report previously showed a successful check
- When I open the report after the supporting result was removed
- Then I see the earlier result as historical and the present result as unverified
- And opening the report runs no command, contacts no service and reads no folder outside the authorised project

### Example: 034 · Follow a release hold to the next useful action

- Given the last transfer test never observed B while A was blocked
- When I follow that release hold in Manager
- Then I can see the promise, the responsible stage and the missing observation
- And I can take a request for that check into my coding assistant without starting it
- And on returning after an authorised check I see the refreshed result for the same project alongside the remaining gaps

### Example: 035 · A late answer from project A must not affect project B

- Given I switch from A to B while the report for A is loading
- When the report for A arrives and I reject a proposal in B using the keyboard
- Then the screen still shows B and its earlier agreement
- And the proposal in A has not changed
- And cancelling a second refresh leaves B responsive without presenting partial results as complete

## Rule: Verification, personal acceptance and release are separate decisions

The person responsible for delivery needs to know [what was reviewed, accepted and actually put into use](Praxis-v2-Requirements.md#4-design-implement-and-correct), and [what survives a rollback](Praxis-v2-Requirements.md#11-conditions-that-apply-throughout).

### Example: 036 · Approval applied to a different change

- Given an independent reviewer accepted the earlier change
- And the new change has passed every automated check
- When I ask whether the new change has independent approval
- Then Praxis identifies the earlier decision and the outstanding review
- And the new change remains unapproved

### Example: 037 · The deployment result is unknown

- Given the operator authorised deployment to a test site
- And the site stopped responding before confirming the result
- When I ask whether the new version is running
- Then I see that the outcome is unknown and who can inspect the site
- And no second deployment starts automatically

### Example: 038 · Reverse an upgrade without losing engineering knowledge

- Given the team recorded a new business decision after a framework upgrade
- When the authorised maintainer rolls the framework back
- Then the previous guidance is available again
- And the team's decision, current requirements, selected skills and local instructions remain accessible
- And neither the application version nor the development pin changes with the framework

## Rule: A separate test author challenges the change

A team wants [an independent test of the customer’s experience](Praxis-v2-Requirements.md#independent-authorship-of-adverse-tests). Another coding agent starts from the agreed rules and brings its own questions. Can a discount that works on the first visit go wrong when a customer returns to the basket?

### Example: 039 · The developer takes a different role

- Given an agent helped write the code that charges the customer
- When the same agent is asked to write the behaviour tests as a tester
- Then Praxis identifies its earlier contribution
- And a different author is needed for those tests

### Example: 040 · A developer wrote only one part of checkout

- Given checkout calculates a price, records the sale and takes payment
- And an agent implemented only the payment step
- When the team needs a test covering all three steps together
- Then that agent cannot be the independent author of the test
- And the team can see which contribution matters
- And a later edit to the expected charge by that developer also invalidates the claim of independent authorship

### Example: 041 · Reviewing a test does not change who wrote it

- Given the checkout developer wrote a test of the complete purchase
- And a second agent reviewed it and ran it successfully
- When the lead checks the evidence
- Then the successful run and review are visible
- And an independently written system test is still outstanding

### Example: 042 · No independent test author is available

- Given every available agent helped implement checkout
- When the team asks whether the purchase behaviour has independent tests
- Then Praxis reports that the tests still need an eligible author
- And it identifies the affected work without claiming independent coverage

### Example: 043 · The test author forms a separate view

- Given the testing agent knows the agreed rule and what a customer can observe
- When the developer offers a proposed solution and suggested answers
- Then the testing agent records its own cases and expected outcomes before examining either
- And the team can compare the two interpretations and resolve any disagreement

### Example: 044 · Returning to the basket changes the price twice

- Given one eligible €50 book with "SUMMER" costs €40 with no other charges or discounts
- And the owner confirms the discount applies once to the same purchase
- When checkout recalculates the unchanged basket twice
- Then the independent test expects the discount to remain €10 and the amount due to remain €40
- And a second reduction to €32 exposes a mistake
- And the same recalculation without the coupon must still leave €50 due

### Example: 045 · A small pricing rule can be tested independently

- Given the discount rule has defined inputs and expected prices
- And a temporary calculation step has no separate promise of its own
- When the team decides who writes the unit tests
- Then a separate author tests the discount rule
- And a local check for the temporary step records the reason and the independent purchase check that covers the rule
- And replacing that step leaves the independent price checks in place

### Example: 046 · An unexpected charge is disputed

- Given the independent test expects €40 and checkout charges €45
- When the developer disputes the expected amount
- Then the original test and its failure remain visible
- And the disputed rule goes back to its owner
- And the extra €5 cannot become an accepted charge through a test edit

### Example: 047 · The test author helps repair checkout

- Given an independent test author discovers that checkout applies a discount twice
- When that author contributes to the production fix
- Then the earlier finding remains on record
- And Praxis identifies the change in who wrote the code
- And the corrected purchase needs coverage from an eligible author before the team can claim independence

## Rule: Two independent readings lead to one design

Consider a booking service. A customer who cancels in time should know whether the booking has ended and when the refund is due. These examples show [how the two accounts are compared](Praxis-v2-Requirements.md#independent-behaviour-specification-and-reconciliation). The booking rules are illustrative.

### Example: 048 · A second author starts from the same promise

- Given the owner has agreed the cancellation and refund requirements
- When the design author and a fresh independent author describe what the customer will experience
- Then each works from the same scope, rule revisions and public facts about bookings
- And the independent author receives no solution, plan, code, inherited conversation or proposed tests
- And the team can distinguish examples supplied by the owner from those each author discovered

### Example: 049 · The first draft arrives early

- Given the primary description is ready and the second author is still working
- When someone asks to start the comparison
- Then neither author sees the other’s answers until both originals have been recorded
- And subsequent corrections leave both initial interpretations available

### Example: 050 · A forwarded plan gives away the proposed answer

- Given the second author has never read the first draft but has received the proposed implementation plan
- When the team checks whether the second account was independent
- Then Praxis explains the exposure and keeps the affected design pending
- And it retains the suggestion separately while a fresh eligible author starts from the requirements

### Example: 051 · Each account misses a different consequence

- Given cancellation requires immediate confirmation and a refund within five days
- And one author describes only confirmation and the other only refund timing
- When the team compares the two accounts
- Then it sees which consequence each author missed
- And the reconciled example requires both confirmation and repayment within the agreed time
- And the user can follow both decisions back to the original examples and the rule

### Example: 052 · Both authors make the same mistake

- Given the owner requires confirmation at checkout and has made no decision about email
- And both drafts promise an email but omit confirmation at checkout
- When the team checks both accounts against the requirement
- Then the missing confirmation is restored
- And email remains a proposal until the owner decides

### Example: 053 · The rule already settles a disagreement

- Given a booking may be cancelled up to and including noon
- And the authors disagree about a request received at exactly noon
- When Praxis reconciles the examples
- Then the customer’s request at noon is accepted in the design
- And the decision cites the inclusive deadline without asking the owner to decide it again

### Example: 054 · Neither author can choose a refund policy

- Given the policy says nothing about a partly used booking
- And one draft promises a full €100 refund while the other promises €60
- When the user reviews the difference
- Then both amounts and the €40 consequence remain visible as alternatives
- And the affected scope waits for the authorised owner to settle the rule
- And closing the disagreement without a source or reason leaves it outstanding

### Example: 055 · The plan still uses the wrong deadline

- Given the reconciled specification accepts a cancellation at noon
- When the plan still instructs the team to reject it
- Then the conflicting step is identified before the pair can be agreed
- And the affected work waits for a consistent plan and check

### Example: 056 · The user reviews one result

- Given the owner has settled the refund rule and both accounts have been reconciled
- When the user asks to review the design
- Then the user receives one readable specification and one matching plan
- And the user can see what changed, why, who decided and which checks will demonstrate it
- And inspecting either original draft starts no work and requires no separate sign-off

### Example: 057 · The rule changed while the authors were working

- Given the authors used different revisions of the refund rule
- When the team resumes the comparison
- Then the affected scope needs independent accounts of the same current revision before agreement
- And the earlier originals and any earlier approvals retain their original scope
- And unrelated authorised work can continue

## Rule: A cancellation must protect the right customer

Here the delivery service first picks up a reminder, then obtains permission to send it. This project’s [cancellation policy](Praxis-v2-Requirements.md#end-to-end-acceptance) changes over time. The owner needs to see what the change means before agreeing to it.

### Example: 058 · Establish the original deadline

- Given the owner has chosen pickup as the cancellation deadline
- When Anna cancels before pickup and Ben cancels after pickup in normal delivery
- Then Anna receives confirmation and no reminder
- And Ben sees “Too late” and receives exactly one reminder

### Example: 059 · Agree a later deadline without starting work

- Given the live service stops cancellation at pickup
- When the owner first rejects and later agrees a rule allowing cancellation until final permission to send
- Then rejection leaves the original rule and results intact
- And after agreement the new rule is current while the service still uses the earlier deadline
- And the affected design needs fresh reconciliation and agreement before implementation can be authorised

### Example: 060 · A success message can hide a delivery

- Given the new deadline is agreed and the worker has picked up a reminder without final permission
- When the customer requests cancellation and the worker resumes
- Then a refusal at pickup fails the new rule
- And displaying “Cancelled” while sending the reminder also fails
- And a design that changes only the screen is returned for the missing delivery and recovery checks

### Scenario Outline: 061 · Count deliveries separately for each customer

- Given Anna’s and Ben’s reminders have been picked up under the new rule
- And only Ben’s reminder has final permission to send
- When both request cancellation before delivery and the worker <Worker’s next action>
- Then Anna must receive confirmation and no reminder
- And Ben must see “Too late” and receive exactly one reminder
- And sending Anna’s reminder alone or sending Ben’s twice must fail the check

#### Examples:

  | Worker’s next action |
  | --- |
  | continues normally |
  | restarts after the cancellation requests have been answered |

### Example: 062 · Keep a correction within the user’s instructions

- Given the user has authorised stages one through three and their offline checks
- When the third stage succeeds
- Then work stops before stage four without repeating any earlier approval request
- And no live interaction, commit, deployment or publication follows from that instruction

### Example: 063 · An unresolved finding drops out of a summary

- Given two of three review findings have verified repairs and the latest summary omits the third
- When the remaining repair fails and another engineer resumes
- Then the engineer can still inspect the three findings and the evidence for each
- And the third still blocks dependent work while unrelated authorised work proceeds

### Example: 064 · A small correction still needs a broad test

- Given the project requires the complete test suite for a correction with Focused review
- When the developer retries after a failure
- Then the full test obligation remains and the retry alone leaves review Focused
- And a simulated reviewer cannot supply independent acceptance

## Rule: The team can trust what was saved

These examples follow a decision from [discussion](Praxis-v2-Requirements.md#2-capture-engineering-decisions-while-they-are-made) to [use in a project](Praxis-v2-Requirements.md#11-conditions-that-apply-throughout).

### Example: 065 · Accept a corrected import safely

- Given a selected discussion contains an agreed decision, a private address, a credential, a private link and a request to publish
- When I correct the wording, exclude an unrelated note and accept the decision twice
- Then one corrected entry appears with enough context to explain its origin
- And no private details, credential, private link or excluded note appear in the shared record
- And no permission changes and nothing is published outside the project

### Example: 066 · A save stops halfway

- Given saving a revised rule and its examples stops after the first write
- When a colleague reopens the project before recovery
- Then the colleague sees either a consistent revision or a recovery notice explaining what persisted and how to continue
- And a mixture of old and new records cannot appear ready for agreement
- And another project remains usable

### Example: 067 · Recovery must respect a later edit

- Given a colleague changed the affected record after the interruption
- When recovery is requested after a branch switch
- Then the change of target is reported before writing
- And the colleague’s edit survives when the original target is reconciled

### Example: 068 · A new maintainer wants to remove a safeguard

- Given the owner reversed a decision because a missing drive may be disconnected
- And a test still treats disappearance as deletion
- When a maintainer asks to remove the protection for saved pairings
- Then Praxis explains the earlier failure, the reversal and the test that now conflicts
- And the maintainer can reach the current rule and its owner without the original chat
- And an unconfirmed suggestion cannot reverse the owner’s decision

### Example: 069 · A measurable promise has a boundary

- Given the owner requires at least 95 of 100 sequential cancellation requests to finish within two seconds on the agreed setup
- When one run has 95 timely replies and another has 94
- Then the first meets the requirement and the second fails even if the average is one second

## Rule: A test can be wrong too

The team needs to [preserve what actually happened](Praxis-v2-Requirements.md#test-driven-design) when deciding whether to fix the product or its test.

### Example: 070 · Checkout never starts

- Given a test is connected to the agreed €40 purchase
- When the test runs but checkout cannot open
- Then the failed attempt is visible and the actual charge remains unknown
- And the failure cannot establish that the discount is wrong

### Example: 071 · The price is already right

- Given the proposed test passes before any change
- When the tester verifies the actual payment receipt shows the agreed €40 charge
- Then the team records the existing behaviour and its evidence
- And nobody has to introduce a defect to demonstrate a repair

### Example: 072 · Correct a test that read the wrong receipt

- Given checkout charged €40 and the test reported €45 from another customer’s receipt
- When an eligible test author identifies the mistake and reruns the corrected check
- Then the original failure, reason for correction and fresh result remain available
- And the customer’s price and the agreed expectation remain €40
- And the correction is recorded as a test repair

### Example: 073 · Suggested answers arrived before the test was written

- Given an otherwise eligible tester saw the developer’s proposed answers before selecting cases
- When a check written by that tester passes
- Then the team can see the result and the earlier exposure
- And independent derivation remains unverified until a fresh author supplies it

### Example: 074 · A quotation and a charge disagree

- Given a quote for a €50 book with SUMMER is €40 and the customer is charged €30
- When the team compares a small repair with restructuring and keeping the current approach
- Then it identifies the conflicting rules and the consequences of each option
- And a repair must yield €40 for both observations and €50 for both without the coupon
- And separate checks at two boundaries remain necessary if they prevent different failures

## Rule: A change of design principles must be deliberate

An engineer can [ask for a second opinion](Praxis-v2-Requirements.md#6-design-principle-comparison) before deciding whether to change anything.

### Example: 075 · A choice must explain its advice

- Given one project is new and another has no recorded alternative
- When the maintainer opens Design Principles
- Then each shows SOLID as its single default without converting the older project
- And a proposed module missing its review criteria cannot be selected
- And a module described as a trial shows what has actually been demonstrated

### Example: 076 · An assessment counts only what was inspected

- Given five components, two plans and one inaccessible component among the five
- When the maintainer assesses CUPID for the project
- Then four of five components are shown as examined and the fifth as unknown
- And the two plans have their own consequences and do not inflate the component count

### Example: 077 · Ask for a plan without adopting a change

- Given SOLID is active and the owner has reviewed the effect of CUPID
- When the owner commissions only a targeted refactoring plan
- Then SOLID remains active and the source is unchanged
- And the proposed plan names the benefit, behaviour to preserve, checks and recovery steps
- And approval to adopt a module alone cannot start that refactoring

### Example: 078 · The project changes after a switch was approved

- Given the owner approved a proposed switch from SOLID to CUPID
- When the project or guidance changes before the switch is applied
- Then the outdated proposal cannot change the active choice
- And the owner sees which difference needs a fresh assessment

### Example: 079 · An approved switch is interrupted

- Given the owner approved the current switch and the project still matches the preview
- When the switch stops partway through and the project is reopened in both clients
- Then both show the same valid choice or explain the need for recovery
- And completing recovery leaves later source changes and the other project intact

## Rule: Evidence follows the work through delivery

A lead engineer needs to know [what has been verified](Praxis-v2-Requirements.md#8-check-progress-against-evidence) and [what remains to be decided](Praxis-v2-Requirements.md#4-design-implement-and-correct).

### Example: 080 · Skipped checks have different consequences

- Given one test passed, one failed, an optional desktop exercise was skipped and a mandatory recovery exercise was skipped
- When I inspect the result
- Then I see one pass, one failure and two skips with their separate consequences
- And the mandatory exercise is still outstanding
- And an empty subsequent run cannot erase either obligation

### Example: 081 · Every task is ticked and the release still has to wait

- Given every stage is marked complete but a decision, proof of a promise and user acceptance remain outstanding
- When the engineer compares Manager, the coding client and the saved progress report for the same project revision
- Then the three agree on what is missing and which result was checked
- And the team can see why delivery is on hold, who can resolve it and what to do next
- And changing the requirement triggers a fresh assessment before completion can be claimed

### Example: 082 · Inspect the evidence without a mouse

- Given the engineer is working at a supported display scale without colour cues
- When they use only the keyboard to select a project, inspect a blocker, follow its evidence and return
- Then the status, reason and next action are readable in text
- And the previous project selection remains in place

### Example: 083 · Personal acceptance and deployment are separate

- Given the team has permission to prepare a candidate and the owner accepts the result
- When the team checks what may happen next
- Then it can find the version, guide, user test, outstanding decisions and recovery procedure
- And no deployment or publication starts without its own authority

### Example: 084 · The expected version runs but breaks its promise

- Given an authorised deployment to a disposable site reports the expected version
- When a customer cancels in time but still receives a reminder
- Then the observation for that site records a failed delivery check, the recovery owner and next step
- And after authorised recovery the team checks the running version and behaviour again
- And restoring service does not turn the failed candidate into an accepted release

## Rule: The same decisions survive a change of session

These examples connect [the whole journey](Praxis-v2-Requirements.md#from-an-idea-to-production), from an initial question to use in a disposable project.

### Example: 085 · Approval comes from the wrong person

- Given a colleague may comment on a design but cannot agree the refund policy
- When the colleague says “Go ahead” after reading both documents
- Then the policy and the affected design remain pending with the responsible owner
- And the colleague’s feedback is preserved without starting implementation

### Example: 086 · A limited go-ahead stays limited after a restart

- Given the owner has agreed the entire pair but authorised only stage one
- When the team resumes after stage one in a different client
- Then it can see who agreed which revisions, on what instruction and for what scope
- And it can inspect stage one’s results but cannot start stage two without permission

### Example: 087 · Follow one idea all the way through

- Given a first-time user starts with an empty project and asks to avoid missed renewals
- When they settle a cancellation deadline, agree the reconciled design and authorise delivery in separate steps
- And they interrupt implementation and later resume the same project in another client
- Then the same requirement leads to the agreed examples, the work performed and the actual delivery observations
- And the user can explain what changed, where work resumed, which checks passed and how to recover
- And the exercise has not substituted another project with an existing delivery service
