# Praxis by Mannstaedt 1.9.9

The [installation contract](contracts/Installation.md) applies to this version. The earlier packaged RC1 and published documentation describe the original installer. Build to a separate disposable directory for development trials. The installed workflows used to develop Praxis remain on their own approved pin.

Install the x64 .NET 10 Desktop Runtime first. Run **PraxisManager-1.9.9-x64.exe**. Setup creates the **Praxis Manager** Start menu shortcut for the current Windows user and offers a desktop shortcut. The finish page offers **Launch Praxis by Mannstaedt** and **Open the user manual (PDF)**. The application includes framework `1.7.6`. Manager performs discovery, preview, application, rollback and recovery in C#. Projects receive instructions and supporting documents. Their build and test commands remain project-owned.

To upgrade, close Manager and run the new setup from the same Windows account. Setup replaces the existing per-user Manager in its standard installation folder, reusing the Start menu shortcut and the Windows Installed apps entry. To refresh an older desktop icon, select **Create a desktop shortcut** during setup. Both shortcuts use the blue icon installed with Praxis. Workspace settings and Praxis installations in projects are preserved.

Open **Settings** in Manager for **About**, the [User Manual](<manuals/Praxis User Manual.pdf>) and the [Administrator’s Guide](<manuals/Praxis Administrator Guide.pdf>). About shows the application and included kit versions and both full license notices. Both guides are installed as offline PDF files beside the application.

Close Manager and run the same setup to repair its files or a newer setup to upgrade. Setup verifies its own installation record and shortcut target before replacing them. If a location belongs to another application, preserve its contents and resolve the conflict first. Use **Settings → Apps → Installed apps → Praxis by Mannstaedt → Uninstall** to remove the application. This leaves projects, history and workspace preferences intact. The registration and removal steps still require verification on a disposable Windows profile.

Read the [Praxis Community and Professional licenses](../LICENSE) in setup or from **About → View license**. Keep the Praxis terms, [YamlDotNet license](../src/Praxis.Manager/YamlDotNet-LICENSE.txt), PDF guides and checksums with the executable when distributing the installer. The bundled framework installs its [own MIT notice](../kits/1.7.6/LICENSE) at `.agents/framework/LICENSE` inside each project.

## Local framework releases

Framework 1.7.6 is the only release included with Manager 1.9.9. Choose your skills in the project details and use **Apply framework** to preview the selected skills and their standards. See the [independent skill audit](Skill-Audit-1.7.1.md) for the framework changes.

Open **Manage frameworks** to edit a copy with **Create draft** and save it with **Add framework**. Keep the saved release folder at a stable local path. Manager remembers its location and checks that its files match the release when you select it.

Under **Manage frameworks**, select the version and choose **Use as current**. Manager remembers the choice and verifies the release when it restarts. If the saved release is unavailable, the notice explains the fallback to the included release. Review the selected projects, then choose **Apply framework → Apply**. Restart the coding client after adoption. A later framework can update review guidance without changing the project's analyser configuration. A candidate is for disposable trials until approved. Preview a deliberate downgrade for one row or use rollback to restore the previous installation from history.

## Choose projects

First launch starts empty. Choose **Add folder** to scan a workspace or **Add project** to include a specific root, even a nested folder without a recognised project marker. In the Projects toolbar, **Remove** hides the checked projects in the current view, or the highlighted project if none are checked there. The confirmation identifies manual entries, saved configurations and unapplied choices. Project files and history stay in place. Removed entries stay hidden across restarts. Add a project again manually or use **Rescan** to restore it if a saved scan folder still finds it. If you cancel a scan, the previous list remains visible and changes wait for a fresh scan.

**Locations** lets you manage scan folders, manual entries and exclusions. Manager saves workspace choices, coding tool preferences and verified local kit registrations in `%LOCALAPPDATA%\Praxis\Manager\workspaces.json`. A missing file starts an empty list. If the file cannot be read, use **Reload** after restoring access. For invalid contents **Back up and reset** preserves the old bytes and clears the list. A stale writer must reload before saving. For a temporary session that ignores existing preferences and saves nothing to them, launch with `--temporary-session`.

Manager carries pending project, skill and coding tool choices through a rescan or framework switch when they still fit. If the checkout or available choices change, the project’s status shows **On hold**. Choose **Apply framework** to compare the pending and current choices. **Preview pending choices** prepares a file preview and leaves the choices on hold until they are applied. **Keep current choices** clears the hold so you can edit the project again. The warning on close covers pending edits, including edits on hold. The scan status tooltip includes reference notes about choices set aside when removing a project from the list.

The scan looks up to three directories below each selected folder. It stops at a Git root, a Praxis lock or declaration, a Visual Studio project or solution, or a supported package marker (`package.json`, `pyproject.toml` or `Cargo.toml`). It skips the lab, hidden directories, links and common dependency and build folders. Add a nested project directly if its parent is already a project. The scan status tooltip reports unavailable paths and the last observation from this session when available. Saved paths remain available for retry after restarting. Previous observations never authorise project changes.

The Praxis development checkout appears as a regular project. Review changes there before applying them, then run the development verification command. The manager protects `framework/`, `kits/` and `releases/` inside the Praxis checkout from discovery and installation as separate targets. [Framework development](Shared-Source.md) governs those release inputs.

Under **Settings → Coding tools**, enable the detected tools you want to use and choose a default for new projects. Manager detects the Codex Windows app and looks for Codex and Claude Code on the Windows command path and in their usual per-user CLI locations. Use **Coding tools** after **Status** in each project row to select from the detected options. **Apply framework** previews the selected routes and their managed files. Multi-tool installations use a single copy of the shared guidance.

For a custom, test or planned installation, select **Show all known tools** in Settings. Manager labels each undetected tool. Check one to offer it in Projects even if it is unavailable locally. Clear its checkbox to remove that choice.

An unavailable tool can still have guidance installed in a project for use elsewhere. Open the project details to see the installed routes. Manager preserves those routes through a scan, and the change preview shows the routes it will retain or replace.

Choose the active model in the coding tool itself. Manager can show simple top-level `model` settings from `.codex/config.toml`, `.claude/settings.json` and `.claude/settings.local.json` up to 64 KiB each. Expand **Project and tool evidence** for sources and detected tool markers. Shared instructions such as `AGENTS.md` alone leave the tool unknown.

- Select a row to inspect the project and open **Apply framework** for it. If any boxes are checked, **Apply framework** previews the checked batch, including checks outside the filter.
- **Updates only** replaces the selection with visible installed projects that have a compatible version update. **Select all** includes all visible rows, including fresh installations. Filtering preserves checks outside the filter. **Clear** removes every check.
- **Manage frameworks** lists the included release and local releases by version and optional alias. **Add existing release** reads the version from a local `manifest.json`, then checks the structure and local Markdown links when you confirm. **Open folder** shows the framework files Manager reads. Setup places the included release under `frameworks\1.7.6` in the Manager installation folder. Use **Create draft** to make an editable copy. **Remove from list** leaves the release folder and installed project copies in place. Removing the current local release returns Manager to the included release.
- Use **Use as current** to verify a local release again, even if it is already selected. If Manager finds edits, click **Yes** to open the review. Manager uses the existing library when it can write there and otherwise uses `%LOCALAPPDATA%\Praxis\Manager\frameworks`. Review the changed and excluded files, enter a new version, and choose **Add and use framework** to save and select the verified release. Restore any changed manifest or catalogue and any missing declared file before reviewing these edits.
- When the included framework changes, Manager checks its structure and links and asks whether to use the changed files. You can apply accepted changes to projects through the usual review, including projects on the same release version. Setup and removal preserve edited framework files.
- Edit a name directly in the **Alias** column. Press Enter or leave the field to save, or press Escape to cancel the edit. Clear the field to remove the alias. Manager stores aliases in its local workspace preferences.
- The installed version comes from `.agents/framework.lock.json`. An unmanaged project can have existing engineering skills. The first-install preview checks for conflicts at managed destinations. Inventory never plans a deployment just to display a pin.

Manager accepts compatible 1.x frameworks newer than 1.6.2. The installer reopens each proposed lock before allowing installation. Keep old trials separate from new disposable checkouts.

### Edit a framework in Manager

1. Select the framework under **Manage frameworks**, then choose **Create draft**. Manager creates a sibling draft for a release in a writable local library. For the included release or a protected source, choose a writable library folder.
2. Select **Open folder** and edit the Markdown in your usual editor. To add a skill, create `skills/<name>/SKILL.md` with matching `name` and `description` front matter, the same shared guidance link and project companion reference as an existing skill. Keep its extra Markdown inside that skill folder. To remove a skill, remove its folder from the draft and repair any links to it. Manager reads the draft when the editor opens. Use **Reload files** after editing files while the editor is open.
3. In a project’s **Skills** list, choose which skills from the saved version to install. Each skill must work with the shared standards and its own supporting files.
4. Enter a newer framework version and, if you want, an alias. **Add framework** checks the draft, builds the release beside it and adds it to the list. The file changes update automatically as you edit the version or reload the draft. Select the new version and use **Apply framework** when you want to apply it to a project.

Open **Manage frameworks → Add from draft** to see saved drafts with their full paths. Select a draft and click **Install** to open its review. Manager checks the draft’s structure and local Markdown links before adding the framework. Select **Open folder** to inspect a draft in Explorer, or **Browse** to find one elsewhere. If a folder was deleted or moved, use **Remove from list** to forget its saved location. **Delete draft** permanently deletes the selected draft after confirmation. The confirmation shows the full path. Manager refuses deletion if it detects linked entries or files outside the draft layout.

When a project review lists a file as **Conflict**, choose **Compare and resolve** to see the local contents and the proposed change. **Keep local file** leaves the project out of the operation. **Save local copy** writes a separate copy for inspection. **Back up and replace** is available for a modified, previously managed file when verified history can establish the prior contents and the update supplies a replacement. Save the copy outside the project, then confirm **Apply** in the project preview. **Save to new draft** is available when the conflicting path maps directly to framework source.

The framework source and draft live separately from managed project files. A retired skill appears in the next project preview. Confirmed changes retire the files that match the previous receipt and keep project-owned companions. A local edit at a managed path needs reconciliation. Local releases created this way use the versioned skill inventory format and require a Manager that supports it.

## Adopt existing engineering skills

The framework includes [Domain Analysis](../framework/skills/domain-analysis/SKILL.md) in core for both clients. A project with its own active `domain-analysis` skill must resolve the naming conflict before adoption or upgrade. Manager leaves the project’s [domain record and profile](Shared-Source.md#domain-analysis-in-162) in place, including during downgrade and removal.

The first-install preview finds the eight original engineering workflow names using the top-level `name` in each skill's YAML front matter. It searches `.agents/skills`, `.ai/skills`, `.codex/skills`, `.github/skills` and `skills` in the project. A direct Markdown entry can use another filename if its declared identity is unambiguous. Reconcile contradictory names and ambiguous nested entries before installation. Manager archives each matched skill with its supporting files. The scan stops at nested Git repositories and worktrees. Local skills with other names remain in place. A `references/project-guidance.md` companion belongs to the project in every listed skill location, including nested skills. Manager keeps the file at its original path. Preserve links to it from the project profile if a new skill uses a different path. Check which guidance the new client can discover.

A retained instruction can depend on an ordinary file from an old skill. For example, a project companion might require a checklist stored beside it. If the checklist would disappear into the archive, the preview identifies the link and its target. Keep the required project rules in a project-owned location outside the outgoing package, update the reference and preview again. A replacement at the same path keeps the link available. Review its contents before accepting a change of behaviour.

Before adopting a replacement, compare the outgoing skills and references with the selected release and list any binding local clauses. Move each still-applicable unmatched rule into project-owned guidance with the maintainer's authority. Verify the selected client reaches that source, including required setup, manual acceptance, exact commands and plan bookkeeping. Review the resulting scope before confirming the adoption.

Confirming an adoption archives the old files outside the project, retires their old entry points and installs the pinned Praxis skills. By default, Manager preserves existing project instructions and adds a Praxis section when adopting legacy workflows.

### Replace project instructions and merge later

On first installation, select **Replace AGENTS.md and back up the original** only for the projects where you want a fresh start. This can resolve conflicting instructions in the root file. Other conflicts still require attention. Each preview names a free backup path, starting with `AGENTS.bak`, then `AGENTS.bak.1` and so on. The original also goes into private history. **Accept and apply** activates the Praxis section alone in that file. Project rules present only in the backup are inactive until restored.

Select a project marked **Pending guidance review** and choose **Review and merge AGENTS.md**. Compare the files, edit the active file yourself or choose **Copy merge prompt**. Run the prompt in the selected assistant in that project. The temporary Framework Adoption skill proposes a merge for your approval. Keep the Praxis section intact. **Refresh files** reloads your edits. **Mark reviewed** clears the reminder and removes the temporary merge skill while keeping both files. **Remove temporary skill** lets you postpone review without holding up other Praxis operations.

Full uninstall and rollback of the original adoption restore the old file and remove its unchanged project backup. Manager saves subsequent edits to the active file under a fresh backup name. A changed backup, a missing backup or a damaged Praxis section requires reconciliation first.

### Review project workflows

The **Apply framework** preview lists the projects and files affected when Praxis would replace local workflows. Choose **Accept and apply** to confirm the displayed changes for every ready project in one click. You can defer individual projects or open **Review project workflows** to compare guidance and choose which local workflows to keep. Choose **Review manually** to return to the file preview with your choices. Move any missing requirements into project-owned guidance separately, then reopen the preview. Upgrades and full uninstall also offer the comparison when Manager can compute their proposed states.

To ask your coding assistant for advice, open **Assistant assessment**. Manager prepares the prompt and temporary skill for the selected client. If preparation takes more than two seconds, the status area shows **Working… preparing assessment…** until it finishes. Inspect the displayed skill path, copy the prompt, and run it in the project. Verify that your client selects the displayed skill. When a project name is already in use, Manager chooses a numbered suffix. You can reopen the same review to resume a prepared assessment after restarting Manager. Finish or cancel the assessment before applying to that checkout, including from a temporary session. In a batch, other ready projects can still apply. Recovery of an interrupted write can proceed when it leaves the assessment files safe.

Close older Manager windows before upgrading. In the updated Manager you can resume or cancel an existing assessment from the same checkout. Finish or cancel outstanding assessments before going back to an older Manager. If a checkout has been renamed, restore its previous location before cancelling so Manager can verify the original assessment files.

Choose **Import assessment** to read the advisory report. Manager checks the report against the captured inputs and refreshes the proposal before you confirm. If the project or selected framework changes, review the new proposal. **Cancel assessment** removes the temporary skill files Manager still owns and identifies modified or extra files it preserves. Evidence and reports stay in your private Manager assessment folder for inspection. The framework receipt and rollback history track the confirmed framework operation separately.

An existing installation can have a recognizable Praxis section in `AGENTS.md` and lack its original installation history. In the update preview, choose **View AGENTS.md…** to read the whole file. If Manager proposes a change, the entire file after applying appears alongside the current file. Use **Go to Praxis section** to find the affected text, or **Open project folder** to inspect the file in your editor. If you edit it, open a fresh preview.

Close the viewer to return to the preview. **Accept and apply** approves the displayed update. Manager updates only the Praxis section if it needs to point to a different coding tool’s skills. It leaves the file as it is when the existing section already matches. A successful update creates a rollback point for that update. Full uninstall requires the original installation history.

## Review and apply

Use **Skills** in the project details to choose individual Praxis skills. New projects start with every skill checked. Existing projects start with their installed skills that are available in the selected release. Check new skills individually when you want to add them.

Manager includes every shared standards document supplied by the release. Installed skills direct the coding tool to the relevant standards. If you install only standards, your own project instructions can point to `.agents/framework/start.md`. A skill may refer to a related workflow you chose to omit, such as Refactor Planning referring to Implementation Plan. Install that skill too if you want to follow its link. An existing project declaration still supplies local verification requirements.

The manager rechecks the kit, project location, settings, lock, selected skills and current bytes before writing. It checks each file again before moving it and writes the lock last. Keep the installed managed files and lock together when recording a project revision. A fresh checkout contains the guidance needed by the client. Activation and independent verification are separate project responsibilities.

## Change the installed coding tools

1. Close client sessions for the project. Open Manager and select the project **row**. Install with Codex first if this is a new adoption. Moves are individual, irrespective of the checked projects.
2. Select the exact installed release under **Manage frameworks** and choose **Use as current**. Keep the matching adoption archive available. Apply or revert pending skill edits separately.
3. Use the coding tool selector in the project row. Choose **Review coding tool changes** or check the project and choose **Apply framework**. Inspect the target, version and file decisions. Confirm to change the installed tools while keeping the framework, skill selection, project verification and existing client settings.
4. Open a fresh session in the destination client. Check its skill list and project instructions before assigning work. Credentials, conversations and subscriptions stay with their respective clients.

Codex discovers the managed skills under `.agents/skills`. Claude Code uses `.claude/skills` and the separate `.claude/rules/praxis.md` rule. Manager preserves existing `CLAUDE.md` files. Where adoption added a section to `AGENTS.md`, only that section switches routes. Project companions remain in their original `.agents/skills/<name>/references/project-guidance.md` locations. Empty folders may remain. See [installation contract](contracts/Installation.md).

Within one Git repository, choose a single installation along each parent-to-child path. A nested Git repository has its own discovery boundary. When you select a change, Manager checks ancestors for inherited activations and looks below the selected root for existing managed installations, excluding ignored locations and independent checkouts. Sibling projects can have separate installations.

If Manager reports an occupied path, competing command, override or ambiguous instruction, cancel. Preserve the existing file and reconcile its purpose before rescanning. Do not remove personal skills or local requirements to force a move. Personal and system settings may also affect discovery.

A personal command or project guidance file can link directly to a skill that will move. Manager checks those links even in guidance retained for a deselected Praxis skill. If a link blocks the move, check the named document. Where possible, point it to equivalent shared guidance that will remain in both layouts. For an ambiguous character reference, use literal text or percent encoding. Preview again after editing. Keep the current integration if both layouts cannot honour the requirement.

**Roll back** returns the project to the preceding integration, including when both versions are identical. Manager stops if it finds an extra generated Praxis rule or skill outside the managed files, including a renamed copy or a deselected skill. Inspect the reported path, reconcile the copy and retry. Independent personal skills remain in place. After an interruption use **Preview recovery** first. Confirm the named destination and restart the client only after Manager reports success. **Uninstall Praxis** restores the pre-adoption files directly, including after a move.

## Change versions or uninstall Praxis

Choose a release first. Use **Apply framework** to preview a newer release for the selected project or the checked batch. To return to an earlier supported release newer than 1.6.2, select one row and choose **Preview downgrade**. This can install a release the working copy has never used. Manager keeps the installed skills available in the older release and shows the file changes before confirmation. Rolling it back restores the installation from before the downgrade.

To return directly to the original project after several changes, select one row and choose **Uninstall Praxis** in the project details. Check the paths and confirm the individual preview. The installer verifies the complete history and restores displaced files at their original locations. It removes the unique guidance section it installed while preserving text added around it. Conflicting destinations and ambiguous guidance stop the change. A later adoption starts a new history.

When the complete history is unavailable, project details explain why full uninstall is unavailable. **Roll back** remains available if Manager can verify a recent rollback point for this checkout.

## Undo or recover

Use **Roll back** with one or more matching projects checked. The preview shows the previous version and file changes. An upgrade rollback restores the previous Praxis bytes and lock. Rolling back the first adoption removes that installation and restores the archived engineering files and original `AGENTS.md` at their old paths. A rollback of a skill change restores the prior selection. Each rollback moves back one installation and leaves the earlier history available. Empty directories can remain.

When rolling back to a legacy installation, the preview checks that its guidance selection agrees with the current project declaration. The preview identifies the conflict.

Each checkout has its own rollback records in `%LOCALAPPDATA%\Praxis\Manager\History\v3\<directory-id>`. The project and the Windows user profile can be on different drives. It contains the previous and current managed bytes, archived legacy files and transaction state. Manager creates new history slots for the current Windows user, SYSTEM and local Administrators. Before writing, it checks the permissions of an existing slot and its history records. If Manager reports broader access on an older slot or a restored backup, restrict the permissions on the reported slot and its records before retrying. Published files keep their recorded project access or inherit the destination's access when first added. An original restored from older history without recorded permissions stays private. Cloning the workflow files leaves private history behind. Restore a moved checkout to its original location before undoing changes.

Manage a checkout from one Windows account. Each account has its own recovery records and assessment holds. Give each developer a separate checkout.

Earlier versions stored records under `.praxis-history\v2` beside the project. Scans and previews leave those records in place. On the next approved change, Manager validates the checkout and journal chain and compares the copy byte for byte before retiring the old records. Recover an interrupted operation at its original location first. If two copies disagree, keep both and investigate. Use 1.9.9 or later for that checkout after migration. Older versions only know the old location.

Installation, update and recovery stop before writing a project lock around an existing private history directory. Uninstall and rollback check the same boundary before removing the lock so it can be restored after an interruption. Select the intended project root and preserve the existing store. The Git reader supports ordinary files and packed references, including registered linked worktrees. It refuses reftable repositories.

A rescan can find an interrupted uninstall within the scan scope even after the last project marker has disappeared. If interrupted, return to that project's details and choose **Preview recovery**. The preview shows the files and routing from just before the interrupted action. When the interrupted action was a rollback, recovery can restore the installed Praxis files and remove a legacy file that briefly returned. A local edit, missing backup or damaged journal can prevent recovery. Preserve the project and its history directory, compare the affected files and reconcile them before retrying. Do not delete the marker to force an update.

## Development checks

Open [Praxis.slnx](../Praxis.slnx) and start **Praxis.Manager**. Follow the [verification guide](Verification.md) for release, integration and isolated setup trials. The framework is embedded from the exact selected [kit](../kits/1.7.6/manifest.json). A trusted compatible kit may update or retire released skills. Preview the resulting project files before applying it.
