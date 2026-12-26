# Praxis Manager 1.8.0

The [installation contract](contracts/Installation.md) applies to this version. The earlier packaged RC1 and published documentation describe the original installer. Build to a separate disposable directory for development trials. The installed workflows used to develop Praxis remain on their own approved pin.

Install the x64 .NET 10 Desktop Runtime first. Run **PraxisManager-1.8.0-x64.exe**. Setup creates the Start menu shortcut for the current Windows user and offers a desktop shortcut. The finish page offers to launch Manager and open the user manual. The existing 1.8.0 installer includes framework `1.6.2`. New builds include `1.7.1`. Manager performs discovery, preview, application, rollback and recovery in C#. Projects receive instructions and supporting documents. Their build and test commands remain project-owned.

To upgrade, close Manager and run the new setup from the same Windows account. Setup replaces the existing per-user Manager in its standard installation folder, reusing the Start menu shortcut and the Windows Installed apps entry. Workspace settings and Praxis installations in projects are preserved.

Open **Settings** in Manager for **About**, the [User Manual](manuals/Praxis-User-Manual.pdf) and the [Administrator’s Guide](manuals/Praxis-Administrators-Guide.pdf). About shows the application and included kit versions and both full license notices. Both guides are installed as offline PDF files beside the application.

Close Manager and run the same setup to repair its files or a newer setup to upgrade. Setup verifies its own installation record and shortcut target before replacing them. If a location belongs to another application, preserve its contents and resolve the conflict first. Use **Settings → Apps → Installed apps → Praxis Manager → Uninstall** to remove the application. This leaves projects, history and workspace preferences intact. The registration and removal steps still require verification on a disposable Windows profile.

Read the [Praxis Community and Professional licenses](../LICENSE) in setup or from **About → View license**. Keep the Praxis terms, [YamlDotNet license](../src/Praxis.Manager/YamlDotNet-LICENSE.txt), PDF guides and checksums with the executable when distributing the installer. The bundled framework installs its [own MIT notice](../kits/1.7.1/LICENSE) at `.agents/framework/LICENSE` inside each project.

## Local framework releases

Manager starts with its included kit. To use [1.7.1](../kits/1.7.1/manifest.json) with the original 1.8.0 setup, choose **Choose bundle → Import local release** and select its `manifest.json`. Keep the complete release folder in place. See the [independent skill audit](Skill-Audit-1.7.1.md) for what changed. Select a project and use **Review changes** to preview the eight core skills, including Domain Analysis. UI Review is available with UI or WPF. When Manager includes 1.7.1, the release is available to preview immediately.

For a later approved release, use a stable local copy of its **whole folder** from the [archive](../kits/index.json), outside a checkout that may change branches. Keep a backup and obtain the manifest SHA-256 independently. A registration only remembers where to look. It does not keep a copy.

Use **Choose bundle → Import local release**, review the selected projects, then choose **Review changes → Apply**. Restart the coding client after adoption. A later framework can update review guidance without changing the project's analyser configuration. A candidate is for disposable trials until approved. After a restart Manager selects the included framework again. Reselect any later release you wish to use. Preview a deliberate downgrade for one row or use rollback to restore the previous installation from history.

## Choose projects

First launch starts empty. Choose **Add folder** to scan a workspace or **Add project** to include a specific root, even a nested folder without a recognised project marker. In the Projects toolbar, **Remove** hides the checked projects in the current view, or the highlighted project if none are checked there. The confirmation identifies manual entries, saved configurations and unapplied choices. Project files and history stay in place. Removed entries stay hidden across restarts. Add a project again manually or use **Rescan** to restore it if a saved scan folder still finds it. If you cancel a scan, the previous list remains visible and changes wait for a fresh scan.

**Locations** lets you manage scan folders, manual entries and exclusions. Manager saves workspace choices, coding tool preferences and verified local kit registrations in `%LOCALAPPDATA%\Praxis\Manager\workspaces.json`. A missing file starts an empty list. If the file cannot be read, use **Reload** after restoring access. For invalid contents **Back up and reset** preserves the old bytes and clears the list. A stale writer must reload before saving. For a temporary session that ignores existing preferences and saves nothing to them, launch with `--temporary-session`.

An unapplied module or tool choice belongs to the checkout you reviewed. If that checkout becomes unavailable, Manager holds the choice until it can verify the same project again. If the checkout, pin or declaration changes, or you remove the project, open **Skipped** for a read-only note of the previous choices. Reselect them if they still apply. The saved project list is written when you confirm removal. The warning on close is for pending edits, including edits on hold. Rollback and uninstall previews warn before discarding pending edits.

The scan looks up to three directories below each selected folder. It stops at a Git root, a Praxis lock or declaration, a Visual Studio project or solution, or a supported package marker (`package.json`, `pyproject.toml` or `Cargo.toml`). It skips the lab, hidden directories, links and common dependency and build folders. Add a nested project directly if its parent is already a project. **Skipped** reports unavailable paths and the last observation from this session when available. Saved paths remain available for retry after restarting. Previous observations never authorise project changes.

The Praxis development checkout appears as a regular project. Review changes there before applying them, then run the development verification command. The manager protects `framework/`, `kits/` and `releases/` inside the Praxis checkout from discovery and installation as separate targets. [Framework development](Shared-Source.md) governs those release inputs.

Under **Settings → Coding tools**, enable the detected tools you want to use and choose a default for new projects. Manager detects the Codex Windows app and looks for Codex and Claude Code on the Windows command path and in their usual per-user CLI locations. Use **Coding tools** after **Status** in each project row to select from the detected options. **Review changes** previews the selected routes and their managed files. Multi-tool installations use a single copy of the shared guidance.

For a custom, test or planned installation, select **Show all known tools** in Settings. Manager labels each undetected tool. Check one to offer it in Projects even if it is unavailable locally. Clear its checkbox to remove that choice.

An unavailable tool can still have guidance installed in a project for use elsewhere. Open the project details to see the installed routes. Manager preserves those routes through a scan, and the change preview shows the routes it will retain or replace.

Choose the active model in the coding tool itself. Manager can show simple top-level `model` settings from `.codex/config.toml`, `.claude/settings.json` and `.claude/settings.local.json` up to 64 KiB each. Expand **Project and tool evidence** for sources and detected tool markers. Shared instructions such as `AGENTS.md` alone leave the tool unknown.

- Click a row to inspect its location, installation, modules and previous version. Use its checkbox to include it in a batch.
- **Updates only** replaces the selection with visible installed projects that have a compatible version update. **Select all** includes all visible rows, including fresh installations. Filtering preserves checks outside the filter. **Clear** removes every check.
- **Choose bundle** lists the included release and remembered local releases. Select **Import local release** and choose its `manifest.json`. Supply the SHA-256 of that file from an independent, trusted source. Manager checks the digest and validates the package contents, paths, modules and contracts. A second digest for the same registered version requires reconciliation. A saved registration records a path, version and digest. Selecting it checks the files again. Forgetting it removes the registration only. On restart the included release is selected.
- The installed version comes from `.agents/framework.lock.json`. An unmanaged project can have existing engineering skills. The first-install preview checks for conflicts at managed destinations. Inventory never plans a deployment just to display a pin.

Manager accepts framework 1.6.2 and compatible later 1.x kits. It rejects earlier kits and project locks. The installer reopens each proposed lock before allowing installation. Keep old trials separate from new disposable checkouts.

### Edit a framework in Manager

1. Select the framework under **Choose bundle**, then choose **Create draft from …**. Manager creates a sibling draft for a release in a writable local library. For the included release or a protected source, choose a writable library folder. Use **Resume** or **Open framework draft** to continue later.
2. Select **Open folder** and edit the Markdown in your usual editor. To add a skill, create `skills/<name>/SKILL.md` with matching `name` and `description` front matter, the same shared guidance link and project companion reference as an existing skill. Keep its extra Markdown inside that skill folder. To remove a skill, remove its folder from the draft and repair any links to it. Reload the files in Manager and choose modules for your skills. Manager remembers module choices with the draft.
3. Enter a newer framework version and choose **Review version**. Review the added, updated and retired files. **Save as new version** builds a verified copy beside the draft and registers it under **Choose bundle**. Keep the saved folder available. Select it and use **Review changes** when you want to apply it to a project.

The framework source and draft live separately from managed project files. A retired skill appears in the next project preview. Confirmed changes retire the files that match the previous receipt and keep project-owned companions. A local edit at a managed path needs reconciliation. Local releases created this way use the versioned skill inventory format and require a Manager that supports it.

## Adopt existing engineering skills

The framework includes [Domain Analysis](../framework/skills/domain-analysis/SKILL.md) in core for both clients. A project with its own active `domain-analysis` skill must resolve the naming conflict before adoption or upgrade. Manager leaves the project’s [domain record and profile](Shared-Source.md#domain-analysis-in-162) in place, including during downgrade and removal.

The first-install preview finds the eight original engineering workflow names using the top-level `name` in each skill's YAML front matter. It searches `.agents/skills`, `.ai/skills`, `.codex/skills`, `.github/skills` and `skills` in the project. A direct Markdown entry can use another filename if its declared identity is unambiguous. Reconcile contradictory names and ambiguous nested entries before installation. Manager archives each matched skill with its supporting files. The scan stops at nested Git repositories and worktrees. Local skills with other names remain in place. A `references/project-guidance.md` companion belongs to the project in every listed skill location, including nested skills. Manager keeps the file at its original path. Preserve links to it from the project profile if a new skill uses a different path. Check which guidance the new client can discover.

A retained instruction can depend on an ordinary file from an old skill. For example, a project companion might require a checklist stored beside it. If the checklist would disappear into the archive, the preview identifies the link and its target. Keep the required project rules in a project-owned location outside the outgoing package, update the reference and preview again. A replacement at the same path keeps the link available. Review its contents before accepting a change of behaviour.

Before adopting a replacement, compare the outgoing skills and references with the selected release and list any binding local clauses. Move each still-applicable unmatched rule into project-owned guidance with the maintainer's authority. Verify the selected client reaches that source, including required setup, manual acceptance, exact commands and plan bookkeeping. Review the resulting scope before confirming the adoption.

Confirming an adoption archives the old files outside the project, retires their old entry points and installs the pinned Praxis skills. The preview also includes the routing change to `AGENTS.md`. Existing project standards and gate commands continue to apply. Where the project has no declaration, a retiring UI review skill selects the Praxis UI module automatically.

## Review and apply

Modules select optional engineering guidance. Core is always included. For a project without a Praxis installation or a project declaration, Manager reads source and project manifests to look for evidence of applicable modules. The scan skips nested Git checkouts, linked paths and common build folders. Expand **Project and tool evidence** to see a file and reason for each suggestion. **Skipped** lists eligible inputs that could not be inspected. After resolving a scan warning, rescan to refresh the suggestions. You can adjust the suggestions before applying. Dependencies are added automatically. Installed choices are retained. Where `.agents/framework.json` exists, it owns selection and names the project's Markdown verification guide.

Hover over a module to see what it covers, when to choose it and which other modules it includes. **Services** covers APIs, hosted services and background jobs. **UI review** covers usability and accessibility across UI frameworks. **WPF** adds guidance for XAML, data binding, MVVM and the WPF UI thread, and includes **UI review** and **.NET**.

Choose **Review changes** and inspect the versions and file decisions for each project. Hover over a file for the previous and proposed hashes. A preview is read-only. Cancel to leave all projects untouched. **Apply** changes only the ready projects listed there. If more than one project is ready, coding-tool changes are set aside for individual review and their choices are retained. Conflicts, incompatible inputs and projects already current are skipped. The result reports successes and failures separately, including when the list cannot refresh. If a refresh fails, rescan to enable further project changes.

The manager rechecks the kit, project location, settings, lock, selected modules and current bytes before writing. It checks each file again before moving it and writes the lock last. Keep the installed managed files and lock together when recording a project revision. A fresh checkout contains the guidance needed by the client. Activation and independent verification are separate project responsibilities.

## Change the installed coding tools

1. Close client sessions for the project. Open Manager and select the project **row**. Install with Codex first if this is a new adoption. Moves are individual, irrespective of the checked projects.
2. Select the exact installed release under **Choose bundle**. Keep the matching adoption archive available. Apply or revert pending module edits separately.
3. Use the coding tool selector in the project row. Choose **Review coding tool changes** or check the project and choose **Review changes**. Inspect the target, version and file decisions. Confirm to change the installed tools while keeping the framework, module set, project verification and existing client settings.
4. Open a fresh session in the destination client. Check its skill list and project instructions before assigning work. Credentials, conversations and subscriptions stay with their respective clients.

Codex discovers the managed skills under `.agents/skills`. Claude Code uses `.claude/skills` and the separate `.claude/rules/praxis.md` rule. Manager preserves existing `CLAUDE.md` files. Where adoption added a section to `AGENTS.md`, only that section switches routes. Project companions remain in their original `.agents/skills/<name>/references/project-guidance.md` locations. Empty folders may remain. See [installation contract](contracts/Installation.md).

Within one Git repository, choose a single installation along each parent-to-child path. A nested Git repository has its own discovery boundary. When you select a change, Manager checks ancestors for inherited activations and looks below the selected root for existing managed installations, excluding ignored locations and independent checkouts. Sibling projects can have separate installations.

If Manager reports an occupied path, competing command, override or ambiguous instruction, cancel. Preserve the existing file and reconcile its purpose before rescanning. Do not remove personal skills or local requirements to force a move. Personal and system settings may also affect discovery.

A personal command or project guidance file can link directly to a skill that will move. Manager checks those links even in guidance retained for a deselected Praxis module. If a link blocks the move, check the named document. Where possible, point it to equivalent shared guidance that will remain in both layouts. For an ambiguous character reference, use literal text or percent encoding. Preview again after editing. Keep the current integration if both layouts cannot honour the requirement.

**Roll back** returns the project to the preceding integration, including when both versions are identical. Manager stops if it finds an extra generated Praxis rule or skill outside the managed files, including a renamed copy or one from an unselected module. Inspect the reported path, reconcile the copy and retry. Independent personal skills remain in place. After an interruption use **Preview recovery** first. Confirm the named destination and restart the client only after Manager reports success. **Uninstall Praxis** restores the pre-adoption files directly, including after a move.

## Change versions or uninstall Praxis

Choose a release first. A newer release can be applied to checked projects through **Review changes**. To return to an earlier supported release (1.6.2 or later), select one row and choose **Preview downgrade**. This can install a release the working copy has never used. Manager checks the target modules and records a new change. Rolling it back restores the installation from before the downgrade.

To return directly to the original project after several changes, select one row and choose **Uninstall Praxis** in the project details. Check the paths and confirm the individual preview. The installer verifies the complete history and restores displaced files at their original locations. It removes the unique guidance section it installed while preserving text added around it. Conflicting destinations and ambiguous guidance stop the change. A later adoption starts a new history.

If the original history is missing, choose **Check history backup** and point to a saved folder containing `previous.json`. The check reads the archive in place. It validates the chain against the checkout and pin. Verify the backup origin before restoring it to the indicated location. Preserve other history separately, then rescan. A different clone or an incomplete backup cannot establish the displaced originals. Recover the original checkout and its matching archive or reconcile its files manually.

## Undo or recover

Use **Roll back** with one or more matching projects checked. The preview shows the previous version and file changes. An upgrade rollback restores the previous Praxis bytes and lock. Rolling back the first adoption removes that installation and restores the archived engineering files and original `AGENTS.md` at their old paths. A module-only change restores the prior selection. Each rollback moves back one installation and leaves the earlier history available. Empty directories can remain.

If a previous installation's modules differ from the current project declaration, reconcile the declaration with the desired version before rolling back. The preview identifies the conflict.

Local rollback data lives in `.praxis-history/v2/<directory-id>` outside the containing projects on the same volume. It contains the previous and current managed bytes, archived legacy files and transaction state. Manager creates new history slots for the current Windows user, SYSTEM and local Administrators. Before writing, it checks the permissions of an existing slot and its history records. If Manager reports broader access on an older slot or a restored backup, restrict the permissions on the reported slot and its records before retrying. Published files keep their recorded project access or inherit the destination's access when first added. An original restored from older history without recorded permissions stays private. Each checkout has its own recovery records. Cloning the workflow files leaves private history behind. Restore a moved checkout to its original location before undoing changes.

Installation, update and recovery stop before writing a project lock around an existing private history directory. Uninstall and rollback check the same boundary before removing the lock so it can be restored after an interruption. Select the intended project root and preserve the existing store. The Git reader supports ordinary files and packed references, including registered linked worktrees. It refuses reftable repositories.

A rescan can find an interrupted uninstall within the scan scope even after the last project marker has disappeared. If interrupted, return to that project's details and choose **Preview recovery**. The preview shows the files and routing from just before the interrupted action. When the interrupted action was a rollback, recovery can restore the installed Praxis files and remove a legacy file that briefly returned. A local edit, missing backup or damaged journal can prevent recovery. Preserve the project and its history directory, compare the affected files and reconcile them before retrying. Do not delete the marker to force an update.

## Development checks

Open [Praxis.slnx](../Praxis.slnx) and start **Praxis.Manager**. Follow the [verification guide](Verification.md) for release, integration and isolated setup trials. The framework is embedded from the exact selected [kit](../kits/1.7.1/manifest.json). A trusted compatible kit may update content or explicitly retire an optional module within the known file inventory. New paths, schema changes or major-version migrations require a compatible Manager.
