namespace Praxis.Engine;

internal record Contracts(int Manifest, int Project, int Policy, int Review, int Installer)
{
    internal static readonly Contracts Current = new(1,2,1,2,1);
}

internal record Module(string[] Requires, string[] Skills);
internal record Entry(string Source, string? Module, string? Path, string Sha256);
internal record Manifest(int SchemaVersion, string FrameworkVersion, Contracts Contracts,
    Dictionary<string, Module> Modules, Entry[] Files, string[] Retired);
internal record Catalog(string FrameworkVersion, int SchemaVersion, Contracts Contracts,
    Dictionary<string, Module> Modules);
