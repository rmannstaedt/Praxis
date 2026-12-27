# Praxis Manager User Manual

## Install and start

Praxis Manager 1.8.9 installs engineering skills and guidance for Codex and Claude Code. The included framework is 1.7.2.

### Install Praxis Manager

- On Windows x64, install the x64 .NET 10 Desktop Runtime if it is missing. Run **PraxisManager-1.8.9-x64.exe** and review the license terms in setup.
- Setup always adds **Praxis Manager** to the Start menu for your Windows account. Choose **Create a desktop shortcut** on the Additional Tasks page if you also want a desktop shortcut.
- On the completed page, choose **Launch Praxis Manager**, **Open the user manual (PDF)**, or both. Select **Finish** to run what you selected.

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

## Edit and save a framework version

1. Select the source release under **Manage frameworks**, then choose **Create draft**. Manager creates a draft beside a local release. For the included release or a protected source, choose a writable library.
2. Select **Open folder** to edit the Markdown in your usual editor. To add a skill, create its own folder under `skills` with a `SKILL.md` file. Use an existing skill as a template for the name, description, and guidance references. To retire a skill, remove its folder and update any links to it.
3. Manager loads the draft when you open it. Use **Reload files** if you edit files while the window is open.
4. Enter a newer framework version and an optional alias. **Add framework** checks the draft, saves a release beside it and adds the version to the list.

Use **Manage frameworks → Add from draft** to select a saved draft. Click **Install** to review it. Manager checks the draft’s structure and local links before adding it. Use **Browse** to find a draft elsewhere. **Open folder** shows the selected draft in Explorer. **Remove from list** forgets a saved path and leaves the files in place. **Delete draft** permanently deletes the chosen draft after confirmation.

Use **Add existing release** for a local release you already have. Select its manifest file and enter an alias if you want one. Removing a release from the list keeps its files and installed project copies.

Select the new release and use **Apply framework** when you are ready to apply it to a project. Check skill retirements and any conflicts in the preview.

## Recover or remove

### Change your mind

Use **Roll back** to preview a return to the previous Praxis state. A rollback of the first adoption restores the original project guidance. Other rollbacks can restore the version, skill selection, or client routing used before the most recent change.

To remove Praxis from one project and restore its pre-adoption files, choose **Uninstall Praxis** in that project’s details. Inspect the preview and confirm. Resolve conflicts before applying. Keep the same checkout and its private history available during recovery.

### Repair or remove the Windows app

Close Manager before running setup again to repair it. To remove the app, go to Windows **Settings**, then **Apps**, **Installed apps**, and **Praxis Manager**. Project skills, workspace preferences, and the project's rollback history remain available.

For rollout controls, release verification, and backup guidance, open **Settings** and choose **Administrator’s guide**.
