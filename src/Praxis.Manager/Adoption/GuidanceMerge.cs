using System.IO;
using Praxis.Engine;
using static Praxis.Engine.Storage;

namespace Praxis.Desktop;

// Keep the acknowledgement bound to the exact checkout, adoption and pair of documents displayed.
internal sealed record GuidanceDocuments(ProjectInfo Project,GuidanceReview Review,string Original,string Active)
{
    internal static string[] AvailableBackups(string folder)
    {
        try
        {
            return Directory.EnumerateFiles(folder,"AGENTS.bak*").Select(Path.GetFileName).OfType<string>()
                .Where(GuidanceBackup.IsBackup).Order(StringComparer.Ordinal).ToArray();
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException) { return []; }
    }

    internal static (string Active,string Backup) CompareBackup(Manager manager,ProjectInfo expected,string filename)
    {
        var current = manager.Inspect(expected.Root);
        Require(current.CheckoutToken != null && current.CheckoutToken == expected.CheckoutToken && current.LockHash == expected.LockHash,
            "The checkout changed. Rescan the project.");
        Require(GuidanceBackup.IsBackup(filename),"Choose an AGENTS.bak file in the project folder.");
        var backup = Read(current.Root,filename) ?? throw new IOException("The selected backup is missing. Choose another backup.");
        var active = Read(current.Root,LegacySkills.GuidancePath);
        return (active == null ? "" : Utf8.GetString(active),Utf8.GetString(backup));
    }

    internal static GuidanceDocuments Open(Manager manager,ProjectInfo expected)
    {
        var current = manager.Inspect(expected.Root);
        var review = current.PendingGuidance ?? throw new IOException("No pending guidance review. Rescan the project.");
        Require(expected.PendingGuidance == review && current.CheckoutToken == expected.CheckoutToken &&
            current.LockHash == expected.LockHash,"The installation changed. Rescan the project.");
        var saved = Read(current.Root,review.Backup);
        Require(Digest(saved) == review.OriginalHash,$"{review.Backup} is missing or changed. Check the original backup before merging.");
        var active = Read(current.Root,LegacySkills.GuidancePath) ?? throw new IOException("AGENTS.md is missing.");
        return new(current,review,Utf8.GetString(saved!),Utf8.GetString(active));
    }

    internal void Verify(Manager manager)
    {
        var latest = Open(manager,Project);
        Require(latest.Active == Active && latest.Original == Original,"The instructions changed. Refresh both files before continuing.");
        Require(latest.Project.Conflict == null,latest.Project.Conflict ?? "Reconcile the project instructions first.");
    }
}

// A merge needs the two live documents, not a pre-installation inventory or a JSON report.
internal sealed partial class AssessmentStore
{
    internal AssessmentSession PrepareMerge(Manager manager,GuidanceDocuments pair,string client)
    {
        var project = pair.Project;
        var checkout = Checkout.Inspect(project.Root);
        return Reserve(checkout,() =>
        {
            pair.Verify(manager);
            Require(project.InstalledTools.Contains(client),"Choose an installed coding tool.");
            var existing = Resume(project.Root,checkout);
            if (existing != null)
            {
                Require(existing.Merge == pair.Review && existing.Client == client,
                    "Finish or cancel the existing temporary skill first.");
                _ = ReadPreparedSkill(existing);
                return existing;
            }
            Require(!Checkout.HasPending(project.Root),"Recover the interrupted framework change before preparing the merge.");
            AssessmentHold.RequireAvailable(checkout,project.Root);
            var name = FindName(project.Root,project.InstalledSkills,client);
            var session = new AssessmentSession(Guid.NewGuid(),project.Root,checkout.Id,client,name,"",[])
                { Merge = pair.Review, UsesCheckoutHold = true };
            _ = ResolveProjectDirectory(session,session.SkillDirectory);
            _ = ResolveProjectDirectory(session,session.StageDirectory);
            var folder = CheckoutFolder(checkout.Id);
            HistoryAccess.Prepare(folder);
            InstallSkill(checkout,session,Resolve(folder,"active.json"));
            return Resume(project.Root,checkout)!;
        });
    }

    internal string MarkReviewed(Manager manager,GuidanceDocuments pair)
    {
        var checkout = Checkout.Inspect(pair.Project.Root);
        return Reserve(checkout,() =>
        {
            pair.Verify(manager);
            var active = Resume(pair.Project.Root,checkout);
            var cleanup = active?.Merge == pair.Review ? CancelReserved(active) : "";
            checkout = Manager.MigrateForOperation(pair.Project.Root,checkout,out var historyWarning);
            HistoryAccess.Prepare(checkout.History);
            Create(Resolve(checkout.History,pair.Review.Receipt),Utf8.GetBytes(pair.Review.Backup));
            return string.Join(Environment.NewLine,new[] { cleanup,historyWarning }.Where(message => !string.IsNullOrEmpty(message)));
        });
    }
}
