# Installation contract

Manager reads the included kit from the installation directory. The single embedded kit supplies the original release identity and the shared ownership contract. The validated kit inventory defines permissible file ownership. Manager supports framework releases newer than 1.6.2 within the 1.x series. Project and framework are independently identified.

Manager checks edited included files for valid structure and links before asking whether to use them. A receipt from accepted edits records the actual inventory and its identity alongside the identity of the original included release. Updating, rolling back or removing a project with an edited receipt requires Manager 1.8.4 or later. Receipts for unedited releases keep their existing format.

## Project content

| Location | Ownership |
| --- | --- |
| `.agents/framework/` | All shared standards supplied by the selected release, two passive JSON schemas and the MIT notice |
| `.agents/skills/` or `.claude/skills/` | Active skill entries and their selected supporting material |
| `.claude/rules/praxis.md` | Managed rule for Claude Code |
| `.agents/framework.lock.json` | Passive installation receipt with project and adoption IDs, release, selection, integration and file hashes. The [example legacy receipt](example-lock.json) predates individual skill selection. |
| `.agents/framework.json` | Optional project-owned declaration of verification settings. Its legacy module list remains readable for older receipts. |
| `AGENTS.md` | Project instructions. A confirmed adoption may add a bounded section or explicitly replace this file after backup. |
| `AGENTS.bak`, `AGENTS.bak.N` | Byte-exact copies created only by an opted-in replacement or restoration of edited guidance. Existing destinations are never overwritten. |
| `references/project-guidance.md`, domain record, verification guide | Project-owned content outside the managed inventory |

A declaration such as the following uses the project's own `docs/Verification.md`. The guide is a Markdown document under `docs` with a simple filename. Manager reads its identity to detect changes after preview. It never runs project commands.

```json
{
  "schemaVersion": 1,
  "modules": ["durable-files", "wpf"],
  "verificationGuide": "docs/Verification.md",
  "interactiveTests": "explicit",
  "independentReview": "requiredForImplementation",
  "finalRequiresFull": false
}
```

Use **Skills** in Manager to select the project’s Praxis skill entries and their supporting files. A new receipt records that selection in `package.selectedSkills`. An empty list installs the standards by themselves. Use Manager 1.8.1 or a compatible later build to manage receipts with this property. A receipt without the property uses the legacy module selection rules. Manager preserves the project declaration and its verification settings. See the [operating guide](../Manager.md) for adoption and client moves.

A local release saved from a Manager draft uses manifest format 2. The manifest declares its exact skill, supporting Markdown and guidance inventory. The catalogue retains module identifiers for compatibility with release formats and older installations. Format 2 treats the complete declared inventory as the release's ownership boundary. The installed package records that manifest as passive data, binds it to the manifest digest, and records the selected layout and file hashes. This lets Manager verify rollback and recovery with the recorded inventory even when the original library folder is unavailable. Format 1 releases and receipts retain their baseline ownership rules.

## Application and recovery

The current Windows user owns the checkout history under `%LOCALAPPDATA%\Praxis\Manager\History\v3\<directory-id>`. Discovery checks for pending work in this index and the exact legacy `.praxis-history/v2` slot. A preview performs no migration. Approved changes take the existing writer reservation, verify checkout identity, permissions and journal links, compare every copied file, and retire only that verified slot. Interrupted legacy transactions are recovered in place first. Conflicting histories require reconciliation.

On different drives, the writer saves and verifies each displaced file under the user's private history before removing it through the same file handle. Incoming files are flushed beside their destination and renamed without replacement. Recovery rechecks the staged and published bytes and restores the original access rules before republishing the lock.

A read-only preview binds the incoming release, the observed checkout, the project declaration and guide, the client routes, and the proposed bytes. The engine verifies both the identity and readiness of a fresh preview under the writer reservation. Changed inputs invalidate the preview. It checks private permissions before staging a journal in the user’s Manager data folder, checks each destination, publishes the project lock last and validates the result. A new copy of the checkout can use its files independently. Reversal of displaced files requires the matching local history.

The Manager preview identifies the local workflows each adoption would displace. The developer can explicitly approve those replacements together or review and defer projects individually. Each project in the confirmed batch retains its own preview and revalidation. The optional Framework Adoption skill is supplied by Manager in the selected client's project location. Manager associates its versioned advisory report with a captured preview and bounded before-and-after evidence. The review rechecks that evidence against the current preview on Apply. Temporary skill files are tracked separately from the project receipt and installation history. The report is advisory.

A same-client update may include a replacement of one exact generated Praxis paragraph in `AGENTS.md` when the installed receipt is present and the original local adoption history is absent. The final **Accept and apply** action confirms the displayed change. Manager offers an optional comparison. The preview and journal require the surrounding bytes to remain intact. A matching paragraph needs no file write. A changed paragraph is recorded for rollback. Full uninstall and tool moves retain their existing history requirements.

Recovery validates each before and after image. Unexplained changes block automatic repair. Inspect the reported location before retrying. Keep the project's private transaction records separate from disposable build artifacts and release packages.

History format 3 records project file access rules. An update that replaces backed-up local edits records format 4. It preserves the bytes found on disk before the update and the separately verified bytes of the earlier installation. Recovery of a failed update uses the former. Rollback of a completed update uses the latter.

Manager 1.9.3 reads formats 2 through 5. Format 5 records the first-install replacement of an existing root `AGENTS.md` and its reversal. The backup must match the archived original. The installed document begins with only the generated Praxis section. The inactive original is excluded from active instruction checks. Other project and ancestor controls still apply. The private review acknowledgement belongs to that adoption in that checkout. It survives later updates and leaves the original journal intact.

On reversal Manager verifies the project backup, restores the exact original from history and removes the unchanged backup. It preserves a modified active document with intact Praxis routing as another numbered backup. Missing or changed originals and damaged routing block reversal. The optional merge prompt uses a separately tracked temporary skill. Marking the files reviewed rechecks the displayed pair and never writes to either document.
