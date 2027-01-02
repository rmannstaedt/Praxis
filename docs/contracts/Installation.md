# Installation contract

Manager reads the included kit from the installation directory. The single embedded kit supplies the original release identity and the shared ownership contract. The validated kit inventory defines permissible file ownership. Manager supports framework releases newer than 1.6.2 within the 1.x series. Project and framework are independently identified.

Manager checks edited included files for valid structure and links before asking whether to use them. A receipt from accepted edits records the actual inventory and its identity alongside the identity of the original included release. Updating, rolling back or removing a project with an edited receipt requires Manager 1.8.4 or later. Receipts for unedited releases keep their existing format.

## Framework inventory formats

Manager 1.10.0 adds schema 3 for the catalogue and manifest. The existing contract tuple, outer receipt version 2 and journal formats are unchanged. Schema 1 uses the last indexed 1.7.3 ownership layout (also used in 1.7.4) for receipts lacking an inventory. Schema 2 retains its fixed guides. Older drafts continue to use schema 2 for editable releases. Schema 3 drafts preserve their format.

In schema 3 every shared Markdown file under `guidance/` belongs to core. Prefix each source path with `.agents/`, so `guidance/start.md` installs as `.agents/guidance/start.md`. Schema 1 and 2 receipts retain `.agents/framework/`. Upgrades and downgrades use the two inventories and update the generated routing section. Rollback restores the recorded paths. Keep start, index, standards, policy, both schemas and the licence. Use lowercase ASCII letters, digits, hyphens and underscores in new topic components, starting with a letter or digit. Windows device names, the root `guidance/license/` directory (which would collide with the installed `LICENSE` file), reserved skill entries, project companions and alternate destinations are invalid. Keep an exact, case-unique, canonical inventory. Only the declared Markdown routes in the [authoring guide](../Shared-Source.md) describe topic selection. A subject never requires its own module. Module dependencies and skill selection remain independent.

Use a compatible Manager before opening a schema 3 kit. Roll back projects with that reader before reverting Manager. An unsupported document is left in place for a compatible reader.

## Project content

| Location | Ownership |
| --- | --- |
| `.agents/guidance/` (schema 3) or `.agents/framework/` (schemas 1 and 2) | All shared standards supplied by the selected release, two passive JSON schemas and the MIT notice |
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

A local release saved from a Manager draft uses manifest format 2 for an older source or 3 for a topic source. The manifest declares its exact skill, supporting Markdown and guidance inventory. The catalogue retains module identifiers for compatibility with release formats and older installations. Each inventory format treats the complete declared inventory as the release's ownership boundary. The installed package records that manifest as passive data, binds it to the manifest digest, and records the selected layout and file hashes. This lets Manager verify rollback and recovery with the recorded inventory even when the original library folder is unavailable. Format 1 releases and receipts retain their baseline ownership rules.

## Application and recovery

Rollback is a project-framework operation only. It restores the preceding recorded framework installation, not the Manager application. A separately installed older Manager is outside the framework rollback contract; 1.9.9 may not be able to use repaired history or history produced by newer Managers. Praxis never reinstates the obsolete protective permissions for this purpose.

The checkout history lives under `%LOCALAPPDATA%\Praxis by Mannstaedt\Manager\History\v3\<directory-id>`. Discovery checks for pending work in this index, the corresponding former `%LOCALAPPDATA%\Praxis\Manager\History\v3` slot and the exact legacy `.praxis-history/v2` slot. A preview performs no migration. Approved changes take the existing writer reservation, verify checkout identity and journal links, compare every copied file, and retire only that verified slot. Interrupted legacy transactions are recovered in place first. Conflicting histories require reconciliation.

On either drive layout, the writer saves and verifies each displaced file in the existing user-history location before removing it through the same file handle. Incoming files are flushed beside their destination and renamed without replacement. Recovery rechecks staged and published bytes before republishing the lock. Windows governs access. New files inherit their destination folder's permissions, including project replacements, restored files, backups, assessment copies and imported preferences. Manager reports Windows I/O failures during project changes or assessment preparation. The one-time Setup repair verifies provenance and exact old Praxis-imposed protection before restoring immediate-parent inheritance. It verifies the repair and reports unresolved paths. Unknown or customised objects and interrupted operations are left for reconciliation.

A read-only preview binds the incoming release, the observed checkout, the project declaration and guide, the client routes, and the proposed bytes. The engine verifies both the identity and readiness of a fresh preview under the writer reservation. Changed relevant inputs invalidate the preview. From 1.9.11, checkout identity is the physical directory and history path, independent of Git. Legacy composite identity requires proof from the original directory and matching legacy history. Git metadata is consulted for that compatibility and for client discovery. Manager preserves an unmatched old record. It stages the journal in the user’s Manager data folder, checks each destination, publishes the project lock last and validates the result. A new copy of the checkout can use its files independently. Reversal of displaced files requires the matching local history.

The Manager preview identifies the local workflows each adoption would displace. The developer can explicitly approve those replacements together or review and defer projects individually. Each project in the confirmed batch retains its own preview and revalidation. The optional Framework Adoption skill is supplied by Manager in the selected client's project location. Manager associates its versioned advisory report with a captured preview and bounded before-and-after evidence. The review rechecks that evidence against the current preview on Apply. Temporary skill files are tracked separately from the project receipt and installation history. The report is advisory.

A change of shared guidance folder updates the exact Praxis paragraph in `AGENTS.md` even when the coding tools stay the same. With a copied receipt and no original adoption history, Manager also offers a comparison of the generated paragraph. A matching paragraph needs no write. Rollback restores the recorded paragraph and keeps later project edits around it. Manager removes empty retired guidance folders after a successful operation. It leaves other files in place.

A valid installed receipt also supports a change of coding tools without the original adoption history. The individually approved preview keeps the installed skill selection. It shows any update to a newer selected release alongside the tool change. Manager verifies the current managed files and both client routes and records the actual before and after states for recovery and rollback.

When matching adoption history is available, uninstall restores the displaced files as recorded. Without it, uninstall uses the receipt to identify the managed files and removes only those files, the receipt and any exact generated Praxis section for the installed tools. It preserves project backups and surrounding project instructions.

### Locally edited managed files

A valid installed receipt identifies the managed file paths. A local difference is advisory in Manager. The user can review all affected files and approve their replacement, removal or recreation together. A choice to back up affected files is independent of the operation and defaults on. The engine saves exact copies under `Local edits` in the physical checkout’s history slot before publication. Failure permits a fresh attempt of that project without optional copies only after explicit consent and revalidation. Backups survive project removal.

Journal format 6 marks local images only at receipt-owned paths. Rollback restores the actual file recorded before the change, including local edits. When that file was missing, rollback can use a verified supplied copy. Recovery restores the actual pre-operation state, including absence. The separate supplied image supports receipt validation. A change of skill or tool selection preserves edits on unchanged paths at the same release. Skip same-state repairs when choosing the rollback target, retaining real selection changes. Read formats 2–5 with their original validation. Format 4 also retains the recorded edited file. Older Manager versions cannot read format 6. Use 1.9.11 or later to finish interrupted changes.

A missing or damaged completed history record leaves the verified restoration steps before it available. When no exact previous state is recorded, **Roll back** can preview a verified older release selected by the user or removal of the current installation. The confirmation asks whether to proceed with the verified changes shown. Updates, downgrades, skill and coding tool changes, and receipt-based uninstall can proceed after review of current files. Manager retains the earlier records, including unusable bytes, and writes a new record for recovery and rollback. Changes to unavailable evidence invalidate an affected preview. Recovery of an interrupted write still relies on the pending transaction’s verified file images.

Windows governs access to history. History files inherit their destination's permissions. Manager verifies checkout ownership and the bytes of a history move. If Windows refuses the move, an operation can use the verified history at its existing location. If Windows refuses a necessary history write, Manager reports the affected path and error.

Recovery validates each before and after image. Unexplained changes block automatic repair. Inspect the reported location before retrying. Keep the project's private transaction records separate from disposable build artifacts and release packages.

Older journals may contain access-rule metadata and the physical identity of a file updated in place. Manager reads those journals, and recovery can restore the recorded bytes in the original file object. The one-time setup repair can use legacy access metadata to identify 1.9.9 protection. Earlier Managers recorded approved local replacements in format 4. Those records retain both the exact working copy for recovery and the separately verified framework bytes for rollback.

Manager 1.9.3 reads formats 2 through 5. Format 5 records the first-install replacement of an existing root `AGENTS.md` and its reversal. The backup must match the archived original. The installed document begins with only the generated Praxis section. The inactive original is excluded from active instruction checks. Other project and ancestor controls still apply. The private review acknowledgement belongs to that adoption in that checkout. It survives later updates and leaves the original journal intact. It only clears the review reminder. When previously managed guidance is unrecognisable or a saved original cannot be verified during removal, the approved preview can preserve the current instructions and any saved copies. The transaction records that choice without recording a write to either file, so recovery can restore the managed framework files independently.

When reversing a replacement with recognised routing and a verified backup, Manager restores the exact original from history and removes the unchanged backup. It preserves a modified active document with intact Praxis routing as another numbered backup. The optional merge prompt uses a separately tracked temporary skill. Marking the files reviewed rechecks the displayed pair and never writes to either document.
