using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace Praxis.Build;

// Checks staged setup files before replacing a release to protect a working installation set.
internal static class ManagerPackage
{
    private const string Checksums = "SHA256SUMS.txt";
    private const string PreviousUserManual = "Praxis-User-Manual.pdf";
    private static readonly string[] Companions =
        ["LICENSE","YamlDotNet-LICENSE.txt","Praxis User Manual.pdf","Praxis Administrator Guide.pdf"];
    private static readonly string[] PreviousCompanions =
        ["LICENSE","YamlDotNet-LICENSE.txt",PreviousUserManual,"Praxis-Administrators-Guide.pdf"];

    // Generate setup's expected paths and hashes from the verified package payload.
    internal static void WriteFrameworkChecks(string archive,string version,string folder,string script)
    {
        KitBuilder.VerifyIndexedManifest(archive,version);
        var source = Path.Combine(archive,version);
        var expected = KitBuilder.Inventory(source).Select(path => Path.GetRelativePath(source,path)).ToHashSet(StringComparer.Ordinal);
        var actual = KitBuilder.Inventory(folder).Select(path => Path.GetRelativePath(folder,path)).ToArray();
        if (!expected.SetEquals(actual)) throw new InvalidDataException("The installed framework payload differs from the release inventory.");
        var checks = new List<string>();
        foreach (var file in actual.Order(StringComparer.Ordinal))
        {
            var bytes = File.ReadAllBytes(Path.Combine(folder,file));
            if (!bytes.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(source,file))))
                throw new InvalidDataException($"The installed framework payload differs at {file}.");
            var hash = Convert.ToHexString(SHA256.HashData(bytes));
            var escaped = file.Replace("'","''",StringComparison.Ordinal);
            checks.Add($"  if not InstalledFrameworkFileIsSafe(Root, '{escaped}', '{hash}', Reserve, Slot, Remaining) then Exit;");
        }
        File.WriteAllLines(script,checks,new System.Text.UTF8Encoding(true));
    }

    // Validate the complete staged set before switching directories and keep replacement explicit.
    public static void Publish(string stage,string destination,string setup,bool replace)
    {
        stage = Path.TrimEndingDirectorySeparator(Path.GetFullPath(stage));
        destination = Path.TrimEndingDirectorySeparator(Path.GetFullPath(destination));
        var match = Regex.Match(setup,@"\A(?:Trial-)?PraxisManager-(\d{1,4}\.\d{1,4}\.\d{1,4})-x64\.exe\z");
        if (!match.Success || Path.GetFileName(destination) != match.Groups[1].Value ||
            stage.Equals(destination,StringComparison.OrdinalIgnoreCase) ||
            Path.GetRelativePath(destination,stage).Split(Path.DirectorySeparatorChar)[0] != "..")
            throw new InvalidDataException("Expected a staged Praxis installer and its version directory.");
        bool trial = setup.StartsWith("Trial-",StringComparison.Ordinal);
        var incoming = Read(stage,setup,trial,requireTrialPayload:trial);
        var parent = Path.GetDirectoryName(destination)!;
        CheckDirectories(parent);
        Directory.CreateDirectory(parent);
        CheckDirectories(parent);
        var reservation = Path.Combine(parent,$".{Path.GetFileName(destination)}.publish");
        using var guard = new FileStream(reservation,FileMode.CreateNew,FileAccess.Write,FileShare.None,1,FileOptions.DeleteOnClose);
        var parked = destination + ".pending-replacement";
        FinishEarlierReplacement();

        if (!Directory.Exists(destination))
        {
            Directory.Move(stage,destination);
            return;
        }

        var existing = Read(destination,setup,trial,allowPreviousNames:true);
        if (existing.SequenceEqual(incoming)) return;
        if (!replace)
            throw new IOException("This version already has a verified installer. Choose a new version or explicitly replace this local package.");

        Directory.Move(destination,parked);
        try { Directory.Move(stage,destination); }
        catch
        {
            if (!Directory.Exists(destination)) Directory.Move(parked,destination);
            throw;
        }
        try { RetainPrevious(); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"The corrected installer set was published. The previous verified set is retained at {parked}. {error.Message}");
        }

        void FinishEarlierReplacement()
        {
            if (!Directory.Exists(parked)) return;
            _ = Read(parked,setup,trial,allowPreviousNames:true);
            if (!Directory.Exists(destination)) Directory.Move(parked,destination);
            else
            {
                _ = Read(destination,setup,trial,allowPreviousNames:true);
                RetainPrevious();
            }
        }

        void RetainPrevious() => Directory.Move(parked,destination + ".previous-" + Guid.NewGuid().ToString("N"));
    }

    internal static void CleanWork(string work,string version)
    {
        if (!Regex.IsMatch(version,@"\A\d{1,4}\.\d{1,4}\.\d{1,4}\z"))
            throw new ArgumentException("Expected a numeric Manager version.");
        var path = Path.TrimEndingDirectorySeparator(Path.GetFullPath(work));
        var expectedParent = Path.GetFullPath(Path.Combine("artifacts","build",version));
        if (!string.Equals(Path.GetDirectoryName(path),expectedParent,StringComparison.OrdinalIgnoreCase) ||
            !Guid.TryParseExact(Path.GetFileName(path),"N",out _))
            throw new IOException("Refusing to clean outside the package staging directory.");
        CheckDirectories(path);
        if (Directory.Exists(path)) Directory.Delete(path,recursive:true);
    }

    private static string[] Read(string directory,string setup,bool trial,bool requireTrialPayload = false,
        bool allowPreviousNames = false)
    {
        CheckDirectories(directory);
        // Prior packages must still be verifiable before replacement or recovery.
        // Staged packages always use the current names.
        var companions = allowPreviousNames && File.Exists(Path.Combine(directory,PreviousUserManual))
            ? PreviousCompanions : Companions;
        var files = companions.Prepend(setup).ToArray();
        var expected = new HashSet<string>(files,StringComparer.Ordinal) { Checksums };
        var payload = Path.Combine(directory,"app");
        if (trial && Directory.Exists(payload))
        {
            CheckDirectories(payload);
            var payloadFiles = companions.Prepend("Praxis.Manager.exe").ToArray();
            var entries = payloadFiles.ToHashSet(StringComparer.Ordinal);
            var frameworks = Path.Combine(payload,"frameworks");
            if (Directory.Exists(frameworks))
            {
                if (!KitBuilder.Inventory(frameworks).Any())
                    throw new InvalidDataException("The isolated framework payload is empty.");
                entries.Add("frameworks");
            }
            if (!entries.SetEquals(Directory.EnumerateFileSystemEntries(payload).Select(Path.GetFileName)!))
                throw new InvalidDataException("Unexpected files in the isolated installer payload.");
            foreach (var name in payloadFiles) PlainFile(Path.Combine(payload,name));
            foreach (var name in companions)
                if (!File.ReadAllBytes(Path.Combine(payload,name)).AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(directory,name))))
                    throw new InvalidDataException($"The isolated payload has different companion bytes at {name}.");
            expected.Add("app");
        }
        else if (requireTrialPayload)
            throw new InvalidDataException("The isolated installer payload is missing.");

        if (!expected.SetEquals(Directory.EnumerateFileSystemEntries(directory).Select(Path.GetFileName)!))
            throw new InvalidDataException("Unexpected or missing installer files.");
        var checksumPath = Path.Combine(directory,Checksums);
        PlainFile(checksumPath);
        var actual = files.Select(name =>
        {
            var path = Path.Combine(directory,name);
            PlainFile(path);
            using var source = File.OpenRead(path);
            return $"{Convert.ToHexString(SHA256.HashData(source))}  {name}";
        }).ToArray();
        if (!actual.SequenceEqual(File.ReadLines(checksumPath)))
            throw new InvalidDataException("The installer set does not match its checksums.");
        return actual;
    }

    private static void CheckDirectories(string directory)
    {
        for (var current = new DirectoryInfo(directory); current != null; current = current.Parent)
            if (current.Exists && current.Attributes.HasFlag(FileAttributes.ReparsePoint))
                throw new IOException($"Linked packaging directory {current.FullName}.");
    }

    private static void PlainFile(string path)
    {
        if ((File.GetAttributes(path) & (FileAttributes.ReparsePoint | FileAttributes.Directory)) != 0)
            throw new IOException($"Expected a regular package file at {path}.");
    }
}
