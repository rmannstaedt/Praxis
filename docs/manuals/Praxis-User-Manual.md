# Praxis Manager User Manual

## Install and start

Praxis Manager 1.7.4 installs engineering skills and guidance for Codex and Claude Code. The included framework is 1.6.2.

### Install Praxis Manager

- On Windows x64, install the x64 .NET 10 Desktop Runtime if it is missing. Run **PraxisManager-1.7.4-x64.exe** and review the license terms in setup.
- Setup always adds **Praxis Manager** to the Start menu for your Windows account. Choose **Create a desktop shortcut** on the Additional Tasks page if you also want a desktop shortcut.
- On the completed page, choose **Launch Praxis Manager**, **Open the user manual (PDF)**, or both. Select **Finish** to run what you selected.

### Find your way around

- Open **Praxis Manager** from Start or from the desktop shortcut you selected. The header shows the Manager version and the selected framework release.
- **Choose bundle** changes the framework release you are working with. The included release is ready to use on the first launch.
- Use **Settings** in the top-right corner for **About**, **User manual**, and **Administrator’s guide**. **About → View license** opens the full licenses and notices without a network connection.

## Add projects and apply skills

### Find your projects

Use **Add folder** to scan a workspace or **Add project** to add one exact folder. Click a row to inspect it. Check its box to include it in a batch.

**Remove** hides the checked projects in the current view, or the highlighted row. The confirmation shows saved settings and pending choices. Add a project again manually or use **Rescan** to rediscover it from a saved scan folder.

### Choose coding tools and modules

Open **Settings → Coding tools** to enable detected tools and choose a default. Use **Show all known tools** to enable a tool for a custom, test or planned installation. Use **Coding tools** after **Status** to select the tools for a project. Manager shows model names it reads from project settings. Choose the active model in the coding tool.

Manager reads local project files to suggest modules, such as WPF guidance or durable file guidance. Hover over a module to see what it covers and which other modules it includes. Open **Project and tool evidence** for the reasons behind the suggestions. A project declaration or an existing installation supplies its own choices.

The Praxis development checkout also appears in Projects. Review an update there as you would for another project. Its framework authoring and release directories are protected.

### Review before applying

Select **Review changes**. Check the preview and resolve any conflicts before choosing **Apply**. Reopen each selected coding tool so it discovers the guidance. Projects can use the installed skills with Manager closed.

### Update or undo a change

Use **Updates only** to select visible projects that can use a newer release. Choose a verified release first, then preview and apply as you would for a fresh installation. If an operation was interrupted and Manager offers **Preview recovery**, read the recovery plan before applying another change.

## Recover or remove

### Change your mind

Use **Roll back** to preview a return to the previous Praxis state. A rollback of the first adoption restores the original project guidance. Other rollbacks can restore the version, modules, or client routing used before the most recent change.

To remove Praxis from one project and restore its pre-adoption files, choose **Uninstall Praxis** in that project’s details. Inspect the preview and confirm. Resolve conflicts before applying. Keep the same checkout and its private history available during recovery.

### Repair or remove the Windows app

Close Manager before running setup again to repair it. To remove the app, go to Windows **Settings**, then **Apps**, **Installed apps**, and **Praxis Manager**. Project skills, workspace preferences, and the project's rollback history remain available.

For rollout controls, release verification, and backup guidance, open **Settings** and choose **Administrator’s guide**.
