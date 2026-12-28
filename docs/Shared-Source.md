# Framework development

The authoritative [catalogue](../framework/catalog.json) describes the release, module dependencies and skill membership. Edit the [skills](../framework/skills/) and [guidance](../framework/guidance/) together. The [skill comparison](Skill-Requirements.md) records requirements that must survive future revisions.

## From Markdown to a project

1. Author a new framework version using the current source layout. Preserve each skill's name, description, relative link to shared guidance and project companion instructions. Review every related file, including the Code Review checklist. New ownership rules or changes to the supported contract require a compatible engine.
   For schema 2 kits, declare each skill in its catalogue module. Supporting Markdown can live alongside the entry or under its subfolders. Both the build tool and Manager validate the skill header and live Markdown links against each supported client layout. Link projection leaves literal destinations in code examples and comments alone. A skill can link to another skill's entry, while its required supporting files belong inside its own folder. The `references/project-guidance.md` companion belongs to the project. The build tool checks the project and review schemas against the approved contract before writing a candidate or extending the archive.
2. Run `dotnet run --project build/Praxis.Build -c Release -- kit <fresh-directory>` to assemble a candidate outside discovery. The default destination is `artifacts/build/kit`. A changed candidate needs an empty destination. An existing complete match is verified in place. There is no accumulating queue of candidate directories.
3. For an approved archive change, run `dotnet run --project build/Praxis.Build -c Release -- freeze`. The builder stages a complete kit, compares every byte, places it at `kits/<version>` and updates [the index](../kits/index.json) last. A retry verifies an identical release. A reused version with different bytes is refused. Inspect an interrupted staging directory before removing it.
4. Verify the current authoring release with `dotnet run --project build/Praxis.Build -c Release -- verify`. Manager packaging verifies the version selected by FrameworkVersion in [Directory.Build.props](../Directory.Build.props) against its archive entry. It also checks that the executable embeds exactly that kit. Verify upgrades and restoration of projects pinned to the prior kit before shipping a new default. Review the development pin separately.
5. Run the [checks](Verification.md) before distribution. The release identity is the SHA-256 of the precise manifest bytes. Compare it with the independently approved identity. File hashes alone cannot establish approval.

The Microsoft desktop application embeds the complete selected release. Codex receives entries under `.agents/skills`. Claude Code uses `.claude/skills` and a routing rule. Shared documents live under `.agents/framework`. Manager writes the receipt last. The installed files include Markdown, notices and passive schema data. The build tool, catalogue, tests and application remain outside adopting projects.

The [framework license](../framework/LICENSE) is an authoring input and travels with the kit. The Manager's [distribution terms](../LICENSE) ship with the application. Updating either set of terms follows its own release process.

Use the ordinary Projects row to review and apply an update to the Praxis development checkout. The project receipt identifies the skills used for development. The verification command checks that receipt, the installed files and the development declaration. Rollback restores the previous receipt with its files. The archive used to build the installer remains a separate input.

## Source organisation in 1.7.6

Architecture Review examines the actual source tree and requires useful subfolders when grouping related files would clearly improve navigation or show who owns a responsibility. The reviewer also checks each existing folder against what its files do today and identifies files that belong in a different folder. Findings name the affected workflow, proposed destinations and paths the moves would affect. A simple project can keep a flat layout when it is already easy to navigate. Manager 1.9.8 includes the [1.7.6 kit](../kits/1.7.6/manifest.json), which the Praxis development checkout also uses.

## Test scope in 1.7.3

Framework 1.7.3 separates version verification from test selection. Verify the version in the affected build and package outputs, and choose tests for substantive changes and affected consumers. Earlier test results can cover unchanged work when a source comparison establishes that they still apply. The rule is part of the [shared review policy](../framework/guidance/policy.md#verifying-a-proposal). To try this release in Manager, use **Manage frameworks → Add existing release** and select the [1.7.3 manifest](../kits/1.7.3/manifest.json).

## Skill audit in 1.7.1

The [independent audit](Skill-Audit-1.7.1.md) compares all nine workflows and the original project bundles, their supporting documents and practical scenarios. Framework 1.7.2 preserves those skills and updates three standards documents. Manager 1.8.13 shipped the exact 1.7.5 kit saved through Manager.

## Standards in 1.7.0

The [shared standards](../framework/guidance/standards.md) and [modules](../framework/guidance/modules/) contain the full rules. Each skill routes to the standards index. The [comparison](Standards-Reconciliation.md) records the inputs and specialist requirements. Keep core checks usable when a project omits a module. Updating the development project, embedding a release in future builds and rebuilding an installer remain separate actions.

## Domain Analysis in 1.6.2

Eight skills are in core, including [Domain Analysis](../framework/skills/domain-analysis/SKILL.md). UI Review is added by UI or WPF. Consult the domain record before substantial design or refactoring and whenever business rules change. Start with terminology, boundaries, examples and ownership. Adopt tactical patterns only where the domain warrants them. The project owns its domain record and all local companions. See [the module table](../framework/guidance/start.md#supporting-modules).

## History and recovery

Run `dotnet run --project build/Praxis.Build -c Release -- history code-review` to list the indexed releases that supply the skill. The command verifies the inventory and contents of each archived skill directory, including its checklist, before reporting its identity. Use Git to compare the actual source, common guidance and module membership separately. Each version identifies the complete framework. Never replace one skill inside a frozen version. Keep externally registered kit directories stable and backed up. Registration stores a path and identity. Manager reopens that path on selection. A local registration is insufficient for recovery of displaced files. Preserve the checkout's separate history as described in the [Manager guide](Manager.md).
