namespace Praxis.ClientInventory;

// Selects an isolated placement and removes only the unique scratch directory owned by this invocation.
internal static class DisposableDirectory
{
    private static readonly string[] Markers = [".git",".agents",".claude",".codex","AGENTS.md","AGENTS.override.md","CLAUDE.md","CLAUDE.local.md"];

    internal static DirectoryInfo Create(string? tempRoot,bool checkAncestors)
    {
        string path = tempRoot ?? Path.GetTempPath();
        if (!Path.IsPathFullyQualified(path)) throw new ArgumentException("The temporary base must be an absolute path.");
        string full = Path.GetFullPath(path);
        if (checkAncestors) CheckAncestors(full);
        if (tempRoot == null) return Directory.CreateTempSubdirectory("Praxis-client-inventory-");

        // The explicitly selected scratch base may be created; it is never recursively deleted.
        Directory.CreateDirectory(full);
        var owned = Path.Combine(full,"Praxis-client-inventory-" + Guid.NewGuid().ToString("N"));
        if (Exists(owned)) throw new IOException("The unique scratch directory already exists.");
        return Directory.CreateDirectory(owned);
    }

    internal static void CheckAncestors(string path)
    {
        // A redirected HOME does not prevent directory-based discovery from reaching real ancestors.
        for (DirectoryInfo? ancestor = new DirectoryInfo(path); ancestor != null; ancestor = ancestor.Parent)
        {
            if (Exists(ancestor.FullName) && File.GetAttributes(ancestor.FullName).HasFlag(FileAttributes.ReparsePoint))
                throw new IOException($"Temporary base has a reparse-point ancestor: {ancestor.FullName}. Choose --temp-root elsewhere.");
            foreach (string marker in Markers)
            {
                string candidate = Path.Combine(ancestor.FullName,marker);
                if (Exists(candidate)) throw new IOException($"Temporary base has a real discovery marker: {candidate}. Choose --temp-root elsewhere.");
            }
        }
    }

    private static bool Exists(string path)
    {
        try { File.GetAttributes(path); return true; }
        catch (FileNotFoundException) { return false; }
        catch (DirectoryNotFoundException) { return false; }
    }

    internal static void Remove(DirectoryInfo directory)
    {
        RequireOrdinaryDirectory(directory.FullName);
        // Git creates read-only loose objects on Windows. Remove just that DOS attribute from these owned
        // disposable objects before deletion. Never change ACLs, ownership, inheritance or other files.
        var project = Path.Combine(directory.FullName,"projects");
        if (Directory.Exists(project))
        {
            RequireOrdinaryDirectory(project);
            var options = new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint };
            foreach (var git in Directory.EnumerateDirectories(project,".git",options))
            {
                var objects = Path.Combine(git,"objects");
                if (!Directory.Exists(objects) || File.GetAttributes(objects).HasFlag(FileAttributes.ReparsePoint)) continue;
                foreach (var file in Directory.EnumerateFiles(objects,"*",options))
                {
                    var attributes = File.GetAttributes(file);
                    if (attributes.HasFlag(FileAttributes.ReadOnly)) File.SetAttributes(file,attributes & ~FileAttributes.ReadOnly);
                }
            }
        }
        directory.Delete(recursive:true);
        if (Exists(directory.FullName)) throw new IOException("Fixture still exists after cleanup.");
    }

    internal static void RequireOrdinaryDirectory(string path)
    {
        var attributes = File.GetAttributes(path);
        if (!attributes.HasFlag(FileAttributes.Directory) || attributes.HasFlag(FileAttributes.ReparsePoint))
            throw new IOException("Unexpected non-directory or reparse-point fixture root: " + path);
    }
}
