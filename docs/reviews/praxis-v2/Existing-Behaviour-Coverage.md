# How well do the tests protect existing Praxis behaviour?

**31 December 2026 · Manager 1.9.9 · Framework 1.7.6 · Source and tests at `15697e7`**

Of the [133 current behaviours in Draft 4](../../Praxis-v2-Behaviour.feature.md#current-behaviour), **67 have direct automated evidence, 46 have partial evidence and 20 have no matching automated check that I could find**. The 66 gaps include 56 application behaviours assigned to [P00](../../../.agents/implementation-plans/active/010-praxis-v2.md#p00--close-the-56-gaps-in-existing-behaviour-tests) and 10 agent outcomes deferred for future evaluation. These are gaps in the evidence. They do not establish that the product is broken.

**Baseline note (1 January 2027).** These are the original 1.9.9 evidence counts, not a new 1.9.10 audit. [Plan 011](../../plans/011-praxis-1.9.10.md) records the approved corrections, candidate evidence and pending acceptance. In particular B069's old same-repository rule is superseded by D2, and the original 56 P00 application gaps remain traceable until a matching baseline is approved.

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
- **Partial** means a related assertion exists but could still pass if part of the promised behaviour failed. Each entry says what remains to observe.
- **Gap** means I found no automated assertion of the particular effect. A menu label, a rendered image, an installed file or a written instruction alone cannot prove that the action worked.

This is a focused reading of the [test source](../../../tests/Praxis.Tests/), including test helpers, against the specified outcomes. The links point to relevant assertions or the start of the exercise. Some tests cover several behaviours. Several tests may jointly cover one behaviour. Counts describe the strength of the available evidence, independent of how often the tests run. The [87 v2 acceptance scenarios](../../Praxis-v2-Behaviour.feature.md#acceptance-scenarios) provide no additional execution evidence here.

## What to do before changing the product

Use [P00 in Plan 010](../../../.agents/implementation-plans/active/010-praxis-v2.md#p00--close-the-56-gaps-in-existing-behaviour-tests) to establish a repeatable baseline on disposable copies of 1.9.9. The original findings below remain the starting measurement. The owner has assigned the 46 partial and 10 missing checks in M01–M09 to this preliminary stage. No implementation stage has started.

1. **Protect the right project first.** Start with B019–B030. Check A and B, hide A, highlight C and inspect the preview. Apply must target A and B. Remove must name only B. Clear the checks and confirm rollback is disabled. Compare names as well as counts. Repeat with no visible checks.
2. **Protect existing work.** Cover cancellation, keeping local edits, backups, adoption and rollback. Check the original files, the proposed changes, the state immediately after confirmation and the state after recovery. Keep an untouched neighbouring project as a control.
3. **Finish the remaining Manager checks.** Extend the existing tests where a single missing assertion would suffice. Use the actual control when the trigger matters, such as Enter versus Escape. For Windows integration, check the requested destination in automation and record any separately authorised observation of the external application.
4. **Keep the scope clear.** Retain the B123 discovery check. Evals for B124–B133 are deferred without a target release. Those ten entries document gaps observed during the audit. They require no scoring, user grading or release decision in v2.
5. **Account for each of the 56 application gaps.** Have an independent test author derive adverse cases and expected outcomes before seeing the proposed implementation. Verify each new check can expose the particular mistake on a controlled example. If 1.9.9 disagrees with the specification, investigate which is correct before fixing either. Keep each unresolved observation visible with an owner and procedure. Repeat the same checks against the candidate in S10.

## Verification of the audit

The development receipt passed. The earlier 38 tests covered workspace settings, offscreen Manager actions, selected installation cases and skill choices. The source, tests and build inputs remained unchanged. This audit ran a further 29 test methods, which produced **49 passing cases** on disposable targets. These included discovery, file conflicts, adoption, history migration, recovery and rollback. No broad suite rerun was needed. A migration result on the default fixture does not establish a new cross-drive result.

The optional [native client and setup tests](../../../tests/Praxis.Tests/Installation/InstalledIntegrationTests.cs) were inspected only. The [native check](../../../tests/Praxis.Tests/Installation/ClientIntegrationVerification.cs#L123) verifies discovery for B123. It sends no work prompts. The [isolated setup check](../../../tests/Praxis.Tests/Installation/SetupVerification.cs#L10) disables normal registration. No live Windows session, installed user project or real coding-client conversation was used in this audit. See the [verification guide](../../Verification.md) for the separate procedures.

## M01 · Find projects

[Read the expected results](../../Praxis-v2-Behaviour.feature.md#find-projects) · [Back to totals](#coverage-by-feature)

**B001 — Partial coverage**

- **Action:** Open Manager with no saved locations.
- **Existing evidence:** Empty first launch is asserted.
- **Missing observation:** Check that both ways (add location, add project) to add a location are offered.
- **References:** [Desktop L124](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L124) · [Workspace L21](../../../tests/Praxis.Tests/Desktop/WorkspaceTests.cs#L21)

**B002 — Direct coverage**

- **Action:** Choose **Add folder** and select a workspace.
- **Evidence:** Saving a scan folder populates the project list with recognised projects.
- **References:** [Desktop L129](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L129) · [Desktop L605](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L605) · [Installer L444](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L444)

**B003 — Partial coverage**

- **Action:** Scan folders that contain projects at different depths.
- **Existing evidence:** Deep targets and ignored build folders are tested.
- **Missing observation:** Add the exact third level, hidden and linked folders.
- **References:** [Installer L459](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L459) · [Inventory L39](../../../tests/Praxis.Tests/Installation/InventoryTests.cs#L39)

**B004 — Direct coverage**

- **Action:** Scan a workspace containing a recognised project root with further project files in its subfolders.
- **Evidence:** Only the recognised root appears in the project list.
- **References:** [Installer L444](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L444)

**B005 — Direct coverage**

- **Action:** Choose **Add project** and select the nested folder.
- **Evidence:** An explicit nested path appears alongside its parent.
- **References:** [Desktop L232](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L232) · [Inventory L39](../../../tests/Praxis.Tests/Installation/InventoryTests.cs#L39)

**B006 — Direct coverage**

- **Action:** Add a project folder without a recognised project file.
- **Evidence:** A folder without a project marker is accepted as an explicit entry.
- **References:** [Inventory L39](../../../tests/Praxis.Tests/Installation/InventoryTests.cs#L39) · [Desktop L235](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L235)

**B007 — Direct coverage**

- **Action:** Restart Manager with saved locations.
- **Evidence:** The reopened list contains the manual entry and projects from saved locations.
- **References:** [Desktop L243](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L243) · [Desktop L154](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L154)

**B008 — Partial coverage**

- **Action:** Read a project row.
- **Existing evidence:** Status, version and tool text have checks.
- **Missing observation:** Verify all five fields together on the same displayed row.
- **References:** [Desktop L1855](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1855) · [Inventory L279](../../../tests/Praxis.Tests/Installation/InventoryTests.cs#L279) · [Desktop L625](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L625)

**B009 — Partial coverage**

- **Action:** Choose **Rescan** after adding a project under a saved folder.
- **Existing evidence:** A retry finds a previously unavailable target.
- **Missing observation:** Add a new project between scans and assert its appearance.
- **References:** [Inventory L198](../../../tests/Praxis.Tests/Installation/InventoryTests.cs#L198) · [Desktop L739](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L739)

**B010 — Partial coverage**

- **Action:** Point to the scan status when a location is unavailable.
- **Existing evidence:** The tooltip and skipped paths are tested separately.
- **Missing observation:** Assert the exact inaccessible path in the tooltip.
- **References:** [Desktop L337](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L337) · [Inventory L209](../../../tests/Praxis.Tests/Installation/InventoryTests.cs#L209)

**B011 — Partial coverage**

- **Action:** Cancel a scan.
- **Existing evidence:** Cancellation and the disabled Apply action are checked.
- **Missing observation:** Inspect the old list immediately, before the next scan.
- **References:** [Desktop L224](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L224)

**B012 — Coverage gap**

- **Action:** Open **Locations**.
- **Missing observation:** Open Locations and compare the displayed folders, manual entries and exclusions.

**B013 — Coverage gap**

- **Action:** Remove a scan folder in **Locations**.
- **Missing observation:** Remove a saved scan folder, restart and compare both the saved list and the untouched folder on disk.

**B014 — Partial coverage**

- **Action:** Confirm **Remove** for a project.
- **Existing evidence:** Removal preserves the receipt.
- **Missing observation:** Compare the rest of the project and its rollback history as well.
- **References:** [Desktop L239](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L239) · [Desktop L729](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L729)

**B015 — Direct coverage**

- **Action:** Restart Manager after removing an entry.
- **Evidence:** Removed paths remain absent after reopening Manager.
- **References:** [Desktop L245](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L245) · [Desktop L736](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L736)

**B016 — Direct coverage**

- **Action:** Rescan a saved folder that still contains the removed project.
- **Evidence:** An explicit rescan restores the discovered path while the removed manual entry stays excluded.
- **References:** [Desktop L739](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L739)

## M02 · Select projects and choose an operation

[Read the expected results](../../Praxis-v2-Behaviour.feature.md#select-projects-and-choose-an-operation) · [Back to totals](#coverage-by-feature)

**B017 — Partial coverage**

- **Action:** Type part of a name or path in **Find a project**.
- **Existing evidence:** A name filter narrows the rows.
- **Missing observation:** Check a path fragment and the displayed count.
- **References:** [Desktop L164](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L164) · [Desktop L1402](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1402)

**B018 — Partial coverage**

- **Action:** Click a project row.
- **Existing evidence:** Selection and project-specific details are exercised.
- **Missing observation:** Assert the highlight and details follow the same clicked row.
- **References:** [Desktop L131](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L131) · [Desktop L1393](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1393) · [Desktop L424](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L424)

**B019 — Partial coverage**

- **Action:** Check a project’s box.
- **Existing evidence:** The test sets row state and reads the count.
- **Missing observation:** Exercise the checkbox itself and verify the count changes by one.
- **References:** [Desktop L185](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L185) · [Desktop L192](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L192)

**B020 — Partial coverage**

- **Action:** Check another project.
- **Existing evidence:** The count reaches two.
- **Missing observation:** Assert both intended project identities remain checked after the second selection.
- **References:** [Desktop L185](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L185) · [Desktop L192](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L192) · [Desktop L197](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L197)

**B021 — Direct coverage**

- **Action:** Filter a checked project out of view.
- **Evidence:** A hidden check remains the preview target and the count reports one outside the filter.
- **References:** [Desktop L1404](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1404)

**B022 — Direct coverage**

- **Action:** Choose **Select all**.
- **Evidence:** Select all is exercised with both a full list and a filtered list.
- **References:** [Desktop L159](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L159) · [Desktop L166](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L166)

**B023 — Partial coverage**

- **Action:** Choose **Updates only**.
- **Existing evidence:** An eligible update is selected.
- **Missing observation:** Mix hidden, current, incompatible and fresh projects and verify the exact set.
- **References:** [Desktop L535](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L535) · [Inventory L105](../../../tests/Praxis.Tests/Installation/InventoryTests.cs#L105)

**B024 — Direct coverage**

- **Action:** Choose **Clear**.
- **Evidence:** Clear empties the selection and returns the preview from a hidden target to the highlighted row.
- **References:** [Desktop L162](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L162) · [Desktop L1410](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1410)

**B025 — Direct coverage**

- **Action:** Highlight an eligible project with no boxes checked.
- **Evidence:** The highlighted row enables Apply with every box clear and becomes the sole preview target.
- **References:** [Desktop L1393](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1393)

**B026 — Partial coverage**

- **Action:** Check two ready projects, highlight a third and choose **Apply framework**.
- **Existing evidence:** The actual targeting test has one hidden check. The two-row test builds its own preview.
- **Missing observation:** Combine both checks with a third highlighted row.
- **References:** [Desktop L1404](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1404) · [Desktop L193](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L193)

**B027 — Partial coverage**

- **Action:** Check a project with an available rollback point after a successful scan.
- **Existing evidence:** Select all enables rollback. The single-project preview is constructed separately.
- **Missing observation:** Enable it by checking just one eligible row.
- **References:** [Desktop L161](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L161) · [Desktop L201](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L201)

**B028 — Partial coverage**

- **Action:** Clear all checkmarks while the project stays highlighted.
- **Existing evidence:** Enabling rollback and clearing selection are exercised separately.
- **Missing observation:** Assert rollback becomes disabled while the row stays highlighted.
- **References:** [Desktop L161](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L161) · [Desktop L1410](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1410)

**B029 — Coverage gap**

- **Action:** Choose **Remove** with checked rows in view.
- **Missing observation:** Filter a checked project away. Open Remove and assert the confirmation names only visible checked projects.

**B030 — Coverage gap**

- **Action:** Choose **Remove** with a row highlighted and no visible boxes checked.
- **Missing observation:** With no visible checks, assert Remove names the highlighted row, including when a hidden check exists.

## M03 · Choose coding tools and skills

[Read the expected results](../../Praxis-v2-Behaviour.feature.md#choose-coding-tools-and-skills) · [Back to totals](#coverage-by-feature)

**B031 — Direct coverage**

- **Action:** Open **Settings → Coding tools**.
- **Evidence:** The settings window checks detected tool visibility and default selection.
- **References:** [Desktop L629](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L629)

**B032 — Direct coverage**

- **Action:** Choose **Show all known tools**.
- **Evidence:** Show all reveals the unavailable tool with its detection label.
- **References:** [Desktop L675](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L675)

**B033 — Direct coverage**

- **Action:** Enable a tool that Manager has not detected.
- **Evidence:** An explicitly enabled undetected tool survives saving and appears in project choices.
- **References:** [Desktop L683](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L683) · [Desktop L695](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L695)

**B034 — Direct coverage**

- **Action:** Enable a tool and save it as the default.
- **Evidence:** The saved default supplies the initial tool for an unmanaged project.
- **References:** [Desktop L612](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L612) · [Desktop L616](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L616)

**B035 — Partial coverage**

- **Action:** Change **Coding tools** on a project row.
- **Existing evidence:** Pending tool choices are checked.
- **Missing observation:** Compare an already installed project before and after the unconfirmed edit.
- **References:** [Desktop L621](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L621) · [Desktop L1148](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1148)

**B036 — Partial coverage**

- **Action:** Rescan a project that uses a tool missing from this computer.
- **Existing evidence:** Pending choices and installed tools are observed separately.
- **Missing observation:** Make an installed tool unavailable and inspect its project details after rescan.
- **References:** [Desktop L646](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L646) · [Desktop L1343](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1343)

**B037 — Partial coverage**

- **Action:** Expand **Project and tool evidence**.
- **Existing evidence:** Model evidence is tested.
- **Missing observation:** Expand the panel and verify the path, tool and model together.
- **References:** [Inventory L226](../../../tests/Praxis.Tests/Installation/InventoryTests.cs#L226) · [Desktop L557](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L557) · [Desktop L617](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L617)

**B038 — Direct coverage**

- **Action:** Select a new project.
- **Evidence:** Every offered skill on a new project has a checked box.
- **References:** [Desktop L170](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L170)

**B039 — Partial coverage**

- **Action:** Select an installed project.
- **Existing evidence:** Installed skill choices are reused.
- **Missing observation:** Inspect the actual boxes after a release adds a new skill.
- **References:** [Desktop L363](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L363) · [Inventory L334](../../../tests/Praxis.Tests/Installation/InventoryTests.cs#L334)

**B040 — Partial coverage**

- **Action:** Clear the skill choices and preview the change.
- **Existing evidence:** The standards survive installation without skills.
- **Missing observation:** Assert they appear in the preview before confirmation.
- **References:** [SkillSelection L44](../../../tests/Praxis.Tests/Installation/SkillSelectionTests.cs#L44)

**B041 — Direct coverage**

- **Action:** Rescan after changing a selection.
- **Evidence:** Compatible skill, tool and project choices return after a scan.
- **References:** [Desktop L1122](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1122) · [Desktop L347](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L347)

**B042 — Direct coverage**

- **Action:** Open **Apply framework** for a project marked **On hold**.
- **Evidence:** A held item exposes its saved and current choices in the same review.
- **References:** [Desktop L375](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L375) · [Desktop L1136](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1136)

**B043 — Direct coverage**

- **Action:** Choose **Preview pending choices**.
- **Evidence:** Previewing the pending choices makes the item ready without clearing the hold or changing the installed selection.
- **References:** [Desktop L381](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L381) · [Desktop L1378](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1378)

**B044 — Direct coverage**

- **Action:** Choose **Keep current choices**.
- **Evidence:** Choosing current skills clears the hold and leaves the installed selection intact.
- **References:** [Desktop L481](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L481)

**B045 — Direct coverage**

- **Action:** Close Manager with unapplied choices.
- **Evidence:** The close confirmation can be declined while outstanding choices exist.
- **References:** [Desktop L340](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L340) · [Desktop L440](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L440)

## M04 · Choose a framework release

[Read the expected results](../../Praxis-v2-Behaviour.feature.md#choose-a-framework-release) · [Back to totals](#coverage-by-feature)

**B046 — Direct coverage**

- **Action:** Open **Manage frameworks**.
- **Evidence:** The list distinguishes included and saved releases with versions and aliases.
- **References:** [Desktop L1700](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1700) · [Desktop L1713](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1713)

**B047 — Direct coverage**

- **Action:** Choose **Add existing release** and confirm a compatible local release.
- **Evidence:** The compatible release is registered and selectable. A mismatched version is refused.
- **References:** [Desktop L1747](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1747) · [Desktop L1580](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1580)

**B048 — Coverage gap**

- **Action:** Select a release and choose **Open folder**.
- **Missing observation:** Check that Open folder requests the selected path. Separately observe Explorer opening that path.

**B049 — Partial coverage**

- **Action:** Edit an alias and press Enter.
- **Existing evidence:** Editing saves via loss of focus.
- **Missing observation:** Exercise Enter with focus still in the alias editor and verify persistence.
- **References:** [Desktop L1730](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1730) · [Desktop L1791](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1791)

**B050 — Coverage gap**

- **Action:** Press Escape while editing an alias.
- **Missing observation:** Edit an existing alias, press Escape, then check the row, header and saved value after reopening.

**B051 — Direct coverage**

- **Action:** Choose **Use as current** for a valid release.
- **Evidence:** Selecting a release updates the version and alias while the installed project receipt stays intact.
- **References:** [Desktop L1721](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1721) · [Desktop L573](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L573)

**B052 — Direct coverage**

- **Action:** Restart Manager while the saved release is available.
- **Evidence:** A new Manager instance restores the saved selection.
- **References:** [Desktop L530](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L530)

**B053 — Direct coverage**

- **Action:** Clear a saved alias.
- **Evidence:** Empty text clears the stored alias and the selected version survives restart.
- **References:** [Desktop L1736](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1736) · [Desktop L1767](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1767)

**B054 — Direct coverage**

- **Action:** Restart Manager when the saved local release is unavailable.
- **Evidence:** The included version and the unavailable-release notice are both checked.
- **References:** [Desktop L544](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L544)

**B055 — Direct coverage**

- **Action:** Choose **Use as current** for an edited local release.
- **Evidence:** The changed-release review can be declined or accepted for a new draft.
- **References:** [Desktop L1599](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1599) · [Desktop L1617](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1617)

**B056 — Direct coverage**

- **Action:** Choose a changed included release.
- **Evidence:** The decision is requested and only accepted contents become current.
- **References:** [Desktop L847](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L847) · [Desktop L852](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L852)

**B057 — Direct coverage**

- **Action:** Remove a local release from the list.
- **Evidence:** Deregistration removes the saved entry and leaves its manifest on disk.
- **References:** [Desktop L580](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L580) · [Desktop L1744](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1744)

**B058 — Direct coverage**

- **Action:** Remove the current local release from the list.
- **Evidence:** Removing the current local release selects the included release.
- **References:** [Desktop L1741](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1741)

## M05 · Create and manage framework drafts

[Read the expected results](../../Praxis-v2-Behaviour.feature.md#create-and-manage-framework-drafts) · [Back to totals](#coverage-by-feature)

**B059 — Direct coverage**

- **Action:** Choose **Create draft** for a release.
- **Evidence:** An editable copy is created and the original release identity survives changes to the draft.
- **References:** [Desktop L1479](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1479) · [FrameworkDraft L177](../../../tests/Praxis.Tests/Frameworks/FrameworkDraftTests.cs#L177)

**B060 — Direct coverage**

- **Action:** Edit a draft file and choose **Reload files**.
- **Evidence:** Reloading displays a newly edited file in the list of differences.
- **References:** [Desktop L1534](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1534)

**B061 — Direct coverage**

- **Action:** Choose **Add framework** with a valid draft and newer version.
- **Evidence:** Saving creates the sibling release manifest and a registration that survives restart.
- **References:** [FrameworkDraft L175](../../../tests/Praxis.Tests/Frameworks/FrameworkDraftTests.cs#L175) · [Desktop L1552](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1552)

**B062 — Direct coverage**

- **Action:** Submit a draft with a broken local guidance link.
- **Evidence:** A link error is displayed. Neither release folder nor registration is created.
- **References:** [Desktop L1523](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1523)

**B063 — Partial coverage**

- **Action:** Open **Add from draft**.
- **Existing evidence:** The picker loads both records with matching leaf names.
- **Missing observation:** Assert both full paths are visible to distinguish them.
- **References:** [Desktop L1809](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1809)

**B064 — Partial coverage**

- **Action:** Choose **Install** for a saved draft.
- **Existing evidence:** Install is enabled.
- **Missing observation:** Activate it and verify review opens for that draft before any registration.
- **References:** [Desktop L1821](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1821)

**B065 — Partial coverage**

- **Action:** Remove a draft from the list.
- **Existing evidence:** Forget is tested with a missing draft.
- **Missing observation:** Repeat with an existing folder and verify it survives.
- **References:** [Desktop L1817](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1817)

**B066 — Direct coverage**

- **Action:** Confirm **Delete draft** for an eligible draft.
- **Evidence:** Declining keeps the folder. Confirmation removes it and the saved record.
- **References:** [Desktop L1824](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1824)

**B067 — Direct coverage**

- **Action:** Try to delete a draft containing a link or an unexpected file.
- **Evidence:** Unexpected files and linked entries block deletion and protected contents remain.
- **References:** [FrameworkDraft L95](../../../tests/Praxis.Tests/Frameworks/FrameworkDraftTests.cs#L95) · [FrameworkDraft L103](../../../tests/Praxis.Tests/Frameworks/FrameworkDraftTests.cs#L103)

## M06 · Preview and apply a framework

[Read the expected results](../../Praxis-v2-Behaviour.feature.md#preview-and-apply-a-framework) · [Back to totals](#coverage-by-feature)

**B068 — Direct coverage**

- **Action:** Choose **Apply framework** for a ready project.
- **Evidence:** Preview entries contain file changes and the pre-apply project snapshot stays intact.
- **References:** [Desktop L195](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L195) · [Installer L524](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L524) · [Installer L546](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L546)

**B069 — Partial coverage**

- **Action:** Preview a second installation above or below an existing one in the same repository.
- **Existing evidence:** The engine refuses overlapping installations.
- **Missing observation:** Check Manager names the conflicting root in both directions.
- **References:** [Integration L645](../../../tests/Praxis.Tests/Installation/IntegrationTests.cs#L645)

**B070 — Direct coverage**

- **Action:** Defer one project in a batch.
- **Evidence:** Deferring a project removes exactly that target from the ready list.
- **References:** [Desktop L1217](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1217)

**B071 — Partial coverage**

- **Action:** Cancel the preview before applying.
- **Existing evidence:** Read-only preview and closing are exercised.
- **Missing observation:** Cancel an ordinary update and compare the entire installed tree.
- **References:** [Installer L524](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L524) · [Desktop L1426](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1426) · [Desktop L385](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L385)

**B072 — Direct coverage**

- **Action:** Confirm the preview for a ready project.
- **Evidence:** The chosen skills, standards, client destinations and release are checked after application.
- **References:** [SkillSelection L32](../../../tests/Praxis.Tests/Installation/SkillSelectionTests.cs#L32) · [SkillSelection L36](../../../tests/Praxis.Tests/Installation/SkillSelectionTests.cs#L36) · [Desktop L1330](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1330)

**B073 — Direct coverage**

- **Action:** Apply a batch in which one project fails.
- **Evidence:** The report ties each success, failure and skipped outcome to its own project.
- **References:** [Desktop L1315](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1315) · [Desktop L1324](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1324)

**B074 — Direct coverage**

- **Action:** Apply the framework for both Codex and Claude Code.
- **Evidence:** The two distinct client entries refer to the same shared files.
- **References:** [MultipleTools L26](../../../tests/Praxis.Tests/Installation/MultipleToolsTests.cs#L26) · [MultipleTools L32](../../../tests/Praxis.Tests/Installation/MultipleToolsTests.cs#L32)

**B075 — Direct coverage**

- **Action:** Inspect a successful installation.
- **Evidence:** The package comparison uses a 1.7.2 fixture. The current checks read back the installed selection and managed entries.
- **References:** [InstallationContract L932](../../../tests/Praxis.Tests/Installation/InstallationContractTests.cs#L932) · [SkillSelection L32](../../../tests/Praxis.Tests/Installation/SkillSelectionTests.cs#L32) · [SkillSelection L39](../../../tests/Praxis.Tests/Installation/SkillSelectionTests.cs#L39)

**B076 — Direct coverage**

- **Action:** Remove an installed skill and confirm the preview.
- **Evidence:** Managed entries disappear while local companions and unrelated skills survive.
- **References:** [FrameworkDraft L209](../../../tests/Praxis.Tests/Frameworks/FrameworkDraftTests.cs#L209) · [SkillSelection L44](../../../tests/Praxis.Tests/Installation/SkillSelectionTests.cs#L44) · [MultipleTools L43](../../../tests/Praxis.Tests/Installation/MultipleToolsTests.cs#L43)

**B077 — Direct coverage**

- **Action:** Change an affected file after preview and try to apply.
- **Evidence:** A later edit invalidates application, preserves the edit and identifies the failed project in the report.
- **References:** [Installer L722](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L722) · [Desktop L1313](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1313) · [Desktop L1325](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1325)

**B078 — Coverage gap**

- **Action:** Open **Compare and resolve** on a conflict.
- **Missing observation:** Open Compare and resolve and check that local and proposed content are shown for the same path.

**B079 — Coverage gap**

- **Action:** Choose **Keep local file**.
- **Missing observation:** Choose Keep local file in a mixed batch. Check the project is excluded and the remaining project can proceed.

**B080 — Direct coverage**

- **Action:** Choose **Save local copy** and a destination.
- **Evidence:** A copy is saved at the requested destination and its contents match the local edit.
- **References:** [Installer L717](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L717) · [Installer L746](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L746)

**B081 — Direct coverage**

- **Action:** Choose **Save to new draft** for an eligible conflict.
- **Evidence:** The file written to the new draft contains the exact local change.
- **References:** [Installer L738](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L738)

**B082 — Partial coverage**

- **Action:** Save the backup and confirm replacement of an eligible file.
- **Existing evidence:** Backup and subsequent undo are checked.
- **Missing observation:** Inspect the replacement contents immediately after confirmation, before undo.
- **References:** [Installer L741](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L741) · [Installer L746](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L746)

## M07 · Adopt existing project guidance

[Read the expected results](../../Praxis-v2-Behaviour.feature.md#adopt-existing-project-guidance) · [Back to totals](#coverage-by-feature)

**B083 — Partial coverage**

- **Action:** Preview a first installation over recognised local workflows.
- **Existing evidence:** Affected workflows and archive entries are identified internally.
- **Missing observation:** Check the preview names the outgoing workflows and files.
- **References:** [Desktop L986](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L986) · [Installer L141](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L141)

**B084 — Direct coverage**

- **Action:** Open **Review project workflows**.
- **Evidence:** Both versions and the local workflow choice appear in the review dialog.
- **References:** [Desktop L998](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L998)

**B085 — Direct coverage**

- **Action:** Review a replacement that would break a retained guidance link.
- **Evidence:** The refusal names the referring document and the file that would be lost.
- **References:** [Integration L1591](../../../tests/Praxis.Tests/Installation/IntegrationTests.cs#L1591)

**B086 — Partial coverage**

- **Action:** Confirm adoption with the default instruction choice.
- **Existing evidence:** Archival, the new section and restoration are checked.
- **Missing observation:** Assert the original instruction text is still present immediately after adoption.
- **References:** [Installer L143](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L143) · [Installer L149](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L149) · [Installer L159](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L159)

**B087 — Direct coverage**

- **Action:** Choose to replace AGENTS.md on first installation and confirm.
- **Evidence:** The replacement is active, original instructions survive and review is pending.
- **References:** [Desktop L958](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L958) · [GuidanceBackup L35](../../../tests/Praxis.Tests/Installation/GuidanceBackupTests.cs#L35)

**B088 — Direct coverage**

- **Action:** Open **Review and merge AGENTS.md**.
- **Evidence:** The review shows both texts. The prepared merge prompt refers to the backup and skill.
- **References:** [Desktop L962](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L962) · [GuidanceBackup L39](../../../tests/Praxis.Tests/Installation/GuidanceBackupTests.cs#L39)

**B089 — Coverage gap**

- **Action:** Choose **Copy merge prompt**.
- **Missing observation:** Check the clipboard receives the merge request for this project when Copy merge prompt is chosen.

**B090 — Partial coverage**

- **Action:** Choose **Mark reviewed** after completing the merge.
- **Existing evidence:** Review clears the reminder and temporary skill.
- **Missing observation:** Read both instruction files immediately afterwards.
- **References:** [GuidanceBackup L47](../../../tests/Praxis.Tests/Installation/GuidanceBackupTests.cs#L47) · [GuidanceBackup L50](../../../tests/Praxis.Tests/Installation/GuidanceBackupTests.cs#L50)

**B091 — Direct coverage**

- **Action:** Choose **Assistant assessment** for a supported project.
- **Evidence:** The prepared temporary skill and prompt match the selected client.
- **References:** [Desktop L1007](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1007) · [AdoptionAssessment L302](../../../tests/Praxis.Tests/Installation/AdoptionAssessmentTests.cs#L302)

**B092 — Direct coverage**

- **Action:** Reopen Manager before finishing an assessment.
- **Evidence:** The session survives reopening, blocks the affected checkout and lets its neighbour proceed.
- **References:** [Desktop L1077](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1077) · [AdoptionAssessment L149](../../../tests/Praxis.Tests/Installation/AdoptionAssessmentTests.cs#L149) · [AdoptionAssessment L152](../../../tests/Praxis.Tests/Installation/AdoptionAssessmentTests.cs#L152)

**B093 — Direct coverage**

- **Action:** Import a matching assessment.
- **Evidence:** The matching report is visible and the project receipt is absent until installation.
- **References:** [Desktop L1030](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1030) · [Desktop L1094](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1094)

**B094 — Partial coverage**

- **Action:** Change the project before accepting an assessment.
- **Existing evidence:** The stale assessment is rejected.
- **Missing observation:** Check the revised proposal actually shows the intervening edit before acceptance.
- **References:** [Desktop L1031](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1031)

**B095 — Partial coverage**

- **Action:** Cancel a prepared assessment.
- **Existing evidence:** Temporary files are removed and edits survive.
- **Missing observation:** Assert the cancellation result lists the preserved paths.
- **References:** [AdoptionAssessment L314](../../../tests/Praxis.Tests/Installation/AdoptionAssessmentTests.cs#L314) · [AdoptionAssessment L341](../../../tests/Praxis.Tests/Installation/AdoptionAssessmentTests.cs#L341)

**B096 — Direct coverage**

- **Action:** Choose **View AGENTS.md** in the update preview.
- **Evidence:** The read-only viewer shows both versions when routing changes and hides the proposed panel otherwise.
- **References:** [Desktop L1228](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1228) · [Desktop L1248](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1248)

## M08 · Change or undo an installation

[Read the expected results](../../Praxis-v2-Behaviour.feature.md#change-or-undo-an-installation) · [Back to totals](#coverage-by-feature)

**B097 — Partial coverage**

- **Action:** Choose **Review coding tool changes** for one installed project.
- **Existing evidence:** The preview names the tool transition and target paths.
- **Missing observation:** Check the complete add, retain and remove lists.
- **References:** [Desktop L415](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L415) · [MultipleTools L38](../../../tests/Praxis.Tests/Installation/MultipleToolsTests.cs#L38)

**B098 — Partial coverage**

- **Action:** Confirm an eligible tool change at the installed release.
- **Existing evidence:** The tool move and framework identity are asserted.
- **Missing observation:** Compare both clients’ settings immediately after the move.
- **References:** [Integration L45](../../../tests/Praxis.Tests/Installation/IntegrationTests.cs#L45) · [Integration L54](../../../tests/Praxis.Tests/Installation/IntegrationTests.cs#L54) · [Desktop L1343](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1343)

**B099 — Direct coverage**

- **Action:** Attempt a tool change with pending skill edits.
- **Evidence:** A pending skill change disables the move and tells the user to revert or apply it.
- **References:** [Desktop L406](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L406)

**B100 — Partial coverage**

- **Action:** Choose an older supported release and **Preview downgrade**.
- **Existing evidence:** The downgrade preview is ready and the project stays unchanged.
- **Missing observation:** Check the displayed target and exact changed files.
- **References:** [Desktop L559](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L559) · [Lifecycle L48](../../../tests/Praxis.Tests/Installation/LifecycleTests.cs#L48)

**B101 — Partial coverage**

- **Action:** Choose **Roll back** for checked projects.
- **Existing evidence:** Rollback details and restore entries exist.
- **Missing observation:** Verify each checked project’s previous version and file list in one preview.
- **References:** [Desktop L202](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L202) · [Desktop L431](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L431) · [Installer L157](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L157)

**B102 — Direct coverage**

- **Action:** Confirm rollback after an upgrade.
- **Evidence:** A fresh Manager restores the prior upgrade snapshot, including the receipt.
- **References:** [Installer L553](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L553) · [Installer L554](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L554)

**B103 — Direct coverage**

- **Action:** Confirm rollback after a change of skills or tools.
- **Evidence:** Undo restores the previous skills and tool routes independently of a version change.
- **References:** [SkillSelection L49](../../../tests/Praxis.Tests/Installation/SkillSelectionTests.cs#L49) · [MultipleTools L45](../../../tests/Praxis.Tests/Installation/MultipleToolsTests.cs#L45)

**B104 — Direct coverage**

- **Action:** Confirm rollback of the first adoption.
- **Evidence:** Undo of the first adoption reproduces the original project snapshot.
- **References:** [Installer L159](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L159) · [Installer L532](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L532)

**B105 — Direct coverage**

- **Action:** Restore the original instructions after editing the replacement.
- **Evidence:** Restoration keeps subsequent edits under another backup name and restores the original instructions.
- **References:** [GuidanceBackup L53](../../../tests/Praxis.Tests/Installation/GuidanceBackupTests.cs#L53) · [GuidanceBackup L57](../../../tests/Praxis.Tests/Installation/GuidanceBackupTests.cs#L57)

**B106 — Partial coverage**

- **Action:** Inspect a project with only a recent, valid rollback point.
- **Existing evidence:** Missing history and recent undo are exercised.
- **Missing observation:** Check the explanation and available recent preview together for one partial history.
- **References:** [Desktop L140](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L140) · [HistoryMigration L43](../../../tests/Praxis.Tests/Installation/HistoryMigrationTests.cs#L43) · [HistoryMigration L69](../../../tests/Praxis.Tests/Installation/HistoryMigrationTests.cs#L69)

**B107 — Direct coverage**

- **Action:** Confirm **Uninstall Praxis** for one project with complete history.
- **Evidence:** The uninstall plan restores displaced files and leaves the original tree after several changes.
- **References:** [Lifecycle L59](../../../tests/Praxis.Tests/Installation/LifecycleTests.cs#L59) · [Lifecycle L63](../../../tests/Praxis.Tests/Installation/LifecycleTests.cs#L63)

**B108 — Direct coverage**

- **Action:** Scan a checkout with earlier local rollback records.
- **Evidence:** The history and project snapshots match before and after inspection and preview.
- **References:** [HistoryMigration L165](../../../tests/Praxis.Tests/Installation/HistoryMigrationTests.cs#L165) · [HistoryMigration L170](../../../tests/Praxis.Tests/Installation/HistoryMigrationTests.cs#L170)

**B109 — Direct coverage**

- **Action:** Confirm the next project change with valid earlier history.
- **Evidence:** Confirmed changes preserve the rollback chain under the profile and retire the earlier location.
- **References:** [HistoryMigration L177](../../../tests/Praxis.Tests/Installation/HistoryMigrationTests.cs#L177) · [HistoryMigration L182](../../../tests/Praxis.Tests/Installation/HistoryMigrationTests.cs#L182) · [HistoryMigration L218](../../../tests/Praxis.Tests/Installation/HistoryMigrationTests.cs#L218)

**B110 — Partial coverage**

- **Action:** Rescan after an interrupted operation.
- **Existing evidence:** Recovery is discovered and ready.
- **Missing observation:** Assert the Preview recovery action is visible for that row after rescan.
- **References:** [Inventory L164](../../../tests/Praxis.Tests/Installation/InventoryTests.cs#L164) · [Desktop L300](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L300)

**B111 — Direct coverage**

- **Action:** Confirm recovery with intact records and matching files.
- **Evidence:** Recovery through a new Manager restores the previous bytes and clears the pending state.
- **References:** [Installer L661](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L661)

**B112 — Partial coverage**

- **Action:** Attempt recovery with a missing required backup.
- **Existing evidence:** A missing backup prevents recovery and leaves it pending.
- **Missing observation:** Check the visible reason names the missing backup.
- **References:** [Installer L819](../../../tests/Praxis.Tests/Installation/InstallerTests.cs#L819)

## M09 · Set up Manager and get help

[Read the expected results](../../Praxis-v2-Behaviour.feature.md#set-up-manager-and-get-help) · [Back to totals](#coverage-by-feature)

**B113 — Partial coverage**

- **Action:** Install Manager for the current Windows user.
- **Existing evidence:** Optional isolated setup checks both shortcut choices.
- **Missing observation:** Normal per-user registration is outside that test.
- **References:** [SetupVerification L100](../../../tests/Praxis.Tests/Installation/SetupVerification.cs#L100) · [InstalledIntegration L12](../../../tests/Praxis.Tests/Installation/InstalledIntegrationTests.cs#L12)

**B114 — Partial coverage**

- **Action:** Upgrade Manager using the same account.
- **Existing evidence:** The isolated upgrade compares project and history contents.
- **Missing observation:** Reopen with saved workspace preferences and verify the list.
- **References:** [SetupVerification L65](../../../tests/Praxis.Tests/Installation/SetupVerification.cs#L65) · [SetupVerification L249](../../../tests/Praxis.Tests/Installation/SetupVerification.cs#L249)

**B115 — Partial coverage**

- **Action:** Run setup again to repair Manager.
- **Existing evidence:** Repair restores damaged files.
- **Missing observation:** Check that the same saved workspace choices are available afterwards.
- **References:** [SetupVerification L251](../../../tests/Praxis.Tests/Installation/SetupVerification.cs#L251) · [SetupVerification L258](../../../tests/Praxis.Tests/Installation/SetupVerification.cs#L258)

**B116 — Coverage gap**

- **Action:** Select a guide under **Settings** with a PDF viewer installed.
- **Missing observation:** Verify each menu item requests its own installed PDF and confirm the viewer opens it. A PDF header alone cannot prove this.

**B117 — Direct coverage**

- **Action:** Open **Settings → About**.
- **Evidence:** About shows both versions and the licence window contains the two notices.
- **References:** [Desktop L109](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L109) · [Desktop L117](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L117)

**B118 — Partial coverage**

- **Action:** Start a temporary session.
- **Existing evidence:** The optional launch checks an empty session.
- **Missing observation:** Seed real-looking disposable preferences, edit in temporary mode and verify the original bytes.
- **References:** [SetupVerification L118](../../../tests/Praxis.Tests/Installation/SetupVerification.cs#L118) · [Desktop L1596](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L1596)

**B119 — Partial coverage**

- **Action:** Choose **Reload** after restoring access to saved settings.
- **Existing evidence:** A restart after a locked preferences file is tested.
- **Missing observation:** Use Reload on the recovery screen and verify the restored list.
- **References:** [Desktop L217](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L217)

**B120 — Direct coverage**

- **Action:** Choose **Back up and reset** for invalid preferences.
- **Evidence:** Reset preserves the broken bytes, clears saved folders and dismisses the warning.
- **References:** [Workspace L59](../../../tests/Praxis.Tests/Desktop/WorkspaceTests.cs#L59) · [Desktop L770](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L770)

**B121 — Partial coverage**

- **Action:** Save from an older Manager window after a newer window saved changes.
- **Existing evidence:** The older save fails, newer choices survive and a warning appears.
- **Missing observation:** Assert it calls for a reload and shows the winning choices afterwards.
- **References:** [Workspace L71](../../../tests/Praxis.Tests/Desktop/WorkspaceTests.cs#L71) · [Desktop L210](../../../tests/Praxis.Tests/Desktop/DesktopTests.cs#L210)

**B122 — Partial coverage**

- **Action:** Uninstall Manager from Windows.
- **Existing evidence:** Isolated removal compares project and history files.
- **Missing observation:** Check saved workspace preferences after normal Windows removal.
- **References:** [SetupVerification L65](../../../tests/Praxis.Tests/Installation/SetupVerification.cs#L65) · [SetupVerification L202](../../../tests/Praxis.Tests/Installation/SetupVerification.cs#L202) · [SetupVerification L259](../../../tests/Praxis.Tests/Installation/SetupVerification.cs#L259)

## M10 · Use installed skills in a coding client

Only B123 is in scope for v2 verification here. Suggestions for B124–B133 are retained for future consideration.

[Read the expected results](../../Praxis-v2-Behaviour.feature.md#use-installed-skills-in-a-coding-client) · [Back to totals](#coverage-by-feature)

**B123 — Direct coverage**

- **Action:** Open a project in a newly started, configured client with Manager closed.
- **Evidence:** The optional native check compares the actual skill lists for single and combined installations. It sends no work prompts.
- **References:** [ClientIntegrationVerification L129](../../../tests/Praxis.Tests/Installation/ClientIntegrationVerification.cs#L129) · [ClientIntegrationVerification L177](../../../tests/Praxis.Tests/Installation/ClientIntegrationVerification.cs#L177) · [InstalledIntegration L19](../../../tests/Praxis.Tests/Installation/InstalledIntegrationTests.cs#L19)

**B124 — Coverage gap**

- **Action:** Request **Domain Analysis**.
- **Missing observation:** Give Domain Analysis an ambiguous rule and check it identifies the rule and the question for the owner.

**B125 — Coverage gap**

- **Action:** Request **Architecture Review**.
- **Missing observation:** Give Architecture Review a cross-component change. Verify the affected consumer and consequence are reported.

**B126 — Coverage gap**

- **Action:** Request **Code Review**.
- **Missing observation:** Give Code Review a seeded defect and an omitted check. Verify both are found and compare with a clean control.

**B127 — Coverage gap**

- **Action:** Read the review summary.
- **Missing observation:** Request a bounded review needing broad tests. Verify the summary states the review scope separately from the tests selected.

**B128 — Coverage gap**

- **Action:** Request **UI Review**.
- **Missing observation:** Give UI Review a known keyboard problem and an unobserved screen. Verify it reports both and distinguishes their status.

**B129 — Coverage gap**

- **Action:** Request **Refactor Planning**.
- **Missing observation:** Request Refactor Planning for a concrete change. Verify alternatives and the existing behaviour to preserve.

**B130 — Coverage gap**

- **Action:** Request **Implementation Plan**.
- **Missing observation:** Request an Implementation Plan and inspect the order, stage checks and final user exercise.

**B131 — Coverage gap**

- **Action:** Ask **Plan Runner** to carry out an authorised stage.
- **Missing observation:** Authorise one disposable stage. Compare the work, results and unresolved checks with the saved plan after restart.

**B132 — Coverage gap**

- **Action:** Request **Documentation Refresh**.
- **Missing observation:** Seed an obsolete instruction. Check Documentation Refresh corrects the authorised document and leaves an unrelated one untouched.

**B133 — Coverage gap**

- **Action:** Request **Handoff Generation**.
- **Missing observation:** Resume from a generated handover in a fresh session. Check the prior decision, unfinished work and exact next action.
