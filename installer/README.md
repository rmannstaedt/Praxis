# Praxis Manager 1.6.1

The [Stage 1 contract](../docs/contracts/004-installation.md) applies to this version. The earlier packaged RC1 and published documentation describe the original installer. Build to a separate disposable directory for development trials. The installed workflows used to develop Praxis remain on their own approved pin.

Install the x64 .NET 10 Desktop Runtime first. Run **PraxisManager-1.6.1-x64.exe**, then open **Praxis Manager** from Start. Setup installs the application and notices for the current Windows user. It never searches for projects. Manager includes framework `1.6.1` and performs discovery, preview, application, rollback and recovery in C#. It never launches a project script or changes Git settings. The framework includes its PowerShell review tools.

Close Manager and run the same setup to repair its files or a newer setup to upgrade. Setup verifies its own installation record and shortcut target before replacing them. If a location belongs to another application, preserve its contents and resolve the conflict first. Use **Settings → Apps → Installed apps → Praxis Manager → Uninstall** to remove the application. This leaves projects, history and workspace preferences intact. The registration and removal steps still require verification on a disposable Windows profile.

Keep the [Praxis MIT License](../LICENSE) and [YamlDotNet license](Praxis.Installer/YamlDotNet-LICENSE.txt) with the executable when distributing the installer. The framework installs the Praxis notice at `.agents/framework/LICENSE` inside each project.

## Local framework releases

Manager starts with the [included 1.6.1 kit](../kits/1.6.1/manifest.json). Select a project and use **Review changes** to preview the eight core skills, including Domain Analysis. UI Review is available with UI or WPF. No separate framework download or import is required.

For a later approved release, use a stable local copy of its **whole folder** from the [archive](../kits/index.json), outside a checkout that may change branches. Keep a backup and obtain the manifest SHA-256 independently. A registration only remembers where to look. It does not keep a copy.

Use **Choose bundle → Import local release**, review the selected projects, then choose **Review changes → Apply**. Restart the coding client after adoption. A later framework can update review guidance without changing the project's analyser configuration. A candidate is for disposable trials until approved. After a restart Manager selects the included framework again. Reselect any later release you wish to use. Preview a deliberate downgrade for one row or use rollback to restore the previous installation from history.

## Choose projects

First launch starts empty. Choose **Add folder** to scan a workspace or **Add project** to include a specific root, even a nested folder without a recognised project marker. **Rescan** reads them again. If you cancel a scan, the previous list remains visible and changes wait for a fresh scan. **Remove from list** hides a project from future scans. **Locations** lets you forget a scan folder, remove a manual entry or include a hidden project again. These actions leave every project and its history in place. Manager saves workspace choices and verified local kit registrations in `%LOCALAPPDATA%\Praxis\Manager\workspaces.json`. It reads them at startup. A missing file starts an empty list. If the file cannot be read, use **Reload** after restoring access. For invalid contents **Back up and reset** preserves the old bytes and clears the list. A stale writer must reload before saving. For a temporary session that ignores existing preferences and saves nothing to them, launch with `--temporary-session`.

An unapplied module choice belongs to the checkout you reviewed. If that checkout becomes unavailable, Manager holds the choice until it can verify the same project again. If the checkout, pin or declaration changes, or you remove the project, open **Skipped** for a read-only note of the previous choices. Reselect them if they still apply. The notes last for the current session and are cleared when you confirm a release switch or reset. Rollback and uninstall previews warn before discarding pending edits.

The scan looks up to three directories below each selected folder. It stops at a Git root, a Praxis lock or declaration, a Visual Studio project or solution, or a supported package marker (`package.json`, `pyproject.toml` or `Cargo.toml`). It skips the Praxis source, the lab, hidden directories, links and common dependency and build folders. Add a nested project directly if its parent is already a project. **Skipped** reports unavailable paths and the last observation from this session when available. Saved paths remain available for retry after restarting. Previous observations never authorise project changes.

**Detected** identifies Codex and Claude Code markers. Expand **Project and tool evidence** for the files and provider. Shared instructions such as `AGENTS.md` alone leave the tool unknown. Manager can display simple top-level `model` settings from `.codex/config.toml`, `.claude/settings.json` and `.claude/settings.local.json` up to 64 KiB each. More complex configurations can remain unknown. A local setting cannot establish which model is running. Detected clients are independent of the active integration shown in project details.

- Click a row to inspect its location, installation, modules and previous version. Use its checkbox to include it in a batch.
- **Updates only** replaces the selection with visible installed projects that have a compatible version update. **Select all** includes all visible rows, including fresh installations. Filtering preserves checks outside the filter. **Clear** removes every check.
- **Choose bundle** lists the included release and remembered local releases. Select **Import local release** and choose its `manifest.json`. Supply the SHA-256 of that file from an independent, trusted source. Manager checks the digest and validates the package contents, paths, modules and contracts. A second digest for the same registered version requires reconciliation. A saved registration records a path, version and digest. Selecting it checks the files again. Forgetting it removes the registration only. On restart the included release is selected.
- The installed version comes from `.agents/framework.lock.json`. An unmanaged project can have existing engineering skills. The first-install preview checks for conflicts at managed destinations. Inventory never plans a deployment just to display a pin.

Manager 1.6.1 accepts the built-in MIT 1.6.1 framework and compatible later 1.x kits. It rejects earlier kits and project locks. The installer reopens each proposed lock before allowing installation. Keep old trials separate from new disposable checkouts.

## Adopt existing engineering skills

The 1.6.1 framework adds [Domain Analysis](../framework/payload/skills/domain-analysis/SKILL.md) to core for both clients. A project with its own active `domain-analysis` skill must resolve the naming conflict before adoption or upgrade. Manager leaves the project’s [domain record and profile](../framework/Migrations.md) in place, including during downgrade and removal.

The first-install preview finds the eight original engineering workflow names using the top-level `name` in each skill's YAML front matter. It searches `.agents/skills`, `.ai/skills`, `.codex/skills`, `.github/skills` and `skills` in the project. A direct Markdown entry can use another filename if its declared identity is unambiguous. Reconcile contradictory names and ambiguous nested entries before installation. Manager archives each matched skill with its supporting files. The scan stops at nested Git repositories and worktrees. Local skills with other names remain in place. A `references/project-guidance.md` companion belongs to the project in every listed skill location, including nested skills. Manager keeps the file at its original path. Preserve links to it from the project profile if a new skill uses a different path. Check which guidance the new client can discover.

A retained instruction can depend on an ordinary file from an old skill. For example, a project companion might require a checklist stored beside it. If the checklist would disappear into the archive, the preview identifies the link and its target. Keep the required project rules in a project-owned location outside the outgoing package, update the reference and preview again. A replacement at the same path keeps the link available. Review its contents before accepting a change of behaviour.

Confirming an adoption archives the old files outside the project, retires their old entry points and installs the pinned Praxis skills. The preview also includes the routing change to `AGENTS.md`. Existing project standards and gate commands continue to apply. Where the project has no declaration, a retiring UI review skill selects the Praxis UI module automatically.

## Review and apply

Core is always included. For a project without `.agents/framework.json`, choose optional modules in its details panel. Dependencies are added automatically. Each choice checks that project. Where a declaration exists, it owns selection and adapter requirements.

Choose **Review changes** and inspect the versions and file decisions for each project. Hover over a file for the previous and proposed hashes. A preview is read-only. Cancel to leave all projects untouched. **Apply** changes only the ready projects listed there. Conflicts, incompatible inputs and projects already current are skipped. The result reports successes and failures separately. A failure in one project does not undo a successful update elsewhere.

The manager rechecks the kit, project location, settings, lock, selected modules and current bytes before writing. It checks each file again before moving it and writes the lock last. Keep the installed managed files and lock together when recording a project revision. A fresh checkout contains its own guidance and tools. Activation and independent verification are separate project responsibilities.

## Move between Codex and Claude Code

1. Close client sessions for the project. Open Manager and select the project **row**. Install with Codex first if this is a new adoption. Moves are individual, irrespective of the checked projects.
2. Select the exact installed release under **Choose bundle**. Keep the matching adoption archive available. Apply or revert pending module edits separately.
3. Choose **Move to Claude Code** or **Move to Codex**. Inspect the target, version and file decisions. Cancel to leave the checkout unchanged. Confirm to change the active integration while keeping the framework, module set, project verification and existing client settings.
4. Open a fresh session in the destination client. Check its skill list and project instructions before assigning work. Credentials, conversations and subscriptions stay with their respective clients.

Codex discovers the managed skills under `.agents/skills`. Claude Code uses `.claude/skills` and the separate `.claude/rules/praxis.md` rule. Manager preserves existing `CLAUDE.md` files. Where adoption added a section to `AGENTS.md`, only that section switches routes. Project companions remain in their original `.agents/skills/<name>/references/project-guidance.md` locations. Empty folders may remain. See [client versions and limits](../docs/contracts/004-environments.md).

Within one Git repository, choose a single installation along each parent-to-child path. A nested Git repository has its own discovery boundary. When you select a change, Manager checks ancestors for inherited activations and looks below the selected root for existing managed installations, excluding ignored locations and independent checkouts. Sibling projects can have separate installations.

If Manager reports an occupied path, competing command, override or ambiguous instruction, cancel. Preserve the existing file and reconcile its purpose before rescanning. Do not remove personal skills or local requirements to force a move. Personal and system settings may also affect discovery.

A personal command or project guidance file can link directly to a skill that will move. Manager checks those links even in guidance retained for a deselected Praxis module. If a link blocks the move, check the named document. Where possible, point it to equivalent shared guidance that will remain in both layouts. For an ambiguous character reference, use literal text or percent encoding. Preview again after editing. Keep the current integration if both layouts cannot honour the requirement.

**Roll back** returns the project to the preceding integration, including when both versions are identical. Manager stops if it finds an extra generated Praxis rule or skill outside the managed files, including a renamed copy or one from an unselected module. Inspect the reported path, reconcile the copy and retry. Independent personal skills remain in place. After an interruption use **Preview recovery** first. Confirm the named destination and restart the client only after Manager reports success. **Uninstall Praxis** restores the pre-adoption files directly, including after a move.

## Change versions or uninstall Praxis

Choose a release first. A newer release can be applied to checked projects through **Review changes**. To return to an earlier supported release (1.6.1 or later), select one row and choose **Preview downgrade**. This can install a release the working copy has never used. Manager checks the target modules and records a new change. Rolling it back restores the installation from before the downgrade.

To return directly to the original project after several changes, select one row and choose **Uninstall Praxis** in the project details. Check the paths and confirm the individual preview. The installer verifies the complete history and restores displaced files at their original locations. It removes the unique guidance section it installed while preserving text added around it. Conflicting destinations and ambiguous guidance stop the change. A later adoption starts a new history.

If the original history is missing, choose **Check history backup** and point to a saved folder containing `previous.json`. The check reads the archive in place. It validates the chain against the checkout and pin. Verify the backup origin before restoring it to the indicated location. Preserve other history separately, then rescan. A different clone or an incomplete backup cannot establish the displaced originals. Recover the original checkout and its matching archive or reconcile its files manually.

## Undo or recover

Use **Roll back** with one or more matching projects checked. The preview shows the previous version and file changes. An upgrade rollback restores the previous Praxis bytes and lock. Rolling back the first adoption removes that installation and restores the archived engineering files and original `AGENTS.md` at their old paths. A module-only change restores the prior selection. Each rollback moves back one installation and leaves the earlier history available. Empty directories can remain.

If a previous installation's modules differ from the current project declaration, reconcile the declaration with the desired version before rolling back. The preview identifies the conflict.

Local rollback data lives in `.praxis-history/v2/<directory-id>` outside the containing projects on the same volume. Keep this directory private and available. It contains the previous and current managed bytes, archived legacy files and transaction state. Each checkout has its own recovery records. Cloning the workflow files leaves private history behind. Restore a moved checkout to its original location before undoing changes. The project details name a file if its exact bytes prevent rollback, even when normalised text is current.

Installation, update and recovery stop before writing a project lock around an existing private history directory. Uninstall and rollback check the same boundary before removing the lock so it can be restored after an interruption. Select the intended project root and preserve the existing store. The Git reader supports ordinary files and packed references, including registered linked worktrees. It refuses reftable repositories.

A rescan can find an interrupted uninstall within the scan scope even after the last project marker has disappeared. If interrupted, return to that project's details and choose **Preview recovery**. The preview shows the files and routing from just before the interrupted action. When the interrupted action was a rollback, recovery can restore the installed Praxis files and remove a legacy file that briefly returned. A local edit, missing backup or damaged journal can prevent recovery. Preserve the project and its history directory, compare the affected files and reconcile them before retrying. Do not delete the marker to force an update.

## Development checks

Open `Praxis.slnx` and set `Praxis.Installer` as the startup project to work on the GUI. The output is `Praxis.Manager.exe`. The earlier [RC1 desktop verification](../.agents/implementation-plans/active/003-praxis-shared-framework.md#stage-4-execution-record) applies only to that earlier package.

Use PowerShell 7.4 or newer in the 7.x family, an SDK targeting .NET 10, Git and Inno Setup 6 on Windows x64. Run from the repository root. [Build-Manager.ps1](setup/Build-Manager.ps1) prints the new package path under `artifacts/Manager`. Each build has its own output directory with the payload, both notices and `SHA256SUMS.txt`. No setup is run by the build.

```text
dotnet test Praxis.slnx -c Release
dotnet test Praxis.slnx -c Release --filter FullLifecycleRecoversFromFreshProcess --environment PRAXIS_RECOVERY_MATRIX=1
pwsh -NoProfile -File ./installer/setup/Build-Manager.ps1
```

Tests use private temporary directories, local Git and one PowerShell invocation to exercise the installed consumer tools. The desktop test uses a WPF dispatcher and renders the checklist and confirmation screens offscreen. The simulated subsequent release exists only in disposable tests.

For a separate local discovery trial after the Release build, run `pwsh -NoProfile -File ./tests/IntegrationClients.ps1` with the tested Codex CLI and Claude Code on PATH. It creates a disposable repository, stops a child process mid-move and checks the recovered files and both client inventories. It requests no model responses. The offline verification adapter does not invoke either client.

With the desktop available, run `pwsh -NoProfile -File ./installer/setup/Test-ManagerSetup.ps1`. The [trial](setup/Test-ManagerSetup.ps1) compiles the [same setup script](setup/Praxis.Manager.iss) with an isolated destination, a local test shortcut and Windows registration disabled. It starts Manager in a temporary session, upgrades and repairs it, removes and reinstalls it, and compares all files and directories in a two-project workspace after each operation. This tests the packaging mechanics. Also repeat in a disposable Windows profile with the standard package. Confirm that Start opens the application, Settings lists it once and removal clears both entries while preserving both project pins, their histories and the saved workspace list.

[Default.manifest.json](Praxis.Engine/Default.manifest.json) is a byte-for-byte copy of the verified 1.6.1 kit manifest. Manager embeds the complete folder from the archive. The included kit determines the minimum supported version. Rebuild the kit after changes, verify the manifest and update the example lock and identity tests together. The source checkout’s separate development pin stays in place. A compatible new bundle may update content or explicitly retire an optional module within the known file inventory. Manager checks for nonempty canonical text, required skill headers and references, and supported project and review schemas during import. Each kit skill needs a nonblank YAML description of at most 1,024 Unicode characters, the supported guidance link and the project companion reference. The publisher must still be trusted. These checks cannot establish what a script will do when someone runs it. New paths, schema changes or major-version migrations require a compatible installer. Existing independent project enforcement stays in place.
