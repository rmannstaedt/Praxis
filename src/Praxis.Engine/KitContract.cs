namespace Praxis.Engine;

// Identifies schema versions separately so incompatible kits are rejected before use.
internal record Contracts(int Manifest, int Project, int Policy, int Review, int Installer)
{
    internal static readonly Contracts Current = new(1,2,1,2,1);
}

// Groups skills and prerequisites so project selections can be expanded.
internal record Module(string[] Requires, string[] Skills);
// Connects a kit source to its destination and digest for ownership checks.
internal record Entry(string Source, string? Module, string? Path, string Sha256);
// Describes released and retired paths to distinguish removal from corruption.
internal record Manifest(int SchemaVersion, string FrameworkVersion, Contracts Contracts,
    Dictionary<string, Module> Modules, Entry[] Files, string[] Retired);
// Declares module composition and contract versions for framework construction.
internal record Catalog(string FrameworkVersion, int SchemaVersion, Contracts Contracts,
    Dictionary<string, Module> Modules);
