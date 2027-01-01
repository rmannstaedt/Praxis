using Microsoft.Win32.SafeHandles;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using static Praxis.Engine.Storage;

namespace Praxis.Engine;

// Copies under stable Windows handles and retires the original only after verifying the saved bytes.
internal static class ProjectTransfer
{
    internal static void Park(string path,string slot,byte[] expected)
    {
        using var source = OpenChecked(path,expected);
        if (slot.EndsWith(".new",StringComparison.Ordinal) && (Proof(slot) != null ||
            !Checkout.SameVolume(Path.GetDirectoryName(path)!,Path.GetDirectoryName(slot)!)))
            Require(Checkout.FileSystemKey(source.SafeFileHandle,path) == Proof(slot),
                $"The published file was replaced. Check {path}.");
        if (!Checkout.Exists(slot)) CreateCopy(slot,expected);
        using var saved = File.OpenRead(slot);
        Verify(saved,expected);
        SetDeletion(source,true);
    }

    internal static void Publish(string slot,string path,byte[] expected)
    {
        using var source = OpenChecked(slot,expected);
        var stage = TemporaryPath(path,slot);
        var identity = CreateCopy(stage,expected,slot);
        File.Move(stage,path);
        using var saved = File.OpenRead(path);
        Require(Checkout.FileSystemKey(saved.SafeFileHandle,path) == identity,$"File replaced during publication. Check {path}.");
        Verify(saved,expected);
        SetDeletion(source,true);
    }

    // Keep an incomplete copy delete-pending even if the process exits during the write.
    internal static string CreateCopy(string path,byte[] expected,string? slot = null)
    {
        using var file = new FileInfo(path).Create(FileMode.CreateNew,FileSystemRights.Write | FileSystemRights.Delete,
            FileShare.None,4096,FileOptions.None,fileSecurity:null);
        var identity = Checkout.FileSystemKey(file.SafeFileHandle,path);
        SetDeletion(file,true);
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

    // Older pending journals can require restoration on the same physical file object.
    internal static void RestoreExisting(string path,string savedSlot,byte[] published,byte[] original,string identity)
    {
        using var file = new FileInfo(path).Create(FileMode.Open,FileSystemRights.Read | FileSystemRights.WriteData,
            FileShare.Read,4096,FileOptions.None,fileSecurity:null);
        Verify(file,published);
        Require(Checkout.FileSystemKey(file.SafeFileHandle,path) == identity,$"The existing file was replaced. Check {path}.");
        RequireSingleLink(file);
        using (var saved = File.OpenRead(savedSlot)) Verify(saved,original);
        RequireSingleLink(file);
        file.Position = 0;
        file.Write(original);
        file.SetLength(original.Length);
        file.Flush(true);
        file.Position = 0;
        Verify(file,original);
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

    private static FileStream OpenChecked(string path,byte[] expected)
    {
        var file = new FileInfo(path).Create(FileMode.Open,FileSystemRights.Read | FileSystemRights.Delete,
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
