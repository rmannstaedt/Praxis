# Praxis by Mannstaedt User Manual

Preview a framework change, fit it to your project, and recover when plans change.

## Install and find your bearings

Praxis by Mannstaedt installs engineering skills and guidance for Codex and Claude Code. This manual covers the Windows application **1.10.0** and the included framework **1.8.1**.

1. On Windows x64, install the x64 .NET 10 Desktop Runtime if it is missing. Run **PraxisManager-1.10.0-x64.exe** and review the license terms.
2. Setup adds a per-user **Praxis Manager** shortcut to Start. Select **Create a desktop shortcut** if you also want one on the desktop.
3. On the last page, choose **Launch Praxis by Mannstaedt**, **Open the user manual (PDF)**, or both. Select **Finish**.

![About shows the application version in the header and the included framework below.](images/about.png)

| Where to look | What you will find |
| --- | --- |
| **Praxis** at the top left | The application version. |
| **Framework release** at the top right | The release selected for new previews. |
| **Settings** | Coding tools, both offline guides, and **About → View license**. |

## Upgrading from 1.9.9 (1.10.0)

During installation of Manager 1.10.0, setup uses a temporary standalone repair executable for a one-time compatibility repair for Windows permissions imposed by Praxis 1.9.9. It restores ordinary parent-folder inheritance on the files and folders it can establish were protected by Praxis itself. It does not change ownership, elevate privileges, reset unrelated folders, or override customised permissions. If setup cannot verify a repair, it reports the location and continues installing Manager. The repair does not update or reinstall any project framework. Normal operation and later startup never perform permission repair.

Framework rollback restores the previous project framework, not the Manager application. If you choose to reinstall Manager 1.9.9 yourself, it may refuse to use repaired history or history written by a later Manager. Praxis 1.10.0 never restores the old protective permissions to enable that older version. Use the current Manager to roll back a project framework.

## Check for Manager updates (1.10.0)

Choose **Settings → Check for updates** to check whether a newer stable Praxis Manager installer is available in the published GitHub releases. If one is available, Manager offers the release page, where you may choose to download the installer yourself.

If you prefer, enable **Settings → Check for updates at startup**. This option is **disabled by default** and is remembered between sessions. The startup check does not interrupt your work when no newer installer is available or the check cannot be completed.

**Praxis only notifies you of updates. It never automatically downloads or installs them, and checking for Manager updates never changes your selected framework or any installed project skills.**

## Add projects and choose skills

Choose **Add folder** to scan a workspace, or **Add project** to add one exact folder. Automatic scanning suggests projects from local build and skill indicators, including Java Maven and Gradle. Add any folder directly, even an empty or nested one. Only demonstrated conflicts in client discovery or an actual file or recovery obstacle prevent installation; sharing a Git repository does not. Use **Find a project** to narrow the list. **Remove** removes the entry from the workspace list. **Rescan** can rediscover a project in a saved scan folder.

![Projects shows a batch of two checked projects. The details pane follows the highlighted row.](images/projects.png)

1. Select the row to read its status, current framework version and project details. Click a single row to preview one project. Check rows to prepare a batch, including checks outside the current filter.
2. Use the row’s **Coding tools** picker and the **Skills** list to make your choices. New projects start with all available skills checked. Existing projects keep their selected skills when those skills are available in the new release. Framework standards are included with every selection.
3. Find client preferences under **Settings → Coding tools**. Choose the active model in the coding client itself. **Show all known tools** lets you configure a known client for a custom or planned installation.

## Preview and apply a change

Open **Apply framework** to see a read-only preview. Expand **Inspect file decisions** to see the paths and kinds of change. Read messages for projects marked **Skipped**, **Conflict**, or **On hold**. Discovery predictions use documented local client defaults; a specific unresolved visibility concern is advisory. A batch applies its ready projects independently. Reopen each selected coding tool after a successful change so it discovers the updated instructions.

![The review identifies two ready projects and offers an individual file list for each.](images/review.png)

| If the preview shows… | What to do |
| --- | --- |
| **Install**, **Update**, or a ready change | Read the file decisions, then choose the apply action. |
| **On hold** | Review the earlier choices and restore them or keep the current choices. |
| A conflict or a workflow replacement | Compare the files, review local guidance, or defer the affected project. |

> Use **Updates only** to select visible projects that can use the current release, then preview them as a batch.

## Keep a copy of your local edits

You can edit an installed skill or standard. After **Rescan**, look for **Local edits** beside the project status. The installed version, **Updates only**, coding tools and skill choices still work.

1. Choose the action you want. You can update or reapply a framework, change skills or tools, downgrade, roll back or uninstall.
2. Read **Local edits affected by this operation**. Choose **Compare** beside a file to see your version and the proposed result. A file marked **Remove** will disappear. **Recreate** restores a missing file.
3. Leave **Back up locally modified files before proceeding** checked to save the affected files. Clear it to continue without a separate copy. Approve the project once in the preview, or cancel to keep your files as they are.

![The preview lists an edited standard with its optional backup selected.](images/local-edits.png)

### Find your saved work

Select the project and choose **Open backup folder** in project details. Each folder shows the time and action. The files inside follow their original project paths. The copies remain available after you uninstall Praxis from the project.

If a backup fails, choose whether to continue without it. If you decline, that project stays unchanged. A change to a file after preview requires a fresh review.

### What happens when you roll back

**Roll back** restores the edited files recorded before an upgrade, even without a separate backup. It skips repairs that leave the framework and choices in place. It reverses real changes to skills and coding tools while keeping unrelated edits.

> Praxis does not merge edits into an incoming skill. Use the saved copy to bring your changes forward. If earlier history is incomplete, check which files the preview can restore before you continue.

## How your assistant chooses guidance

Framework **1.8.0** installs the shared guides once in `.agents/guidance`. Codex and Claude Code can use them offline with Manager closed. You can install standards alone or choose the skills you use. You never need to choose individual topics.

### Start with your task

An assistant changing a checkbox caption checks wording, keyboard access, layout and the result on screen. If you also ask it to remember a new default, it needs to check where the setting is saved, how it loads after restart and what happens to other preferences. Expect an update when the work expands.

Praxis skills share one **My Thoughts** log per conversation. Plan Runner starts a section for the plan. Other skills use the same log for longer tasks. If a separate page is unavailable, look for a linked file or progress in chat.

### Keep your own decisions

Your current project instructions and local verification rules still apply. An example in another product does not set your policy. The assistant should explain missing evidence and the choices you still have. If a guide is missing, it should name the gap and continue independent work.

### Change versions in order

Upgrade Manager to **1.10.0** before using framework **1.8.1**. Preview the changes, including any local edits, before accepting. Restart your coding client afterwards. To go back, use the newer Manager to roll back the project framework first. Manager **1.9.11** can use framework **1.7.9** but cannot read the new layout. Rolling back a project leaves the application version unchanged.

## Review existing workflows

Choose **Review project workflows** to inspect local workflows that Praxis would replace and choose the ones to keep. **Review manually** returns you to the preview. If the displayed choices are ready, **Accept and apply** confirms them for the batch. You can defer individual projects.

![Assistant assessment is optional. Manager prepares the prompt and provides the copy, import and cancel actions.](images/assessment-controls.png)

```flow
Praxis prepares | The review creates a temporary skill and a prompt for the selected client.
Your client assesses | Run the prompt in the project and import the report into Praxis.
You decide | Review the evidence and choose which changes to apply.
```

1. For a second opinion, open **Assistant assessment**. Manager prepares a temporary skill and prompt for the selected client. If preparation takes more than two seconds, the status area shows **Working… preparing assessment…** until it finishes. Copy the prompt, open the project in that client, and check that it selects the displayed skill before running the prompt.
2. Use **Import assessment** to inspect the report and its cited evidence. Make the project decisions yourself and review the final file preview. If you change the underlying instructions, prepare a fresh preview.
3. Finish or choose **Cancel assessment** to release that checkout. You can close the review and resume later, even after restarting Manager. The hold follows the checkout, including in a temporary session. Other ready projects can still apply.

> Reports remain in private local assessment storage. Manager reports any temporary files it preserves because they were modified.

## Keep or replace AGENTS.md

Before applying, choose **Compare AGENTS.md before and after**. The first pane shows your existing file and the second shows the exact proposed file when it changes. Check that the proposed file still contains the instructions you need.

![Replacement is a per-project choice. The preview names the backup before you confirm.](images/guidance.png)

1. On first installation, **Replace AGENTS.md and back up the original as AGENTS.bak** starts checked when the file exists. Clear it to keep the project’s instructions active.
2. If you choose replacement, check the backup name before applying. Manager uses `AGENTS.bak` or a free numbered name such as `AGENTS.bak.1`. Rules found only in that backup are inactive until you merge them into the new file.
3. You can review or merge the files in your editor. **Review saved instructions** is optional and shows the inactive backup alongside the active file. Use **Copy merge prompt** if you want help from your coding assistant. **Mark reviewed** clears the reminder when you are satisfied.

> If the Praxis section or saved original cannot be verified, Manager shows a warning. Confirm the preview to continue and keep the active instructions and any saved copies.

## Work with framework releases

**Manage frameworks** lists the included release and saved versions. Select a release and use **Use as current** to choose it for future previews. This choice is restored after restarting Manager. **Open folder** shows the release on disk. Set or clear an alias in the list with Enter.

![The framework library separates the active release from the selection in the list.](images/frameworks.png)

1. Use **Add existing release** to register a verified local release from its `manifest.json`. To edit a release, choose **Create draft** and work on the Markdown in the draft folder.
2. When returning from your editor, use **Reload files**. Enter a newer version and optional alias, then choose **Add framework**. A saved draft can also be reopened using **Add from draft**.
3. When Manager finds edits to a saved release, accept the prompt to review them if you want to proceed. Inspect changed and excluded files, enter a newer version, then choose **Add and use framework**.
4. Return to Projects and use **Apply framework** to preview the effect on each checkout. Removing a local registration keeps its files and installed project copies.

To add or switch clients on an installed project, use its **Coding tools** selector and open **Review coding tool changes**. If the selected release is newer, the preview shows the framework update alongside the tool change.

## Recover or remove

Choose the action that matches the change you want to reverse.

| Action | Use it when… |
| --- | --- |
| **Roll back** | You want to return to the last recorded Praxis state. The first rollback can restore the pre-adoption instructions. |
| **Uninstall Praxis** | Remove the framework from one checkout. Manager restores pre-adoption files when their history can be verified. Otherwise it removes the files listed in the project receipt and keeps project backups such as `AGENTS.bak`. |
| **Preview recovery** | An operation was interrupted. Read the recovery plan before applying another change. |
| **Installed apps → Praxis by Mannstaedt → Uninstall** | You want to remove the Windows application. The installed project skills, preferences and local history remain available. |

Back up the checkout, `AGENTS.bak` and the history in `%LOCALAPPDATA%\Praxis by Mannstaedt\Manager\History\v3` together. Review marked conflicts before applying. If you edited the active instructions after replacement, the rollback preview names a separate backup for those edits.

When a history record is missing or damaged, the preview explains what Praxis can still verify and asks whether to continue. **Roll back** can review an older selected release or removal of the current release when exact restoration is unavailable. Use **Compare AGENTS.md backup** to compare an available backup with the active instructions.

Windows controls access. New files, including `AGENTS.bak`, restored project files and assessment copies, inherit their destination folder’s permissions. Manager reports the affected path if Windows refuses a required file operation.

> For deployment, release verification, and history backup, use **Settings → Administrator’s guide**.
