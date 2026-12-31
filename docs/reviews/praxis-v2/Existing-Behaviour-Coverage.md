# How well do the tests protect existing Praxis behaviour?

**31 December 2026 · Manager 1.9.9 · Framework 1.7.6 · Source and tests at `15697e7`**

Of the [133 current behaviours in Draft 4](../../Praxis-v2-Behaviour.feature.md#current-behaviour), **67 have direct automated evidence, 46 have partial evidence and 20 have no matching automated check that I could find**. The 66 gaps include 56 application behaviours assigned to [P00](../../../.agents/implementation-plans/active/010-praxis-v2.md#p00--close-the-56-gaps-in-existing-behaviour-tests) and 10 agent outcomes deferred for future evaluation. These are gaps in the evidence. They do not establish that the product is broken.

## Coverage by feature

| Feature | Behaviours | Direct | Partial | Gap |
| --- | --- | ---: | ---: | ---: |
| [Find projects](#m01--find-projects) | B001–B016 | 7 | 7 | 2 |
| [Select projects and choose an operation](#m02--select-projects-and-choose-an-operation) | B017–B030 | 4 | 8 | 2 |
| [Choose coding tools and skills](#m03--choose-coding-tools-and-skills) | B031–B045 | 10 | 5 | 0 |
| [Choose a framework release](#m04--choose-a-framework-release) | B046–B058 | 10 | 1 | 2 |
| [Create and manage framework drafts](#m05--create-and-manage-framework-drafts) | B059–B067 | 6 | 3 | 0 |
| [Preview and apply a framework](#m06--preview-and-apply-a-framework) | B068–B082 | 10 | 3 | 2 |
| [Adopt existing project guidance](#m07--adopt-existing-project-guidance) | B083–B096 | 8 | 5 | 1 |
| [Change or undo an installation](#m08--change-or-undo-an-installation) | B097–B112 | 9 | 7 | 0 |
| [Set up Manager and get help](#m09--set-up-manager-and-get-help) | B113–B122 | 2 | 7 | 1 |
| [Use installed skills in a coding client](#m10--use-installed-skills-in-a-coding-client) | B123–B133 | 1 | 0 | 10 |
| **Total** | **133** | **67** | **46** | **20** |

- **Direct** means one or more automated assertions exercise the relevant condition and check the promised result. For a saved result, reading the actual files can be sufficient. For a screen result, the check needs to inspect what Manager presents. An offscreen check can exercise a window without driving the physical desktop.
- **Partial** means a related assertion exists but could still pass if part of the promised behaviour failed. Each row says what remains to observe.
- **Gap** means I found no automated assertion of the particular effect. A menu label, a rendered image, an installed file or a written instruction alone cannot prove that the action worked.

This is a focused reading of the [test source](../../../tests/Praxis.Tests/), including test helpers, against the specified outcomes. The links point to relevant assertions or the start of the exercise. Some tests cover several behaviours. Several tests may jointly cover one behaviour. Counts describe the strength of the available evidence, independent of how often the tests run. The [87 v2 acceptance scenarios](../../Praxis-v2-Behaviour.feature.md#acceptance-scenarios) provide no additional execution evidence here.

## What to do before changing the product

Use [P00 in Plan 010](../../../.agents/implementation-plans/active/010-praxis-v2.md#p00--close-the-56-gaps-in-existing-behaviour-tests) to establish a repeatable baseline on disposable copies of 1.9.9. The original findings below remain the starting measurement. The owner has assigned the 46 partial and 10 missing checks in M01–M09 to this preliminary stage. No implementation stage has started.

1. **Protect the right project first.** Start with B019–B030. Check A and B, hide A, highlight C and inspect the preview. Apply must target A and B. Remove must name only B. Clear the checks and confirm rollback is disabled. Compare names as well as counts. Repeat with no visible checks.
2. **Protect existing work.** Cover cancellation, keeping local edits, backups, adoption and rollback. Check the original files, the proposed changes, the state immediately after confirmation and the state after recovery. Keep an untouched neighbouring project as a control.
3. **Finish the remaining Manager checks.** Extend the existing tests where a single missing assertion would suffice. Use the actual control when the trigger matters, such as Enter versus Escape. For Windows integration, check the requested destination in automation and record any separately authorised observation of the external application.
4. **Keep the scope clear.** Retain the B123 discovery check. Evals for B124–B133 are deferred without a target release. Those ten rows document gaps observed during the audit. They require no scoring, user grading or release decision in v2.
5. **Account for each of the 56 application gaps.** Have an independent test author derive adverse cases and expected outcomes before seeing the proposed implementation. Verify each new check can expose the particular mistake on a controlled example. If 1.9.9 disagrees with the specification, investigate which is correct before fixing either. Keep each unresolved observation visible with an owner and procedure. Repeat the same checks against the candidate in S10.

## Verification of the audit

The development receipt passed. The earlier 38 tests covered workspace settings, offscreen Manager actions, selected installation cases and skill choices. The source, tests and build inputs remained unchanged. This audit ran a further 29 test methods, which produced **49 passing cases** on disposable targets. These included discovery, file conflicts, adoption, history migration, recovery and rollback. No broad suite rerun was needed. A migration result on the default fixture does not establish a new cross-drive result.

The optional [native client and setup tests](../../../tests/Praxis.Tests/Installation/InstalledIntegrationTests.cs) were inspected only. The [native check](../../../tests/Praxis.Tests/Installation/ClientIntegrationVerification.cs#L123) verifies discovery for B123. It sends no work prompts. The [isolated setup check](../../../tests/Praxis.Tests/Installation/SetupVerification.cs#L10) disables normal registration. No live Windows session, installed user project or real coding-client conversation was used in this audit. See the [verification guide](../../Verification.md) for the separate procedures.

## M01 · Find projects

[Read the expected results](../../Praxis-v2-Behaviour.feature.md#find-projects) · [Back to totals](#coverage-by-feature)

| Behaviour and action | Coverage | Evidence or missing observation |
| --- | --- | --- |
| **B001** Open Manager with no saved locations. | Partial | Empty first launch is asserted. Check that both ways to add a location are offered. [Desktop L124](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L124) · [Workspace L21](../../../tests/Praxis.Tests/Desktop/WorkspaceTests.cs#L21) |
| **B002** Choose **Add folder** and select a workspace. | Direct | Saving a scan folder populates the project list with recognised projects. [Desktop L129](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L129) · [Desktop L605](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L605) · [Installer L444](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L444) |
| **B003** Scan folders that contain projects at different depths. | Partial | Deep targets and ignored build folders are tested. Add the exact third level, hidden and linked folders. [Installer L459](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L459) · [Inventory L39](../../../tests/Praxis.Tests/Installation/InventoryTests.cs#L39) |
| **B004** Scan a project containing another project. | Direct | The expected list contains the parent and excludes its nested project. [Installer L444](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L444) |
| **B005** Choose **Add project** and select the nested folder. | Direct | An explicit nested path appears alongside its parent. [Desktop L232](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L232) · [Inventory L39](../../../tests/Praxis.Tests/Installation/InventoryTests.cs#L39) |
| **B006** Add a project folder without a recognised project file. | Direct | A folder without a project marker is accepted as an explicit entry. [Inventory L39](../../../tests/Praxis.Tests/Installation/InventoryTests.cs#L39) · [Desktop L235](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L235) |
| **B007** Restart Manager with saved locations. | Direct | The reopened list contains the manual entry and projects from saved locations. [Desktop L243](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L243) · [Desktop L154](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L154) |
| **B008** Read a project row. | Partial | Status, version and tool text have checks. Verify all five fields together on the same displayed row. [Desktop L1855](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1855) · [Inventory L279](../../../tests/Praxis.Tests/Installation/InventoryTests.cs#L279) · [Desktop L625](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L625) |
| **B009** Choose **Rescan** after adding a project under a saved folder. | Partial | A retry finds a previously unavailable target. Add a new project between scans and assert its appearance. [Inventory L198](../../../tests/Praxis.Tests/Installation/InventoryTests.cs#L198) · [Desktop L739](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L739) |
| **B010** Point to the scan status when a location is unavailable. | Partial | The tooltip and skipped paths are tested separately. Assert the exact inaccessible path in the tooltip. [Desktop L337](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L337) · [Inventory L209](../../../tests/Praxis.Tests/Installation/InventoryTests.cs#L209) |
| **B011** Cancel a scan. | Partial | Cancellation and the disabled Apply action are checked. Inspect the old list immediately, before the next scan. [Desktop L224](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L224) |
| **B012** Open **Locations**. | Gap | Open Locations and compare the displayed folders, manual entries and exclusions. |
| **B013** Remove a scan folder in **Locations**. | Gap | Remove a saved scan folder, restart and compare both the saved list and the untouched folder on disk. |
| **B014** Confirm **Remove** for a project. | Partial | Removal preserves the receipt. Compare the rest of the project and its rollback history as well. [Desktop L239](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L239) · [Desktop L729](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L729) |
| **B015** Restart Manager after removing an entry. | Direct | Removed paths remain absent after reopening Manager. [Desktop L245](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L245) · [Desktop L736](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L736) |
| **B016** Rescan a saved folder that still contains the removed project. | Direct | An explicit rescan restores the discovered path while the removed manual entry stays excluded. [Desktop L739](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L739) |

## M02 · Select projects and choose an operation

[Read the expected results](../../Praxis-v2-Behaviour.feature.md#select-projects-and-choose-an-operation) · [Back to totals](#coverage-by-feature)

| Behaviour and action | Coverage | Evidence or missing observation |
| --- | --- | --- |
| **B017** Type part of a name or path in **Find a project**. | Partial | A name filter narrows the rows. Check a path fragment and the displayed count. [Desktop L164](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L164) · [Desktop L1402](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1402) |
| **B018** Click a project row. | Partial | Selection and project-specific details are exercised. Assert the highlight and details follow the same clicked row. [Desktop L131](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L131) · [Desktop L1393](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1393) · [Desktop L424](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L424) |
| **B019** Check a project’s box. | Partial | The test sets row state and reads the count. Exercise the checkbox itself and verify the count changes by one. [Desktop L185](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L185) · [Desktop L192](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L192) |
| **B020** Check another project. | Partial | The count reaches two. Assert both intended project identities remain checked after the second selection. [Desktop L185](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L185) · [Desktop L192](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L192) · [Desktop L197](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L197) |
| **B021** Filter a checked project out of view. | Direct | A hidden check remains the preview target and the count reports one outside the filter. [Desktop L1404](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1404) |
| **B022** Choose **Select all**. | Direct | Select all is exercised with both a full list and a filtered list. [Desktop L159](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L159) · [Desktop L166](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L166) |
| **B023** Choose **Updates only**. | Partial | An eligible update is selected. Mix hidden, current, incompatible and fresh projects and verify the exact set. [Desktop L535](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L535) · [Inventory L105](../../../tests/Praxis.Tests/Installation/InventoryTests.cs#L105) |
| **B024** Choose **Clear**. | Direct | Clear empties the selection and returns the preview from a hidden target to the highlighted row. [Desktop L162](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L162) · [Desktop L1410](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1410) |
| **B025** Highlight an eligible project with no boxes checked. | Direct | The highlighted row enables Apply with every box clear and becomes the sole preview target. [Desktop L1393](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1393) |
| **B026** Check two ready projects, highlight a third and choose **Apply framework**. | Partial | The actual targeting test has one hidden check. The two-row test builds its own preview. Combine both checks with a third highlighted row. [Desktop L1404](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1404) · [Desktop L193](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L193) |
| **B027** Check a project with an available rollback point after a successful scan. | Partial | Select all enables rollback. The single-project preview is constructed separately. Enable it by checking just one eligible row. [Desktop L161](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L161) · [Desktop L201](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L201) |
| **B028** Clear all checkmarks while the project stays highlighted. | Partial | Enabling rollback and clearing selection are exercised separately. Assert rollback becomes disabled while the row stays highlighted. [Desktop L161](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L161) · [Desktop L1410](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1410) |
| **B029** Choose **Remove** with checked rows in view. | Gap | Filter a checked project away. Open Remove and assert the confirmation names only visible checked projects. |
| **B030** Choose **Remove** with a row highlighted and no visible boxes checked. | Gap | With no visible checks, assert Remove names the highlighted row, including when a hidden check exists. |

## M03 · Choose coding tools and skills

[Read the expected results](../../Praxis-v2-Behaviour.feature.md#choose-coding-tools-and-skills) · [Back to totals](#coverage-by-feature)

| Behaviour and action | Coverage | Evidence or missing observation |
| --- | --- | --- |
| **B031** Open **Settings → Coding tools**. | Direct | The settings window checks detected tool visibility and default selection. [Desktop L629](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L629) |
| **B032** Choose **Show all known tools**. | Direct | Show all reveals the unavailable tool with its detection label. [Desktop L675](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L675) |
| **B033** Enable a tool that Manager has not detected. | Direct | An explicitly enabled undetected tool survives saving and appears in project choices. [Desktop L683](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L683) · [Desktop L695](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L695) |
| **B034** Enable a tool and save it as the default. | Direct | The saved default supplies the initial tool for an unmanaged project. [Desktop L612](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L612) · [Desktop L616](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L616) |
| **B035** Change **Coding tools** on a project row. | Partial | Pending tool choices are checked. Compare an already installed project before and after the unconfirmed edit. [Desktop L621](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L621) · [Desktop L1148](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1148) |
| **B036** Rescan a project that uses a tool missing from this computer. | Partial | Pending choices and installed tools are observed separately. Make an installed tool unavailable and inspect its project details after rescan. [Desktop L646](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L646) · [Desktop L1343](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1343) |
| **B037** Expand **Project and tool evidence**. | Partial | Model evidence is tested. Expand the panel and verify the path, tool and model together. [Inventory L226](../../../tests/Praxis.Tests/Installation/InventoryTests.cs#L226) · [Desktop L557](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L557) · [Desktop L617](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L617) |
| **B038** Select a new project. | Direct | Every offered skill on a new project has a checked box. [Desktop L170](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L170) |
| **B039** Select an installed project. | Partial | Installed skill choices are reused. Inspect the actual boxes after a release adds a new skill. [Desktop L363](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L363) · [Inventory L334](../../../tests/Praxis.Tests/Installation/InventoryTests.cs#L334) |
| **B040** Clear the skill choices and preview the change. | Partial | The standards survive installation without skills. Assert they appear in the preview before confirmation. [SkillSelection L44](../../../tests/Praxis.Tests/Installation/SkillSelectionTests.cs#L44) |
| **B041** Rescan after changing a selection. | Direct | Compatible skill, tool and project choices return after a scan. [Desktop L1122](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1122) · [Desktop L347](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L347) |
| **B042** Open **Apply framework** for a project marked **On hold**. | Direct | A held item exposes its saved and current choices in the same review. [Desktop L375](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L375) · [Desktop L1136](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1136) |
| **B043** Choose **Preview pending choices**. | Direct | Previewing the pending choices makes the item ready without clearing the hold or changing the installed selection. [Desktop L381](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L381) · [Desktop L1378](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1378) |
| **B044** Choose **Keep current choices**. | Direct | Choosing current skills clears the hold and leaves the installed selection intact. [Desktop L481](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L481) |
| **B045** Close Manager with unapplied choices. | Direct | The close confirmation can be declined while outstanding choices exist. [Desktop L340](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L340) · [Desktop L440](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L440) |

## M04 · Choose a framework release

[Read the expected results](../../Praxis-v2-Behaviour.feature.md#choose-a-framework-release) · [Back to totals](#coverage-by-feature)

| Behaviour and action | Coverage | Evidence or missing observation |
| --- | --- | --- |
| **B046** Open **Manage frameworks**. | Direct | The list distinguishes included and saved releases with versions and aliases. [Desktop L1700](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1700) · [Desktop L1713](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1713) |
| **B047** Choose **Add existing release** and confirm a compatible local release. | Direct | The compatible release is registered and selectable. A mismatched version is refused. [Desktop L1747](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1747) · [Desktop L1580](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1580) |
| **B048** Select a release and choose **Open folder**. | Gap | Check that Open folder requests the selected path. Separately observe Explorer opening that path. |
| **B049** Edit an alias and press Enter. | Partial | Editing saves via loss of focus. Exercise Enter with focus still in the alias editor and verify persistence. [Desktop L1730](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1730) · [Desktop L1791](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1791) |
| **B050** Press Escape while editing an alias. | Gap | Edit an existing alias, press Escape, then check the row, header and saved value after reopening. |
| **B051** Choose **Use as current** for a valid release. | Direct | Selecting a release updates the version and alias while the installed project receipt stays intact. [Desktop L1721](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1721) · [Desktop L573](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L573) |
| **B052** Restart Manager while the saved release is available. | Direct | A new Manager instance restores the saved selection. [Desktop L530](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L530) |
| **B053** Clear a saved alias. | Direct | Empty text clears the stored alias and the selected version survives restart. [Desktop L1736](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1736) · [Desktop L1767](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1767) |
| **B054** Restart Manager when the saved local release is unavailable. | Direct | The included version and the unavailable-release notice are both checked. [Desktop L544](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L544) |
| **B055** Choose **Use as current** for an edited local release. | Direct | The changed-release review can be declined or accepted for a new draft. [Desktop L1599](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1599) · [Desktop L1617](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1617) |
| **B056** Choose a changed included release. | Direct | The decision is requested and only accepted contents become current. [Desktop L847](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L847) · [Desktop L852](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L852) |
| **B057** Remove a local release from the list. | Direct | Deregistration removes the saved entry and leaves its manifest on disk. [Desktop L580](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L580) · [Desktop L1744](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1744) |
| **B058** Remove the current local release from the list. | Direct | Removing the current local release selects the included release. [Desktop L1741](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1741) |

## M05 · Create and manage framework drafts

[Read the expected results](../../Praxis-v2-Behaviour.feature.md#create-and-manage-framework-drafts) · [Back to totals](#coverage-by-feature)

| Behaviour and action | Coverage | Evidence or missing observation |
| --- | --- | --- |
| **B059** Choose **Create draft** for a release. | Direct | An editable copy is created and the original release identity survives changes to the draft. [Desktop L1479](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1479) · [FrameworkDraft L177](../../../tests/Praxis.Tests/Frameworks/FrameworkDraftTests.cs#L177) |
| **B060** Edit a draft file and choose **Reload files**. | Direct | Reloading displays a newly edited file in the list of differences. [Desktop L1534](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1534) |
| **B061** Choose **Add framework** with a valid draft and newer version. | Direct | Saving creates the sibling release manifest and a registration that survives restart. [FrameworkDraft L175](../../../tests/Praxis.Tests/Frameworks/FrameworkDraftTests.cs#L175) · [Desktop L1552](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1552) |
| **B062** Submit a draft with a broken local guidance link. | Direct | A link error is displayed. Neither release folder nor registration is created. [Desktop L1523](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1523) |
| **B063** Open **Add from draft**. | Partial | The picker loads both records with matching leaf names. Assert both full paths are visible to distinguish them. [Desktop L1809](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1809) |
| **B064** Choose **Install** for a saved draft. | Partial | Install is enabled. Activate it and verify review opens for that draft before any registration. [Desktop L1821](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1821) |
| **B065** Remove a draft from the list. | Partial | Forget is tested with a missing draft. Repeat with an existing folder and verify it survives. [Desktop L1817](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1817) |
| **B066** Confirm **Delete draft** for an eligible draft. | Direct | Declining keeps the folder. Confirmation removes it and the saved record. [Desktop L1824](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1824) |
| **B067** Try to delete a draft containing a link or an unexpected file. | Direct | Unexpected files and linked entries block deletion and protected contents remain. [FrameworkDraft L95](../../../tests/Praxis.Tests/Frameworks/FrameworkDraftTests.cs#L95) · [FrameworkDraft L103](../../../tests/Praxis.Tests/Frameworks/FrameworkDraftTests.cs#L103) |

## M06 · Preview and apply a framework

[Read the expected results](../../Praxis-v2-Behaviour.feature.md#preview-and-apply-a-framework) · [Back to totals](#coverage-by-feature)

| Behaviour and action | Coverage | Evidence or missing observation |
| --- | --- | --- |
| **B068** Choose **Apply framework** for a ready project. | Direct | Preview entries contain file changes and the pre-apply project snapshot stays intact. [Desktop L195](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L195) · [Installer L524](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L524) · [Installer L546](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L546) |
| **B069** Preview a second installation above or below an existing one in the same repository. | Partial | The engine refuses overlapping installations. Check Manager names the conflicting root in both directions. [Integration L645](../../../tests/Praxis.Tests/Installation/IntegrationTests.cs#L645) |
| **B070** Defer one project in a batch. | Direct | Deferring a project removes exactly that target from the ready list. [Desktop L1217](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1217) |
| **B071** Cancel the preview before applying. | Partial | Read-only preview and closing are exercised. Cancel an ordinary update and compare the entire installed tree. [Installer L524](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L524) · [Desktop L1426](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1426) · [Desktop L385](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L385) |
| **B072** Confirm the preview for a ready project. | Direct | The chosen skills, standards, client destinations and release are checked after application. [SkillSelection L32](../../../tests/Praxis.Tests/Installation/SkillSelectionTests.cs#L32) · [SkillSelection L36](../../../tests/Praxis.Tests/Installation/SkillSelectionTests.cs#L36) · [Desktop L1330](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1330) |
| **B073** Apply a batch in which one project fails. | Direct | The report ties each success, failure and skipped outcome to its own project. [Desktop L1315](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1315) · [Desktop L1324](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1324) |
| **B074** Apply the framework for both Codex and Claude Code. | Direct | The two distinct client entries refer to the same shared files. [MultipleTools L26](../../../tests/Praxis.Tests/Installation/MultipleToolsTests.cs#L26) · [MultipleTools L32](../../../tests/Praxis.Tests/Installation/MultipleToolsTests.cs#L32) |
| **B075** Inspect a successful installation. | Direct | The package comparison uses a 1.7.2 fixture. The current checks read back the installed selection and managed entries. [InstallationContract L932](../../../tests/Praxis.Tests/Installation/InstallationContractTests.cs#L932) · [SkillSelection L32](../../../tests/Praxis.Tests/Installation/SkillSelectionTests.cs#L32) · [SkillSelection L39](../../../tests/Praxis.Tests/Installation/SkillSelectionTests.cs#L39) |
| **B076** Remove an installed skill and confirm the preview. | Direct | Managed entries disappear while local companions and unrelated skills survive. [FrameworkDraft L209](../../../tests/Praxis.Tests/Frameworks/FrameworkDraftTests.cs#L209) · [SkillSelection L44](../../../tests/Praxis.Tests/Installation/SkillSelectionTests.cs#L44) · [MultipleTools L43](../../../tests/Praxis.Tests/Installation/MultipleToolsTests.cs#L43) |
| **B077** Change an affected file after preview and try to apply. | Direct | A later edit invalidates application, preserves the edit and identifies the failed project in the report. [Installer L722](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L722) · [Desktop L1313](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1313) · [Desktop L1325](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1325) |
| **B078** Open **Compare and resolve** on a conflict. | Gap | Open Compare and resolve and check that local and proposed content are shown for the same path. |
| **B079** Choose **Keep local file**. | Gap | Choose Keep local file in a mixed batch. Check the project is excluded and the remaining project can proceed. |
| **B080** Choose **Save local copy** and a destination. | Direct | A copy is saved at the requested destination and its contents match the local edit. [Installer L717](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L717) · [Installer L746](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L746) |
| **B081** Choose **Save to new draft** for an eligible conflict. | Direct | The file written to the new draft contains the exact local change. [Installer L738](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L738) |
| **B082** Save the backup and confirm replacement of an eligible file. | Partial | Backup and subsequent undo are checked. Inspect the replacement contents immediately after confirmation, before undo. [Installer L741](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L741) · [Installer L746](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L746) |

## M07 · Adopt existing project guidance

[Read the expected results](../../Praxis-v2-Behaviour.feature.md#adopt-existing-project-guidance) · [Back to totals](#coverage-by-feature)

| Behaviour and action | Coverage | Evidence or missing observation |
| --- | --- | --- |
| **B083** Preview a first installation over recognised local workflows. | Partial | Affected workflows and archive entries are identified internally. Check the preview names the outgoing workflows and files. [Desktop L986](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L986) · [Installer L141](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L141) |
| **B084** Open **Review project workflows**. | Direct | Both versions and the local workflow choice appear in the review dialog. [Desktop L998](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L998) |
| **B085** Review a replacement that would break a retained guidance link. | Direct | The refusal names the referring document and the file that would be lost. [Integration L1591](../../../tests/Praxis.Tests/Installation/IntegrationTests.cs#L1591) |
| **B086** Confirm adoption with the default instruction choice. | Partial | Archival, the new section and restoration are checked. Assert the original instruction text is still present immediately after adoption. [Installer L143](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L143) · [Installer L149](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L149) · [Installer L159](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L159) |
| **B087** Choose to replace AGENTS.md on first installation and confirm. | Direct | The replacement is active, original instructions survive and review is pending. [Desktop L958](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L958) · [GuidanceBackup L35](../../../tests/Praxis.Tests/Installation/GuidanceBackupTests.cs#L35) |
| **B088** Open **Review and merge AGENTS.md**. | Direct | The review shows both texts. The prepared merge prompt refers to the backup and skill. [Desktop L962](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L962) · [GuidanceBackup L39](../../../tests/Praxis.Tests/Installation/GuidanceBackupTests.cs#L39) |
| **B089** Choose **Copy merge prompt**. | Gap | Check the clipboard receives the merge request for this project when Copy merge prompt is chosen. |
| **B090** Choose **Mark reviewed** after completing the merge. | Partial | Review clears the reminder and temporary skill. Read both instruction files immediately afterwards. [GuidanceBackup L47](../../../tests/Praxis.Tests/Installation/GuidanceBackupTests.cs#L47) · [GuidanceBackup L50](../../../tests/Praxis.Tests/Installation/GuidanceBackupTests.cs#L50) |
| **B091** Choose **Assistant assessment** for a supported project. | Direct | The prepared temporary skill and prompt match the selected client. [Desktop L1007](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1007) · [AdoptionAssessment L302](../../../tests/Praxis.Tests/Installation/AdoptionAssessmentTests.cs#L302) |
| **B092** Reopen Manager before finishing an assessment. | Direct | The session survives reopening, blocks the affected checkout and lets its neighbour proceed. [Desktop L1077](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1077) · [AdoptionAssessment L149](../../../tests/Praxis.Tests/Installation/AdoptionAssessmentTests.cs#L149) · [AdoptionAssessment L152](../../../tests/Praxis.Tests/Installation/AdoptionAssessmentTests.cs#L152) |
| **B093** Import a matching assessment. | Direct | The matching report is visible and the project receipt is absent until installation. [Desktop L1030](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1030) · [Desktop L1094](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1094) |
| **B094** Change the project before accepting an assessment. | Partial | The stale assessment is rejected. Check the revised proposal actually shows the intervening edit before acceptance. [Desktop L1031](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1031) |
| **B095** Cancel a prepared assessment. | Partial | Temporary files are removed and edits survive. Assert the cancellation result lists the preserved paths. [AdoptionAssessment L314](../../../tests/Praxis.Tests/Installation/AdoptionAssessmentTests.cs#L314) · [AdoptionAssessment L341](../../../tests/Praxis.Tests/Installation/AdoptionAssessmentTests.cs#L341) |
| **B096** Choose **View AGENTS.md** in the update preview. | Direct | The read-only viewer shows both versions when routing changes and hides the proposed panel otherwise. [Desktop L1228](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1228) · [Desktop L1248](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1248) |

## M08 · Change or undo an installation

[Read the expected results](../../Praxis-v2-Behaviour.feature.md#change-or-undo-an-installation) · [Back to totals](#coverage-by-feature)

| Behaviour and action | Coverage | Evidence or missing observation |
| --- | --- | --- |
| **B097** Choose **Review coding tool changes** for one installed project. | Partial | The preview names the tool transition and target paths. Check the complete add, retain and remove lists. [Desktop L415](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L415) · [MultipleTools L38](../../../tests/Praxis.Tests/Installation/MultipleToolsTests.cs#L38) |
| **B098** Confirm an eligible tool change at the installed release. | Partial | The tool move and framework identity are asserted. Compare both clients’ settings immediately after the move. [Integration L45](../../../tests/Praxis.Tests/Installation/IntegrationTests.cs#L45) · [Integration L54](../../../tests/Praxis.Tests/Installation/IntegrationTests.cs#L54) · [Desktop L1343](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1343) |
| **B099** Attempt a tool change with pending skill edits. | Direct | A pending skill change disables the move and tells the user to revert or apply it. [Desktop L406](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L406) |
| **B100** Choose an older supported release and **Preview downgrade**. | Partial | The downgrade preview is ready and the project stays unchanged. Check the displayed target and exact changed files. [Desktop L559](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L559) · [Lifecycle L48](../../../tests/Praxis.Tests/Installation/LifecycleTests.cs#L48) |
| **B101** Choose **Roll back** for checked projects. | Partial | Rollback details and restore entries exist. Verify each checked project’s previous version and file list in one preview. [Desktop L202](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L202) · [Desktop L431](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L431) · [Installer L157](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L157) |
| **B102** Confirm rollback after an upgrade. | Direct | A fresh Manager restores the prior upgrade snapshot, including the receipt. [Installer L553](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L553) · [Installer L554](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L554) |
| **B103** Confirm rollback after a change of skills or tools. | Direct | Undo restores the previous skills and tool routes independently of a version change. [SkillSelection L49](../../../tests/Praxis.Tests/Installation/SkillSelectionTests.cs#L49) · [MultipleTools L45](../../../tests/Praxis.Tests/Installation/MultipleToolsTests.cs#L45) |
| **B104** Confirm rollback of the first adoption. | Direct | Undo of the first adoption reproduces the original project snapshot. [Installer L159](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L159) · [Installer L532](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L532) |
| **B105** Restore the original instructions after editing the replacement. | Direct | Restoration keeps subsequent edits under another backup name and restores the original instructions. [GuidanceBackup L53](../../../tests/Praxis.Tests/Installation/GuidanceBackupTests.cs#L53) · [GuidanceBackup L57](../../../tests/Praxis.Tests/Installation/GuidanceBackupTests.cs#L57) |
| **B106** Inspect a project with only a recent, valid rollback point. | Partial | Missing history and recent undo are exercised. Check the explanation and available recent preview together for one partial history. [Desktop L140](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L140) · [HistoryMigration L43](../../../tests/Praxis.Tests/Installation/HistoryMigrationTests.cs#L43) · [HistoryMigration L69](../../../tests/Praxis.Tests/Installation/HistoryMigrationTests.cs#L69) |
| **B107** Confirm **Uninstall Praxis** for one project with complete history. | Direct | The uninstall plan restores displaced files and leaves the original tree after several changes. [Lifecycle L59](../../../tests/Praxis.Tests/Installation/LifecycleTests.cs#L59) · [Lifecycle L63](../../../tests/Praxis.Tests/Installation/LifecycleTests.cs#L63) |
| **B108** Scan a checkout with earlier local rollback records. | Direct | The history and project snapshots match before and after inspection and preview. [HistoryMigration L165](../../../tests/Praxis.Tests/Installation/HistoryMigrationTests.cs#L165) · [HistoryMigration L170](../../../tests/Praxis.Tests/Installation/HistoryMigrationTests.cs#L170) |
| **B109** Confirm the next project change with valid earlier history. | Direct | Confirmed changes preserve the rollback chain under the profile and retire the earlier location. [HistoryMigration L177](../../../tests/Praxis.Tests/Installation/HistoryMigrationTests.cs#L177) · [HistoryMigration L182](../../../tests/Praxis.Tests/Installation/HistoryMigrationTests.cs#L182) · [HistoryMigration L218](../../../tests/Praxis.Tests/Installation/HistoryMigrationTests.cs#L218) |
| **B110** Rescan after an interrupted operation. | Partial | Recovery is discovered and ready. Assert the Preview recovery action is visible for that row after rescan. [Inventory L164](../../../tests/Praxis.Tests/Installation/InventoryTests.cs#L164) · [Desktop L300](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L300) |
| **B111** Confirm recovery with intact records and matching files. | Direct | Recovery through a new Manager restores the previous bytes and clears the pending state. [Installer L661](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L661) |
| **B112** Attempt recovery with a missing required backup. | Partial | A missing backup prevents recovery and leaves it pending. Check the visible reason names the missing backup. [Installer L819](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L819) |

## M09 · Set up Manager and get help

[Read the expected results](../../Praxis-v2-Behaviour.feature.md#set-up-manager-and-get-help) · [Back to totals](#coverage-by-feature)

| Behaviour and action | Coverage | Evidence or missing observation |
| --- | --- | --- |
| **B113** Install Manager for the current Windows user. | Partial | Optional isolated setup checks both shortcut choices. Normal per-user registration is outside that test. [SetupVerification L100](../../../tests/Praxis.Tests/Installation/SetupVerification.cs#L100) · [InstalledIntegration L12](../../../tests/Praxis.Tests/Installation/InstalledIntegrationTests.cs#L12) |
| **B114** Upgrade Manager using the same account. | Partial | The isolated upgrade compares project and history contents. Reopen with saved workspace preferences and verify the list. [SetupVerification L65](../../../tests/Praxis.Tests/Installation/SetupVerification.cs#L65) · [SetupVerification L249](../../../tests/Praxis.Tests/Installation/SetupVerification.cs#L249) |
| **B115** Run setup again to repair Manager. | Partial | Repair restores damaged files. Check that the same saved workspace choices are available afterwards. [SetupVerification L251](../../../tests/Praxis.Tests/Installation/SetupVerification.cs#L251) · [SetupVerification L258](../../../tests/Praxis.Tests/Installation/SetupVerification.cs#L258) |
| **B116** Select a guide under **Settings** with a PDF viewer installed. | Gap | Verify each menu item requests its own installed PDF and confirm the viewer opens it. A PDF header alone cannot prove this. |
| **B117** Open **Settings → About**. | Direct | About shows both versions and the licence window contains the two notices. [Desktop L109](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L109) · [Desktop L117](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L117) |
| **B118** Start a temporary session. | Partial | The optional launch checks an empty session. Seed real-looking disposable preferences, edit in temporary mode and verify the original bytes. [SetupVerification L118](../../../tests/Praxis.Tests/Installation/SetupVerification.cs#L118) · [Desktop L1596](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1596) |
| **B119** Choose **Reload** after restoring access to saved settings. | Partial | A restart after a locked preferences file is tested. Use Reload on the recovery screen and verify the restored list. [Desktop L217](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L217) |
| **B120** Choose **Back up and reset** for invalid preferences. | Direct | Reset preserves the broken bytes, clears saved folders and dismisses the warning. [Workspace L59](../../../tests/Praxis.Tests/Desktop/WorkspaceTests.cs#L59) · [Desktop L770](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L770) |
| **B121** Save from an older Manager window after a newer window saved changes. | Partial | The older save fails, newer choices survive and a warning appears. Assert it calls for a reload and shows the winning choices afterwards. [Workspace L71](../../../tests/Praxis.Tests/Desktop/WorkspaceTests.cs#L71) · [Desktop L210](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L210) |
| **B122** Uninstall Manager from Windows. | Partial | Isolated removal compares project and history files. Check saved workspace preferences after normal Windows removal. [SetupVerification L65](../../../tests/Praxis.Tests/Installation/SetupVerification.cs#L65) · [SetupVerification L202](../../../tests/Praxis.Tests/Installation/SetupVerification.cs#L202) · [SetupVerification L259](../../../tests/Praxis.Tests/Installation/SetupVerification.cs#L259) |

## M10 · Use installed skills in a coding client

Only B123 is in scope for v2 verification here. Suggestions for B124–B133 are retained for future consideration.

[Read the expected results](../../Praxis-v2-Behaviour.feature.md#use-installed-skills-in-a-coding-client) · [Back to totals](#coverage-by-feature)

| Behaviour and action | Coverage | Evidence or missing observation |
| --- | --- | --- |
| **B123** Open a project in a newly started, configured client with Manager closed. | Direct | The optional native check compares the actual skill lists for single and combined installations. It sends no work prompts. [ClientIntegrationVerification L129](../../../tests/Praxis.Tests/Installation/ClientIntegrationVerification.cs#L129) · [ClientIntegrationVerification L177](../../../tests/Praxis.Tests/Installation/ClientIntegrationVerification.cs#L177) · [InstalledIntegration L19](../../../tests/Praxis.Tests/Installation/InstalledIntegrationTests.cs#L19) |
| **B124** Request **Domain Analysis**. | Gap | Give Domain Analysis an ambiguous rule and check it identifies the rule and the question for the owner. |
| **B125** Request **Architecture Review**. | Gap | Give Architecture Review a cross-component change. Verify the affected consumer and consequence are reported. |
| **B126** Request **Code Review**. | Gap | Give Code Review a seeded defect and an omitted check. Verify both are found and compare with a clean control. |
| **B127** Read the review summary. | Gap | Request a bounded review needing broad tests. Verify the summary states the review scope separately from the tests selected. |
| **B128** Request **UI Review**. | Gap | Give UI Review a known keyboard problem and an unobserved screen. Verify it reports both and distinguishes their status. |
| **B129** Request **Refactor Planning**. | Gap | Request Refactor Planning for a concrete change. Verify alternatives and the existing behaviour to preserve. |
| **B130** Request **Implementation Plan**. | Gap | Request an Implementation Plan and inspect the order, stage checks and final user exercise. |
| **B131** Ask **Plan Runner** to carry out an authorised stage. | Gap | Authorise one disposable stage. Compare the work, results and unresolved checks with the saved plan after restart. |
| **B132** Request **Documentation Refresh**. | Gap | Seed an obsolete instruction. Check Documentation Refresh corrects the authorised document and leaves an unrelated one untouched. |
| **B133** Request **Handoff Generation**. | Gap | Resume from a generated handover in a fresh session. Check the prior decision, unfinished work and exact next action. |
