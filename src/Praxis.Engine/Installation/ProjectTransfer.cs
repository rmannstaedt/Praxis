using Microsoft.Win32.SafeHandles;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using static Praxis.Engine.Storage;

namespace Praxis.Engine;

// Copy under stable handles and retire the original only after verification. Files are created
// in their destination's permission domain on every drive layout; none receives a custom ACL.
internal static class ProjectTransfer
{
    internal static void Park(string path,string slot,byte[] expected,string? access,bool replacing = false)
    {
        using var source = OpenChecked(path,expected,replacing);
        if (slot.EndsWith(".new",StringComparison.Ordinal) && (Proof(slot) != null ||
            !Checkout.SameVolume(Path.GetDirectoryName(path)!,Path.GetDirectoryName(slot)!)))
            Require(Checkout.FileSystemKey(source.SafeFileHandle,path) == Proof(slot),
                $"The published file was replaced. Check {path}.");
        var current = ProjectFileAccess.Read(source);
        if (access != null) ProjectFileAccess.Same(access,current,path);
        if (replacing) ProjectFileAccess.Same(current,ProjectFileAccess.Inherited(Path.GetDirectoryName(path)!),path);
        if (!Checkout.Exists(slot)) CreateCopy(slot,expected,restrictions:[current]);
        using var saved = File.OpenRead(slot);
        Verify(saved,expected);
        ProjectFileAccess.NoBroaderRead(current,ProjectFileAccess.Read(saved),slot);
        SetDeletion(source,true);
    }

    internal static void Publish(string slot,string path,byte[] expected,string? currentAccess,string? originalAccess)
    {
        using var source = OpenChecked(slot,expected);
        var stage = TemporaryPath(path,slot);
        var identity = CreateCopy(stage,expected,slot,restrictions:[originalAccess == ProjectFileAccess.KeepPrivate ? ProjectFileAccess.Read(source) : originalAccess],sameAs:currentAccess);
        File.Move(stage,path);
        using var saved = File.OpenRead(path);
        Require(Checkout.FileSystemKey(saved.SafeFileHandle,path) == identity,$"File replaced during publication. Check {path}.");
        Verify(saved,expected);
        SetDeletion(source,true);
    }

    // Keep an incomplete copy delete-pending even if the process exits during the write.
    internal static string CreateCopy(string path,byte[] expected,string? slot = null,IEnumerable<string?>? restrictions = null,string? sameAs = null)
    {
        using var file = new FileInfo(path).Create(FileMode.CreateNew,FileSystemRights.Write | FileSystemRights.Delete | FileSystemRights.ReadPermissions,
            FileShare.None,4096,FileOptions.None,fileSecurity:null);
        var identity = Checkout.FileSystemKey(file.SafeFileHandle,path);
        SetDeletion(file,true);
        if (sameAs != null || restrictions != null)
        {
            var actual = ProjectFileAccess.Read(file);
            if (sameAs != null) ProjectFileAccess.Same(sameAs,actual,path);
            foreach (var restriction in restrictions ?? []) ProjectFileAccess.NoBroaderRead(restriction,actual,path);
        }
        file.Write(expected);
        file.Flush(true);
        // A crash between rename and source removal can leave two equal files. Only the
        // identity of the prepared sibling distinguishes publication from a competing arrival.
        if (slot != null) CreateCopy(ProofPath(slot),Utf8.GetBytes(identity));
        SetDeletion(file,false);
        return identity;
    }

    private static string ProofPath(string slot) =>
        Resolve(Path.GetDirectoryName(slot)!,Path.GetFileName(slot) + ".id");

    private static string? Proof(string slot) => Checkout.Exists(ProofPath(slot))
        ? Utf8.GetString(File.ReadAllBytes(ProofPath(slot))) : null;

    internal static bool Published(string path,string slot) => Checkout.PayloadFileKey(path) == Proof(slot);

    internal static bool HasProof(string slot) => Proof(slot) != null;

    internal static void ForgetProof(string slot)
    {
        var proof = Proof(slot);
        if (proof == null) return;
        Require(IsHash(proof),$"Unrecognised publication proof at {ProofPath(slot)}.");
        RemoveMatching(ProofPath(slot),Utf8.GetBytes(proof));
    }

    // A restart may find a prepared sibling that was never published. Leave foreign bytes alone.
    internal static void DiscardStage(string path,string slot,byte[]? expected)
    {
        if (expected == null) return;
        var stage = TemporaryPath(path,slot);
        if (Checkout.Exists(stage))
        {
            using var file = OpenChecked(stage,expected);
            Require(Checkout.FileSystemKey(file.SafeFileHandle,stage) == Proof(slot),
                $"Unrecognised temporary file. Check {stage}.");
            SetDeletion(file,true);
        }
        if (slot.EndsWith(".old",StringComparison.Ordinal)) ForgetProof(slot);
    }

    internal static void RemoveMatching(string path,byte[] expected)
    {
        using var file = OpenChecked(path,expected);
        SetDeletion(file,true);
    }

    private static string TemporaryPath(string path,string slot) =>
        Resolve(Path.GetDirectoryName(path)!,$".praxis-{Path.GetFileName(slot)}.tmp");

    internal static string? CheckReplacement(string path,byte[] expected,string access)
    {
        bool preserveFile = !ProjectFileAccess.Equivalent(access,ProjectFileAccess.Inherited(Path.GetDirectoryName(path)!));
        using var file = preserveFile ? OpenExistingForWrite(path,expected) : OpenChecked(path,expected,write:true);
        ProjectFileAccess.Same(access,ProjectFileAccess.Read(file),path);
        if (preserveFile) RequireSingleLink(file);
        return preserveFile ? Checkout.FileSystemKey(file.SafeFileHandle,path) : null;
    }

    // Older Praxis releases could leave protected files in an ordinary directory.
    // Updating the existing object through its permitted write handle preserves every
    // permission instead of replacing that object with a differently inherited one.
    internal static void WriteExisting(string path,string originalSlot,string stagedSlot,byte[] before,byte[] after,
        string identity,string? access,string? originalAccess,bool restoring = false,Action? saved = null)
    {
        using var file = OpenExistingForWrite(path,before);
        Require(Checkout.FileSystemKey(file.SafeFileHandle,path) == identity,$"The existing file was replaced. Check {path}.");
        RequireSingleLink(file);
        var current = ProjectFileAccess.Read(file);
        if (access != null) ProjectFileAccess.Same(access,current,path);
        ProjectFileAccess.NoBroaderRead(originalAccess,current,path);
        if (!restoring)
        {
            if (!Checkout.Exists(originalSlot)) CreateCopy(originalSlot,before,restrictions:[current]);
            using var backup = File.OpenRead(originalSlot);
            Verify(backup,before);
            ProjectFileAccess.NoBroaderRead(current,ProjectFileAccess.Read(backup),originalSlot);
        }
        using (var staged = File.OpenRead(stagedSlot)) Verify(staged,after);
        saved?.Invoke();
        RequireSingleLink(file);
        file.Position = 0;
        file.Write(after);
        file.SetLength(after.Length);
        file.Flush(true);
        file.Position = 0;
        Verify(file,after);
    }

    private static FileStream OpenExistingForWrite(string path,byte[] expected)
    {
        var file = new FileInfo(path).Create(FileMode.Open,FileSystemRights.Read | FileSystemRights.WriteData,
            FileShare.Read,4096,FileOptions.None,fileSecurity:null);
        try { Verify(file,expected); return file; }
        catch { file.Dispose(); throw; }
    }

    internal static void RequireSingleLink(FileStream file)
    {
        if (!GetFileInformationByHandleEx(file.SafeFileHandle,1,out var information,Marshal.SizeOf<FileStandardInfo>()))
            throw new IOException($"Cannot establish link count for {file.Name}.",new Win32Exception(Marshal.GetLastWin32Error()));
        Require(information.NumberOfLinks == 1,$"The existing file has another hard link. Reconcile {file.Name} before writing it.");
    }

    // FILE_STANDARD_INFO supplies the link count of the actual open file object.
    [StructLayout(LayoutKind.Sequential)]
    private readonly record struct FileStandardInfo(long AllocationSize,long EndOfFile,uint NumberOfLinks,byte DeletePending,byte Directory);

    [DllImport("kernel32.dll",SetLastError=true)]
    private static extern bool GetFileInformationByHandleEx(SafeFileHandle file,int infoClass,out FileStandardInfo information,int size);

    private static FileStream OpenChecked(string path,byte[] expected,bool write = false)
    {
        var file = new FileInfo(path).Create(FileMode.Open,FileSystemRights.Read | FileSystemRights.Delete |
            (write ? FileSystemRights.WriteData : 0),
            FileShare.Read,4096,FileOptions.None,fileSecurity:null);
        try { Verify(file,expected); return file; }
        catch { file.Dispose(); throw; }
    }

    private static void Verify(FileStream file,byte[] expected)
    {
        Require(file.Length == expected.Length,$"Unexpected file length. Check {file.Name}.");
        var bytes = new byte[expected.Length];
        file.ReadExactly(bytes);
        Require(bytes.AsSpan().SequenceEqual(expected),$"Changed outside Praxis. Check {file.Name}.");
    }

    private static void SetDeletion(FileStream file,bool pending)
    {
        const int fileDispositionInfo = 4;
        byte delete = pending ? (byte)1 : (byte)0;
        if (!SetFileInformationByHandle(file.SafeFileHandle,fileDispositionInfo,ref delete,1))
            throw new IOException($"Could not change deletion state for {file.Name}.",new Win32Exception(Marshal.GetLastWin32Error()));
    }

    [DllImport("kernel32.dll",SetLastError=true)]
    private static extern bool SetFileInformationByHandle(SafeFileHandle file,int infoClass,ref byte disposition,int size);
}
