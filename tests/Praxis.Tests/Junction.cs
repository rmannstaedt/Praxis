using Microsoft.Win32.SafeHandles;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Praxis.Tests;

// A directory symbolic link needs a user privilege on some Windows hosts.
// Use a mount point to exercise the ordinary-user junction case.
internal static class Junction
{
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
    private static extern SafeFileHandle CreateFileW(string path,uint access,uint share,
        IntPtr attributes,uint disposition,uint flags,IntPtr template);

    [DllImport("kernel32.dll",SetLastError=true)]
    private static extern bool DeviceIoControl(SafeFileHandle file,uint operation,byte[] buffer,
        int length,IntPtr output,int size,out int returned,IntPtr overlapped);

    internal static void Create(string path,string target)
    {
        Directory.CreateDirectory(path);
        using var file = CreateFileW(path,0x40000000,0,IntPtr.Zero,3,0x02200000,IntPtr.Zero);
        if (file.IsInvalid) throw new Win32Exception();
        var substitute = Encoding.Unicode.GetBytes(@"\??\" + Path.GetFullPath(target));
        using var data = new MemoryStream();
        using var writer = new BinaryWriter(data);
        writer.Write(0xa0000003u); // IO_REPARSE_TAG_MOUNT_POINT
        writer.Write(checked((ushort)(substitute.Length + 12)));
        writer.Write((ushort)0);
        writer.Write((ushort)0);
        writer.Write((ushort)substitute.Length);
        writer.Write((ushort)(substitute.Length+2));
        writer.Write((ushort)0);
        writer.Write(substitute);
        writer.Write(0);
        if (!DeviceIoControl(file,0x900a4,data.ToArray(),(int)data.Length,IntPtr.Zero,0,out _,IntPtr.Zero))
            throw new Win32Exception();
    }
}
