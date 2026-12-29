# Praxis by Mannstaedt

Praxis by Mannstaedt is a Windows application for installing and maintaining engineering skills in local projects. It includes a verified framework with nine skills. Once applied, the client can use the project files offline with the application closed.

The source on this branch builds version 1.9.8 with framework 1.7.6. The [v1.9.9 tag](https://github.com/rmannstaedt/Praxis/tree/v1.9.9) contains the source for the Windows download. Use **Skills** in the project details to choose individual skills. The application includes all framework standards when you apply the selection. See the [framework manifest](kits/1.7.6/manifest.json), [engineering standards](framework/guidance/standards.md) and [independent skill audit](docs/Skill-Audit-1.7.1.md).

## Install

[Download Praxis 1.9.9 for Windows x64](https://github.com/rmannstaedt/Praxis/releases/download/v1.9.9/PraxisManager-1.9.9-x64.exe) · [SHA-256 checksum](https://github.com/rmannstaedt/Praxis/releases/download/v1.9.9/PraxisManager-1.9.9-x64.exe.sha256)

You’ll need the x64 .NET 10 Desktop Runtime. Setup installs for the current Windows user and offers a desktop shortcut. You can launch the application or open the user manual when setup finishes. Find both PDF guides under **Settings**.

- [Illustrated user manual](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/docs/manuals/Praxis%20User%20Manual.pdf)
- [Administrator’s guide](https://github.com/rmannstaedt/Praxis/blob/v1.9.9/docs/manuals/Praxis%20Administrator%20Guide.pdf)
- [Product brochure](docs/marketing/Praxis-Product-Brochure.pdf)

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
