using Microsoft.Win32.SafeHandles;
using System.ComponentModel;
using System.Runtime.InteropServices;
using static Praxis.Engine.Storage;

namespace Praxis.Engine;

// A lock travels with the source. The physical project directory identifies local history.
internal sealed record Checkout(string Id, string Destination, string Project, ulong Volume)
{
    internal string? Legacy { get; init; }
    internal bool Retiring { get; init; }
    internal string History => Retiring ? Destination : Legacy ?? Destination;
    internal string Token => Hash(Encode(new { Id, History = Destination }));
    internal string WriterName => $@"Global\Praxis.Manager.History.v2.{Volume:X16}";

    private const string Store = ".praxis-history/v2";
    private static string Slot(FileIdentity directory) => Store + "/" + Hash(Encode(directory));
    internal static string DirectoryKey(string root) => Hash(Encode(Identity(root)));
    internal static bool SameVolume(string a,string b) => Identity(a).Volume == Identity(b).Volume;
    internal static string FileSystemKey(SafeFileHandle file,string path) => Hash(Encode(Identity(file,path)));

    // Keep an existing legacy directory from being renamed or replaced during setup repair.
    internal static SafeFileHandle HoldDirectory(string path)
    {
        var full = Path.GetFullPath(path);
        if (full.Length >= 248 && !full.StartsWith(@"\\?\",StringComparison.Ordinal))
            full = full.StartsWith(@"\\",StringComparison.Ordinal) ? @"\\?\UNC\" + full[2..] : @"\\?\" + full;
        var handle = CreateFileW(full,0,FileShare.ReadWrite,IntPtr.Zero,FileMode.Open,0x02200000,IntPtr.Zero);
        if (!handle.IsInvalid) return handle;
        var error = Marshal.GetLastWin32Error();
        handle.Dispose();
        throw new IOException($"Cannot reserve {path} for legacy repair.",new Win32Exception(error));
    }

    internal static string PayloadFileKey(string path)
    {
        using var file = File.OpenHandle(path,FileMode.Open,FileAccess.Read,FileShare.Read);
        return FileSystemKey(file,path);
    }

    internal static bool HasPending(string root) => PendingInScope(root)(root);

    // A pending operation may have removed every on-disk marker. Check only
    // the exact private slots of candidates at or below this boundary.
    internal static Func<string,bool> PendingInScope(string root)
    {
        var index = HistoryLocation.Index(root);
        var legacyIndex = HistoryLocation.FormerIndex(root);
        var parents = new List<string>();
        for (var dir = Directory.GetParent(root); dir != null; dir = dir.Parent)
            if (Exists(Resolve(dir.FullName,Store))) parents.Add(dir.FullName);
        return candidate =>
        {
            if (parents.Count == 0 && !Exists(index) && (legacyIndex == null || !Exists(legacyIndex))) return false;
            var pending = DirectoryKey(candidate) + "/pending.json";
            return Exists(Resolve(index,pending)) || legacyIndex != null && Exists(Resolve(legacyIndex,pending)) ||
                parents.Any(parent => Exists(Resolve(parent,Store + "/" + pending)));
        };
    }

    internal static Checkout Inspect(string root,CancellationToken cancellation = default)
    {
        cancellation.ThrowIfCancellationRequested();
        var directory = Identity(root);
        // Keep the existing directory-addressed history slot, independently of Git.
        string slot = Slot(directory);
        var ancestors = new List<DirectoryInfo>();
        int established = -1;
        int firstSafe = 0;
        for (var dir = new DirectoryInfo(root); dir != null; dir = dir.Parent)
        {
            cancellation.ThrowIfCancellationRequested();
            if (dir.Name.Equals(".praxis-history",StringComparison.OrdinalIgnoreCase))
                throw new IOException("A project cannot be a private history directory or its descendant.");
            if (dir.FullName == root) continue;
            var legacy = Resolve(dir.FullName,".praxis-history");
            if (Exists(legacy) && (!Directory.Exists(legacy) || Exists(Path.Combine(legacy,".git"))))
                throw new IOException($"Invalid legacy history directory at {legacy}.");
            if (Exists(Resolve(dir.FullName,Store)))
            {
                if (Exists(Resolve(dir.FullName,slot)))
                {
                    if (established >= 0)
                        throw new IOException("Multiple private history locations. Reconcile this checkout first.");
                    established = ancestors.Count;
                }
                // A manual parent's only lock may be parked during update, rollback or recovery.
                // Its pending journal reserves the same boundary until the transaction finishes.
                for (int i = ancestors.Count - 1; i >= firstSafe; --i)
                {
                    cancellation.ThrowIfCancellationRequested();
                    string pending = Slot(Identity(ancestors[i].FullName)) + "/pending.json";
                    if (!Exists(Resolve(dir.FullName,pending))) continue;
                    firstSafe = i + 1;
                    break;
                }
            }
            ancestors.Add(dir);
            if (Exists(Path.Combine(dir.FullName,LockPath)) ||
                Exists(Path.Combine(dir.FullName,ProfilePath)) || Projects.HasProjectFile(dir))
                firstSafe = ancestors.Count;
        }

        if (established >= 0 && established < firstSafe)
            throw new IOException($"Existing private history is now inside a project. Restore the original boundary at {ancestors[firstSafe-1].FullName}.");
        string id = LegacyId(directory,null);
        var key = Path.GetFileName(slot);
        var destination = Resolve(HistoryLocation.Index(root),key);
        HistoryLocation.Validate(root,destination);
        var checkout = new Checkout(id,destination,root,directory.Volume);
        var formerIndex = HistoryLocation.FormerIndex(root);
        var former = formerIndex == null ? null : Resolve(formerIndex,key);
        bool hasFormer = former != null && Exists(former);
        if (established < 0 && !hasFormer) return checkout;
        Require(established < 0 || !hasFormer,"Multiple private history locations. Reconcile this checkout first.");
        string? parent = established < 0 ? null : ancestors[established].FullName;
        var history = parent == null ? former! : Resolve(parent,slot);
        if (parent == null) HistoryLocation.Validate(root,history);
        else HistoryLocation.CheckDirectories(history,parent);
        bool retiring = Exists(destination);
        if (retiring) HistoryMigration.CheckRetirement(history,destination);
        return checkout with { Legacy = history, Retiring = retiring };
    }

    // Prior releases included the nearest Git marker's physical identity in the checkout ID.
    // Consult it only when proving an old record. Preserve the proof once a matching operation
    // has been validated under the writer reservation, so later Git changes are immaterial.
    internal const string LegacyIdentityRecord = "legacy-checkout.json";
    // The exact pre-1.9.10 identity inputs, not an arbitrary alias.
    private sealed record LegacyIdentity(string Project,FileIdentity Directory,FileIdentity Repository);
    private static string LegacyId(FileIdentity directory,FileIdentity? repository) => Hash(Encode(new { directory,repository }));

    private LegacyIdentity? ObserveLegacy()
    {
        try
        {
            for (var dir = new DirectoryInfo(Project); dir != null; dir = dir.Parent)
            {
                var marker = Path.Combine(dir.FullName,".git");
                if (Exists(marker)) return new(Project,Identity(Project),Identity(marker));
            }
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException) { }
        return null;
    }

    private LegacyIdentity? SavedLegacy(string history)
    {
        var bytes = Read(history,LegacyIdentityRecord);
        if (bytes == null) return null;
        var saved = Decode<LegacyIdentity>(bytes);
        Require(saved.Project.Equals(Project,StringComparison.OrdinalIgnoreCase) && saved.Directory == Identity(Project),
            $"Legacy history identity does not match the physical project directory. Check {history}.");
        return saved;
    }

    internal IEnumerable<string> KnownIds(string? history = null)
    {
        yield return Id;
        if ((SavedLegacy(history ?? History) ?? (history != null && history != History ? SavedLegacy(History) : null)) is { } saved)
            yield return LegacyId(saved.Directory,saved.Repository);
        else if (ObserveLegacy() is { } observed) yield return LegacyId(observed.Directory,observed.Repository);
    }

    internal bool Accepts(string id,string? history = null) => KnownIds(history).Contains(id,StringComparer.Ordinal);

    internal void RememberLegacy(string id)
    {
        if (id == Id) return;
        if (SavedLegacy(History) is { } saved)
        {
            Require(LegacyId(saved.Directory,saved.Repository) == id,"Legacy history identity differs from the original proven checkout.");
            return;
        }
        var observed = ObserveLegacy();
        Require(observed != null && LegacyId(observed.Directory,observed.Repository) == id,
            "Cannot prove the original legacy checkout identity. Preserve its history for reconciliation.");
        ProjectTransfer.CreateCopy(Resolve(History,LegacyIdentityRecord),Encode(observed));
    }

    internal void VerifyLegacyRecord(string history) => _ = SavedLegacy(history);

    // A manually selected folder might have had no detectable marker when a child was adopted.
    // Refuse to enclose a store, including one below an intermediate unmarked directory.
    internal static void CheckHistoryBoundary(string root)
    {
        var options = new EnumerationOptions
        {
            RecurseSubdirectories = true, IgnoreInaccessible = false,
            AttributesToSkip = FileAttributes.ReparsePoint, MatchCasing = MatchCasing.CaseInsensitive
        };
        var conflict = Directory.EnumerateDirectories(root,".praxis-history",options).FirstOrDefault();
        if (conflict != null)
            throw new IOException($"Publishing the project lock would enclose private history at {conflict}. Reconcile that location first.");
    }

    internal static bool Exists(string path)
    {
        try
        {
            Require(!File.GetAttributes(path).HasFlag(FileAttributes.ReparsePoint),$"Linked project boundary at {path}.");
            return true;
        }
        catch (FileNotFoundException) { return false; }
        catch (DirectoryNotFoundException) { return false; }
    }

    // Combines volume and file identifiers to recognise a replaced checkout at the same path.
    [StructLayout(LayoutKind.Sequential)]
    private readonly record struct FileIdentity(ulong Volume, ulong Low, ulong High);

    private static FileIdentity Identity(string path)
    {
        // Metadata-only handle, shared with readers, writers and renames. FILE_ID_INFO is volume-local.
        var full = Path.GetFullPath(path);
        if (full.Length >= 248 && !full.StartsWith(@"\\?\",StringComparison.Ordinal))
            full = full.StartsWith(@"\\",StringComparison.Ordinal) ? @"\\?\UNC\" + full[2..] : @"\\?\" + full;
        using var handle = CreateFileW(full,0,FileShare.ReadWrite | FileShare.Delete,IntPtr.Zero,
            FileMode.Open,0x02000000,IntPtr.Zero);
        return Identity(handle,path);
    }

    private static FileIdentity Identity(SafeFileHandle handle,string path)
    {
        if (handle.IsInvalid || !GetFileInformationByHandleEx(handle,18,out var id,24))
            throw new IOException($"Cannot establish checkout identity for {path}.",
                new Win32Exception(Marshal.GetLastWin32Error()));
        Require(id.Low != 0 || id.High != 0,"Stable checkout identity is unavailable.");
        return id;
    }

    [DllImport("kernel32.dll",CharSet=CharSet.Unicode,ExactSpelling=true,SetLastError=true)]
    private static extern SafeFileHandle CreateFileW(string path,int access,FileShare share,IntPtr security,
        FileMode disposition,int flags,IntPtr template);

    [DllImport("kernel32.dll",SetLastError=true)]
    private static extern bool GetFileInformationByHandleEx(SafeFileHandle file,int infoClass,
        out FileIdentity id,int size);
}
