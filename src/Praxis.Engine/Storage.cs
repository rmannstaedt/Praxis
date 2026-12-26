using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Praxis.Engine;

// Centralises strict encoding, file identity and guarded I/O so planning and recovery agree on stored bytes.
internal static class Storage
{
    internal const string LockPath = ".agents/framework.lock.json";
    internal const string ProfilePath = ".agents/framework.json";
    internal static readonly UTF8Encoding Utf8 = new(false, true);
    static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        AllowDuplicateProperties = false,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
        WriteIndented = true,
        NewLine = "\n"
    };
    public static byte[] Encode<T>(T value) => JsonSerializer.SerializeToUtf8Bytes(value, Options);
    // Reject unknown or duplicate members and missing required values before trusting durable state.
    public static T Decode<T>(byte[] bytes) =>
        JsonSerializer.Deserialize<T>(Normalize(bytes), Options) ?? throw new InvalidDataException("Empty JSON document.");
    // Canonicalise a text payload for comparison. Keep the original bytes for exact restoration.
    public static byte[] Normalize(byte[] bytes) =>
        Utf8.GetBytes(Utf8.GetString(bytes).TrimStart('\uFEFF').Replace("\r\n", "\n"));
    public static string Hash(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes));
    public static string? Digest(byte[]? bytes) => bytes == null ? null : Hash(bytes);
    public static string? TextHash(byte[]? bytes) => bytes == null ? null : Hash(Normalize(bytes));
    public static bool IsHash(string? value) => value is { Length: 64 } && value.All(char.IsAsciiHexDigitUpper);

    // Require an existing non-root directory and reject links in its ancestry before resolving project files.
    public static string Root(string folder)
    {
        string full = Path.TrimEndingDirectorySeparator(Path.GetFullPath(folder));
        if (!Directory.Exists(full) || Directory.GetParent(full) is null)
            throw new IOException($"Choose an existing project folder, not a drive root. {folder}");
        for (var dir = new DirectoryInfo(full); dir != null; dir = dir.Parent)
            CheckLink(dir.FullName);
        return full;
    }

    static void CheckLink(string path)
    {
        try
        {
            if (File.GetAttributes(path).HasFlag(FileAttributes.ReparsePoint))
                throw new IOException($"Links and junctions are excluded. {path}");
        }
        catch (FileNotFoundException) { }
        catch (DirectoryNotFoundException) { }
    }

    // Validate each slash-separated component and reject existing links, even when the leaf is still missing.
    public static string Resolve(string root, string relative)
    {
        CheckLink(root);
        var path = root;
        foreach (var part in relative.Split('/'))
        {
            if (!IsFileComponent(part))
                throw new InvalidDataException($"Unsupported path {relative}.");
            path = Path.Combine(path, part);
            CheckLink(path);
        }
        return path;
    }

    internal static bool IsFileComponent(string part) =>
        part.Length != 0 && !part.EndsWith('.') && !part.EndsWith(' ') &&
        !part.Any(c => c is '/' or '\\' || char.IsControl(c) || "<>:\"|?*".Contains(c)) &&
        !IsDeviceName(part.Split('.')[0].TrimEnd().ToUpperInvariant());

    private static bool IsDeviceName(string name) =>
        name is "CON" or "PRN" or "AUX" or "NUL" or "CONIN$" or "CONOUT$" ||
        (name.Length == 4 && (name.StartsWith("COM",StringComparison.Ordinal) ||
                              name.StartsWith("LPT",StringComparison.Ordinal)) &&
         "0123456789¹²³".Contains(name[3]));

    // Only a missing file or directory yields null. Access failures must block the caller's decision.
    public static byte[]? Read(string root,string relative) => ReadCancellable(root,relative,CancellationToken.None);

    internal static byte[]? ReadCancellable(string root,string relative,CancellationToken cancellation)
    {
        var path = Resolve(root, relative);
        try
        {
            if (!cancellation.CanBeCanceled) return File.ReadAllBytes(path);
            cancellation.ThrowIfCancellationRequested();
            using var stream = File.OpenRead(path);
            var bytes = new byte[stream.Length];
            for (int offset = 0; offset < bytes.Length;)
            {
                cancellation.ThrowIfCancellationRequested();
                var length = Math.Min(65536,bytes.Length - offset);
                stream.ReadExactly(bytes.AsSpan(offset,length));
                offset += length;
            }
            return bytes;
        }
        catch (FileNotFoundException) { return null; }
        catch (DirectoryNotFoundException) { return null; }
    }

    // Use exclusive creation and flush to disk so a concurrent file is never silently replaced.
    public static void Create(string path, byte[] bytes)
    {
        using var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        file.Write(bytes);
        file.Flush(true);
    }

    public static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidDataException(message);
    }
}
