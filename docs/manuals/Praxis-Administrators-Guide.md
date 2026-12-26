# Praxis Manager Administrator’s Guide

## Deploy the Windows application

This guide covers Praxis Manager 1.8.1 with the included framework 1.7.1. The Windows application installs per user and requires the x64 .NET 10 Desktop Runtime.

### Distribute and install

- Keep the installer, SHA256SUMS.txt, the Praxis and YamlDotNet notices, and the two PDF guides together. Compare the installer’s SHA-256 with a checksum obtained from the release owner. The local installer is unsigned.
- Run **PraxisManager-1.8.1-x64.exe** under the Windows account that will use it. The standard installation is under %LOCALAPPDATA%\Programs\Praxis Manager.
- Setup adds a per-user Start menu shortcut. The desktop shortcut is optional. The completion page offers to launch Manager and open the installed user manual.

### Upgrade, repair, and remove

Close Manager and any open installation files before running setup. Run a newer setup from the same Windows account to replace the current Manager in place. The Start menu shortcut, Installed apps entry, workspace settings and installed project guidance are preserved. Run the same setup to repair it. Leave an unrelated shortcut with the same name in place by omitting the desktop task. If you want setup to create its own shortcut, move or rename the conflicting desktop shortcut first.

Remove the application through **Windows Settings**, **Apps**, and **Installed apps**. Manage Praxis inside an individual project through that project's review and removal workflow.

## Control framework adoption

### Keep the application and project release identities

Manager versions and framework versions can advance separately. The installed application includes a verified framework kit. The kit supplies Markdown skills and supporting documents. A project stores its applied release and owned paths in .agents/framework.lock.json.

Praxis Manager is available under Community and Professional terms. Review **Settings → About → View license** before rolling it out. The bundled framework kit carries its own MIT notice.

For another approved compatible release, keep the full kit folder on a stable local path. Use **Choose bundle**, then **Import local release**, select its manifest.json, and enter the manifest SHA-256 from an independent trusted source. The saved registration records the path and identity. Keep the original kit available for later use.

### Preview a rollout

1. Add a disposable project or checkout with the same client layout and project rules as the intended rollout.
2. Select the coding tools in Manager's project row. Choose the Praxis skills for the project. Manager includes all framework standards. Use **Review changes** to check conflicts and displaced files before confirming.
3. Reopen each selected tool to confirm discovery. Rehearse rollback and project uninstall before repeating the same process on the intended projects.

When both tools are selected, the project has two sets of client entry points and one copy of the shared guidance. For an installed project, apply skill changes separately from tool changes. Keep the matching release and the adoption history available.

## Maintain a local framework library

Use **Create draft from …** in **Choose bundle** to edit a copy of a verified release. Manager records choices with the draft. **Save as new version** writes the verified release beside the draft and records its path and manifest identity.

Keep both versions available and exchange the complete saved release folder when distributing a new kit. Releases saved this way require Praxis Manager 1.8.0 or a compatible later version.

Preview updates before retiring skills in managed projects. Manager retires unchanged files owned by the earlier release, preserves project-owned companion guidance, and flags local edits for review.

## Preserve history and handle failures

### Protect the recovery records

Local rollback data is under .praxis-history/v2/<directory-id> outside the containing projects on the same volume. It can contain archived project material. Keep it private and include it in a trusted backup. A clone alone does not carry this history.

If Manager reports missing history, select **Check history backup** and point it at the matching saved folder with previous.json. Manager checks that history against the current checkout and lock. Restore a backup only after verifying its origin and match, then rescan.

### Reconcile interrupted or conflicting changes

Use **Preview recovery** for an interrupted project operation. Keep the lock and the history intact during diagnosis. If local edits prevent recovery, review the indicated paths and reconcile the edits before retrying. Use **Roll back** to return to the prior managed state or **Uninstall Praxis** to restore the project's original guidance.

Workspace choices, coding tool defaults and local release registrations reside in %LOCALAPPDATA%\Praxis\Manager\workspaces.json. Access failures call for **Reload** once access is restored. For invalid contents, **Back up and reset** preserves the captured bytes before clearing the list.

### Reach the installed references

The **Settings** menu gives access to both PDFs. **About** displays the Manager and included framework versions. Choose **View license** for the Praxis terms and third-party notice. The guides and notices also sit beside the installed application.
