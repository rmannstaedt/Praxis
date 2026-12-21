# Praxis project manager

Open **Praxis.Installer.exe** in `artifacts/Installer`. This Windows x64 build uses the installed .NET 10 Desktop Runtime and includes Praxis `1.0.0-rc.1`. The installer performs discovery, preview, application, rollback and recovery in C#. It never launches a script, runs the project verification adapter or changes Git settings. The installed framework still includes its PowerShell review tools.

Keep the [Praxis MIT License](../LICENSE) and [YamlDotNet license](Praxis.Installer/YamlDotNet-LICENSE.txt) with the executable when distributing the installer. The framework installs the Praxis notice at `.agents/framework/LICENSE` inside each project.

## Choose projects

When launched from this checkout, the manager starts with the directory containing Praxis. Use **Add folder** to include other workspaces or individual projects. Folders added this way last for the current session. A standalone copy outside this checkout starts with an empty list.

The scan looks up to three directories below each selected folder. It stops at a Git root, a Praxis lock or declaration, a Visual Studio project or solution, or a supported package marker (`package.json`, `pyproject.toml` or `Cargo.toml`). It skips the Praxis source, the lab, hidden directories, links and common dependency and build folders. Add a nested project directly if its parent is already a project.

- Click a row to inspect its location, installation, modules and previous version. Use its checkbox to include it in a batch.
- **Updates only** replaces the selection with visible installed projects that have a compatible version update. **Select all** includes all visible rows, including fresh installations. Filtering preserves checks outside the filter. **Clear** removes every check.
- **Choose bundle** opens a trusted local kit's `manifest.json`. The manager checks the kit against the supported contracts, paths and content hashes. Verify the manifest ID against a trusted source. Hashes alone cannot identify a publisher. Restart to return to the included release.
- The installed version comes from `.agents/framework.lock.json`. A project with older engineering skills and no Praxis lock can show **Ready to adopt**. A file at a managed destination that the installer cannot match to an engineering skill still appears as a conflict.

Projects pinned to the original `0.1.0-alpha.1` candidate can update directly to the bundled RC1. The installer checks the prior manifest and file hashes during preview. **Roll back** restores the exact prior installation. [Migration notes](../framework/Migrations.md#upgrade-boundaries)

## Adopt existing engineering skills

The first-install preview finds the eight engineering workflow names supplied by Praxis using the top-level `name` in each skill's YAML front matter. It searches `.agents/skills`, `.ai/skills`, `.codex/skills`, `.github/skills` and `skills` in the project. Matching flat Markdown entries and supporting files in matched skill folders are eligible. The scan stops at nested Git repositories and worktrees. Local skills with other names and the canonical `references/project-guidance.md` companions remain in place.

Confirming an adoption archives the old files outside the project, retires their old entry points and installs the pinned Praxis skills. The preview also includes the routing change to `AGENTS.md`. Existing project standards and gate commands continue to apply. Where the project has no declaration, a retiring UI review skill selects the Praxis UI module automatically.

## Review and apply

Core is always included. For a project without `.agents/framework.json`, choose optional modules in its details panel. Dependencies are added automatically. Each choice checks that project. Where a declaration exists, it owns selection and adapter requirements.

Choose **Review changes** and inspect the versions and file decisions for each project. Hover over a file for the previous and proposed hashes. A preview is read-only. Cancel to leave all projects untouched. **Apply** changes only the ready projects listed there. Conflicts, incompatible inputs and projects already current are skipped. The result reports successes and failures separately. A failure in one project does not undo a successful update elsewhere.

The manager rechecks the kit, project location, settings, lock, selected modules and current bytes before writing. It checks each file again before moving it and writes the lock last. Keep the installed managed files and lock together when recording a project revision. A fresh checkout contains its own guidance and tools. Activation and independent verification are separate project responsibilities.

## Undo or recover

Use **Roll back** with one or more matching projects checked. The preview shows the previous version and file changes. An upgrade rollback restores the previous Praxis bytes and lock. Rolling back the first adoption removes that installation and restores the archived engineering files and original `AGENTS.md` at their old paths. A module-only change restores the prior selection. Each rollback moves back one installation and leaves the earlier history available. Empty directories can remain.

If a previous installation's modules differ from the current project declaration, reconcile the declaration with the desired version before rolling back. The preview identifies the conflict.

Local rollback data lives in `.praxis-history/<project-path-hash>` beside each project, outside its worktree. Keep this directory private and available. It contains the previous and current managed bytes, archived legacy files and transaction state. Applying changes requires a writable parent on the same volume. Rollback history must match the installed lock. The chain ends when a rollback restores a project that had no starting Praxis lock. An older journal without direction information can provide a rollback point for a matching first installation or a strictly forward upgrade. Rollback and recovery can restore original skill declarations accepted by earlier versions. Adoptions done manually with an earlier installer retain their earlier rollback scope.

If interrupted, return to that project's details and choose **Preview recovery**. The preview shows the files and routing from just before the interrupted action. When the interrupted action was a rollback, recovery can restore the installed Praxis files and remove a legacy file that briefly returned. A local edit, missing backup or damaged journal can prevent recovery. Preserve the project and its history directory, compare the affected files and reconcile them before retrying. Do not delete the marker to force an update.

## Development checks

Open `Praxis.slnx` and set `Praxis.Installer` as the startup project to work on the GUI. The Stage 4 record identifies the package tested on the live desktop and the independent review decision. [Stage 4 verification](../.agents/implementation-plans/active/003-praxis-shared-framework.md#stage-4-execution-record)

Run these commands from the repository root to reproduce the local build.

```text
dotnet test Praxis.slnx -c Release
dotnet publish installer/Praxis.Installer/Praxis.Installer.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -p:DebugType=None -o artifacts/Installer
```

Tests use private temporary directories, local Git and one PowerShell invocation to exercise the installed consumer tools. The desktop test uses a WPF dispatcher and renders the checklist and confirmation screens offscreen. The simulated subsequent release exists only in disposable tests.

[Default.manifest.json](Praxis.Engine/Default.manifest.json) is a byte-for-byte copy of the verified RC1 candidate manifest. Resources come from the corresponding source files. A change to that input requires a coordinated, tested candidate and pin update. A compatible new bundle may update content or explicitly retire an optional module within the known file inventory. New paths, schema changes or major-version migrations require a compatible installer. Existing independent project enforcement stays in place.
