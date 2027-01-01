using System.Text.Json;
using static Praxis.Engine.Storage;

namespace Praxis.Engine;

// Coordinates checkout writes with an assessment while the volume writer is held.
internal sealed record AssessmentHold(int SchemaVersion,string CheckoutId,Guid SessionId,string Client,string Name,bool Cleaned)
{
    private const string Record = "assessment-hold.json";
    private const int LegacyLimit = 128 * 1024;
    private const string Held = "Finish or cancel the prepared framework assessment before applying to this project.";

    internal static string DefaultStore => Path.Combine(ManagerProfile.Directory(ManagerProfile.Local),"assessments");
    internal static string? FormerStore =>
        ManagerProfile.FindFormerData(ManagerProfile.Local,"assessments");

    internal string SkillDirectory => (Client == CodingTools.Codex ? AdapterLayout.CodexPrefix : AdapterLayout.ClaudePrefix) + Name;
    internal string StageDirectory => SkillDirectory[..SkillDirectory.LastIndexOf('/')] + $"/.assessment-{SessionId:N}";

    internal static void RequireAvailable(Checkout checkout,string project) =>
        Require(ReadHold(checkout) is not { Cleaned: false } && ReadDefaultRegistration(checkout,project) == null,Held);

    internal static void Begin(Checkout checkout,Guid id,string client,string name)
    {
        var current = ReadHold(checkout);
        Require(current == null || current.Cleaned || current.SessionId == id,Held);
        var record = new AssessmentHold(1,checkout.Id,id,client,name,false);
        Validate(record,checkout,checkout.History);
        if (current == record) return;
        Require(current == null || current.Cleaned,Held);
        Save(checkout,record,replace:current != null);
    }

    internal static void MarkCleaned(Checkout checkout,Guid id)
    {
        if (ReadHold(checkout) is not { } current) return;
        Require(current.SessionId == id,Held);
        if (!current.Cleaned) Save(checkout,current with { Cleaned = true },replace:true);
    }

    internal static void RequireOwner(Checkout checkout,Guid id)
    {
        Require(ReadHold(checkout) is not { } current || current.SessionId == id,Held);
    }

    internal static void ForgetCleaned(Checkout checkout,Guid id,bool finishInterruptedCleanup = false)
    {
        var current = ReadHold(checkout);
        if (current != null)
        {
            Require(current.Cleaned && current.SessionId == id,Held);
            File.Delete(Resolve(checkout.History,Record));
        }
        else if (!finishInterruptedCleanup) return;
        // Stop at the history container. Never remove the user's Manager data directory.
        var slot = new DirectoryInfo(checkout.History);
        if (slot.Exists) File.Delete(StagingPath(checkout,id));
        foreach (var directory in new[] { slot,slot.Parent!,slot.Parent!.Parent! })
        {
            if (!directory.Exists) continue;
            if (Directory.EnumerateFileSystemEntries(Root(directory.FullName)).Any()) break;
            directory.Delete(recursive:false);
        }
    }

    internal static void Admit(Preview preview,string? legacyStore = null)
    {
        var hold = ReadHold(preview.Checkout);
        if (hold is not { Cleaned: false }) hold = legacyStore == null ? ReadDefaultRegistration(preview.Checkout,preview.Project) :
            ReadLegacy(preview.Checkout,preview.Project,legacyStore);
        if (hold == null) return;
        Require(preview.Operation == Operation.Recover,Held);
        var issue = RecoveryIssue(preview,hold.SkillDirectory,hold.StageDirectory);
        Require(issue == null,issue!);
    }

    private static AssessmentHold? ReadDefaultRegistration(Checkout checkout,string project)
    {
        var current = ReadLegacy(checkout,project,DefaultStore);
        var former = FormerStore is { } location ? ReadLegacy(checkout,project,location) : null;
        Require(current == null || former == null,"Multiple active framework assessments. Reconcile this project first.");
        return current ?? former;
    }

    internal static string? RecoveryIssue(Preview preview,string skill,string stage) =>
        preview.Images.Any(image => Overlaps(image.Path,skill) || Overlaps(image.Path,stage))
            ? "Recovery would change the prepared framework assessment. Finish or cancel the assessment before recovering this project." : null;

    private static bool Overlaps(string path,string directory) => path.Equals(directory,StringComparison.OrdinalIgnoreCase) ||
        path.StartsWith(directory + "/",StringComparison.OrdinalIgnoreCase) || directory.StartsWith(path + "/",StringComparison.OrdinalIgnoreCase);

    private static AssessmentHold? ReadHold(Checkout checkout)
    {
        var path = Resolve(checkout.History,Record);
        return ReadRecord(path,4096,bytes =>
        {
            var hold = Decode<AssessmentHold>(bytes);
            Validate(hold,checkout,path);
            return hold;
        });
    }

    // Older Manager releases keep the active record in one per-user location. Inspect only the
    // exact slot for this checkout, without opening workspace preferences or the generated reports.
    internal static AssessmentHold? ReadLegacy(Checkout checkout,string project,string root)
    {
        Require(Path.IsPathFullyQualified(root),"Cannot locate the private Praxis assessment folder for this Windows user.");
        var records = RegistrationSlots(checkout,project,root).Select(ReadSlot).OfType<AssessmentHold>().ToArray();
        Require(records.Length <= 1,"Multiple active framework assessments. Reconcile this project first.");
        return records.SingleOrDefault();

        AssessmentHold? ReadSlot(string id)
        {
            var path = Resolve(root,$"{id}/active.json");
            return ReadRecord(path,LegacyLimit,bytes =>
            {
                using var document = JsonDocument.Parse(bytes,new JsonDocumentOptions { AllowDuplicateProperties = false });
                var data = document.RootElement;
                Require(data.GetProperty("project").GetString()?.Equals(project,StringComparison.OrdinalIgnoreCase) == true,
                    $"The assessment belongs to a different project location. Check {path}.");
                var hold = new AssessmentHold(1,data.GetProperty("checkoutId").GetString()!,data.GetProperty("id").GetGuid(),
                    data.GetProperty("client").GetString()!,data.GetProperty("name").GetString()!,false);
                Require(hold.CheckoutId == id,$"Assessment identity differs from its slot. Check {path}.");
                Validate(hold,checkout,path);
                return hold;
            });
        }
    }

    // Older registrations are addressed by their former composite ID, not their physical
    // directory. Detect an unmatched registration at this same project path without adopting it.
    internal static string[] RegistrationSlots(Checkout checkout,string project,string root)
    {
        var ids = checkout.KnownIds().Distinct(StringComparer.Ordinal).ToArray();
        if (!Directory.Exists(root)) return ids;
        foreach (var directory in new DirectoryInfo(Root(root)).EnumerateDirectories())
        {
            if (!IsHash(directory.Name) || ids.Contains(directory.Name,StringComparer.Ordinal) ||
                directory.Attributes.HasFlag(FileAttributes.ReparsePoint)) continue;
            var path = Path.Combine(directory.FullName,"active.json");
            bool matches;
            try
            {
                path = Resolve(directory.FullName,"active.json");
                var bytes = AdoptionEvidence.ReadBounded(path,LegacyLimit);
                if (bytes == null) continue;
                using var document = JsonDocument.Parse(bytes,new JsonDocumentOptions { AllowDuplicateProperties = false });
                matches = document.RootElement.TryGetProperty("project",out var owner) && owner.GetString()?.Equals(project,StringComparison.OrdinalIgnoreCase) == true;
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException or JsonException or InvalidOperationException)
            {
                System.Diagnostics.Trace.TraceWarning($"Cannot inspect an unrelated assessment registration at {path}: {error.Message}");
                continue;
            }
            if (matches)
                throw new InvalidDataException($"Cannot establish the original checkout identity of the prepared assessment. Preserve {path} for reconciliation.");
        }
        return ids;
    }

    private static T? ReadRecord<T>(string path,int limit,Func<byte[],T> read) where T : class
    {
        try { return AdoptionEvidence.ReadBounded(path,limit) is { } bytes ? read(bytes) : null; }
        catch (Exception error) when (error is JsonException or KeyNotFoundException or InvalidOperationException or FormatException or
            IOException or UnauthorizedAccessException or InvalidDataException)
        {
            throw new InvalidDataException($"Cannot verify the prepared framework assessment. Check {path}. {error.Message}",error);
        }
    }

    private static void Validate(AssessmentHold hold,Checkout checkout,string path) =>
        Require(hold.SchemaVersion == 1 && checkout.Accepts(hold.CheckoutId) && hold.SessionId != Guid.Empty &&
            CodingTools.Supported.Contains(hold.Client) && KitInventory.IsSkillName(hold.Name) &&
            hold.Name.StartsWith("praxis-framework-adoption",StringComparison.Ordinal),$"Invalid framework assessment hold in {path}.");

    private static void Save(Checkout checkout,AssessmentHold record,bool replace)
    {
        HistoryAccess.Prepare(checkout.History);
        // This path is reserved to the registered session. Replace an uncommitted staging file on retry.
        var next = StagingPath(checkout,record.SessionId);
        File.Delete(next);
        Create(next,Encode(record));
        try { File.Move(next,Resolve(checkout.History,Record),replace); }
        finally { File.Delete(next); }
    }

    private static string StagingPath(Checkout checkout,Guid id) => Resolve(checkout.History,$"assessment-{id:N}.new");
}
