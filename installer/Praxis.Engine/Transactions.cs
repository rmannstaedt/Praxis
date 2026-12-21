using static Praxis.Engine.Storage;

namespace Praxis.Engine;

public record Outcome(string Project, bool Succeeded, string Detail);

public sealed partial class Manager
{
    // Private to each project path and on the same volume. No journal enters the worktree.
    internal static string History(string root)
    {
        var parent = Path.GetDirectoryName(root)!;
        return Resolve(parent, ".praxis-history/" + Hash(Utf8.GetBytes(root.ToUpperInvariant())));
    }

    static string JournalFile(string root, bool pending) => Resolve(History(root),pending ? "pending.json" : "previous.json");
    static string Slot(string root, Journal journal, Image image, string suffix) =>
        Resolve(History(root), $"{journal.Id}-{Hash(Utf8.GetBytes(image.Path))}.{suffix}");
    enum Restoration { AlreadyRestored, ParkPublished, RestoreOriginal, Conflict }

    static Restoration RecoveryState(string root, Journal journal, Image image, byte[]? actual)
    {
        var original = Digest(image.Before);
        var current = Digest(actual);
        if (current == original) return Restoration.AlreadyRestored;
        var backup = Read(History(root),Path.GetFileName(Slot(root,journal,image,"old")));
        if (Digest(backup) != original) return Restoration.Conflict;
        var incoming = Digest(image.After);
        var staged = Read(History(root),Path.GetFileName(Slot(root,journal,image,"new")));
        if (incoming != null && staged == null && current == incoming) return Restoration.ParkPublished;
        if (current == null && Digest(staged) == incoming) return Restoration.RestoreOriginal;
        return Restoration.Conflict;
    }

    static Journal? LoadJournal(string root, bool pending) => ReadJournal(root,pending ? "pending.json" : "previous.json");

    static Journal ReadArchive(string root,string id)
    {
        Require(Guid.TryParseExact(id,"N",out _),"Invalid rollback history link.");
        var archive = ReadJournal(root,$"archive-{id}.json");
        Require(archive?.Id == id && archive.History?.RolledBack != true,"Missing or inconsistent archived installation.");
        return archive!;
    }

    static bool WithinNestedProject(string root,string relative)
    {
        var directory = Path.GetDirectoryName(Resolve(root,relative))!;
        return Projects.InsideNestedRepository(root,directory);
    }

    static bool MatchesInstalledLock(Journal journal,byte[]? installedLock) =>
        installedLock != null && TextHash(journal.Images[^1].After) == TextHash(installedLock);

    static Journal? PreviousInstallation(string root,Journal journal)
    {
        var installedLock = journal.Images[^1].Before;
        if (installedLock == null || journal.History?.PreviousId is not { } id) return null;
        var previous = ReadArchive(root,id);
        if (!IsForwardInstallation(previous)) return null;
        Require(MatchesInstalledLock(previous,installedLock),
            "The previous archive does not match the starting installation.");
        return previous;
    }

    static Journal? UndoJournal(string root,byte[]? installedLock)
    {
        if (installedLock == null) return null;
        var latest = LoadJournal(root,false);
        if (latest == null || !MatchesInstalledLock(latest,installedLock)) return null;
        if (latest.History is { RolledBack:true } link)
        {
            if (link.PreviousId == null) return null;
            var previous = ReadArchive(root,link.PreviousId);
            if (!IsForwardInstallation(previous)) return null;
            Require(MatchesInstalledLock(previous,installedLock),
                "The linked archive does not match the installed lock.");
            return previous;
        }
        return IsForwardInstallation(latest) ? latest : null;
    }

    static bool IsForwardInstallation(Journal journal)
    {
        var after = ReadPin(journal.Images[^1].After);
        if (after == null) return false;
        if (journal.History is { } history) return !history.RolledBack;
        // Old journals have no direction flag. A first install and a strictly
        // newer version establish forward history. A downgrade or same-version
        // record can be an old rollback and must not become an earlier release.
        var before = ReadPin(journal.Images[^1].Before);
        return before == null || Bundle.CompareVersions(after.FrameworkVersion,before.FrameworkVersion) > 0;
    }

    static Journal? ReadJournal(string root,string name)
    {
        var bytes = Read(History(root),name);
        if (bytes == null) return null;
        var envelope = Decode<Envelope>(bytes);
        var journal = envelope.Transaction;
        Require(Hash(Encode(journal)) == envelope.Checksum &&
            root.Equals(journal.Project,StringComparison.OrdinalIgnoreCase) && Guid.TryParseExact(journal.Id,"N",out _) &&
            journal.Images.Length > 0 && journal.Images[^1].Path == LockPath, "Unrecognised project history.");
        if (journal.History?.PreviousId is { } parent)
            Require(Guid.TryParseExact(parent,"N",out _) && parent != journal.Id,"Invalid rollback history link.");
        var before = ReadPin(journal.Images[^1].Before);
        var after = ReadPin(journal.Images[^1].After);
        var legacy = LegacySkills.Validate(journal,before == null,after == null);
        var allowed = Bundle.Owners.Keys.Where(p => before?.Files.ContainsKey(p) == true || after?.Files.ContainsKey(p) == true)
            .ToHashSet(StringComparer.Ordinal);
        allowed.UnionWith(legacy);
        if (legacy.Count != 0) allowed.Add(LegacySkills.GuidancePath);
        var unique = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { LockPath };
        foreach (var image in journal.Images[..^1])
        {
            Require(unique.Add(image.Path) && allowed.Remove(image.Path), $"Unexpected rollback entry {image.Path}.");
            if (image.Path == LegacySkills.GuidancePath) continue;
            VerifySide(before,image.Before,image.Path);
            VerifySide(after,image.After,image.Path);
        }
        Require(allowed.Count == 0, "Incomplete project history.");
        return journal;

        void VerifySide(Pin? pin,byte[]? content,string path)
        {
            if (pin == null && legacy.Contains(path)) return;
            Require(TextHash(content) == pin?.Files.GetValueOrDefault(path),
                $"Archived bytes disagree with the lock for {path}.");
        }
    }

    static void Archive(string root,Journal previous)
    {
        var file = $"archive-{previous.Id}.json";
        var bytes = Encode(new Envelope(Hash(Encode(previous)),previous));
        var existing = Read(History(root),file);
        if (existing != null)
        {
            Check(existing,bytes,file);
            return;
        }
        var staging = Resolve(History(root),Guid.NewGuid().ToString("N") + ".json");
        Create(staging,bytes);
        File.Move(staging,Resolve(History(root),file));
    }

    internal Preview Refresh(Preview preview) => preview.Operation switch
    {
        Operation.Rollback => Undo(preview.Project),
        Operation.Recover => Undo(preview.Project,true),
        _ => Plan(preview.Project,preview.Requested)
    };

    static void Check(byte[]? actual, byte[]? expected, string path) =>
        Require(Digest(actual) == Digest(expected), $"Changed outside Praxis. Check {path}.");

    // A rename never overwrites a concurrent arrival. If the bytes moved were
    // different from the preview, return them immediately and stop publication.
    static void MoveChecked(string source, string destination, byte[] expected)
    {
        File.Move(source,destination);
        try { Check(File.ReadAllBytes(destination),expected,source); }
        catch
        {
            if (!File.Exists(source)) File.Move(destination,source);
            throw;
        }
    }

    public void Apply(Preview preview) => Execute(preview);

    internal void Execute(Preview preview, Action<string,int>? checkpoint = null)
    {
        var root = Root(preview.Project);
        Require(preview.CanApply, "Preview has conflicts or nothing to apply.");
        if (preview.Operation is Operation.Install or Operation.Update) Kit.Recheck();
        var current = Refresh(preview);
        Require(current.Id == preview.Id, "The preview is stale. Review the project again.");
        var history = History(root);
        Directory.CreateDirectory(history);
        using var writer = new FileStream(Resolve(History(root),"writer"),FileMode.OpenOrCreate,FileAccess.Write,FileShare.None);
        current = Refresh(preview);
        Require(current.Id == preview.Id, "The preview is stale. Review the project again.");
        if (current.Operation == Operation.Recover)
        {
            Restore(root,LoadJournal(root,true)!);
            return;
        }

        // Keep the earlier transaction before advancing the history. An interrupted
        // operation leaves the current history and its previous installation intact.
        var previous = UndoJournal(root,Read(root,LockPath));
        var rollingBack = current.Operation == Operation.Rollback;
        var previousId = rollingBack ? PreviousInstallation(root,previous!)?.Id : previous?.Id;
        if (!rollingBack && previous != null) Archive(root,previous);
        var journal = new Journal(root,Guid.NewGuid().ToString("N"),current.Images,current.LegacyPaths,
            new HistoryLink(previousId,rollingBack));
        var pending = JournalFile(root,true);
        var draft = Resolve(history,journal.Id + ".json");
        bool begun = false;
        try
        {
            foreach (var image in journal.Images.Where(i => Digest(i.Before) != Digest(i.After) && i.After != null))
                Create(Slot(root,journal,image,"new"),image.After!);
            Create(draft,Encode(new Envelope(Hash(Encode(journal)),journal)));
            File.Move(draft,pending);
            begun = true;
            for (int i=0; i<journal.Images.Length; ++i)
            {
                var image = journal.Images[i];
                checkpoint?.Invoke("before",i);
                Require(!WithinNestedProject(root,image.Path),$"The destination now belongs to a nested Git project. {image.Path}");
                Check(Read(root,image.Path),image.Before,image.Path);
                if (Digest(image.Before) == Digest(image.After)) continue;
                if (image.Before != null)
                    MoveChecked(Resolve(root,image.Path),Slot(root,journal,image,"old"),image.Before);
                checkpoint?.Invoke("parked",i);
                if (image.After != null)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(Resolve(root,image.Path))!);
                    MoveChecked(Slot(root,journal,image,"new"),Resolve(root,image.Path),image.After);
                }
                checkpoint?.Invoke("published",i);
            }
            foreach (var image in journal.Images) Check(Read(root,image.Path),image.After,image.Path);
            Require(Digest(Read(root,ProfilePath)) == current.ProfileHash, "Project settings changed during apply.");
            File.Move(pending,JournalFile(root,false),true);
        }
        catch (Exception e) when (e is not InterruptedWrite)
        {
            if (begun)
            {
                try { Restore(root,journal); }
                catch (Exception restore)
                {
                    throw new IOException($"{e.Message} Recovery pending. {restore.Message}",e);
                }
            }
            else Cleanup(root,journal);
            throw;
        }
        Cleanup(root,journal);
    }

    // Explicit recovery preflights every path in Undo. Recheck each path as it moves.
    // Automatic recovery can still unwind unaffected changes while leaving conflicts pending.
    static void Restore(string root, Journal journal)
    {
        List<string> errors = [];
        foreach (var image in journal.Images.Reverse())
        {
            if (Digest(image.Before) == Digest(image.After)) continue;
            try
            {
                var path = Resolve(root,image.Path);
                Require(!WithinNestedProject(root,image.Path),$"The destination now belongs to a nested Git project. {image.Path}");
                var staged = Slot(root,journal,image,"new");
                var backup = Slot(root,journal,image,"old");
                var action = RecoveryState(root,journal,image,Read(root,image.Path));
                if (action == Restoration.AlreadyRestored) continue;
                Require(action != Restoration.Conflict,$"Missing or changed recovery data for {image.Path}.");
                if (action == Restoration.ParkPublished) MoveChecked(path,staged,image.After!);
                if (image.Before != null)
                    MoveChecked(backup,Resolve(root,image.Path),image.Before);
            }
            catch (Exception e) { errors.Add(e.Message); }
        }
        if (errors.Count != 0) throw new IOException(string.Join(Environment.NewLine,errors));
        File.Delete(JournalFile(root,true));
        Cleanup(root,journal);
    }

    static void Cleanup(string root, Journal journal)
    {
        foreach (var image in journal.Images)
        foreach (var (suffix,bytes) in new[] { ("old",image.Before),("new",image.After) })
        {
            if (bytes == null) continue;
            try
            {
                var path = Slot(root,journal,image,suffix);
                if (File.Exists(path) && Digest(File.ReadAllBytes(path)) == Digest(bytes)) File.Delete(path);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    public Outcome[] ApplyBatch(IReadOnlyList<Preview> plans)
    {
        Require(plans.Select(p => p.Project).Distinct(StringComparer.OrdinalIgnoreCase).Count() == plans.Count,
            "The same project was selected twice.");
        List<Outcome> results = [];
        foreach (var plan in plans)
        {
            try
            {
                Apply(plan);
                string detail = plan.Operation switch
                {
                    Operation.Recover => "Recovered the state before the interruption.",
                    Operation.Rollback when plan.LegacyFileCount > 0 => "Restored the original engineering skills and guidance.",
                    Operation.Rollback when plan.Target != null => $"Restored {plan.Target}.",
                    _ when plan.Target == null => "Installation removed.",
                    _ => $"Applied {plan.Target}."
                };
                results.Add(new(plan.Project,true,detail));
            }
            catch (Exception error) { results.Add(new(plan.Project,false,error.Message)); }
        }
        return results.ToArray();
    }
}

// Fault injection stops before the normal exception handler, just as a process exit would.
internal sealed class InterruptedWrite : Exception;
