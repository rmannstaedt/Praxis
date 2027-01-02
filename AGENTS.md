# Working on Praxis

## Project context

For plan work, use [docs/plans/](docs/plans/) and [docs/plans/active/](docs/plans/active/). Read the applicable plan’s current status and latest execution record, and use Plan Runner for authorised stages. Consult the [handover](Praxis-Handover.md) when earlier work matters and the thread does not already cover it. For Praxis v2, use [Plan 010](docs/plans/active/010-praxis-v2.md), the [requirements](docs/Praxis-v2-Requirements.md) and [behaviour specification](docs/Praxis-v2-Behaviour.feature.md). Agent Teams is deferred to v3.

## Development

- Use C# for the application, engine, tools and tests. [Praxis.Manager](src/Praxis.Manager/) uses WPF. [Praxis.Engine](src/Praxis.Engine/) keeps operation decisions separate from filesystem effects. Development tools and tests are in [build/](build/) and [tests/](tests/). Build the installer with [the setup target](setup/Package.targets) and follow [Windows setup verification](docs/Verification.md#windows-setup).
- Edit [framework authoring sources](framework/) using the [development guide](docs/Shared-Source.md). Track the [kit archive](kits/), [Manager bundle selection](Directory.Build.props) and [development pin](docs/Verification.md#development-framework-pin) separately.

## Verification and release

- Follow the [verification guide](docs/Verification.md) and [code-quality rules](docs/Code-Quality.md). Run applicable isolated checks, including approved opt-in and prompt-free client checks. This covers Plan 010’s B123 discovery check. Keep NuGet auditing enabled and reuse passing evidence when the relevant inputs still match. Run the complete applicable suite for cross-cutting changes.
- Keep writes in Praxis and owned disposable targets. Use other application repositories as read-only sources. Leave global skills and hooks alone. Obtain Ruben’s authority for live client sessions, interactive desktop trials, installations in real projects, changes to user configuration, commits, pushes and publication. Keep Windows registration, user acceptance and release decisions separate.

## Praxis engineering workflows

For engineering workflows supplied by Praxis, use the installed entry points under `.agents/skills/`. This takes precedence over older routes to the archived copies of those workflows. Start with [.agents/guidance/start.md](.agents/guidance/start.md). Continue to apply this project's standards, project-specific companion guidance and verification controls.