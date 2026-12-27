using Microsoft.Win32.SafeHandles;
using System.ComponentModel;
using System.Runtime.InteropServices;
using static Praxis.Engine.Storage;

namespace Praxis.Engine;

// A lock travels with the source. Directory and repository file IDs belong to one local checkout.
internal sealed record Checkout(string Id, string History, string? Revision, ulong Volume)
{
    internal string Token => Hash(Encode(new { Id, History, Revision }));
    internal string WriterName => $@"Global\Praxis.Manager.History.v2.{Volume:X16}";

    private const string Store = ".praxis-history/v2";
    private static string Slot(FileIdentity directory) => Store + "/" + Hash(Encode(directory));
    internal static string DirectoryKey(string root) => Hash(Encode(Identity(root)));
    internal static string FileSystemKey(SafeFileHandle file,string path) => Hash(Encode(Identity(file,path)));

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
        var parents = new List<string>();
        for (var dir = Directory.GetParent(root); dir != null; dir = dir.Parent)
            if (Exists(Resolve(dir.FullName,Store))) parents.Add(dir.FullName);
        return candidate =>
        {
            if (parents.Count == 0) return false;
            var pending = Slot(Identity(candidate)) + "/pending.json";
            return parents.Any(parent => Exists(Resolve(parent,pending)));
        };
    }

    internal static Checkout Inspect(string root,CancellationToken cancellation = default)
    {
        cancellation.ThrowIfCancellationRequested();
        var directory = Identity(root);
        FileIdentity? repository = null;
        string? revision = null;
        // The address stays discoverable even if a containing Git marker changes.
        // The journal still requires the complete checkout ID, including that marker.
        string slot = Slot(directory);
        var ancestors = new List<DirectoryInfo>();
        int established = -1;
        int firstSafe = 0;
        for (var dir = new DirectoryInfo(root); dir != null; dir = dir.Parent)
        {
            cancellation.ThrowIfCancellationRequested();
            if (dir.Name.Equals(".praxis-history",StringComparison.OrdinalIgnoreCase))
                throw new IOException("A project cannot be a private history directory or its descendant.");
            string marker = Path.Combine(dir.FullName,".git");
            bool git = Exists(marker);
            if (git && repository == null)
            {
                repository = Identity(marker);
                revision = GitRevision.Observe(marker,cancellation);
            }
            if (dir.FullName == root) continue;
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
            if (git || Exists(Path.Combine(dir.FullName,LockPath)) ||
                Exists(Path.Combine(dir.FullName,ProfilePath)) || Projects.HasProjectFile(dir))
                firstSafe = ancestors.Count;
        }

        if (firstSafe >= ancestors.Count)
            throw new IOException("No storage outside the containing worktree.");
        if (established >= 0 && established < firstSafe)
            throw new IOException($"Existing private history is now inside a project. Restore the original boundary at {ancestors[firstSafe-1].FullName}.");
        string parent = ancestors[established >= 0 ? established : firstSafe].FullName;
        string id = Hash(Encode(new { directory, repository }));
        var history = Resolve(parent,slot);
        // An existing archive directory can itself have become a checkout or mount point.
        for (var dir = new DirectoryInfo(history); dir != null; dir = dir.Parent)
        {
            cancellation.ThrowIfCancellationRequested();
            if (Exists(dir.FullName) && !dir.Exists)
                throw new IOException($"Expected a private history directory at {dir.FullName}.");
            if (Exists(Path.Combine(dir.FullName,".git")) || Exists(Path.Combine(dir.FullName,LockPath)) ||
                Exists(Path.Combine(dir.FullName,ProfilePath)))
                throw new IOException("Private history cannot be placed inside a worktree.");
            if (dir.FullName.Equals(parent,StringComparison.OrdinalIgnoreCase)) break;
        }
        Require(Identity(parent).Volume == directory.Volume,"Private history needs the same volume as the project.");
        return new(id,history,revision,directory.Volume);
    }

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

    private static bool Exists(string path)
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
        using var handle = CreateFileW(path,0,FileShare.ReadWrite | FileShare.Delete,IntPtr.Zero,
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
