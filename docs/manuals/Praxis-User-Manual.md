# Praxis by Mannstaedt User Manual

## Install and start

Praxis by Mannstaedt 1.9.6 installs engineering skills and guidance for Codex and Claude Code. The included framework is 1.7.6.

### Install the application

- On Windows x64, install the x64 .NET 10 Desktop Runtime if it is missing. Run **PraxisManager-1.9.6-x64.exe** and review the license terms in setup.
- Setup always adds **Praxis Manager** to the Start menu for your Windows account. Choose **Create a desktop shortcut** on the Additional Tasks page if you also want a desktop shortcut.
- On the completed page, choose **Launch Praxis by Mannstaedt**, **Open the user manual (PDF)**, or both. Select **Finish** to run what you selected.

### Find your way around

- Open **Praxis Manager** from Start or from the desktop shortcut you selected. The header shows the Manager version and the selected framework release.
- **Manage frameworks** lists available versions and aliases. Select a version and choose **Use as current** to work with it. **Open folder** shows the framework files Manager reads. Use **Create draft** to make an editable copy.
- To give a framework a personal name, edit its **Alias** field in the list. Press Enter or leave the field to save. Press Escape to cancel, or clear the field to remove the name.
- If the included framework changes, Manager checks the files and links and asks whether to use the changes. Review and apply the resulting updates to each project as usual.
- Use **Settings** in the top-right corner to find the guides and **About**. **About → View license** opens the full licenses and notices without a network connection.

## Add projects and apply skills

### Find your projects

Use **Add folder** to scan a workspace or **Add project** to add one exact folder. Select a row to inspect it and open **Apply framework**. Checked boxes take precedence and include projects outside the filter.

**Remove** hides the checked projects in the current view, or the highlighted row. The confirmation shows saved settings and pending choices. Add a project again manually or use **Rescan** to rediscover it from a saved scan folder.

### Choose coding tools and skills

Open **Settings → Coding tools** to enable detected tools and choose a default. Use **Show all known tools** to enable a tool for a custom, test or planned installation. Use **Coding tools** after **Status** to select the tools for a project. Manager shows model names it reads from project settings. Choose the active model in the coding tool.

Use **Skills** in the project details to choose what Praxis installs. New projects start with all skills checked. Existing projects keep their installed skills when those skills are available in the selected release. Manager always includes all the framework’s standards. Clear a checkbox before adoption if your project uses its own version of that skill.

The Praxis development checkout also appears in Projects. Review an update there as you would for another project. Its framework authoring and release directories are protected.

### Review before applying

Select **Apply framework**. Check the preview and resolve any conflicts before choosing **Apply**. Reopen each selected coding tool so it discovers the guidance. Projects can use the installed skills with Manager closed.

A project marked **On hold** has earlier choices to review. Open **Apply framework** to compare them with the current choices. Preview the pending choices or keep the current choices to return to editing the project.

### Update or undo a change

Use **Updates only** to select visible projects that can use a newer release. Choose a verified release first, then preview and apply as you would for a fresh installation. If an operation was interrupted and Manager offers **Preview recovery**, read the recovery plan before applying another change.

## Review existing workflows

If Praxis would replace local workflows, **Apply framework** shows the affected projects and files. Choose **Accept and apply** to confirm the displayed changes for every ready project. You can defer a project or choose **Review project workflows** for a closer look and select any local workflows to keep. Use **Review manually** to return to the file preview.

To ask your coding assistant for an assessment, open **Assistant assessment**. Manager prepares the prompt and skill for the selected client. Copy the prompt, open the project in that client, confirm it selects the displayed skill and run the prompt.

Use **Import assessment** to read the report and its cited evidence. Make the project decisions yourself, then review the final file preview. If a local rule needs to move, preserve it in project-owned guidance and prepare a fresh preview. You can also review guidance changes during an upgrade or full uninstall when Manager can prepare that operation.

Use **Cancel assessment** to remove the temporary skill. Manager reports any modified files it preserved. Close and reopen the review to resume a prepared assessment later. The reports stay in the private Manager assessment folder.

Choose **View AGENTS.md** in the update preview to read the full file. If the Praxis section will change, the viewer shows the whole file before and after the update. Use **Go to Praxis section** to find the affected text and **Open project folder** to inspect the file yourself. Close the viewer to return to the preview. **Accept and apply** confirms the update. Full uninstall requires the original installation history.

## Keep or replace project instructions

### Decide for each project

On first installation Manager preserves the project’s existing AGENTS.md by default. When Praxis replaces older engineering workflows, Manager adds a section explaining where to find the new skills. You can defer any project that needs more work.

If existing instructions conflict with Praxis, you can select **Replace AGENTS.md and back up the original** for that project. Check the backup name in the preview. Manager uses AGENTS.bak or a free numbered name such as AGENTS.bak.1. **Accept and apply** confirms the displayed choices for every ready project.

The new AGENTS.md contains only the Praxis section. Instructions found only in the backup, including any project-specific testing or release rules, will be inactive until you merge them. Other files can still block installation.

### Bring back the rules you need

1. Select the project marked **Pending guidance review**. Choose **Review and merge AGENTS.md** to compare the original and active files.
2. Edit AGENTS.md yourself or choose **Copy merge prompt**. Run the prompt in the selected coding assistant in this project. The temporary Framework Adoption skill identifies conflicts, obsolete links and duplicate rules. Check its proposed merge before approving edits. Keep the Praxis section intact.
3. Choose **Refresh files** to check the result. **Mark reviewed** removes the temporary skill and clears the reminder. Both files stay in place.

To finish later, choose **Remove temporary skill** before closing so you can continue applying other Praxis changes. You can return to the comparison from Project details.

### Undo the installation

Keep the original backup unchanged. Rolling back the first installation or uninstalling the framework restores the original and removes that backup. If you edited the active instructions, Manager saves your edits in a separate backup named in the preview.

## Edit and save a framework version

1. Select the source release under **Manage frameworks**, then choose **Create draft**. Manager creates a draft beside a local release. For the included release or a protected source, choose a writable library.
2. Select **Open folder** to edit the Markdown in your usual editor. To add a skill, create its own folder under `skills` with a `SKILL.md` file. Use an existing skill as a template for the name, description, and guidance references. To retire a skill, remove its folder and update any links to it.
3. Manager loads the draft when you open it. Use **Reload files** if you edit files while the window is open.
4. Enter a newer framework version and an optional alias. **Add framework** checks the draft, saves a release beside it and adds the version to the list.

Use **Manage frameworks → Add from draft** to select a saved draft. Click **Install** to review it. Manager checks the draft’s structure and local links before adding it. Use **Browse** to find a draft elsewhere. **Open folder** shows the selected draft in Explorer. **Remove from list** forgets a saved path and leaves the files in place. **Delete draft** permanently deletes the chosen draft after confirmation.

Use **Add existing release** for a local release you already have. Select its manifest and enter an optional alias. **Use as current** remembers your choice when Manager restarts. Removing a release keeps its files and installed project copies.

If **Use as current** detects edits, choose **Yes** to open the review. Check the changed and excluded files, enter a newer version, and choose **Add and use framework**.

Select the new release and use **Apply framework** when you are ready to apply it to a project. Check skill retirements and any conflicts in the preview.

## Recover or remove

### Change your mind

Use **Roll back** to preview a return to the previous Praxis state. A rollback of the first adoption restores the original project guidance. Other rollbacks can restore the version, skill selection, or client routing used before the most recent change.

To remove Praxis from one project and restore its pre-adoption files, choose **Uninstall Praxis** in that project’s details. Inspect the preview and confirm. Resolve conflicts before applying. Keep the same checkout and its private history available during recovery.

### Repair or remove the Windows app

Close Manager before running setup again to repair it. To remove the app, go to Windows **Settings**, then **Apps**, **Installed apps**, and **Praxis by Mannstaedt**. Project skills, workspace preferences, and the project's rollback history remain available.

For rollout controls, release verification, and backup guidance, open **Settings** and choose **Administrator’s guide**.
