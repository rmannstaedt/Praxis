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
        originalSkills = FrameworkInventory.SkillModules(origin.Modules);
        Require(metadata.SkillModules == null || metadata.SkillModules.All(choice =>
            FrameworkInventory.IsSkillName(choice.Key) && choice.Value != null && origin.Modules.ContainsKey(choice.Value)),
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
    public static FrameworkDraft Create(Bundle source,string parent)
    {
        source = source.Recheck();
        parent = LibraryParent(parent);
        var name = source.Version + "-draft";
        var folder = Resolve(parent,name);
        var metadata = new DraftOrigin(1,source.ManifestBytes);
        if (!Directory.Exists(folder))
        {
            var copy = new Dictionary<string,byte[]>(source.Sources,StringComparer.Ordinal)
            {
                [FrameworkInventory.DraftMarker] = Encode(metadata)
            };
            Stage(parent,name,copy,stage =>
            {
                foreach (var (path,bytes) in copy)
                    Require(Digest(Read(stage,path)) == Hash(bytes),$"The draft copy differs at {path}.");
            });
        }
        var draft = Open(folder);
        Require(draft.originId == source.Id,"That draft belongs to another source release. Open it separately or choose another folder.");
        return draft;
    }

    // Reopening uses the draft marker. Validate the current content separately at review.
    public static FrameworkDraft Open(string folder)
    {
        folder = Root(folder);
        Require(!folder.StartsWith(@"\\",StringComparison.Ordinal),"Choose a local Praxis framework draft.");
        var metadata = Read(folder,FrameworkInventory.DraftMarker) ?? throw new InvalidDataException("Choose a Praxis framework draft folder.");
        return new(folder,Decode<DraftOrigin>(metadata));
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
        Require(FrameworkInventory.IsSkillName(name) && origin.Modules.ContainsKey(module),"Choose a valid skill and module.");
        using var writer = new Mutex(false,@"Local\Praxis.FrameworkDraft." + Hash(Utf8.GetBytes(Folder.ToUpperInvariant())));
        try
        {
            if (!writer.WaitOne(0)) throw new IOException("Another Manager is editing this draft. Try again.");
        }
        catch (AbandonedMutexException) { } // The draft marker was replaced atomically or left intact.
        try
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
        finally { writer.ReleaseMutex(); }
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
            Require(FrameworkInventory.IsSkillName(parts[1]),$"Invalid skill folder name at {path}.");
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
        var assignments = skills.ToDictionary(skill => skill.Name,skill => skill.Module,StringComparer.Ordinal);
        var modules = origin.Modules.OrderBy(pair => pair.Key,StringComparer.Ordinal).ToDictionary(pair => pair.Key,
            pair => new Module(pair.Value.Requires,skills.Where(skill => skill.Module == pair.Key).Select(skill => skill.Name).ToArray()),
            StringComparer.Ordinal);
        var catalogue = new Catalog(version,FrameworkInventory.Version,Bundle.Supported,modules);
        var payload = new Dictionary<string,byte[]>(StringComparer.Ordinal)
        {
            ["catalog.json"] = FrameworkInventory.EncodeDocument(catalogue)
        };
        foreach (var path in paths.Where(path => path is not (FrameworkInventory.DraftMarker or "catalog.json")))
            payload.Add(path,NormalizeDraftFile(Read(Folder,path) ?? throw new IOException($"The draft file disappeared: {path}.")));

        var guidance = FrameworkInventory.Guidance(modules);
        var entries = payload.OrderBy(item => item.Key,StringComparer.Ordinal).Select(item =>
        {
            var hash = Hash(item.Value);
            return guidance.TryGetValue(item.Key,out var guide) ? guide with { Sha256 = hash } :
                FrameworkInventory.SkillFile(item.Key,assignments,hash);
        }).ToArray();
        var manifest = new Manifest(FrameworkInventory.Version,version,Bundle.Supported,modules,entries,[]);
        var bundle = Bundle.Assemble(manifest,payload);
        // Each module can be installed with its dependencies alone. Validate both
        // client layouts for those selections as well as the core-only layout.
        _ = AdapterLayout.For(bundle,[],[..CodingTools.Supported]);
        foreach (var option in bundle.Options) _ = AdapterLayout.For(bundle,[option],[..CodingTools.Supported]);
        var before = origin.Files.ToDictionary(entry => entry.Source,StringComparer.Ordinal);
        var after = entries.ToDictionary(entry => entry.Source,StringComparer.Ordinal);
        var differences = before.Keys.Union(after.Keys,StringComparer.Ordinal).Where(path => path != "catalog.json")
            .Order(StringComparer.Ordinal).Where(path => before.GetValueOrDefault(path) != after.GetValueOrDefault(path))
            .Select(path => new DraftChange(path,!before.ContainsKey(path) ? Change.Add : !after.ContainsKey(path) ? Change.Retire : Change.Update))
            .ToImmutableArray();
        return new(this,bundle,[..skills],differences);
    }

    private static byte[] NormalizeDraftFile(byte[] bytes) => Utf8.GetBytes(Utf8.GetString(bytes).TrimStart('\uFEFF').ReplaceLineEndings("\n"));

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
            Require(draft.Review(Version).Identity == Identity,"The draft changed after review. Review it again before saving.");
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
