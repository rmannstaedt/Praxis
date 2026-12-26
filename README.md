# Praxis Manager

Praxis Manager is a Windows application for installing and maintaining engineering skills in local projects. It includes a verified framework with nine skills. Once applied, the client can use the project files offline with Manager closed.

New builds include [framework 1.7.1](kits/1.7.1/manifest.json). Start with the [engineering standards](framework/guidance/standards.md), [specialist modules](framework/guidance/modules/) and the [independent skill audit](docs/Skill-Audit-1.7.1.md). The existing 1.8.0 installer includes framework 1.6.2. To use 1.7.1 with that installation, import the new manifest through **Choose bundle** and review the selected project updates.

## Install

On Windows x64 with the .NET 10 Desktop Runtime, run **PraxisManager-1.8.0-x64.exe** in `releases/1.8.0/`. Setup installs for the current Windows user and offers a desktop shortcut. You can launch Manager or open the user manual when setup finishes. Find both PDF guides under **Settings** in Manager. See the [Manager guide](docs/Manager.md).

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

Praxis Manager is available under the [Community and Professional licenses](LICENSE). The released framework kit has its own [MIT notice](kits/1.7.1/LICENSE).
