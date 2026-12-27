# Praxis by Mannstaedt Administrator’s Guide

## Deploy the Windows application

This guide covers Praxis by Mannstaedt 1.9.6 with the included framework 1.7.6. The Windows application installs per user and requires the x64 .NET 10 Desktop Runtime.

### Distribute and install

- Keep the installer, SHA256SUMS.txt, the Praxis and YamlDotNet notices, and the two PDF guides together. Compare the installer’s SHA-256 with a checksum obtained from the release owner. The local installer is unsigned.
- Run **PraxisManager-1.9.6-x64.exe** under the Windows account that will use it. The standard installation is under %LOCALAPPDATA%\Programs\Praxis Manager.
- Setup adds a per-user **Praxis Manager** Start menu shortcut. The desktop shortcut is optional. The completion page offers to launch Praxis by Mannstaedt and open the installed user manual.

### Upgrade, repair, and remove

Close Manager and any open installation files before running setup. Run a newer setup from the same Windows account to replace the current Manager in place. The Start menu shortcut, Installed apps entry, workspace settings and installed project guidance are preserved. Run the same setup to repair it. Leave an unrelated shortcut with the same name in place by omitting the desktop task. If you want setup to create its own shortcut, move or rename the conflicting desktop shortcut first.

Remove the application through **Windows Settings → Apps → Installed apps → Praxis by Mannstaedt**. Manage Praxis inside an individual project through that project's review and removal workflow.

## Control framework adoption

### Keep the application and project release identities

Manager versions and framework versions can advance separately. The installed application includes a verified framework kit. The kit supplies Markdown skills and supporting documents. A project stores its applied release and owned paths in .agents/framework.lock.json.

Praxis by Mannstaedt is available under Community and Professional terms. Review **Settings → About → View license** before rolling it out. The bundled framework kit carries its own MIT notice.

Use **Manage frameworks** to switch releases. **Use as current** remembers your choice and verifies it on restart. If the saved release is unavailable, Manager uses the included 1.7.6 kit. **Open folder** shows the selected release. Keep each local release folder at a stable path.

Manager asks before using edits to the included framework. Setup preserves edited framework files during repair and removal.

### Preview a rollout

1. Add a disposable project or checkout with the same client layout and project rules as the intended rollout.
2. Select the coding tools in Manager's project row. Choose the Praxis skills for the project. Manager includes all framework standards. Use **Apply framework** to check conflicts and displaced files before confirming.
3. Reopen each selected tool to confirm discovery. Rehearse rollback and project uninstall before repeating the same process on the intended projects.

When both tools are selected, the project has two sets of client entry points and one copy of the shared guidance. For an installed project, apply skill changes separately from tool changes. Keep the matching release and the adoption history available.

Manager lists projects that would replace local workflows. **Accept and apply** confirms the displayed changes for the ready projects in a batch. The developer can review details or defer projects first. The optional assessment keeps copies of the guidance and reports under %LOCALAPPDATA%\Praxis\Manager\assessments. Treat this folder as private project material. Recovery of a committed framework change continues to use the project's adoption history.

## Maintain a local framework library

Use **Create draft** in **Manage frameworks** to edit a copy of a release. Enter a newer version and an optional alias, then choose **Add framework**. Manager checks the draft and saves the release beside it.

**Add existing release** checks the selected manifest, the framework structure and local Markdown links, including heading targets. **Remove from list** leaves the release folder in place. Aliases are workspace preferences.

Manager opens an edited release for review in its existing library when it can write there. Otherwise it uses %LOCALAPPDATA%\Praxis\Manager\frameworks. Review the excluded files before saving the new version.

Preview updates before retiring skills in managed projects. Manager retires unchanged files owned by the earlier release, preserves project-owned companion guidance, and flags local edits for review.

## Preserve history and handle failures

### Protect project instructions

Preserving AGENTS.md is the default. On first installation a developer can explicitly replace it for individual projects. The preview names a new AGENTS.bak or numbered backup in the project root. Project rules in that file become inactive. Review the backup before committing or sharing the project. The original is also in private history.

Manager 1.9.3 and later record these replacements in history format 5. Use a compatible Manager for recovery. Keep the backup intact for rollback. The **Pending guidance review** reminder belongs to this checkout. The optional merge skill proposes changes for approval. Remove the skill or mark the files reviewed before another Praxis operation.

### Protect the recovery records

Local rollback data is under .praxis-history/v2/<directory-id> outside the containing projects on the same volume. It can contain archived project material. Keep it private and include it in a trusted backup. A clone alone does not carry this history.

Full uninstall requires the complete history for this checkout. A matching recent rollback point can still be available.

### Reconcile interrupted or conflicting changes

Use **Preview recovery** for an interrupted project operation. Keep the lock and the history intact during diagnosis. If local edits prevent recovery, review the indicated paths and reconcile the edits before retrying. Use **Roll back** to return to the prior managed state or **Uninstall Praxis** to restore the project's original guidance.

Workspace choices, coding tool defaults and local release registrations reside in %LOCALAPPDATA%\Praxis\Manager\workspaces.json. Access failures call for **Reload** once access is restored. For invalid contents, **Back up and reset** preserves the captured bytes before clearing the list.

### Reach the installed references

The **Settings** menu gives access to both PDFs. **About** displays the Manager and included framework versions. Choose **View license** for the Praxis terms and third-party notice. The guides and notices also sit beside the installed application.
