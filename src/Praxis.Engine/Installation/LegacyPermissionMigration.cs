using static Praxis.Engine.Storage;
using System.Security.AccessControl;
using System.Text.Json;

namespace Praxis.Engine;

// Collects per-object outcomes without turning a failed legacy repair into an installation failure.
internal sealed class LegacyPermissionReport(Func<string,bool> repairDirectory,Func<string,byte[],bool> repairFile,Action<string>? log = null)
{
    internal List<string> Repaired { get; } = [];
    internal List<string> Warnings { get; } = [];
    internal HashSet<string> VisitedProjects { get; } = new(StringComparer.OrdinalIgnoreCase);
    // The setup-only executable supplies the effects. The normal engine contains no ACL setter.
    internal bool RepairDirectory(string path) => repairDirectory(path);
    internal bool RepairFile(string path,byte[] bytes) => repairFile(path,bytes);

    internal void Warn(string message)
    {
        Warnings.Add(message);
        log?.Invoke($"Left unchanged or incomplete: {message}");
    }

    internal void Try(string path,Func<bool> repair)
    {
        try { if (repair()) { Repaired.Add(path); log?.Invoke($"Repaired: {path}"); } }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException or
            System.Security.SecurityException or System.ComponentModel.Win32Exception or InvalidOperationException or
            System.Text.Json.JsonException or ArgumentException or NotSupportedException or KeyNotFoundException or FormatException)
        { Warn($"{path}: {error.Message}"); }
    }
}

// Repairs only old Praxis-owned directories and files whose creation is proved by verified history.
public sealed partial class Manager
{
    internal static void RepairLegacyProjectPermissions(string folder,LegacyPermissionReport report,string? isolatedRoot = null)
    {
        report.Try(folder,() =>
        {
            var root = Root(RepairTarget(folder,isolatedRoot));
            if (!report.VisitedProjects.Add(root)) return false;
            var checkout = Checkout.Inspect(root);
            using var reservation = new Mutex(false,checkout.WriterName);
            WaitForWriter(reservation,CancellationToken.None);
            try
            {
                Require(Checkout.Inspect(root) == checkout,"The project changed before legacy repair.");
                RepairReserved(root,checkout,report);
            }
            finally { reservation.ReleaseMutex(); }
            return false;
        });
    }

    private static void RepairReserved(string root,Checkout checkout,LegacyPermissionReport report)
    {
        if (checkout.Retiring || LoadJournal(root,true) != null)
        {
            report.Warn($"{root}: Interrupted Praxis operation or history migration. Existing permissions were left unchanged until recovery.");
            return;
        }
        var installed = Read(root,LockPath);
        var latest = ReadJournal(root,"previous.json",observed:checkout);
        // Private history may remain after the framework has been removed. Treat it
        // separately from the project payload and never inspect another checkout's slot.
        if (latest != null) RepairHistory(checkout.History,root,latest,report);
        if (installed == null) return;
        var pin = Pin.Read(installed)!;
        var history = ReadInstalledHistory(root,installed,observed:checkout);
        if (history.Adoption == null || latest == null)
        {
            report.Warn($"{root}: No matching original installation history. Existing project permissions were left unchanged.");
            return;
        }

        // Walk from the validated current record backwards. A path is eligible only if it
        // originated as a new framework-owned file, not a restored user file or an existing file.
        var created = new HashSet<string>(StringComparer.Ordinal);
        var decided = new HashSet<string>(StringComparer.Ordinal);
        var current = new Dictionary<string,byte[]?>(StringComparer.Ordinal);
        for (Journal entry = latest;;)
        {
            foreach (var image in entry.Images)
            {
                current.TryAdd(image.Path,image.After);
                if (decided.Contains(image.Path)) continue;
                if (image.After == null || image.RestoreAccess != null) { decided.Add(image.Path); continue; }
                // An older replacement is also evidence if its recorded original ACL
                // was ordinary inherited access, not an explicit user restriction.
                if (image.Before != null && !WasInherited(image.BeforeAccess)) continue;
                decided.Add(image.Path);
                if (image.RestoreAccess == null && (image.Path == LockPath || pin.Files.ContainsKey(image.Path) ||
                        image.Path == LegacySkills.GuidancePath && image.Before == null))
                    created.Add(image.Path);
            }
            if (entry.PreviousId is not { } id) break;
            entry = ReadArchive(root,id,null,checkout,CancellationToken.None);
        }
        foreach (var relative in created)
        {
            string path = Resolve(root,relative);
            report.Try(path,() =>
            {
                Require(!WithinNestedProject(root,relative),$"The destination belongs to another installation. Check {path}.");
                var bytes = Read(root,relative);
                Require(bytes != null && current.TryGetValue(relative,out var expected) && expected != null &&
                    bytes.AsSpan().SequenceEqual(expected) && (relative == LockPath ? Digest(bytes) == Digest(installed) :
                    relative == LegacySkills.GuidancePath || TextHash(bytes) == pin.Files[relative]),
                    $"The installed bytes differ from the verified legacy journal or receipt. Check {path}.");
                return report.RepairFile(path,bytes!);
            });
        }
    }

    private static bool WasInherited(string? descriptor)
    {
        if (string.IsNullOrEmpty(descriptor)) return false;
        var acl = new RawSecurityDescriptor(descriptor);
        return !acl.ControlFlags.HasFlag(ControlFlags.DiscretionaryAclProtected) && acl.DiscretionaryAcl != null &&
            acl.DiscretionaryAcl.Cast<GenericAce>().All(ace => ace.AceFlags.HasFlag(AceFlags.Inherited));
    }

    private static string RepairTarget(string folder,string? isolatedRoot)
    {
        Require(Path.IsPathFullyQualified(folder),"Unrecognised legacy project location.");
        var full = Path.TrimEndingDirectorySeparator(Path.GetFullPath(folder));
        if (isolatedRoot != null) Require(full.StartsWith(isolatedRoot + Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase),
            "The isolated setup trial cannot repair a project outside its fixture.");
        return full;
    }

    private static void RepairHistory(string slot,string project,Journal latest,LegacyPermissionReport report)
    {
        report.Try(slot,() =>
        {
            var allowed = new HashSet<string>(StringComparer.Ordinal) { "previous.json","writer" };
            for (var entry = latest; entry.PreviousId is { } id;)
            {
                Require(allowed.Add($"archive-{id}.json"),"A legacy history link repeats.");
                entry = ReadArchive(project,id,slot,null,CancellationToken.None);
            }
            Require(HistoryMigration.Names(slot).All(allowed.Contains),
                $"Unexpected or interrupted history material. Left legacy folder unchanged: {slot}.");
            using var writer = new FileStream(Resolve(slot,"writer"),FileMode.Open,FileAccess.Read,FileShare.Read);
            Require(writer.Length == 0,"Unrecognised history writer record.");
            return report.RepairDirectory(slot);
        });
    }

    // The setup process examines only the two exact stores formerly created by Manager.
    // History envelopes identify projects even if their rows were removed from the workspace.
    internal static void RepairLegacyProfilePermissions(string managerData,LegacyPermissionReport report,string? isolatedRoot = null)
    {
        if (!Directory.Exists(managerData)) return;
        managerData = Root(managerData);
        var history = Resolve(managerData,"History/v3");
        var projects = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        ForDirectories(history,name => IsHash(name) || name.EndsWith(".copying",StringComparison.Ordinal) && IsHash(name[..^8]),slot =>
        {
            report.Try(slot,() =>
            {
                var bytes = Read(slot,"previous.json");
                if (bytes == null || slot.EndsWith(".copying",StringComparison.Ordinal))
                    return WarnIfProtected(slot,"Incomplete or unrecognised legacy history folder.");
                var record = Decode<Envelope>(bytes);
                Require(Hash(Encode(record.Transaction)) == record.Checksum && Path.IsPathFullyQualified(record.Transaction.Project),
                    $"Unrecognised history. Preserve {slot} for reconciliation.");
                var target = RepairTarget(record.Transaction.Project,isolatedRoot);
                if (!Directory.Exists(target)) return WarnIfProtected(slot,"The original project is unavailable; legacy folder ownership could not be verified.");
                var checkout = Checkout.Inspect(Root(target));
                Require(checkout.History.Equals(slot,StringComparison.OrdinalIgnoreCase),"The recorded history does not belong to this physical project.");
                projects.Add(target);
                return false;
            });
        });
        foreach (var project in projects) RepairLegacyProjectPermissions(project,report,isolatedRoot);

        // Assessment folders are repaired only if their specific session evidence can be verified.
        var assessments = Resolve(managerData,"assessments");
        ForDirectories(assessments,IsHash,folder => RepairAssessmentFolder(folder,report));

        static bool WarnIfProtected(string path,string reason)
        {
            Require(!new DirectoryInfo(path).GetAccessControl().AreAccessRulesProtected,$"{reason} Left {path} unchanged.");
            return false;
        }
        void ForDirectories(string root,Func<string,bool> accepts,Action<string> visit)
        {
            if (!Directory.Exists(root)) return;
            report.Try(root,() =>
            {
                foreach (var directory in new DirectoryInfo(Root(root)).EnumerateDirectories())
                {
                    if (!accepts(directory.Name)) continue;
                    report.Try(directory.FullName,() =>
                    {
                        visit(Resolve(root,directory.Name));
                        return false;
                    });
                }
                return false;
            });
        }
    }

    private static void RepairAssessmentFolder(string folder,LegacyPermissionReport report)
    {
        var sessions = new List<string>();
        bool verified = false;
        report.Try(folder,() =>
        {
            // An active or interrupted assessment remains available for its normal recovery.
            Require(!File.Exists(Resolve(folder,"active.json")),"An active assessment requires reconciliation first.");
            foreach (var item in new DirectoryInfo(Root(folder)).EnumerateFileSystemInfos())
            {
                Require(item is DirectoryInfo && !item.Attributes.HasFlag(FileAttributes.ReparsePoint) &&
                    Guid.TryParseExact(item.Name,"N",out _),$"Unrecognised assessment entry: {item.FullName}.");
                VerifyAssessmentOutput(item.FullName,Guid.ParseExact(item.Name,"N"));
                sessions.Add(item.FullName);
            }
            Require(sessions.Count > 0,"No original assessment evidence remains.");
            var repaired = report.RepairDirectory(folder);
            verified = true;
            return repaired;
        });
        if (verified)
            foreach (var session in sessions) report.Try(session,() => report.RepairDirectory(session));
    }

    private static void VerifyAssessmentOutput(string folder,Guid id)
    {
        var evidence = Decode<AdoptionEvidence>(Read(folder,"reviewed.json") ?? throw new InvalidDataException("Missing original assessment evidence."));
        using var inventory = JsonDocument.Parse(Read(folder,"assessment.json") ?? throw new InvalidDataException("Missing assessment inventory."));
        var record = inventory.RootElement;
        Require(record.GetProperty("schemaVersion").GetInt32() == 1 && record.GetProperty("assessmentId").GetGuid() == id &&
            record.GetProperty("preview").GetString() == evidence.PreviewId && IsHash(evidence.PreviewId),"Unrecognised assessment inventory.");
        var documents = record.GetProperty("documents");
        Require(documents.GetArrayLength() == evidence.Documents.Length,"Assessment evidence differs from its inventory.");
        var allowed = new HashSet<string>(StringComparer.Ordinal) { "reviewed.json","assessment.json","report.json" };
        if (Read(folder,"report.json") is { } reportBytes)
        {
            using var report = JsonDocument.Parse(reportBytes);
            Require(report.RootElement.GetProperty("schemaVersion").GetInt32() == 1 &&
                report.RootElement.GetProperty("assessmentId").GetGuid() == id,"Unrecognised assessment report.");
        }
        for (int i = 0; i < evidence.Documents.Length; i++)
        {
            var source = evidence.Documents[i];
            var entry = documents[i];
            Require(entry.GetProperty("path").GetString() == source.Path,"Unrecognised assessment document.");
            CheckCopy("before",source.Before,i,entry);
            CheckCopy("after",source.After,i,entry);
        }
        Require(HistoryMigration.Names(folder).All(allowed.Contains),"Unexpected assessment material was left unchanged.");

        void CheckCopy(string side,byte[]? expected,int index,JsonElement entry)
        {
            var name = entry.GetProperty(side).GetString();
            if (expected == null) { Require(name == null,"Unexpected assessment copy."); return; }
            Require(name == $"{index:D3}-{side}.txt" && Read(folder,name) is { } bytes && bytes.AsSpan().SequenceEqual(expected),
                "An assessment file differs from its original evidence.");
            allowed.Add(name!);
        }
    }
}
