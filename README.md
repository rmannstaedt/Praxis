# Praxis by Mannstaedt

Praxis by Mannstaedt helps teams bring their engineering standards to AI-assisted development. Its nine skills guide Codex and Claude Code through domain analysis, architecture and code review, implementation planning, staged execution and handoff. The Windows application installs versioned guidance in each repository. The files remain available locally when the application is closed.

[Guiding AI coding agents with Praxis](<docs/marketing/Guiding AI Coding Agents with Praxis.md>) shows how Franz Ruben Mannstaedt directs AI-assisted work, checks the results and tests engineering rules. [Download the PDF](<docs/marketing/Guiding AI Coding Agents with Praxis.pdf>).

The published version is 1.9.9 with framework 1.7.6. The development branch is preparing 1.9.10 under [Plan 011](docs/plans/011-praxis-1.9.10.md), with framework 1.7.9 selected for its candidate build. It is not yet a released replacement. Use **Skills** in the project details to choose individual skills. The application includes all framework standards when you apply the selection. See the [released framework manifest](kits/1.7.6/manifest.json), [candidate manifest](kits/1.7.9/manifest.json), [engineering standards](framework/guidance/standards.md) and [independent skill audit](docs/Skill-Audit-1.7.1.md).

## Install

[Download Praxis 1.9.9 for Windows x64](https://github.com/rmannstaedt/Praxis/releases/download/v1.9.9/PraxisManager-1.9.9-x64.exe) · [SHA-256 checksum](https://github.com/rmannstaedt/Praxis/releases/download/v1.9.9/PraxisManager-1.9.9-x64.exe.sha256)

You’ll need the x64 .NET 10 Desktop Runtime. Setup installs for the current Windows user and offers a desktop shortcut. You can launch the application or open the user manual when setup finishes. Find both PDF guides under **Settings**.

- [Illustrated user manual](<docs/manuals/Praxis User Manual.pdf>)
- [Administrator’s guide](<docs/manuals/Praxis Administrator Guide.pdf>)

## Develop

Open [Praxis.slnx](Praxis.slnx) and start **Praxis.Manager** in Visual Studio. Use a disposable project when testing changes to installations. Git, a .NET 10 compatible SDK and the Windows Desktop Runtime are required for verification. Inno Setup 6 is used only for Windows packaging.

```text
dotnet build Praxis.slnx -c Release
dotnet test Praxis.slnx -c Release --no-build
dotnet run --project src/Praxis.Manager -c Release --no-build -- --temporary-session
```

To build the installation set, run the following command at the solution root. It places setup, both notices, both PDF guides and SHA256SUMS.txt together in `releases/<version>/`. Build output and packaged binaries stay outside Git.

```text
dotnet msbuild src/Praxis.Manager/Praxis.Manager.csproj -t:PackageManager -p:Configuration=Release
```

| Folder | Contents |
| --- | --- |
| [src](src/) | WPF desktop application and the C# engine that inspects, plans, writes and restores project files |
| [tests](tests/) | xUnit suite, disposable trials and test data |
| [framework](framework/) | Authoring sources for skills, shared guidance and technology modules |
| [kits](kits/) | Immutable framework releases and their index |
| [build](build/) | C# framework builder |
| [setup](setup/) | MSBuild packaging target and Windows setup definition |
| [docs](docs/) | Operating instructions, engineering decisions and historical records |
| [.agents](.agents/) | The approved copy of Praxis used to develop this repository |

Use [Verification](docs/Verification.md) for checks, [Framework development](docs/Shared-Source.md) for kit changes, and [Code quality](docs/Code-Quality.md) for the automated and manual review rules. The [handover](Praxis-Handover.md) records remaining release checks. Older publications are [historical](docs/history/README.md).

Original project — Praxis Manager, designed and developed by Franz Ruben Mannstaedt. Copyright © 2026 Franz Ruben Mannstaedt. [Project repository](https://github.com/rmannstaedt/Praxis)

Praxis by Mannstaedt is available under the [Community and Professional licenses](LICENSE). The released framework kit has its own [MIT notice](kits/1.7.6/LICENSE).
