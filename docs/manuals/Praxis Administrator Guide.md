# Praxis by Mannstaedt Administrator’s Guide

Pilot framework changes, maintain a verified library, and keep enough local history to recover.

## Deploy the Windows application

Praxis by Mannstaedt **1.9.11** ships framework **1.7.9**. Setup runs per user on Windows x64 and requires the x64 .NET 10 Desktop Runtime. The standard installation path is `%LOCALAPPDATA%\Programs\Praxis Manager`.

```flow
Confirm prerequisites | Windows x64 and the .NET 10 Desktop Runtime.
Verify the install set | Check the installer and its companions against SHA256SUMS.txt.
Install and confirm | Open the app and check both versions in About.
```

1. Distribute `PraxisManager-1.9.11-x64.exe` with `SHA256SUMS.txt`, both PDF guides, the Praxis license and the YamlDotNet notice. The local installer is unsigned. Obtain the expected checksum through a trusted channel before comparing it.
2. Run setup under the intended Windows account. The **Praxis Manager** Start shortcut is per user. The desktop shortcut is optional. The completion page offers to launch the app and open the user manual.
3. Open **Settings → About** and confirm the application and included framework versions. Review **View license** for the Community and Professional terms and third-party notice. The framework carries its own MIT notice.

> Close the application and any open installation files before upgrading or repairing. Use the same Windows account for an in-place upgrade. Windows removal is under **Installed apps → Praxis by Mannstaedt**.

## One-time 1.9.9 permissions repair in 1.9.11 setup

The 1.9.11 upgrade installer temporarily extracts a separate repair executable and runs it synchronously under the intended Windows account, before Manager starts. Only demonstrated old Praxis protection is removed; the current parent Windows policy is authoritative. The repair does not replay saved ACLs, take ownership, elevate or reset arbitrary folders. Incomplete historical evidence, unknown material, customised permissions and interrupted operations are reported, not guessed at. An unsuccessful repair does not stop installation; review the reported paths in the Manager data folder. Routine Manager operations and later startup never manage permissions. This repair does not apply or update a framework in any project.

Framework rollback restores the previous project framework, not the Manager application. If you choose to reinstall Manager 1.9.9 yourself, it may refuse to use repaired history or history written by a later Manager. Praxis 1.9.11 never restores the old protective permissions to enable that older version. Use the current Manager to roll back a project framework.

## Know which state you are changing

The application version, the selected framework release, and the version applied to a project are separate. Rollback only affects the project framework. Selecting a release changes future previews. Applying a preview changes only the chosen checkout.

| Scope | Authoritative state | What to retain |
| --- | --- | --- |
| Windows application | Executable and installed framework folder | Exact installer and PDF companions for the deployed version. |
| User workspace | `%LOCALAPPDATA%\Praxis by Mannstaedt\Manager\workspaces.json` | Workspace locations, client choices, aliases and local release registrations. |
| Local framework library | Each release folder and its verified manifest | The exact kit used by the projects you manage. |
| Project | `.agents/framework.lock.json`, installed guidance and checkout-private history | The checkout’s current files plus the matching adoption and rollback records. |

![About identifies the application build and the included framework independently.](images/about.png)

> Workspaces, temporary assessment reports, and history may contain sensitive project material. Use normal access controls and retain only what your organisation needs.

## Pilot before rolling out

Use a disposable project or checkout with the same client layout and project rules as the intended rollout. Choose its coding tools and skills, then open **Apply framework** to inspect conflicts, replacements, and recoverability.

![The review shows the proposed backup and file actions for each checkout in the batch.](images/guidance.png)

1. Validate one clean install, one update and one recovery path on representative projects. Reopen the applicable coding tools and check that the expected skills and rules are discoverable.
2. Apply only ready projects. Defer a project if instructions need reconciliation. When both clients are selected, the checkout receives two client entry sets and one shared guidance set. For an installed project, apply skill changes separately from tool changes.
3. Keep the approved release and relevant adoption history available. Capture the release identity and outcome for each checkout before widening the rollout.

## Handle project-owned guidance

On first adoption with an existing `AGENTS.md`, the replacement checkbox starts checked and the preview shows the `AGENTS.bak` or numbered backup that Manager will create. Clear the checkbox to keep the project’s instructions active. Rules found only in a backup stay inactive until merged. Keep the backup intact and review project changes before committing or sharing them.

![An optional assistant assessment presents a temporary skill and an explicit prompt for the chosen coding client.](images/assessment-controls.png)

- **Review project workflows** can identify replaced workflows and preserves the developer’s final choice. Assessment is optional and uses the developer’s own coding client. Review which project documents are being supplied before running the prompt.
- Assessment material is stored under `%LOCALAPPDATA%\Praxis by Mannstaedt\Manager\assessments`. A prepared assessment holds the affected checkout until it is finished or cancelled. Unrelated projects can still proceed. Recovery of an interrupted write may proceed if it protects the assessment’s files.
- For a project marked **Pending guidance review**, review and merge the original and new `AGENTS.md` before marking review complete. Keep the Praxis section and the untouched backup. Manager 1.9.3 and later record replacements in history format 5.

## Maintain the framework library

Use **Add existing release** to verify a local manifest, ownership and links, including heading targets. Keep each known-good release in a stable library folder. **Use as current** remembers the selection. If the saved release is unavailable, Manager reports the fallback to the included release.

![Manage frameworks gives administrators separate actions for selection, inspection and registration.](images/frameworks.png)

1. Use **Create draft** to edit a copy. Supporting Markdown stays with its skill. Use a newer framework version to publish its verified files and ownership with **Add framework**.
2. When selecting a changed release, read the reported changes and excluded files. For protected sources Manager can use the user library under `%LOCALAPPDATA%\Praxis by Mannstaedt\Manager\frameworks`. Save the verified result as a new version.
3. Preview any retirement on representative projects. Manager retires unchanged managed paths, preserves project-owned companion guidance and flags local edits for review. **Remove from list** forgets the registration and keeps its files.

## Manage local edits and backups

The installed receipt identifies the paths managed by Praxis. A difference at one of these paths leaves the project and its actions available. An unrelated file at a new destination, an unsafe path or a change after review is a separate issue. The preview identifies the affected files for each project.

### Retain and retrieve copies

The backup option starts checked. Manager saves and verifies affected files under the checkout’s history directory in `Local edits`, grouped by time and operation. Open it through **Open backup folder** in the project details. Keep these copies under the same retention and access policy as the checkout. Anyone with access to shared history may be able to read local edits.

Treat a folder marked **Incomplete** as a partial backup. If an optional copy fails, the user can decline or proceed without that copy. The choice applies to that project only. A Windows error writing the required recovery journal still prevents safe publication and is reported separately.

### Recover and roll back

History format 6 distinguishes local contents from the supplied framework bytes. Use Manager 1.9.11 or later to recover an interrupted operation that involves local edits. Keep the receipt and history together. Recovery restores the actual pre-operation files even if the user declined a separate copy.

Rollback skips repairs with no effective change. It retains changes of coding tools and skills at the same release. When the old supplied file is unavailable, the preview can restore a recorded local version. When the previous installation is unavailable, select an older release for downgrade or review removal.

> During acceptance, change an installed skill in a disposable checkout. Preview an update, cancel once and compare the file. Then apply with backups selected. Check the saved file against the edit, roll back and confirm that the previous framework is restored.

## Back up and recover safely

```flow
Keep the project files | Preserve the checkout and its installed receipt.
Keep its private history | Back up the history in your Windows profile.
Review before restoring | Use the preview to verify what the operation would put back.
```

| Situation | First action |
| --- | --- |
| An apply or rollback was interrupted | Open **Preview recovery** and inspect the journal-based plan. |
| A completed update needs to be reversed | Open **Roll back** and verify which state it will restore. |
| The framework must come out entirely | Use **Uninstall Praxis**. Its preview shows whether Manager can restore displaced files from the checkout’s history. |
| Preferences are inaccessible or invalid | Restore access and use **Reload**, or use **Back up and reset** when offered for damaged contents. |

Use one Windows account per checkout. Back up `%LOCALAPPDATA%\Praxis by Mannstaedt\Manager\History\v3` with the checkout. Manager attempts to move earlier history on the next approved change. If it cannot complete the move, the operation can use verified history in its current location. Recover interrupted work at its original location first.

New history files, assessment copies, imported preferences, and replacement or restored project files inherit their destination folder’s Windows permissions. Use folder permissions to control access to shared history and assessment copies. Manager reports the affected path for Windows I/O errors during project changes or assessment preparation.

> Keep the receipt and history intact during diagnosis. A preview identifies missing or damaged history and asks whether to continue using the verified records and files. Manager retains the damaged records. When recovery reports a file conflict, inspect the named path and reconcile the edit before retrying.
