# Installation contract

Manager embeds its default kit and retains the [1.6.2 compatibility baseline](../../kits/1.6.2/manifest.json) for receipt and history validation. When the default advances, Manager can still read 1.6.2 receipts and verify their exact package. Each kit file is checked against the manifest SHA-256. A changed kit under an embedded version, an unknown destination, an incomplete module, a missing skill or an incompatible contract is refused. The compatible kit inventory defines permissible file ownership. Project and framework are independently identified.

## Project content

| Location | Ownership |
| --- | --- |
| `.agents/framework/` | All shared standards supplied by the selected release, two passive JSON schemas and the MIT notice |
| `.agents/skills/` or `.claude/skills/` | Active skill entries and their selected supporting material |
| `.claude/rules/praxis.md` | Managed rule for Claude Code |
| `.agents/framework.lock.json` | Passive installation receipt with project and adoption IDs, release, selection, integration and file hashes. The [example legacy receipt](example-lock.json) predates individual skill selection. |
| `.agents/framework.json` | Optional project-owned declaration of verification settings. Its legacy module list remains readable for older receipts. |
| `AGENTS.md` | Project instructions. A confirmed adoption may own a bounded routing section. |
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

A read-only preview binds the incoming release, the observed checkout, the project declaration and guide, the client routes, and the proposed bytes. The engine verifies both the identity and readiness of a fresh preview under the writer reservation. Changed inputs invalidate the preview. It verifies private permissions before staging a journal on the same volume outside the checkout, checks each destination, publishes the project lock last and validates the result. A new copy of the checkout can use its files independently. Reversal of displaced files requires the matching local history.

Recovery validates each before and after image. Unexplained changes block automatic repair. Inspect the reported location before retrying. Keep the project's private transaction records separate from disposable build artifacts and release packages.

History format 3 records project file access rules. Manager continues to read format 2 histories and can follow a chain containing either format. Use a Manager that supports format 3 to recover or roll back an operation recorded in that format.
