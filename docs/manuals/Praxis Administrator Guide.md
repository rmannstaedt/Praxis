# Praxis by Mannstaedt Administrator’s Guide

Pilot framework changes, maintain a verified library, and keep enough local history to recover.

## Deploy the Windows application

Praxis by Mannstaedt **1.9.9** ships framework **1.7.6**. Setup runs per user on Windows x64 and requires the x64 .NET 10 Desktop Runtime. The standard installation path is `%LOCALAPPDATA%\Programs\Praxis Manager`.

```flow
Confirm prerequisites | Windows x64 and the .NET 10 Desktop Runtime.
Verify the install set | Check the installer and its companions against SHA256SUMS.txt.
Install and confirm | Open the app and check both versions in About.
```

1. Distribute `PraxisManager-1.9.9-x64.exe` with `SHA256SUMS.txt`, both PDF guides, the Praxis license and the YamlDotNet notice. The local installer is unsigned. Obtain the expected checksum through a trusted channel before comparing it.
2. Run setup under the intended Windows account. The **Praxis Manager** Start shortcut is per user. The desktop shortcut is optional. The completion page offers to launch the app and open the user manual.
3. Open **Settings → About** and confirm the application and included framework versions. Review **View license** for the Community and Professional terms and third-party notice. The framework carries its own MIT notice.

> Close the application and any open installation files before upgrading or repairing. Use the same Windows account for an in-place upgrade. Windows removal is under **Installed apps → Praxis by Mannstaedt**.

## Know which state you are changing

The application version, the selected framework release, and the version applied to a project are separate. Selecting a release changes future previews. Applying a preview changes only the chosen checkout.

| Scope | Authoritative state | What to retain |
| --- | --- | --- |
| Windows application | Executable and installed framework folder | Exact installer and PDF companions for the deployed version. |
| User workspace | `%LOCALAPPDATA%\Praxis\Manager\workspaces.json` | Workspace locations, client choices, aliases and local release registrations. |
| Local framework library | Each release folder and its verified manifest | The exact kit used by the projects you manage. |
| Project | `.agents/framework.lock.json`, installed guidance and checkout-private history | The checkout’s current files plus the matching adoption and rollback records. |

![About identifies the application build and the included framework independently.](images/about.png)

> Workspaces, temporary assessment reports, and history may contain sensitive project material. Use normal access controls and retain only what your organisation needs.

## Pilot before rolling out

Use a disposable project or checkout with the same client layout and project rules as the intended rollout. Choose its coding tools and skills, then open **Apply framework** to inspect conflicts, replacements, and recoverability.

![A batch can contain a skipped project and a ready project. The review shows the decision and file actions per checkout.](images/guidance.png)

1. Validate one clean install, one update and one recovery path on representative projects. Reopen the applicable coding tools and check that the expected skills and rules are discoverable.
2. Apply only ready projects. Defer a project if instructions need reconciliation. When both clients are selected, the checkout receives two client entry sets and one shared guidance set. For an installed project, apply skill changes separately from tool changes.
3. Keep the approved release and relevant adoption history available. Capture the release identity and outcome for each checkout before widening the rollout.

## Handle project-owned guidance

The default first-adoption choice preserves `AGENTS.md` and integrates Praxis where possible. If a developer elects replacement, the preview identifies a new `AGENTS.bak` or numbered backup. Rules found only in that backup stay inactive until merged. Keep the backup intact and review project changes before committing or sharing them.

![An optional assistant assessment presents a temporary skill and an explicit prompt for the chosen coding client.](images/assessment-controls.png)

- **Review project workflows** can identify replaced workflows and preserves the developer’s final choice. Assessment is optional and uses the developer’s own coding client. Review which project documents are being supplied before running the prompt.
- Assessment material is stored under `%LOCALAPPDATA%\Praxis\Manager\assessments`. A prepared assessment holds the affected checkout until it is finished or cancelled. Unrelated projects can still proceed. Recovery of an interrupted write may proceed if it protects the assessment’s files.
- For a project marked **Pending guidance review**, review and merge the original and new `AGENTS.md` before marking review complete. Keep the Praxis section and the untouched backup. Manager 1.9.3 and later record replacements in history format 5.

## Maintain the framework library

Use **Add existing release** to verify a local manifest, ownership and links, including heading targets. Keep each known-good release in a stable library folder. **Use as current** remembers the selection. If the saved release is unavailable, Manager reports the fallback to the included release.

![Manage frameworks gives administrators separate actions for selection, inspection and registration.](images/frameworks.png)

1. Use **Create draft** to edit a copy. Supporting Markdown stays with its skill. Use a newer framework version to publish its verified files and ownership with **Add framework**.
2. When selecting a changed release, read the reported changes and excluded files. For protected sources Manager can use the user library under `%LOCALAPPDATA%\Praxis\Manager\frameworks`. Save the verified result as a new version.
3. Preview any retirement on representative projects. Manager retires unchanged managed paths, preserves project-owned companion guidance and flags local edits for review. **Remove from list** forgets the registration and keeps its files.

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
| The framework must come out entirely | Use **Uninstall Praxis** when the checkout’s full adoption history is available. |
| Preferences are inaccessible or invalid | Restore access and use **Reload**, or use **Back up and reset** when offered for damaged contents. |

Use one Windows account per checkout. Back up `%LOCALAPPDATA%\Praxis\Manager\History\v3` with the checkout. Scanning leaves older `.praxis-history\v2` records in place. Manager verifies and moves each checkout’s history on its next approved change. Recover interrupted work first. Use 1.9.9 or later after migration.

> Keep the receipt and history intact during diagnosis. When recovery reports conflicts, inspect the named paths and reconcile the edits before retrying. A recent rollback point can be available even when full uninstall is unavailable.
