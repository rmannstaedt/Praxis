using System.Collections.Immutable;
using static Praxis.Engine.Storage;

namespace Praxis.Engine;

// Associates an editable skill with the module controlling its installation.
public sealed record DraftSkill(string Name,string Module);
// Identifies a release difference so authors can review additions and removals.
public sealed record DraftChange(string Path,Change Kind);

// Keeps editable content separate from its source to protect released versions.
/// <summary>Edits a disposable copy of a verified framework and saves a distinct, versioned release.</summary>
public sealed class FrameworkDraft
{
    // Retains the base manifest and assignments so reopening a draft preserves the comparison.
    private sealed record DraftOrigin(int SchemaVersion,byte[] BaseManifest,Dictionary<string,string>? SkillModules = null);
    private readonly Manifest origin;
    private readonly string originId;
    private readonly Dictionary<string,string> originalSkills;
    private readonly DraftOrigin metadata;

    private FrameworkDraft(string folder,DraftOrigin metadata)
    {
        Folder = folder;
        this.metadata = metadata;
        Require(metadata.SchemaVersion == 1,"Unknown framework draft format.");
        originId = Hash(metadata.BaseManifest);
        origin = Decode<Manifest>(metadata.BaseManifest);
        Bundle.ValidateManifest(origin);
        originalSkills = KitInventory.SkillModules(origin.Modules);
        Require(metadata.SkillModules == null || metadata.SkillModules.All(choice =>
            KitInventory.IsSkillName(choice.Key) && choice.Value != null && origin.Modules.ContainsKey(choice.Value)),
            "The draft contains an invalid module choice.");
    }

    public string Folder { get; }
    public string BaseVersion => origin.FrameworkVersion;
    public string[] Modules => origin.Modules.Keys.Order(StringComparer.Ordinal).ToArray();

    /// <summary>Finds the source release's parent when it is available for writable sibling drafts.</summary>
    public static string? SiblingParent(Bundle source)
    {
        if (source.Source == null) return null;
        var parent = Path.GetDirectoryName(Path.GetDirectoryName(source.Source)!)!;
        return Projects.IsProtectedReleasePath(parent) ? null : parent;
    }

    // Keep a resumed draft intact, including edits made outside Manager.
    /// <summary>Copies the verified inputs once. An existing draft of the same source can be resumed.</summary>
    public static FrameworkDraft Create(Bundle source,string parent) => Create(source,parent,null,null);

    internal static FrameworkDraft Create(Bundle source,string parent,string? sourcePath,byte[]? local)
    {
        source = source.Recheck();
        parent = LibraryParent(parent);
        var name = source.Version + "-draft";
        var folder = Resolve(parent,name);
        var metadata = new DraftOrigin(1,source.ManifestBytes);
        if (!Directory.Exists(folder))
        {
            var copy = new Dictionary<string,byte[]>(source.Sources,StringComparer.Ordinal);
            if (sourcePath != null) copy[sourcePath] = local!;
            WriteDraft(parent,name,metadata,copy);
        }
        else Require(sourcePath == null,"A draft already exists there. Choose another folder to keep both drafts.");
        var draft = Open(folder);
        Require(draft.originId == source.Id,"That draft belongs to another source release. Open it separately or choose another folder.");
        return draft;
    }

    // Reads authoring material only after establishing which registered release it belongs to.
    internal static ReleaseEdits? InspectReleaseEdits(string manifestPath,string version,string identity)
    {
        var folder = Root(Path.GetDirectoryName(manifestPath)!);
        var manifest = Read(folder,"manifest.json");
        if (manifest == null || Hash(manifest) != identity) return null;
        var source = Decode<Manifest>(manifest);
        Bundle.ValidateManifest(source);
        Require(source.FrameworkVersion == version,"The registered version and manifest disagree.");
        var files = new Dictionary<string,byte[]>(StringComparer.Ordinal);
        var changes = ImmutableArray.CreateBuilder<string>();
        foreach (var entry in source.Files)
        {
            var bytes = Read(folder,entry.Source);
            Require(bytes != null,$"Missing framework file {entry.Source}. Restore it before reviewing these edits.");
            files.Add(entry.Source,bytes!);
            if (Hash(bytes!) == entry.Sha256) continue;
            Require(entry.Source != "catalog.json","The framework catalogue changed. Restore it before reviewing the file edits.");
            changes.Add(entry.Source);
        }
        var unlisted = FrameworkInventory.FilesAt(folder).Where(path => path != "manifest.json" && !files.ContainsKey(path))
            .Order(StringComparer.Ordinal).ToImmutableArray();
        return changes.Count == 0 ? null : new(folder,version,manifest,files,changes.ToImmutable(),unlisted);
    }

    // Keeps edited source bytes available for authoring without exposing a loadable release.
    internal sealed class ReleaseEdits(string folder,string version,byte[] manifest,Dictionary<string,byte[]> files,
        ImmutableArray<string> changes,ImmutableArray<string> unlisted)
    {
        internal string Folder => folder;
        internal string Version => version;
        internal ImmutableArray<string> Changes => changes;
        internal ImmutableArray<string> Unlisted => unlisted;

        internal FrameworkDraft CreateDraft(string parent,Func<string>? alternateLibrary = null)
        {
            var current = InspectReleaseEdits(Resolve(folder,"manifest.json"),version,Hash(manifest));
            Require(current != null && current.Matches(files,unlisted),
                "The saved framework files changed again. Review the current file list before creating a draft.");
            var name = version + "-edited-" + Guid.NewGuid().ToString("N")[..8] + "-draft";
            try
            {
                parent = LibraryParent(parent);
                WriteDraft(parent,name,new DraftOrigin(1,manifest),new(files,StringComparer.Ordinal));
            }
            catch (Exception error) when (alternateLibrary != null && error is (IOException or UnauthorizedAccessException))
            {
                // Retry only a destination I/O failure, before reopening any published draft.
                var alternate = alternateLibrary();
                if (alternate.Equals(parent,StringComparison.OrdinalIgnoreCase)) throw;
                return CreateDraft(alternate);
            }
            return Open(Resolve(parent,name));
        }

        private bool Matches(Dictionary<string,byte[]> earlier,ImmutableArray<string> earlierUnlisted) =>
            unlisted.SequenceEqual(earlierUnlisted) && files.Count == earlier.Count &&
            files.All(entry => earlier.TryGetValue(entry.Key,out var bytes) && entry.Value.AsSpan().SequenceEqual(bytes));
    }

    private static string? DraftSource(Bundle source,Preview preview,string path) =>
        preview.Target == source.Version && (preview.Changes.Any(change => change.Path == path && change.Kind == Change.Conflict) ||
            preview.LocalEdits.Any(edit => edit.Path == path)) &&
        preview.Images.Any(image => image.Path == path && image.Before != null && image.After != null)
            ? source.Data.Files.SingleOrDefault(entry => entry.Path == path)?.Source : null;

    /// <summary>Indicates whether the conflicting file maps directly to framework source.</summary>
    public static bool CanDraftConflict(Bundle source,Preview preview,string path) => DraftSource(source,preview,path) != null;

    /// <summary>Copies reviewed local content into a new draft based on the verified framework.</summary>
    public static FrameworkDraft FromConflict(Bundle source,Preview preview,string path,string parent)
    {
        var sourcePath = DraftSource(source,preview,path) ?? throw new InvalidDataException("This file does not map to editable framework source.");
        return Create(source,parent,sourcePath,preview.InspectConflict(path).Local);
    }

    // Reopening uses the draft marker. Validate the current content separately at review.
    public static FrameworkDraft Open(string folder)
    {
        folder = Root(folder);
        Require(!folder.StartsWith(@"\\",StringComparison.Ordinal),"Choose a local Praxis framework draft.");
        var metadata = Read(folder,FrameworkInventory.DraftMarker) ?? throw new InvalidDataException("Choose a Praxis framework draft folder.");
        try { return new(folder,Decode<DraftOrigin>(metadata)); }
        catch (Exception error) when (error is System.Text.DecoderFallbackException or System.Text.Json.JsonException)
        {
            throw new InvalidDataException("The framework draft has an invalid marker or source manifest.",error);
        }
    }

    /// <summary>Reads the current skill folders. Newly added skills start with the core module selected.</summary>
    public DraftSkill[] ReadSkills()
    {
        var current = Reload();
        return current.FindSkills(FrameworkInventory.FilesAt(Folder));
    }

    // Serialise Manager edits in this session and reload other assignments before replacing the marker.
    /// <summary>Remembers a module choice in the draft so it survives reopening Manager.</summary>
    public void SetSkillModule(string name,string module)
    {
        Require(KitInventory.IsSkillName(name) && origin.Modules.ContainsKey(module),"Choose a valid skill and module.");
        WithWriter(Folder,() => WriteModule(name,module));
    }

    private static void WithWriter(string folder,Action work)
    {
        using var writer = new Mutex(false,@"Local\Praxis.FrameworkDraft." + Hash(Utf8.GetBytes(folder.ToUpperInvariant())));
        try
        {
            if (!writer.WaitOne(0)) throw new IOException("Another Manager is editing this draft. Try again.");
        }
        catch (AbandonedMutexException) { } // The draft marker was replaced atomically or left intact.
        try { work(); }
        finally { writer.ReleaseMutex(); }
    }

    private void WriteModule(string name,string module)
    {
        var current = Reload();
        Require(File.Exists(Resolve(Folder,$"skills/{name}/SKILL.md")),"The skill folder has changed. Reload the draft.");
        var choices = current.metadata.SkillModules ?? new Dictionary<string,string>(StringComparer.Ordinal);
        foreach (var choice in choices.Keys.ToArray())
            if (!File.Exists(Resolve(Folder,$"skills/{choice}/SKILL.md"))) choices.Remove(choice);
        choices[name] = module;
        var marker = Resolve(Folder,FrameworkInventory.DraftMarker);
        var temporary = Resolve(Path.GetDirectoryName(Folder)!,".praxis-draft-edit-" + Guid.NewGuid().ToString("N"));
        try
        {
            Storage.Create(temporary,Encode(current.metadata with { SkillModules = choices }));
            File.Replace(temporary,marker,null);
        }
        finally { File.Delete(temporary); }
    }

    /// <summary>Captures this draft's directory, marker and current files for the deletion confirmation.</summary>
    /// <exception cref="InvalidDataException">The folder or added files cannot be identified as draft content.</exception>
    public Deletion PrepareDeletion() => new(this);

    // Restricts the operation to one local draft and checks that its identity survives staging.
    public sealed class Deletion
    {
        private readonly string folder;
        private readonly string identity;
        private readonly string marker;
        private readonly Dictionary<string,string> approved = new(StringComparer.Ordinal);

        internal Deletion(FrameworkDraft draft)
        {
            folder = draft.Folder;
            _ = CheckLocation(folder);
            identity = Checkout.DirectoryKey(folder);
            marker = Marker(folder);
            var original = draft.Reload().origin;
            var sources = original.Files.Select(entry => entry.Source).ToHashSet(StringComparer.Ordinal);
            var paths = FrameworkInventory.FilesAt(folder).ToArray();
            foreach (var file in paths) approved.Add(file,Hash(FileBytes(file)));
            var added = paths.Where(path => path != FrameworkInventory.DraftMarker && !sources.Contains(path)).ToArray();
            if (original.SchemaVersion == KitInventory.Topics && added.Any(KitInventory.IsTopic))
                ValidateRoutes(paths);
            foreach (var file in added)
            {
                if (original.SchemaVersion == KitInventory.Topics && KitInventory.IsTopic(file)) continue;
                ValidateSkillFile(file,original.SchemaVersion);
            }
            Check(folder);
        }

        private byte[] FileBytes(string file) =>
            Read(folder,file) ?? throw new IOException($"The draft file disappeared: {file}.");

        // A Markdown suffix alone cannot establish that new notes belong to the draft.
        private void ValidateRoutes(string[] paths)
        {
            var files = paths.Where(KitInventory.IsTopic).ToDictionary(
                topic => ".agents/" + topic,
                topic => NormalizeDraftFile(FileBytes(topic),topic),StringComparer.Ordinal);
            TopicIndex.Validate(files);
        }

        private void ValidateSkillFile(string file,int schema)
        {
            var skill = KitInventory.SkillOwner(file);
            Require(KitInventory.IsSkillName(skill),$"Invalid skill folder name at {file}.");
            var entry = $"skills/{skill}/SKILL.md";
            var bytes = Read(folder,entry) ?? throw new InvalidDataException($"No skill entry owns {file}.");
            KitInventory.ValidateSkill(schema,".agents/" + entry,Utf8.GetString(NormalizeDraftFile(bytes,entry)));
        }

        private static string Marker(string path) => Digest(Read(path,FrameworkInventory.DraftMarker))
            ?? throw new InvalidDataException("This folder no longer has a Praxis draft marker.");

        private static string CheckLocation(string folder)
        {
            var parent = LibraryParent(Path.GetDirectoryName(folder)!);
            Require(!Projects.IsProtectedReleasePath(folder,ignoreDraftMarkerAtRoot:true),Projects.ProtectedRelease);
            return parent;
        }

        private void Check(string path)
        {
            _ = Root(path);
            Require(Checkout.DirectoryKey(path) == identity && Marker(path) == marker,
                "The draft changed. Reopen the list before deleting it.");
            Require(!Projects.HasGitMarker(path),"This folder is also a Git checkout. Check it in File Explorer.");
            var paths = FrameworkInventory.FilesAt(path).ToHashSet(StringComparer.Ordinal);
            Require(paths.SetEquals(approved.Keys) && approved.All(file => Digest(Read(path,file.Key)) == file.Value),
                "The draft files changed. Review them again before deleting the draft.");
        }

        /// <summary>Revalidates the confirmed draft before and after staging, then permanently removes it.</summary>
        /// <exception cref="InvalidDataException">The draft changed. Reopen it and review the current files.</exception>
        /// <exception cref="IOException">Deletion failed. Inspect any staged folder named in the error before retrying.</exception>
        public void Delete() => WithWriter(folder,() =>
        {
            var parent = CheckLocation(folder);
            Check(folder);
            var staged = Resolve(parent,".praxis-framework-stage-" + Guid.NewGuid().ToString("N"));
            Directory.Move(folder,staged);
            CheckStaged(staged);
            try
            {
                Directory.Delete(staged,recursive:true);
            }
            catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                throw new IOException($"Could not finish deleting the draft. Check {staged}. {error.Message}",error);
            }
        });

        private void CheckStaged(string staged)
        {
            try { Check(staged); }
            catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                try { Directory.Move(Root(staged),Resolve(Path.GetDirectoryName(folder)!,Path.GetFileName(folder))); }
                catch (Exception restoreError) when (restoreError is IOException or InvalidDataException or UnauthorizedAccessException)
                {
                    throw new IOException($"Deletion was stopped. The draft could not be put back. Check {staged}. {restoreError.Message}",error);
                }
                throw new IOException($"Deletion was stopped and the draft was put back. {error.Message}",error);
            }
        }
    }

    private FrameworkDraft Reload()
    {
        var current = Open(Folder);
        Require(current.originId == originId,"The draft's source has changed. Reopen the draft.");
        return current;
    }

    private DraftSkill[] FindSkills(IEnumerable<string> paths)
    {
        var skills = new List<DraftSkill>();
        foreach (var path in paths)
        {
            var parts = path.Split('/');
            if (parts.Length != 3 || parts[0] != "skills" || parts[2] != "SKILL.md") continue;
            Require(KitInventory.IsSkillName(parts[1]),$"Invalid skill folder name at {path}.");
            var module = metadata.SkillModules?.GetValueOrDefault(parts[1]) ?? originalSkills.GetValueOrDefault(parts[1],"core");
            skills.Add(new(parts[1],module));
        }
        return skills.OrderBy(skill => skill.Name,StringComparer.Ordinal).ToArray();
    }

    // Bind the proposed version to current files and assignments before the user approves them.
    /// <summary>Validates the draft and prepares the exact inventory to review before saving.</summary>
    public FrameworkDraftReview Review(string version)
    {
        var current = Reload();
        Require(System.Version.TryParse(version,out var number) && number.Build >= 0 && number.Revision < 0 &&
            number.ToString(3) == version && Bundle.SupportedVersion(version) && Bundle.CompareVersions(version,BaseVersion) > 0,
            $"Enter a three-part framework version newer than {BaseVersion}.");
        var paths = FrameworkInventory.FilesAt(Folder).ToArray();
        var skills = current.FindSkills(paths);
        var modules = origin.Modules.OrderBy(pair => pair.Key,StringComparer.Ordinal).ToDictionary(pair => pair.Key,
            pair => new Module(pair.Value.Requires,skills.Where(skill => skill.Module == pair.Key).Select(skill => skill.Name).ToArray()),
            StringComparer.Ordinal);
        var catalogue = new Catalog(version,Math.Max(2,origin.SchemaVersion),Bundle.Supported,modules);
        var payload = new Dictionary<string,byte[]>(StringComparer.Ordinal)
        {
            ["catalog.json"] = KitInventory.EncodeDocument(catalogue)
        };
        foreach (var path in paths.Where(path => path is not (FrameworkInventory.DraftMarker or "catalog.json")))
            payload.Add(path,NormalizeDraftFile(Read(Folder,path) ?? throw new IOException($"The draft file disappeared: {path}."),path));

        var manifest = KitInventory.Describe(catalogue,payload.Select(item => KeyValuePair.Create(item.Key,Hash(item.Value))));
        var bundle = Bundle.Assemble(manifest,payload);
        bundle.CheckProjectLayouts();
        var before = origin.Files.ToDictionary(entry => entry.Source,StringComparer.Ordinal);
        var after = manifest.Files.ToDictionary(entry => entry.Source,StringComparer.Ordinal);
        var differences = before.Keys.Union(after.Keys,StringComparer.Ordinal).Where(path => path != "catalog.json")
            .Order(StringComparer.Ordinal).Where(path => before.GetValueOrDefault(path) != after.GetValueOrDefault(path))
            .Select(path => new DraftChange(path,!before.ContainsKey(path) ? Change.Add : !after.ContainsKey(path) ? Change.Retire : Change.Update))
            .ToImmutableArray();
        return new(this,bundle,[..skills],differences);
    }

    private static byte[] NormalizeDraftFile(byte[] bytes,string path)
    {
        try { return Utf8.GetBytes(Utf8.GetString(bytes).TrimStart('\uFEFF').ReplaceLineEndings("\n")); }
        catch (System.Text.DecoderFallbackException error)
        {
            throw new InvalidDataException($"Invalid UTF-8 in {path}.",error);
        }
    }

    private static string LibraryParent(string parent)
    {
        var absolute = Path.TrimEndingDirectorySeparator(Path.GetFullPath(parent));
        if (Directory.GetParent(absolute) == null)
            Require(Directory.Exists(absolute) && !new DirectoryInfo(absolute).Attributes.HasFlag(FileAttributes.ReparsePoint),
                "Choose an existing framework folder on a local drive.");
        else _ = Root(absolute);
        Require(!absolute.StartsWith(@"\\",StringComparison.Ordinal) && !Projects.IsProtectedReleasePath(absolute),
            "Choose a writable framework library outside protected sources and drafts.");
        return absolute;
    }

    private static void WriteDraft(string parent,string name,DraftOrigin origin,Dictionary<string,byte[]> files)
    {
        files.Add(FrameworkInventory.DraftMarker,Encode(origin));
        Stage(parent,name,files,stage =>
        {
            foreach (var (path,bytes) in files)
                Require(Digest(Read(stage,path)) == Hash(bytes),$"The draft copy differs at {path}.");
        });
    }

    private static void Stage(string parent,string name,IReadOnlyDictionary<string,byte[]> files,Action<string> verify)
    {
        var stage = Resolve(parent,".praxis-framework-stage-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(stage);
        try
        {
            foreach (var (relative,bytes) in files)
            {
                var location = Resolve(stage,relative);
                Directory.CreateDirectory(Path.GetDirectoryName(location)!);
                Storage.Create(Resolve(stage,relative),bytes);
            }
            verify(stage);
            Directory.Move(stage,Resolve(parent,name));
        }
        finally { if (Directory.Exists(stage)) Directory.Delete(stage,recursive:true); }
    }

    // Binds publication to reviewed bytes so subsequent edits require fresh approval.
    public sealed class FrameworkDraftReview
    {
        private readonly FrameworkDraft draft;
        private readonly Bundle bundle;
        public ImmutableArray<DraftSkill> Skills { get; }
        public ImmutableArray<DraftChange> Changes { get; }
        public string Version => bundle.Version;
        public string Identity => bundle.Id;
        public string ReleaseFolder => Path.Combine(Path.GetDirectoryName(draft.Folder)!,Version);

        internal FrameworkDraftReview(FrameworkDraft draft,Bundle bundle,
            ImmutableArray<DraftSkill> skills,ImmutableArray<DraftChange> changes)
        {
            this.draft = draft;
            this.bundle = bundle;
            Skills = skills;
            Changes = changes;
        }

        // Recheck the reviewed identity before publishing or accepting an identical release.
        /// <summary>Saves the reviewed bytes beside the draft. A matching existing release can be reopened after a retry.</summary>
        public Bundle Save()
        {
            Require(draft.Review(Version).Identity == Identity,"The draft changed since the preview. Reload files and review the current changes before saving.");
            var parent = LibraryParent(Path.GetDirectoryName(draft.Folder)!);
            var files = new Dictionary<string,byte[]>(bundle.Sources,StringComparer.Ordinal) { ["manifest.json"] = bundle.ManifestBytes };
            var destination = Resolve(parent,Version);
            if (!Directory.Exists(destination)) Stage(parent,Version,files,stage => _ = Verify(stage));
            return Verify(destination);
        }

        private Bundle Verify(string folder)
        {
            var released = Bundle.Open(Resolve(folder,"manifest.json"));
            Require(released.Id == Identity,$"Framework {Version} already has different contents. Choose another version.");
            return released;
        }
    }
}
