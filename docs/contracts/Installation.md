# Installation contract

Manager 1.6.2 embeds the [1.6.2 manifest](../../kits/1.6.2/manifest.json) and checks each file against the corresponding SHA-256. A changed kit under the included version, an unknown destination, an incomplete module, a missing skill or an incompatible contract is refused. The published kit inventory is the authority for permissible file ownership. Project and framework are independently identified.

## Project content

| Location | Ownership |
| --- | --- |
| `.agents/framework/` | Selected shared Markdown, two passive JSON schemas and the MIT notice |
| `.agents/skills/` or `.claude/skills/` | Active skill entries and their selected supporting material |
| `.claude/rules/praxis.md` | Managed rule for Claude Code |
| `.agents/framework.lock.json` | Passive [installation receipt](example-lock.json) with project and adoption IDs, release, module selection, integration and file hashes |
| `.agents/framework.json` | Optional project-owned declaration. It selects modules and names a document of verification instructions. |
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

A fresh project without a declaration can use Manager's module selector. See the [declaration schema](../../framework/guidance/project.schema.json) and [operating guide](../Manager.md) for module selection, adoption and client moves. The embedded catalogue is for Manager. The project needs no copy of it.

## Application and recovery

A read-only preview binds the incoming release, the observed checkout, the project declaration and guide, the client routes, and the proposed bytes. The engine rechecks before and after the writer reservation. Changed inputs invalidate the preview. It stages a private journal on the same volume outside the checkout, checks each destination, publishes the project lock last and validates the result. A new copy of the checkout can use its files independently. Reversal of displaced files requires the matching local history.

Recovery validates each before and after image. Unexplained changes block automatic repair. Inspect the reported location before retrying. Keep the project's private transaction records separate from disposable build artifacts and release packages.
