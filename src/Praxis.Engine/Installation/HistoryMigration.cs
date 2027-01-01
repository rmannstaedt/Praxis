using static Praxis.Engine.Storage;

namespace Praxis.Engine;

// Compares complete, flat private slots. A partial copy is never a readable history.
internal static class HistoryMigration
{
    internal const string Receipt = "migration.json";

    // Bind cleanup to both physical directories and the exact records verified before promotion.
    private static byte[] Evidence(string source,string destination) => Encode(new
    {
        Source = Checkout.DirectoryKey(source), Destination = Checkout.DirectoryKey(destination),
        Files = Names(destination).Where(n => n != Receipt)
            .Select(name => new { Name = name, Digest = Hash(File.ReadAllBytes(Resolve(destination,name))) })
    });

    internal static string[] Names(string directory)
    {
        var files = new List<string>();
        foreach (var entry in new DirectoryInfo(Root(directory)).EnumerateFileSystemInfos())
        {
            Require(entry is FileInfo && !entry.Attributes.HasFlag(FileAttributes.ReparsePoint) &&
                IsFileComponent(entry.Name),$"Unexpected private history entry. Check {entry.FullName}.");
            files.Add(entry.Name);
        }
        return files.Order(StringComparer.Ordinal).ToArray();
    }

    internal static void Record(string source,string stage)
    {
        var path = Resolve(stage,Receipt);
        if (!Checkout.Exists(path)) ProjectTransfer.CreateCopy(path,Evidence(source,stage));
        CheckRetirement(source,stage,complete:true);
    }

    internal static void CheckRetirement(string source,string destination,bool complete = false)
    {
        var expected = Names(destination).Where(name => name != Receipt).ToArray();
        var remaining = Names(source);
        if (Read(destination,Receipt) is not { } receipt || !receipt.AsSpan().SequenceEqual(Evidence(source,destination)) ||
            complete && !remaining.SequenceEqual(expected) || remaining.Except(expected).Any() ||
            remaining.Any(name => !File.ReadAllBytes(Resolve(source,name)).AsSpan().SequenceEqual(File.ReadAllBytes(Resolve(destination,name)))))
            throw new IOException("Multiple private history locations disagree. Reconcile this checkout first.");
    }

    // Only the verified slot is retired. Another checkout or an unfamiliar file stops cleanup.
    internal static void Retire(string source,string destination,Action<string>? checkpoint)
    {
        CheckRetirement(source,destination);
        var receipt = Evidence(source,destination);
        foreach (var name in Names(source))
        {
            var path = Resolve(source,name);
            ProjectTransfer.RemoveMatching(path,File.ReadAllBytes(Resolve(destination,name)));
            checkpoint?.Invoke("retired-" + name);
        }
        // A new arrival must leave the receipt in place so the operator can reconcile and retry.
        CheckRetirement(source,destination);
        Directory.Delete(source,recursive:false);
        ProjectTransfer.RemoveMatching(Resolve(destination,Receipt),receipt);
        var directory = Directory.GetParent(source)!;
        for (int level = 0; level < 2 && !directory.EnumerateFileSystemInfos().Any(); level++)
        {
            directory.Delete(recursive:false);
            directory = directory.Parent!;
        }
    }
}

// Migrates only the selected checkout while its volume writer is held.
public sealed partial class Manager
{
    /// <summary>Moves the specified checkout's verified legacy history into this user's profile.</summary>
    /// <remarks>The source must be the exact legacy slot of an installed checkout. This does not apply
    /// a framework change. Recover interrupted work and finish active assessments first.</remarks>
    public static string MigrateHistory(string folder,string expectedSource)
    {
        var root = Root(folder);
        var source = Root(expectedSource);
        var checkout = Checkout.Inspect(root);
        Require(source.Equals(checkout.Legacy,StringComparison.OrdinalIgnoreCase),"The selected legacy history does not belong to this checkout.");
        using var reservation = new Mutex(false,checkout.WriterName);
        WaitForWriter(reservation,CancellationToken.None);
        try
        {
            AssessmentHold.RequireAvailable(checkout,root);
            Require(Pin.Read(Read(root,LockPath)) != null,"Praxis is not installed in this checkout.");
            return MigrateReserved(root,checkout).History;
        }
        finally { reservation.ReleaseMutex(); }
    }

    // Keep using the authoritative source when a move fails before promotion.
    internal static Checkout MigrateForOperation(string root,Checkout checkout,out string? warning)
    {
        warning = null;
        try { return MigrateReserved(root,checkout); }
        catch (Exception error) when (!checkout.Retiring &&
            (error is IOException or UnauthorizedAccessException || DamagedRecord(error)) && Checkout.Inspect(root) == checkout)
        {
            warning = $"Praxis kept the history in {checkout.History}. It could not move it to the new location. {error.Message}";
            return checkout;
        }
    }

    internal static Checkout MigrateReserved(string root,Checkout checkout,Action<string>? checkpoint = null)
    {
        if (checkout.Legacy is not { } source) return checkout;
        Require(Checkout.Inspect(root) == checkout,"The checkout changed before history migration.");
        var destination = checkout.Destination;
        var stage = destination + ".copying";
        HistoryAccess.Prepare(source);
        using (var writer = checkout.Retiring && !Checkout.Exists(Resolve(source,"writer")) ? null :
            new FileStream(Resolve(source,"writer"),FileMode.Open,FileAccess.Read,FileShare.Read))
        {
            Require(writer == null || writer.Length == 0,"Unexpected private writer contents.");
            var installed = Read(root,LockPath);
            if (!checkout.Retiring)
            {
                var legacyId = Verify(source);
                if (legacyId != null) checkout.RememberLegacy(legacyId);
                Resolve(Path.GetDirectoryName(stage)!,Path.GetFileName(stage));
                HistoryAccess.Prepare(stage);
                var files = HistoryMigration.Names(source);
                Require(!HistoryMigration.Names(stage).Except(files.Append(HistoryMigration.Receipt)).Any(),"Unexpected files in the migration staging folder.");
                foreach (var name in files)
                {
                    var bytes = File.ReadAllBytes(Resolve(source,name));
                    var path = Resolve(stage,name);
                    if (Checkout.Exists(path))
                        Check(File.ReadAllBytes(path),bytes,path);
                    else ProjectTransfer.CreateCopy(path,bytes);
                    checkpoint?.Invoke(name);
                }
                Verify(stage);
                HistoryMigration.Record(source,stage);
                Require(Checkout.Inspect(root) == checkout,"The checkout changed during history migration.");
                Check(Read(root,LockPath),installed,LockPath);
                Directory.Move(stage,destination);
                checkpoint?.Invoke("copied");
            }
            HistoryAccess.Prepare(destination);
            Verify(destination);
            Require(Checkout.Inspect(root) == (checkout with { Retiring = true }),"The checkout changed during history migration.");
            Check(Read(root,LockPath),installed,LockPath);

            string? Verify(string folder)
            {
                string? legacyId = null;
                Require(Read(folder,"pending.json") == null,"Recover the interrupted operation before moving history.");
                Require(Read(folder,"assessment-hold.json") == null,"Finish the assessment before moving history.");
                foreach (var name in HistoryMigration.Names(folder))
                {
                    if (name is "writer" or "previous.json") continue;
                    if (name == Checkout.LegacyIdentityRecord) { checkout.VerifyLegacyRecord(folder); continue; }
                    if (name == HistoryMigration.Receipt && folder != source) continue;
                    if (name.StartsWith("unverified-",StringComparison.Ordinal) && name.EndsWith(".json",StringComparison.Ordinal) &&
                        IsHash(name[11..^5])) continue;
                    if (name.StartsWith("archive-",StringComparison.Ordinal) && name.EndsWith(".json",StringComparison.Ordinal) &&
                        Guid.TryParseExact(name[8..^5],"N",out _))
                    {
                        // Copy the raw bytes of damaged archives as evidence without using them to establish ownership.
                        Journal? record = null;
                        try { record = ReadJournal(root,name,folder,checkout); }
                        catch (Exception error) when (DamagedRecord(error)) { }
                        if (record?.Id == name[8..^5]) Observe(record);
                    }
                    else Require(name.StartsWith("guidance-reviewed-",StringComparison.Ordinal) &&
                        name.EndsWith(".txt",StringComparison.Ordinal) && Guid.TryParseExact(name[18..^4],"N",out _) &&
                        GuidanceBackup.IsBackup(Utf8.GetString(Read(folder,name)!)),$"Unrecognised history file. Check {name}.");
                }
                var records = ReadInstalledHistory(root,installed,folder,checkout);
                if (records.Latest != null) Observe(records.Latest);
                return legacyId;

                void Observe(Journal record)
                {
                    if (record.CheckoutId == checkout.Id) return;
                    Require(legacyId == null || legacyId == record.CheckoutId,"Legacy history contains different checkout identities.");
                    legacyId = record.CheckoutId;
                }
            }
        }
        HistoryMigration.Retire(source,destination,checkpoint);
        var result = Checkout.Inspect(root);
        Require(result == (checkout with { Legacy = null,Retiring = false }),"Verify the migrated history before continuing.");
        return result;
    }
}
