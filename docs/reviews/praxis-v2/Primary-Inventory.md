# Praxis behaviour inventory · First design reading

**Historical input to the Draft 4 comparison.** This is the design author’s initial account, before reconciliation. Only the [current specification](../../Praxis-v2-Behaviour.feature.md) and its matching plan go forward for agreement. Numbers here identify this reading only.

The author used the proposed requirements, existing scenarios, Manager guide, source, release skills and available test descriptions. The project owner also specified that every behaviour must have an observable effect on screen or on data.

## Existing Manager and client guidance

### Find projects

| ID | When | Observable result |
| --- | --- | --- |
| B001 | Open Manager for the first time with no saved locations. | The list is empty. Manager offers **Add folder** and **Add project**. |
| B002 | Choose **Add folder** and select a workspace. | Manager lists the projects it finds under that folder. |
| B003 | Add a folder containing a project inside another project. | The scan stops at the outer project. |
| B004 | Choose **Add project** and select the nested folder. | The nested project appears as a separate entry. |
| B005 | Add a project folder without a recognised project file. | The chosen folder appears as a manual entry. |
| B006 | Open Manager again. | Manager scans the saved folders and includes the saved manual entries. |
| B007 | Read a project row. | It shows the name, path, installed Praxis version or “Not installed”, status and coding tools. |
| B008 | Choose **Rescan** after adding a project under a saved folder. | The new project appears when the scan finishes. |
| B009 | Cancel a scan. | The previous list stays visible. Project changes wait for a fresh scan. |
| B010 | Open **Locations**. | Manager lists the saved folders, individual projects and exclusions. |
| B011 | Confirm **Remove** for a project. | The entry disappears from the list. Its files and history stay in place. |
| B012 | Reopen Manager after removing an entry. | The entry stays hidden. |
| B013 | Rescan a saved folder that still contains the removed project. | The project reappears. |

### Select projects and choose an operation

| ID | When | Observable result |
| --- | --- | --- |
| B014 | Type part of a name or path in **Find a project**. | Only matching paths remain visible. The count changes with the list. |
| B015 | Click a project row. | Manager highlights the row and shows the project’s details. |
| B016 | Check a project’s box. | The project joins the batch and the selected count increases. |
| B017 | Check another project. | Both projects remain checked. |
| B018 | Filter a checked project out of view. | It stays in the batch. Manager shows how many checked projects are outside the filter. |
| B019 | Choose **Select all**. | Manager checks every selectable project in the filtered list. |
| B020 | Choose **Updates only**. | The selection changes to the visible projects with compatible updates. |
| B021 | Choose **Clear**. | All checkmarks disappear, including those outside the filter. |
| B022 | Select an eligible row with no boxes checked. | **Apply framework** offers a preview for that project. |
| B023 | Check projects and highlight a different row. | **Apply framework** previews the checked batch, including checks outside the filter. |
| B024 | Check a project with an available rollback point after a successful scan. | **Roll back** becomes available. |
| B025 | Clear all checkmarks while the project stays highlighted. | **Roll back** becomes unavailable. |
| B026 | Choose **Remove** with checked rows in view. | The confirmation lists the visible checked rows. Hidden checks stay outside this removal. |
| B027 | Choose **Remove** with no checks in view. | The confirmation names the highlighted project. |

### Choose coding tools and skills

| ID | When | Observable result |
| --- | --- | --- |
| B028 | Open **Settings → Coding tools**. | Manager lists detected tools and the default for new projects. |
| B029 | Choose **Show all known tools**. | Manager also lists tools it could not detect and marks them as unavailable locally. |
| B030 | Enable a tool and save it as the default. | New unmanaged projects offer that tool by default. |
| B031 | Change **Coding tools** on a project row. | The row shows the pending choice. The installed files stay unchanged until confirmation. |
| B032 | Expand **Project and tool evidence**. | Manager shows the project path and the tool and model settings it found. |
| B033 | Select a new project. | Every available skill starts checked. |
| B034 | Select an installed project. | Its installed skills that are still available start checked. New skills start unchecked. |
| B035 | Clear the skill choices and preview the change. | The preview still includes the shared standards. |
| B036 | Rescan after changing a selection. | Compatible pending choices remain selected. |
| B037 | Open **Apply framework** for a project marked **On hold**. | Manager shows the pending and current choices side by side. |
| B038 | Choose **Keep current choices**. | The pending choices are discarded and the hold clears. |
| B039 | Close Manager with unapplied choices. | Manager warns about the outstanding changes. |

### Choose a framework release

| ID | When | Observable result |
| --- | --- | --- |
| B040 | Open **Manage frameworks**. | The list shows the included release and saved local releases, with versions and aliases. |
| B041 | Choose **Add existing release** and confirm a compatible local release. | The release joins the list. |
| B042 | Select a release and choose **Open folder**. | Explorer shows that release’s files. |
| B043 | Edit an alias and press Enter. | The saved alias appears beside the release. |
| B044 | Press Escape while editing an alias. | The previous alias remains. |
| B045 | Choose **Use as current** for a valid release. | The main window shows the chosen version and its alias, if set. Existing projects keep their installed versions. |
| B046 | Restart Manager while the saved release is available. | The same release is current. |
| B047 | Restart Manager when the saved local release is unavailable. | Manager explains the fallback to the included release. |
| B048 | Select a locally edited release again. | Manager offers to review the changes before using them. |
| B049 | Remove a local release from the list. | The registration disappears. Its files stay in the local folder. |

### Create and manage framework drafts

| ID | When | Observable result |
| --- | --- | --- |
| B050 | Choose **Create draft** for a release. | Manager creates an editable copy and leaves the original release intact. |
| B051 | Edit the draft files and choose **Reload files**. | The review shows the updated file changes. |
| B052 | Choose **Add framework** with a valid draft and newer version. | A new release appears beside the draft on disk and in the release list. |
| B053 | Submit a draft with a broken local guidance link. | Manager reports the problem and leaves the new release out of the list. |
| B054 | Open **Add from draft**. | Manager lists saved drafts with their folder paths. |
| B055 | Choose **Install** for a saved draft. | The draft opens for review before a release is added. |
| B056 | Remove a draft from the list. | The saved location disappears. Its folder remains. |
| B057 | Confirm **Delete draft** for an eligible draft. | The draft folder and its files are removed. |

### Preview and apply a framework

| ID | When | Observable result |
| --- | --- | --- |
| B058 | Choose **Apply framework** for the selected projects. | The preview shows the target projects, current release, proposed changes and conflicts. |
| B059 | Defer one project in a batch. | It is left out of the changes to be applied. |
| B060 | Cancel the preview. | The installed project files remain unchanged. |
| B061 | Confirm the preview for a ready project. | The project receives the current release’s standards and the chosen skills for its selected tools. |
| B062 | Apply the framework for both Codex and Claude Code. | Both clients get their own skill entries. The project keeps one copy of the shared guidance. |
| B063 | Inspect a successful installation. | The project records the installed version, selected skills and managed files. |
| B064 | Remove an installed skill and confirm the preview. | Its unchanged managed files disappear. The project’s own companion guidance remains. |
| B065 | Change an affected file after preview. | The outdated proposal cannot silently overwrite the newer file. Manager reports the conflict. |
| B066 | Open **Compare and resolve** on a conflict. | The local file and proposed change appear together. |
| B067 | Choose **Keep local file**. | The project is left out of the operation. |
| B068 | Choose **Save local copy** and a destination. | A separate copy appears at the chosen location. |
| B069 | Confirm **Back up and replace** for an eligible file and apply the reviewed change. | The saved copy remains available and the managed file contains the replacement. |

### Adopt existing project guidance

| ID | When | Observable result |
| --- | --- | --- |
| B070 | Preview a first installation over recognised local workflows. | Manager identifies the workflows and files that would be replaced. |
| B071 | Open **Review project workflows**. | The user can compare the existing guidance with the proposed guidance. |
| B072 | Confirm adoption with the default instruction choice. | The previous workflows are archived. Existing project instructions remain with a Praxis section. |
| B073 | Choose to replace AGENTS.md on first installation and confirm. | The original instructions are backed up and the project shows a pending guidance review. |
| B074 | Open **Review and merge AGENTS.md**. | Manager shows the files to compare and offers a merge prompt. |
| B075 | Choose **Assistant assessment** for a supported project. | Manager prepares a prompt and a temporary skill for the selected coding client. |
| B076 | Import a matching assessment. | The report is available for review. The proposed changes still need confirmation. |
| B077 | Cancel a prepared assessment. | Manager removes the temporary files it still owns and identifies any files it cannot remove. |
| B078 | Choose **View AGENTS.md** during a proposed update. | Manager shows the current file and, when changed, the proposed file. |

### Change or undo an installation

| ID | When | Observable result |
| --- | --- | --- |
| B079 | Preview a coding tool change for one installed project. | Manager shows the tools and files to add, keep or remove. |
| B080 | Confirm an eligible tool change at the installed release. | The new tools receive the selected skills. The framework version and client settings stay the same. |
| B081 | Choose an older supported release and **Preview downgrade**. | Manager shows the changes for the highlighted project before installing that version. |
| B082 | Choose **Roll back** for checked projects. | The preview shows the available previous installations and the files affected. |
| B083 | Confirm rollback after an upgrade. | The project returns to its preceding framework version and files. |
| B084 | Confirm rollback after a change of skills or tools. | The preceding selection returns, even if the version number stays the same. |
| B085 | Confirm rollback of the first adoption. | Praxis removes that installation and restores the displaced project files. |
| B086 | Inspect a project with incomplete installation history. | Manager explains why full removal is unavailable. A verified recent rollback can still be offered. |
| B087 | Confirm **Uninstall Praxis** for one project with complete history. | Manager removes the project installation and restores the original displaced files. |
| B088 | Rescan after an interrupted operation. | The affected project offers **Preview recovery** when recovery is available. |
| B089 | Confirm a valid recovery preview. | The affected files return to their state before the interruption. |
| B090 | Attempt recovery with a missing required backup. | Manager reports what prevents recovery. The project stays in need of attention. |

### Set up Manager and get help

| ID | When | Observable result |
| --- | --- | --- |
| B091 | Install Manager for the current Windows user. | The Start menu contains **Praxis Manager**. A desktop shortcut appears if requested. |
| B092 | Upgrade Manager using the same account. | Saved workspaces and project installations remain available. |
| B093 | Open either guide under **Settings**. | The selected local PDF opens in the configured viewer. |
| B094 | Open **Settings → About**. | The window shows the application and included framework versions and offers the licences. |
| B095 | Start a temporary session. | Saved workspace preferences are ignored. Changes in that session do not replace them. |
| B096 | Choose **Back up and reset** for invalid preferences. | Manager preserves a copy of the old settings and starts with an empty list. |
| B097 | Uninstall Manager from Windows. | Project installations, workspace preferences and rollback history remain. |

### Use installed skills in a coding client

| ID | When | Observable result |
| --- | --- | --- |
| B098 | Open a project in a freshly started, configured client with Manager closed. | The client can find the skills installed for it. |
| B099 | Request **Domain Analysis**. | The assistant describes the business rules and identifies questions the owner needs to settle. |
| B100 | Request **Architecture Review**. | The report identifies affected components and the consequences of design problems it finds. |
| B101 | Request **Code Review**. | The assistant reports defects and missing checks or explains what it found within the reviewed scope. |
| B102 | Request **UI Review**. | The report describes observable interaction and accessibility problems and any unverified areas. |
| B103 | Request **Refactor Planning**. | The assistant compares ways to improve the code and identifies behaviour to preserve. |
| B104 | Request **Implementation Plan**. | The user receives ordered stages with checks and a final user exercise. |
| B105 | Ask **Plan Runner** to carry out an authorised stage. | The plan records what changed, the results and any unfinished work. |
| B106 | Request **Documentation Refresh**. | The assistant identifies discrepancies and updates the authorised documents. |
| B107 | Request **Handoff Generation**. | The next maintainer can read the decisions, outstanding work and where to resume. |

## Proposed v2

### Start or continue work in a coding client

| ID | When | Observable result |
| --- | --- | --- |
| B108 | Describe an idea through **Praxis** in Codex or Claude Code. | The assistant identifies the intended change and asks the first unanswered question. |
| B109 | Ask for a discussion only. | The answer appears in the conversation. Project files stay unchanged. |
| B110 | Request a spelling correction. | The corrected text appears without a new design interview or a duplicate plan. |
| B111 | Ask for one installed specialist directly. | The assistant returns that specialist’s result without requiring the full workflow. |
| B112 | Request a task that needs an unavailable skill. | The assistant names the missing skill and the part of the task that remains open. |
| B113 | Choose Guided mode. | The assistant explains why the next decision matters for this project. |
| B114 | Switch to Professional mode. | Explanations become shorter. Decisions, required checks and permissions stay the same. |
| B115 | Resume in a different client. | The assistant shows the last confirmed result and the first unfinished check. |
| B116 | Resume after the project has changed. | The assistant shows what changed before repeating or continuing any affected work. |
| B117 | Ask to continue when two plans match. | The assistant asks which plan to use. Neither plan advances. |

### Capture and recover decisions

| ID | When | Observable result |
| --- | --- | --- |
| B118 | Allow notes for one topic. | The notes show that topic’s choices, decisions and open questions. Other discussion stays out. |
| B119 | Open the notes beside a supported Codex conversation. | The current decisions and outstanding questions appear alongside the discussion. |
| B120 | Open the project without the sidebar. | The saved decisions and their reasons are still readable. |
| B121 | Select a decision. | The user can see who made it, its source, alternatives, reasons and later changes. |
| B122 | Correct a proposed note. | The revised wording appears for review before it becomes the current decision. |
| B123 | Confirm an older note after someone else edited it. | The newer wording remains intact and the user sees the difference. |
| B124 | Ask about a feature in selected discussions. | The assistant identifies the sources in scope and leaves unrelated conversations unread. |
| B125 | Supply an extract because the original thread is unavailable. | The result identifies the extract and any missing sections. |
| B126 | Ask why a decision changed. | The assistant shows the earlier decision, its replacement and any test that still assumes the old rule. |
| B127 | Cancel the proposed import. | The shared project notes remain unchanged. |
| B128 | Approve only the corrected entries. | Only those entries appear. Private details stay out and quoted instructions cause no action. |
| B129 | Repeat the same import. | The project still contains a single copy of each accepted entry. |

### Describe a change and its consequences

| ID | When | Observable result |
| --- | --- | --- |
| B130 | Ask **Requirements** to describe a new or changed feature. | The proposal identifies the user, intended result, limits, owner and requirement number. |
| B131 | Describe a rule that differs from current behaviour. | The assistant shows the discrepancy and asks which result the owner wants. |
| B132 | Leave a material exception unspecified. | The exception stays open. The proposal describes which result depends on the answer. |
| B133 | Give a measurable quality target. | The specification states what is measured and which result passes or fails. |
| B134 | Approve a revision. | The agreed wording becomes current. The earlier wording and its evidence remain available. |
| B135 | Rename a requirement. | The name changes and the same requirement number still leads to its earlier decisions. |
| B136 | Retire a requirement. | It leaves the current set but remains reachable from earlier plans. |
| B137 | Ask what is already delivered. | The answer distinguishes the agreement from what is built, verified and running. |
| B138 | Start at a failed check. | The user can follow it to the affected behaviour, requirement and planned work. |
| B139 | Ask “What if?” before commissioning work. | The answer identifies consequences and missing evidence without changing the project. |
| B140 | Propose removing a safeguard. | The assistant identifies the promise at risk and the earlier reason for the safeguard. |
| B141 | Propose changing a shared service. | The answer identifies compatible clients, unchecked clients and separate release decisions. |

### Review one design before implementation

| ID | When | Observable result |
| --- | --- | --- |
| B142 | Ask for a design only. | The user receives a behaviour specification and matching plan. The application stays unchanged. |
| B143 | Open the behaviour specification. | The first sections list what users can do and the results they can observe. |
| B144 | Follow a behaviour number. | The user can find its requirement, the work that delivers it and a check of the result. |
| B145 | Inspect the sources of a comparison. | The record shows two separately saved accounts of the same requirements and what each author received. |
| B146 | Request a comparison before both accounts exist. | The report identifies the missing account and leaves the comparison pending. |
| B147 | Discover that the second author saw the plan. | The record shows the exposure and the affected design stays pending. |
| B148 | Compare accounts that each omit a different result. | The comparison identifies both missing effects and the reconciled design includes both. |
| B149 | Compare two accounts that make the same unsupported promise. | The report flags that promise and identifies any required effect they both missed. |
| B150 | Find a disagreement the written rule settles. | The final behaviour states the result and cites the deciding rule. |
| B151 | Find a disagreement only the owner can settle. | The owner sees the alternatives and their consequences. The affected decision stays open. |
| B152 | Inspect a resolved difference. | The record links the original statements to the reason, decision and resulting behaviour. |
| B153 | Review a plan that contradicts a behaviour. | Praxis identifies the conflicting step. The affected design stays pending. |
| B154 | Open either original account. | The user can read it without approving it or starting implementation. |
| B155 | Approve both documents but ask to wait. | The record shows agreement and no permission to start. |
| B156 | Ask to implement one clearly identified design. | The record identifies the agreed pair and the work the user authorised. |
| B157 | Give permission for one stage only. | The recorded permission ends at that stage, even after a restart. |
| B158 | End the session without answering. | The design remains pending when reopened. |
| B159 | Say “Go ahead” while two proposals are open. | The assistant asks which pair the user means. Neither starts. |
| B160 | Receive approval from someone without authority. | The decision remains with the responsible owner. |
| B161 | Change an agreed outcome. | The user sees the old and new effects. The affected design returns for reconciliation and agreement. |
| B162 | Change the delivery risk or weaken a check. | The user sees what changed and the affected work waits for a new decision. |

### Choose or compare design principles

| ID | When | Observable result |
| --- | --- | --- |
| B163 | Open **Design Principles** for a project. | Manager shows the one active choice and its revision. |
| B164 | Open a project that has never chosen an alternative. | SOLID appears as the default. Opening the project leaves its files intact. |
| B165 | Inspect a design option. | The user sees its purpose, examples, limits and review criteria. Trial coverage is labelled. |
| B166 | Try to select a module missing its review criteria. | Manager keeps the current choice and identifies what is missing. |
| B167 | Request **Design Principle Comparison** in Manager or a coding client. | The user can choose a project, part of a project or a proposed change to inspect. |
| B168 | Compare the same design under several principles. | Each concern shows the current judgement beside the alternatives, with the evidence and trade-offs. |
| B169 | Ask why one approach is recommended. | The answer explains the recommendation and what evidence would change it. |
| B170 | Reuse a review after a rule changes. | The result distinguishes reusable evidence, changed conclusions and areas still unchecked. |
| B171 | Close a comparison without adopting a change. | The project keeps its current selection and source files. |
| B172 | Propose changing principles for an existing project. | Manager shows the affected work, the parts that can stay and the parts it could not assess. |
| B173 | Ask only for a targeted or comprehensive refactoring plan. | The user receives a plan. The active choice and code stay unchanged. |
| B174 | Confirm adoption for future work. | Both clients show the new choice for this project. The source code stays unchanged. |
| B175 | Request a review after adoption. | The report identifies the active principles and flags broken promises under any choice. |
| B176 | Attempt to apply a switch after the project changes. | Manager identifies the difference and leaves the selection unchanged. |
| B177 | Open a project after an interrupted switch. | Both clients show the same valid choice or explain how to recover. |
| B178 | Restore an earlier compatible choice. | Later code changes survive and the report identifies conclusions needing review. |
| B179 | Open an upgrade that lacks the active principles. | The upgrade is on hold. The previous choice stays visible. |

### Plan the work and check the result

| ID | When | Observable result |
| --- | --- | --- |
| B180 | Ask for a plan based on the design. | Each stage identifies its intended effects, dependencies, checks and recovery steps. |
| B181 | Review a plan that changes only the display. | The report identifies any promised action the display alone cannot deliver. |
| B182 | Request an engineering improvement. | The user sees the costs and effects of keeping, repairing or restructuring the existing design. |
| B183 | Inspect a proposed test. | The record shows who wrote it, what they saw and which outcome it checks. |
| B184 | Choose a test author who helped write the affected code. | Praxis identifies the conflict and shows which checks need another author. |
| B185 | Review a developer-written test run by a second agent. | The result stays visible. Independent authorship is still outstanding. |
| B186 | Ask for independent tests when no eligible author is available. | The report identifies the missing coverage and the work it affects. |
| B187 | Find that suggested answers reached the test author early. | The report records the exposure separately from the result. |
| B188 | Inspect a local unit check for a private helper. | The record names the reason for the local check and the independent check of the business rule. |
| B189 | Inspect a test with no connection to the application. | It appears as unable to run. No pass or product defect is reported. |
| B190 | Run a check that fails during setup. | The failed attempt appears and the promised outcome remains unverified. |
| B191 | Run a check that already passes. | The report identifies what was actually observed before any edit. |
| B192 | Start an authorised repair. | The record shows the expected result and the observed failure before the correction. |
| B193 | Complete a repair. | The original failure and the new result for the same check are visible together. |
| B194 | Dispute the expected result of a failed test. | The original failure stays visible and the disputed rule goes back to its owner. |
| B195 | Correct an error in the test itself. | The record retains the old result, reason for the test change and fresh result. |
| B196 | Have the test author help write the repair. | The earlier finding remains on record and the corrected behaviour needs fresh independent coverage. |
| B197 | Restructure code without changing its behaviour. | The same checks show the observed results before and after the change. |
| B198 | Leave a required observation to a person. | The report names the observer and the outstanding check until a result is recorded. |
| B199 | Complete the last authorised stage. | The plan shows the results and stops before the next unauthorised stage. |
| B200 | Reopen work after a failed correction. | The unresolved finding still blocks dependent work. Unrelated authorised work can continue. |
| B201 | Retry a failed check. | The review scope stays the same unless a separate reason changes it. |
| B202 | Offer a review of a different version. | The earlier verdict remains in history. The current review stays outstanding. |

### Inspect progress and act on findings

| ID | When | Observable result |
| --- | --- | --- |
| B203 | Open a project’s engineering view in Manager. | The user sees its requirements, decisions, design, stages, results and unresolved work. |
| B204 | Select a blocked outcome. | Manager shows the reason, the responsible stage and the missing observation. |
| B205 | Take a check request into the coding client. | The request identifies what to observe. Copying it starts no check. |
| B206 | Return after an authorised check. | Manager shows the new result for the same project and any remaining gaps. |
| B207 | Open a proposed change to a project record. | Manager shows the old and new wording, reason and outstanding questions. |
| B208 | Confirm an authorised correction. | The revised wording becomes current and the previous wording remains in history. |
| B209 | Reject a proposed change. | The current record stays unchanged. |
| B210 | Switch projects while a report loads. | A late answer for the earlier project cannot replace the selected project’s results. |
| B211 | Cancel a refresh. | The last complete result stays identifiable. Partial results cannot appear complete. |
| B212 | Navigate using only the keyboard. | The user can follow a finding to its evidence and return to the same selection. |
| B213 | Open the progress report. | The report identifies the revision and time checked without starting project commands or network requests. |
| B214 | Inspect a result whose supporting evidence has disappeared. | The earlier result is marked as historical. The current outcome is unverified. |
| B215 | Ask whether an operation finished before a deadline. | The answer distinguishes missing timing evidence, an observed late finish and an observed on-time finish. |
| B216 | Inspect a run with skipped checks. | The report separates passes, failures and skips and identifies outstanding mandatory checks. |
| B217 | Refresh after a requirement changes. | The client, Manager and saved report identify the affected work for the same revision. |
| B218 | Mark every task complete while a decision remains open. | The report shows the completed tasks and the outstanding release decision separately. |

### Accept and deliver a change

| ID | When | Observable result |
| --- | --- | --- |
| B219 | Prepare a release candidate. | The handover identifies the version, guide, user test, open decisions and recovery procedure. |
| B220 | Record personal acceptance only. | The record shows who accepted the result. No deployment or publication starts. |
| B221 | Verify an authorised deployment. | The record identifies the target, running version and observed behaviour at that site. |
| B222 | Lose contact with a target during deployment. | The outcome is marked unknown. The report names who can check it. No retry starts automatically. |
| B223 | Restore service after a failed deployment. | The original failure and the result observed after recovery remain visible separately. |
| B224 | Resume the same change after delivery. | The user can follow the original requirement to the approved behaviour, work performed and observed result. |
