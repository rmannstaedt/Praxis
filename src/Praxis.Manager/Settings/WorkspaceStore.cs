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
internal sealed class WorkspaceStore(string directory,string? formerProfile = null)
{
    internal static WorkspaceStore ForUser() => ForProfile(ManagerProfile.Local);
    internal static WorkspaceStore ForProfile(string profile) =>
        new(ManagerProfile.Directory(profile),profile);
    internal string Location => Path.Combine(directory,"workspaces.json");
    internal string UpdatePreferenceLocation => Path.Combine(directory,"check-updates-at-startup.txt");
    internal string? LegacyAssessmentLocation => formerProfile == null ? null : ManagerProfile.FindFormerData(formerProfile,"assessments");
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

    // Keep this opt-in outside the strict 1.9.9 workspace schema. Any unavailable preference means off.
    internal bool LoadUpdatePreference()
    {
        try
        {
            CheckDirectory();
            var path = Praxis.Engine.Storage.Resolve(directory,Path.GetFileName(UpdatePreferenceLocation));
            if (!File.Exists(path))
                ImportLegacy(Path.GetFileName(path),bytes => bytes.AsSpan().SequenceEqual("true"u8) || bytes.AsSpan().SequenceEqual("false"u8));
            using var stream = File.OpenRead(path);
            if (stream.Length != 4) return false;
            Span<byte> bytes = stackalloc byte[4];
            stream.ReadExactly(bytes);
            return bytes.SequenceEqual("true"u8);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        { return false; }
    }

    internal void SaveUpdatePreference(bool enabled)
    {
        CheckDirectory();
        Directory.CreateDirectory(directory);
        string path = Praxis.Engine.Storage.Resolve(directory,Path.GetFileName(UpdatePreferenceLocation));
        string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        bool created = false;
        try
        {
            using (var stream = new FileStream(temporary,FileMode.CreateNew,FileAccess.Write,FileShare.None))
            {
                created = true;
                stream.Write(enabled ? "true"u8 : "false"u8);
                stream.Flush(true);
            }
            Praxis.Engine.Storage.Resolve(directory,Path.GetFileName(path));
            if (File.Exists(path)) File.Replace(temporary,path,null);
            else File.Move(temporary,path);
            created = false;
        }
        finally { if (created) File.Delete(temporary); }
    }

    private static byte[]? ReadPreferences(string path)
    {
        try
        {
            if (File.GetAttributes(path).HasFlag(FileAttributes.ReparsePoint))
                throw new IOException("The preferences file is a link.");
            return File.ReadAllBytes(path);
        }
        catch (FileNotFoundException) { return null; }
        catch (DirectoryNotFoundException) { return null; }
    }

    private static WorkspaceSettings Parse(byte[] bytes) =>
        (JsonSerializer.Deserialize<WorkspaceSettings>(bytes,Json) ?? throw new InvalidDataException("Empty preferences.")).Validate();

    private byte[]? ImportLegacy(string filename,Func<byte[],bool> recognised)
    {
        if (formerProfile == null) return null;
        string source;
        byte[]? bytes;
        try
        {
            var candidate = ManagerProfile.FindFormerData(formerProfile,filename);
            if (candidate == null) return null;
            source = candidate;
            bytes = ReadPreferences(source);
            if (bytes == null || !recognised(bytes)) return null;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException or JsonException or ArgumentException)
        {
            return null;
        }
        Directory.CreateDirectory(directory);
        var target = Praxis.Engine.Storage.Resolve(directory,filename);
        try { ProjectTransfer.CreateCopy(target,bytes,restrictions:[ProjectFileAccess.Read(source)]); }
        catch (IOException) when (File.Exists(target)) { return ReadPreferences(target); }
        return bytes;
    }

    internal WorkspaceSettings Load()
    {
        loaded = valid = false;
        CheckDirectory();
        observed = ReadPreferences(Location) ?? ImportLegacy(Path.GetFileName(Location),bytes => { _ = Parse(bytes); return true; });
        loaded = true;
        var settings = observed == null ? WorkspaceSettings.Empty : Parse(observed).AdoptIncludedRelease();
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
            var current = ReadPreferences(Location);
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
