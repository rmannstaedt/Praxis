using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using Praxis.Engine;

namespace Praxis.Desktop;

// Remembers the contents explicitly accepted for a particular included release.
internal sealed record IncludedFrameworkAcceptance(string Release,string Content);

// Keeps the personal name associated with the version it was given to.
internal sealed record IncludedFrameworkAlias(string Version,string Alias);

// Persists workspace and tool preferences for restoration on restart.
internal sealed record WorkspaceSettings(int SchemaVersion,string[] Folders,string[] Projects,string[] Excluded)
{
    public KitRegistration[] Kits { get; init; } = [];
    public string[] FrameworkDrafts { get; init; } = [];
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CurrentFrameworkId { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IncludedFrameworkAcceptance? AcceptedIncluded { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IncludedFrameworkAlias? IncludedAlias { get; init; }
    public CodingToolPreferences CodingTools { get; init; } = CodingToolPreferences.Initial;
    // Keep previously saved reminder text when rewriting an older preferences file.
    [JsonPropertyName("models"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public JsonElement? LegacyModelNotes { get; init; }
    internal static WorkspaceSettings Empty => new(1,[],[],[]);

    internal WorkspaceSettings Validate()
    {
        if (SchemaVersion != 1) throw new InvalidDataException("This version of Manager cannot read the saved preferences.");
        if (CodingTools == null) throw new InvalidDataException("Missing coding tool preferences.");
        if (AcceptedIncluded is { } accepted &&
            (!Praxis.Engine.Storage.IsHash(accepted.Release) || !Praxis.Engine.Storage.IsHash(accepted.Content)))
            throw new InvalidDataException("Invalid accepted framework identity.");
        if (IncludedAlias is { } named &&
            (!Praxis.Engine.Bundle.ValidVersion(named.Version) || string.IsNullOrWhiteSpace(named.Alias)))
            throw new InvalidDataException("Invalid included framework alias.");
        if (CurrentFrameworkId != null && !Storage.IsHash(CurrentFrameworkId))
            throw new InvalidDataException("Invalid current framework identity.");
        CodingTools.Validate();
        foreach (var list in new[] { Folders, Projects, Excluded, FrameworkDrafts })
        {
            if (list == null || list.Any(p => string.IsNullOrWhiteSpace(p) ||
                !Path.IsPathFullyQualified(p) || p.StartsWith(@"\\",StringComparison.Ordinal) ||
                Path.TrimEndingDirectorySeparator(Path.GetFullPath(p)) != p || Directory.GetParent(p) == null) ||
                list.Distinct(StringComparer.OrdinalIgnoreCase).Count() != list.Length)
                throw new InvalidDataException("Expected unique, absolute local folders.");
        }
        if (Kits == null || Kits.Any(k => k == null) ||
            Kits.Select(k => k.Version).Distinct(StringComparer.Ordinal).Count() != Kits.Length ||
            Kits.Select(k => k.Digest).Distinct(StringComparer.Ordinal).Count() != Kits.Length)
            throw new InvalidDataException("Invalid list of local releases.");
        foreach (var kit in Kits) kit.ValidateSavedChoice();
        if (Projects.Intersect(Excluded,StringComparer.OrdinalIgnoreCase).Any())
            throw new InvalidDataException("Conflicting saved project choices.");
        return this;
    }

    // Carry a known release's alias forward even if its old library path has moved.
    internal WorkspaceSettings AdoptIncludedRelease()
    {
        var included = Bundle.BuiltIn;
        var saved = Kits.SingleOrDefault(kit => kit.Version == included.Version && kit.Digest == included.Id);
        if (saved == null && CurrentFrameworkId != included.Id) return this;
        return this with
        {
            Kits = saved == null ? Kits : Kits.Where(kit => kit != saved).ToArray(),
            CurrentFrameworkId = CurrentFrameworkId == included.Id ? null : CurrentFrameworkId,
            IncludedAlias = IncludedAlias?.Version != included.Version && saved?.Alias is { } alias && !string.IsNullOrWhiteSpace(alias)
                ? new(included.Version,alias) : IncludedAlias
        };
    }
}

// UI preferences only. Checkout identity, pins, selection and history never come from this file.
internal sealed class WorkspaceStore(string directory)
{
    internal static WorkspaceStore ForUser() =>
        new(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Praxis","Manager"));
    internal string Location => Path.Combine(directory,"workspaces.json");
    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase, WriteIndented = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        AllowDuplicateProperties = false, RespectNullableAnnotations = true, RespectRequiredConstructorParameters = true
    };
    private byte[]? observed;
    private bool loaded, valid;
    internal bool CanReset => loaded && !valid && observed != null;

    // Keep drafts of protected releases in the same profile that owns their registrations.
    internal string OpenFrameworkLibrary()
    {
        CheckDirectory();
        var library = Praxis.Engine.Storage.Resolve(directory,"frameworks");
        if (Praxis.Engine.Projects.IsProtectedReleasePath(library))
            throw new IOException($"The Manager framework library is inside a protected folder. {library}");
        return Directory.CreateDirectory(library).FullName;
    }

    private void CheckDirectory()
    {
        if (!Path.IsPathFullyQualified(directory)) throw new IOException("No local application data directory is available.");
        for (var dir = new DirectoryInfo(directory); dir != null; dir = dir.Parent)
            if (dir.Exists && dir.Attributes.HasFlag(FileAttributes.ReparsePoint))
                throw new IOException("The preferences location contains a linked directory.");
    }

    private byte[]? Read()
    {
        try
        {
            if (File.GetAttributes(Location).HasFlag(FileAttributes.ReparsePoint))
                throw new IOException("The preferences file is a link.");
            return File.ReadAllBytes(Location);
        }
        catch (FileNotFoundException) { return null; }
        catch (DirectoryNotFoundException) { return null; }
    }

    internal WorkspaceSettings Load()
    {
        loaded = valid = false;
        CheckDirectory();
        observed = Read();
        loaded = true;
        var settings = observed == null ? WorkspaceSettings.Empty :
            (JsonSerializer.Deserialize<WorkspaceSettings>(observed,Json)
                ?? throw new InvalidDataException("Empty preferences.")).Validate().AdoptIncludedRelease();
        valid = true;
        return settings;
    }

    internal string? Save(WorkspaceSettings value,bool archive = false,Action? staged = null)
    {
        if (!loaded) throw new IOException("Reload preferences first.");
        if (archive != CanReset) throw new IOException("Reload preferences before saving this change.");
        CheckDirectory();
        var bytes = JsonSerializer.SerializeToUtf8Bytes(value.Validate(),Json);
        Directory.CreateDirectory(directory);
        using var writer = new FileStream(Location + ".writer",FileMode.OpenOrCreate,FileAccess.Write,FileShare.None);
        string temporary = Location + "." + Guid.NewGuid().ToString("N") + ".tmp";
        string? backup = archive && observed != null ? Path.ChangeExtension(temporary,"bak") : null;
        bool created = false;
        try
        {
            using (var stream = new FileStream(temporary,FileMode.CreateNew,FileAccess.Write,FileShare.None))
            {
                created = true;
                stream.Write(bytes);
                stream.Flush(true);
            }
            staged?.Invoke();
            var current = Read();
            if ((observed == null) != (current == null) || !current.AsSpan().SequenceEqual(observed))
                throw new IOException("Another change was saved. Reload preferences first.");
            if (observed == null) File.Move(temporary,Location);
            else File.Replace(temporary,Location,backup);
            created = false;
            observed = bytes;
            valid = true;
            return backup;
        }
        finally { if (created) File.Delete(temporary); }
    }
}
