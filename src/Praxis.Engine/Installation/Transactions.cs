using System.Text.Json;
using static Praxis.Engine.Storage;

namespace Praxis.Engine;

// Reports each project independently so batch failures cannot hide completed writes.
public record Outcome(string Project, bool Succeeded, string Detail)
{
    public bool OptionalBackupFailed { get; init; }
}

// Revalidates approved previews under a writer reservation and recovers interrupted changes.
public sealed partial class Manager
{
    internal static string History(string root) => Checkout.Inspect(root).History;

    static string JournalFile(string history, bool pending) => Resolve(history,pending ? "pending.json" : "previous.json");
    static string Slot(string history, Journal journal, Image image, string suffix) =>
        Resolve(history, $"{journal.Id}-{Hash(Utf8.GetBytes(image.Path))}.{suffix}");
    // Selects recovery steps from observed states to avoid overwriting unrelated edits.
    enum Restoration { AlreadyRestored, ParkPublished, RestoreOriginal, Conflict }

    static Restoration RecoveryState(string history, Journal journal, Image image, byte[]? actual)
    {
        var original = Digest(image.Before);
        var current = Digest(actual);
        if (image.InPlaceFileKey != null)
        {
            if (actual == null || Checkout.PayloadFileKey(Resolve(journal.Project,image.Path)) != image.InPlaceFileKey) return Restoration.Conflict;
            if (current == original) return Restoration.AlreadyRestored;
            if (current == Digest(image.After) && Digest(Read(history,Path.GetFileName(Slot(history,journal,image,"old")))) == original)
                return Restoration.ParkPublished;
            // An unrecognised or partial write is retained with the verified old image;
            // never overwrite uncertain bytes merely because the file identity matches.
            return Restoration.Conflict;
        }
        if (current == original)
        {
            // A prior lock returned by the user must be parked again. Inspect both
            // private slots during preview and again under the writer reservation.
            if (image.Path == LockPath && actual != null)
            {
                var previous = Read(history,Path.GetFileName(Slot(history,journal,image,"old")));
                var next = Read(history,Path.GetFileName(Slot(history,journal,image,"new")));
                if (previous != null && Digest(previous) != original ||
                    next != null && Digest(next) != Digest(image.After)) return Restoration.Conflict;
            }
            return Restoration.AlreadyRestored;
        }
        var backup = Read(history,Path.GetFileName(Slot(history,journal,image,"old")));
        if (Digest(backup) != original) return Restoration.Conflict;
        var incoming = Digest(image.After);
        var staged = Read(history,Path.GetFileName(Slot(history,journal,image,"new")));
        if (incoming != null && current == incoming)
        {
            if (!ProjectTransfer.HasProof(Slot(history,journal,image,"new")) && Checkout.SameVolume(history,journal.Project))
                return staged == null ? Restoration.ParkPublished : Restoration.Conflict;
            if ((staged == null || Digest(staged) == incoming) &&
                ProjectTransfer.Published(Resolve(journal.Project,image.Path),Slot(history,journal,image,"new")))
                return Restoration.ParkPublished;
        }
        if (current == null && Digest(staged) == incoming) return Restoration.RestoreOriginal;
        return Restoration.Conflict;
    }

    static Journal? LoadJournal(string root, bool pending) => ReadJournal(root,pending ? "pending.json" : "previous.json");

    // A backup may be checked in place, never activated by path or by version alone.
    public string VerifyBackup(string folder,string archive)
    {
        var root = Root(folder);
        var checkout = Checkout.Inspect(root);
        var source = Root(archive);
        var bytes = Read(root,LockPath);
        Require(Pin.Read(bytes) != null,"An installed lock is required for archive verification.");
        Require(LoadJournal(root,true) == null && Read(source,"pending.json") == null,
            "An interrupted operation needs recovery first.");
        var history = ReadInstalledHistory(root,bytes,source);
        Require(history.Undo != null && history.Adoption != null && Digest(history.Undo.Images[^1].After) == Digest(bytes),
            "This archive cannot prove a complete adoption for the current pin and checkout.");
        Require(Checkout.Inspect(root) == checkout && Digest(Read(root,LockPath)) == Digest(bytes),
            "Project changed during verification. Check again.");
        return checkout.History;
    }

    static Journal ReadArchive(string root,string id,string? source,Checkout? observed,CancellationToken cancellation) =>
        FindArchive(root,id,source,observed,cancellation) ?? throw new InvalidDataException("Missing archived installation.");

    static Journal? FindArchive(string root,string id,string? source,Checkout? observed,CancellationToken cancellation)
    {
        Require(Guid.TryParseExact(id,"N",out _),"Invalid rollback history link.");
        var archive = ReadJournal(root,$"archive-{id}.json",source,observed,cancellation);
        Require(archive == null || archive.Id == id && archive.Kind is not (JournalKind.Rollback or JournalKind.Uninstall),
            "Inconsistent archived installation.");
        return archive;
    }

    static bool WithinNestedProject(string root,string relative)
    {
        var directory = Path.GetDirectoryName(Resolve(root,relative))!;
        return Projects.InsideNestedInstallation(root,directory);
    }

    static bool MatchesInstalledLock(Journal journal,byte[]? installedLock) =>
        installedLock != null && TextHash(journal.Images[^1].After) == TextHash(installedLock);

    // Identifies the first unavailable record without using it as restoration evidence.
    private sealed record HistoryGap(string Record,string? Digest)
    {
        internal string Warning => Digest == null ? $"The history record {Record} is missing." :
            $"The history record {Record} could not be verified and will be preserved.";
    }

    // Reports the verified prefix and enough evidence to detect a changed gap on confirmation.
    private readonly record struct InstalledHistory(Journal? Latest,Journal? Undo,Journal? Adoption,HistoryGap? Gap)
    {
        internal string? GapId => Gap == null ? null : Hash(Encode(Gap));
    }

    static InstalledHistory ReadInstalledHistory(string root,byte[]? installedLock,string? source = null,
        Checkout? observed = null,CancellationToken cancellation = default)
    {
        var checkout = observed ?? Checkout.Inspect(root,cancellation);
        var location = source ?? checkout.History;
        var seen = new HashSet<string>(StringComparer.Ordinal);
        const string latestName = "previous.json";
        var (latest,gap) = ObserveRecord(latestName,installedLock,matchLock:installedLock != null);
        if (installedLock == null || latest == null)
            return new(latest,null,null,gap?.Digest == null && installedLock == null ? null : gap);
        seen.Add(latest.Id);
        var current = latest;
        Journal? undo = HasUndo(latest) ? latest : null;
        while (current.PreviousId is { } id)
        {
            cancellation.ThrowIfCancellationRequested();
            var expected = current.Kind == JournalKind.Rollback ? current.Images[^1].After : current.Images[^1].Before;
            var (ancestor,broken) = ObserveRecord($"archive-{id}.json",expected,matchLock:true,archiveId:id);
            // The verified prefix still contains complete images for each step it covers.
            if (ancestor == null) return new(latest,undo,null,broken);
            current = ancestor;
            if (undo == null && HasUndo(current)) undo = current;
        }
        return new(latest,undo,current.Kind == JournalKind.Adoption ? current : null,null);

        (Journal? Record,HistoryGap? Gap) ObserveRecord(string name,byte[]? expected,bool matchLock,string? archiveId = null)
        {
            var bytes = ReadCancellable(location,name,cancellation);
            if (bytes == null) return (null,new(name,null));
            try
            {
                var journal = DecodeJournal(root,name,location,checkout,bytes,cancellation);
                if (archiveId != null)
                    Require(journal.Id == archiveId && seen.Add(archiveId) && journal.Kind is not (JournalKind.Rollback or JournalKind.Uninstall),
                        "Inconsistent archived installation.");
                Require(!matchLock || MatchesInstalledLock(journal,expected),"History disagrees with the verified installation.");
                return (journal,null);
            }
            catch (Exception error) when (DamagedRecord(error))
            { return (null,new(name,Hash(bytes))); }
        }
    }

    // A repair can save the local edit while leaving every supplied byte and
    // the receipt unchanged. Follow its predecessor, including for old v4 records.
    private static bool HasUndo(Journal journal) => journal.Kind != JournalKind.Rollback &&
        (journal.Kind != JournalKind.Modules || journal.Images.Any(image =>
            Digest(image.PinnedBefore ?? image.Before) != Digest(image.After)));

    private static bool DamagedRecord(Exception error) =>
        error is InvalidDataException or JsonException or ArgumentException or FormatException or InvalidOperationException;

    private static JournalKind ForwardKind(Pin? before, Pin after)
    {
        if (before == null) return JournalKind.Adoption;
        int direction = Bundle.CompareVersions(after.FrameworkVersion,before.FrameworkVersion);
        return direction switch
        {
            > 0 => JournalKind.Upgrade,
            < 0 => JournalKind.Downgrade,
            _ when !before.Package.Integrations.Select(a => a.Id).SequenceEqual(
                after.Package.Integrations.Select(a => a.Id)) => JournalKind.Move,
            _ => JournalKind.Modules
        };
    }

    private static bool SameClientReconciliation(Pin? before,Pin? after) =>
        before != null && after != null && before.ToolIds.SequenceEqual(after.ToolIds);

    private static bool IsReconciledRouting(Journal journal,Pin? before,Pin? after,Image image)
    {
        if (!SameClientReconciliation(before,after) || journal.LegacyPaths != null ||
            (journal.Kind is not (JournalKind.Upgrade or JournalKind.Modules or JournalKind.Rollback) &&
             !(journal.Kind == JournalKind.Downgrade && before!.StartPath != after!.StartPath))) return false;
        // The inverse transition may restore the exact prior generated variant from the journal.
        var rollback = journal.Kind == JournalKind.Rollback;
        var proposed = LegacySkills.PlanProjectRouting(rollback ? image.After : image.Before,rollback ? before! : after!);
        var expected = rollback ? image.Before : image.After;
        return proposed != null && expected != null && proposed.Document.AsSpan().SequenceEqual(expected);
    }

    // Schema 6 distinguishes observed local bytes from the framework baseline.
    // Only an installed package path can carry an exception to its receipt digest.
    private static void ValidateLocalEdits(Journal journal,Pin? before,Pin? after)
    {
        foreach (var image in journal.Images)
        {
            if (image.LocalBefore)
                Require(before != null && before.Files.TryGetValue(image.Path,out var expected) &&
                    expected != Digest(image.Before) && (image.PinnedBefore == null || Digest(image.PinnedBefore) == expected),
                    $"Invalid edited source for {image.Path}.");
            else Require(image.PinnedBefore == null,$"Unexpected baseline for {image.Path}.");
            if (image.LocalAfter)
                Require(after != null && after.Files.TryGetValue(image.Path,out var target) && target != Digest(image.After) &&
                    (journal.Kind == JournalKind.Rollback || image.LocalBefore && Digest(image.Before) == Digest(image.After) &&
                     before!.Files[image.Path] == target),$"Invalid retained edit for {image.Path}.");
        }
    }

    private static void ValidateTransition(Journal journal, Pin? before, Pin? after)
    {
        var local = journal.SchemaVersion == 6;
        Require(journal.SchemaVersion is 2 or 3 or 4 or 5 or 6 && (before != null || after != null) &&
            (local || (journal.SchemaVersion == 5) == (journal.Backup != null)),"Unknown history format.");
        Require(journal.Images[^1].PinnedBefore == null &&
            (local || (journal.SchemaVersion == 4) == journal.Images.Any(image => image.PinnedBefore != null)) &&
            local == journal.Images.Any(image => image.LocalBefore || image.LocalAfter),
            "The history format does not match the recorded local changes.");
        if (local) ValidateLocalEdits(journal,before,after);
        if (journal.PreservesGuidance)
            Require(before != null && !journal.Images.Any(i => i.Path == LegacySkills.GuidancePath ||
                GuidanceBackup.IsBackup(i.Path)), "Preserved project instructions cannot be changed by this transaction.");
        if (journal.SchemaVersion == 2)
            Require(journal.Images.All(image => image.BeforeAccess == null && image.RestoreAccess == null),
                "Project file permissions require history format 3.");
        if (before != null && after != null)
            Require(before.ProjectId == after.ProjectId && before.AdoptionId == after.AdoptionId,
                "History crosses adoption boundaries.");
        if (before != null && after != null && !before.ToolIds.SequenceEqual(after.ToolIds))
        {
            Require(journal.Kind is JournalKind.Move or JournalKind.Upgrade or JournalKind.Rollback &&
                before.Package.SkillNames().SequenceEqual(after.Package.SkillNames()),
                "A coding tool change must preserve the installed skills.");
            if (Bundle.CompareVersions(before.FrameworkVersion,after.FrameworkVersion) == 0)
            {
                Require(before.ManifestId == after.ManifestId && before.FrameworkVersion == after.FrameworkVersion &&
                    before.Requested.SequenceEqual(after.Requested) && before.Modules.SequenceEqual(after.Modules) &&
                    ((before.Package.SelectedSkills == null) == (after.Package.SelectedSkills == null)),
                    "Changing tools at the installed release must use the existing framework selection.");
                foreach (var path in before.Package.Integrations[0].Shared)
                    Require(after.Files.GetValueOrDefault(path) == before.Files[path],"A move cannot change shared files.");
            }
            foreach (var image in journal.Images.Where(i => i.Path == LegacySkills.GuidancePath))
                Require(LegacySkills.TrySwitch(image.Before,before,after,out var routed) &&
                    Digest(routed) == Digest(image.After),"Invalid switch of project guidance.");
        }
        if (SameClientReconciliation(before,after))
            foreach (var image in journal.Images.Where(i => i.Path == LegacySkills.GuidancePath))
                Require(IsReconciledRouting(journal,before,after,image),"Invalid replacement of the Praxis section in AGENTS.md.");
        if (journal.Kind == JournalKind.Uninstall)
        {
            Require(before != null && after == null && journal.PreviousId == null,"Invalid uninstall record.");
            if (journal.LegacyPaths == null)
                foreach (var image in journal.Images.Where(i => i.Path == LegacySkills.GuidancePath))
                    Require(LegacySkills.TryRemoveRouting(image.Before,before!,out var retained) &&
                        Digest(retained) == Digest(image.After),"Invalid removal of project guidance.");
        }
        else if (journal.Kind == JournalKind.Rollback)
            Require(before != null && (after != null || journal.PreviousId == null),"Invalid rollback record.");
        else
            Require(after != null && journal.Kind == ForwardKind(before,after) &&
                (before != null || journal.PreviousId == null),"Inconsistent transaction kind or predecessor.");
    }

    static Journal? ReadJournal(string root,string name,string? source = null,
        Checkout? observed = null,CancellationToken cancellation = default)
    {
        cancellation.ThrowIfCancellationRequested();
        var checkout = observed ?? Checkout.Inspect(root,cancellation);
        var location = source ?? checkout.History;
        var bytes = ReadCancellable(location,name,cancellation);
        return bytes == null ? null : DecodeJournal(root,name,location,checkout,bytes,cancellation);
    }

    private static Journal DecodeJournal(string root,string name,string location,Checkout checkout,byte[] bytes,CancellationToken cancellation)
    {
        var envelope = Decode<Envelope>(bytes);
        cancellation.ThrowIfCancellationRequested();
        var journal = envelope.Transaction ?? throw new InvalidDataException("Unrecognised project history.");
        Require(Hash(Encode(journal)) == envelope.Checksum &&
            root.Equals(journal.Project,StringComparison.OrdinalIgnoreCase) && Guid.TryParseExact(journal.Id,"N",out _) &&
            journal.Images is { Length: > 0 } && journal.Images.All(image => image != null) && journal.Images[^1].Path == LockPath,
            "Unrecognised project history.");
        Require(checkout.Accepts(journal.CheckoutId,location),"Cannot establish the original physical checkout identity for this history. Preserve it for reconciliation.");
        Require(journal.ReturningConflicts == null || journal.ReturningConflicts.All(IsHash) &&
            journal.ReturningConflicts.Distinct(StringComparer.Ordinal).Count() == journal.ReturningConflicts.Length,
            "Invalid original route evidence in project history.");
        Require(journal.Images.All(image => image.InPlaceFileKey == null || IsHash(image.InPlaceFileKey) &&
            image.Before != null && image.After != null && (image.Path == LockPath || Digest(image.Before) != Digest(image.After))),"Invalid in-place recovery image.");
        if (journal.PreviousId is { } parent)
            Require(Guid.TryParseExact(parent,"N",out _) && parent != journal.Id,"Invalid rollback history link.");
        var before = Pin.Read(journal.Images[^1].Before);
        var after = Pin.Read(journal.Images[^1].After);
        ValidateTransition(journal,before,after);
        var legacy = LegacySkills.Validate(journal,before == null,after == null);
        var allowed = new HashSet<string>(StringComparer.Ordinal);
        if (before != null) allowed.UnionWith(before.Files.Keys);
        if (after != null) allowed.UnionWith(after.Files.Keys);
        if (before != null && after != null && !before.ToolIds.SequenceEqual(after.ToolIds) &&
            journal.Images.Any(i => i.Path == LegacySkills.GuidancePath)) allowed.Add(LegacySkills.GuidancePath);
        if (journal.Images.Any(i => i.Path == LegacySkills.GuidancePath && IsReconciledRouting(journal,before,after,i)))
            allowed.Add(LegacySkills.GuidancePath);
        if (journal.Kind == JournalKind.Uninstall && journal.Images.Any(i => i.Path == LegacySkills.GuidancePath))
            allowed.Add(LegacySkills.GuidancePath);
        allowed.UnionWith(legacy);
        if (legacy.Count != 0 && !journal.PreservesGuidance || journal.Backup != null)
            allowed.Add(LegacySkills.GuidancePath);
        allowed.UnionWith(journal.Images.Select(i => i.Path).Where(GuidanceBackup.IsBackup));
        var unique = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { LockPath };
        foreach (var image in journal.Images[..^1])
        {
            cancellation.ThrowIfCancellationRequested();
            Require(unique.Add(image.Path) && allowed.Remove(image.Path), $"Unexpected rollback entry {image.Path}.");
            if (image.Path == LegacySkills.GuidancePath || GuidanceBackup.IsBackup(image.Path)) continue;
            if (image.PinnedBefore != null && journal.SchemaVersion != 6)
                Require(journal.Kind is JournalKind.Upgrade or JournalKind.Modules && image.Before != null && image.After != null &&
                    before?.Files.ContainsKey(image.Path) == true && after?.Files.ContainsKey(image.Path) == true,
                    $"Invalid archived local change for {image.Path}.");
            if (!image.LocalBefore || image.PinnedBefore != null)
                VerifySide(before,image.PinnedBefore ?? image.Before,image.Path);
            if (!image.LocalAfter) VerifySide(after,image.After,image.Path);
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
        ProjectTransfer.CreateCopy(staging,bytes);
        File.Move(staging,Resolve(History(root),file));
    }

    internal Preview Refresh(Preview preview)
    {
        var observed = RefreshFiles(preview);
        // Assessment and apply must agree on exactly which edits were reviewed.
        return preview.BackupLocalEdits is bool choice && observed.Id == preview.Id
            ? observed.ReviewLocalEdits(choice) : observed;
    }

    private Preview RefreshFiles(Preview preview) => preview.Operation switch
    {
        Operation.Move => ChangeTools(preview.Project,preview.TargetTools),
        Operation.Downgrade => Pin.Read(preview.Images[^1].After)!.Package.SelectedSkills == null
            ? Downgrade(preview.Project) : DowngradeSkills(preview.Project),
        Operation.Uninstall => Uninstall(preview.Project),
        Operation.Rollback => Undo(preview.Project),
        Operation.Recover => Undo(preview.Project,true),
        _ => RefreshInstall(preview)
    };

    private Preview RefreshInstall(Preview preview)
    {
        var next = Pin.Read(preview.Images[^1].After)!;
        return Plan(preview.Project,next.Package.SelectedSkills == null ? preview.Requested : null,
            next.Identity,requestedTools:preview.TargetTools,requestedSkills:next.Package.SelectedSkills,
            replaceGuidance:preview.ReplacesGuidance).RecheckBackups(preview);
    }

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

    // A stale approval must fail before publication, including after waiting for another writer.
    /// <summary>Revalidates the confirmed preview under a writer reservation, then applies it.</summary>
    /// <remarks>A failed write can leave a pending transaction if the original files cannot be restored.
    /// Review recovery before trying another change to that project.</remarks>
    public void Apply(Preview preview) => ReportCleanup(Execute(preview));

    // Do not abandon a partially published checkout when cancellation arrives.
    /// <inheritdoc cref="Apply(Preview)"/>
    /// <param name="preview">The confirmed preview for this checkout.</param>
    /// <param name="cancellation">Cancels before publication, including while waiting for the writer.
    /// Once publication starts, it runs to completion or attempts restoration on failure.</param>
    public void Apply(Preview preview,CancellationToken cancellation) => ReportCleanup(Execute(preview,null,cancellation));

    private static void ReportCleanup(string[] warnings)
    {
        foreach (var warning in warnings) System.Diagnostics.Trace.TraceWarning(warning);
    }

    internal Preview ConfirmReady(Preview preview)
    {
        var current = Refresh(preview);
        Require(current.Id == preview.Id, "The preview is stale. Review the project again.");
        Require(current.CanApply, "Preview has conflicts or nothing to apply.");
        // Keep the reviewed inputs attached through Publish's last pre-write check.
        return preview.Assessment is { } evidence ? current.WithAssessment(evidence) : current;
    }

    internal string[] Execute(Preview preview, Action<string,int>? checkpoint = null,
        CancellationToken cancellation = default, Action? beforeReservation = null)
    {
        var root = Root(preview.Project);
        Require(preview.CanApply, "Preview has conflicts or nothing to apply.");
        cancellation.ThrowIfCancellationRequested();
        ConfirmReady(preview);
        beforeReservation?.Invoke();

        // A per-checkout file guard cannot protect the choice of its own location.
        // Serialise cooperating writers on the volume before creating any directory.
        // This path is synchronous. The owning thread always releases the mutex.
        using var reservation = new Mutex(false,preview.Checkout.WriterName);
        WaitForWriter(reservation,cancellation);
        try
        {
            if (preview.Operation is Operation.Install or Operation.Update or Operation.Downgrade or Operation.Move) Kit.Recheck();
            var current = ConfirmReady(preview);
            AssessmentHold.Admit(current);
            cancellation.ThrowIfCancellationRequested();
            string? migrationWarning = null;
            if (current.Checkout.Legacy != null && current.Operation != Operation.Recover)
            {
                MigrateForOperation(root,current.Checkout,out migrationWarning);
                current = ConfirmReady(preview);
                AssessmentHold.Admit(current);
                cancellation.ThrowIfCancellationRequested();
            }
            var warnings = Publish(root,current,checkpoint);
            return migrationWarning == null ? warnings : [migrationWarning,..warnings];
        }
        finally { reservation.ReleaseMutex(); }
    }

    private static void WaitForWriter(Mutex reservation,CancellationToken cancellation)
    {
        try
        {
            int result = WaitHandle.WaitAny([cancellation.WaitHandle,reservation],TimeSpan.FromSeconds(5));
            if (result == WaitHandle.WaitTimeout) throw new IOException("Another Praxis operation is in progress. Try again.");
            if (result == 0) throw new OperationCanceledException(cancellation);
        }
        catch (AbandonedMutexException) { } // We acquired it. Re-read all state, including pending journals.
    }

    private string[] Publish(string root,Preview preview,Action<string,int>? checkpoint)
    {
        var history = preview.Checkout.History;
        HistoryAccess.Prepare(history);
        using var writer = new FileStream(Resolve(history,"writer"),FileMode.OpenOrCreate,FileAccess.Write,FileShare.None);
        var current = ConfirmReady(preview);
        if (current.Operation == Operation.Recover)
        {
            var pendingJournal = LoadJournal(root,true)!;
            current.Checkout.RememberLegacy(pendingJournal.CheckoutId);
            return Restore(root,current,pendingJournal,checkpoint);
        }

        // Keep the earlier transaction before advancing the history. An interrupted
        // operation leaves the current history and its previous installation intact.
        var installedHistory = ReadInstalledHistory(root,Read(root,LockPath));
        var latest = installedHistory.Latest;
        var previous = installedHistory.Undo;
        var rollingBack = current.Operation == Operation.Rollback;
        var uninstalling = current.Operation == Operation.Uninstall;
        var previousId = uninstalling ? null : rollingBack ? previous!.PreviousId : previous?.Id;
        var unverifiedHead = installedHistory.Gap is { Record: "previous.json", Digest: not null } unusable ? unusable : null;
        if (unverifiedHead != null) PreserveUnverifiedHistory(history,unverifiedHead);
        if (latest?.Kind == JournalKind.Rollback && installedHistory.Gap != null)
        {
            // Keep the last published record even when its link to older history is broken.
            current.Checkout.RememberLegacy(latest.CheckoutId);
            Archive(root,latest);
        }
        if (!rollingBack)
        {
            // A reset can remove the pin without removing its private history.
            var displaced = previous ?? latest;
            if (displaced != null && displaced.Kind != JournalKind.Rollback)
            {
                current.Checkout.RememberLegacy(displaced.CheckoutId);
                Archive(root,displaced);
            }
        }
        else if (previous != null) current.Checkout.RememberLegacy(previous.CheckoutId);
        var images = current.Images;
        var change = images[^1];
        var before = Pin.Read(change.Before);
        var after = Pin.Read(change.After);
        var kind = uninstalling ? JournalKind.Uninstall : rollingBack ? JournalKind.Rollback : ForwardKind(before,after!);
        var format = images.Any(image => image.LocalBefore || image.LocalAfter) ? 6 :
            images.Any(image => GuidanceBackup.IsBackup(image.Path)) ? 5 :
            images.Any(image => image.PinnedBefore != null) ? 4 : 3;
        var returningConflicts = new SortedSet<string>(StringComparer.Ordinal);
        if (before != null && current.RouteProof != null)
        {
            var originalProof = IntegrationRoutes.Inspect(root,images,current.GuidanceHash != null,restoring:true,
                collectConflicts:returningConflicts,preservesGuidance:current.PreservesGuidance);
            Require(originalProof == current.RouteProof,"Project instructions or skills changed. Review the integration again.");
        }
        var journal = new Journal(format,root,current.Checkout.Id,null,Guid.NewGuid().ToString("N"),kind,previousId,
            images,current.LegacyPaths)
        {
            ReturningConflicts = returningConflicts.Count == 0 ? null : [..returningConflicts],
            PreservesGuidance = current.PreservesGuidance
        };
        ValidateTransition(journal,before,after);
        LegacySkills.Validate(journal,before == null,after == null);
        var copies = current.BackupLocalEdits == true ? LocalCopies.Save(current,journal) : null;
        var pending = JournalFile(history,true);
        var draft = Resolve(history,journal.Id + ".json");
        bool begun = false;
        try
        {
            foreach (var image in journal.Images.Where(i => Digest(i.Before) != Digest(i.After) && i.After != null))
                ProjectTransfer.CreateCopy(Slot(history,journal,image,"new"),image.After!);
            ProjectTransfer.CreateCopy(draft,Encode(new Envelope(Hash(Encode(journal)),journal)));
            File.Move(draft,pending);
            begun = true;
            bool destinationVerified = false;
            for (int i=0; i<journal.Images.Length; ++i)
            {
                var image = journal.Images[i];
                checkpoint?.Invoke("before",i);
                if (current.SwitchesIntegration && !destinationVerified &&
                    (image.After == null || image.Path == LegacySkills.GuidancePath))
                {
                    foreach (var entry in journal.Images.Take(i))
                    {
                        Require(!WithinNestedProject(root,entry.Path),$"The integration boundary changed at {entry.Path}.");
                        Check(Read(root,entry.Path),entry.After,entry.Path);
                    }
                    CheckRoutes();
                    destinationVerified = true;
                }
                Require(Checkout.Inspect(root) == current.Checkout,"The working copy changed during apply.");
                Require(!WithinNestedProject(root,image.Path),$"The destination now belongs to a nested Git project. {image.Path}");
                Check(Read(root,image.Path),image.Before,image.Path);
                if (Digest(image.Before) == Digest(image.After)) continue;
                if (image.Before != null)
                {
                    var parked = Slot(history,journal,image,"old");
                    ProjectTransfer.Park(Resolve(root,image.Path),parked,image.Before);
                }
                checkpoint?.Invoke("parked",i);
                if (image.Path == LockPath) VerifyPayload();
                if (image.After != null)
                {
                    if (image.Path == LockPath) Checkout.CheckHistoryBoundary(root);
                    Require(Checkout.Inspect(root) == current.Checkout && !WithinNestedProject(root,image.Path),
                        $"The destination changed during apply. {image.Path}");
                    var destination = Resolve(root,image.Path);
                    Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
                    var staged = Slot(history,journal,image,"new");
                    ProjectTransfer.Publish(staged,destination,image.After);
                }
                checkpoint?.Invoke("published",i);
            }
            VerifyPayload();
            Check(Read(root,LockPath),change.After,LockPath);
            if (unverifiedHead != null)
                Require(Digest(Read(history,unverifiedHead.Record)) == unverifiedHead.Digest,
                    "The unverified history changed. Review the project again.");
            File.Move(pending,JournalFile(history,false),true);

            // The first pass protects the publication boundary even if an earlier file
            // changed during retirement. Verify again before closing the journal.
            void VerifyPayload()
            {
                foreach (var image in journal.Images[..^1])
                {
                    Require(!WithinNestedProject(root,image.Path),$"The integration boundary changed at {image.Path}.");
                    Check(Read(root,image.Path),image.After,image.Path);
                }
                if (after != null) Checkout.CheckHistoryBoundary(root);
                Require(!WithinNestedProject(root,LockPath),"The installation lock is in a nested project.");
                var declaration = Read(root,ProfilePath);
                Require(ProfileIdentity(root,declaration,ReadProfile(declaration)) == current.ProfileHash &&
                    Checkout.Inspect(root) == current.Checkout,"Project settings or checkout changed during apply.");
                if (current.GuidanceHash != null)
                    Require(Digest(Read(root,LegacySkills.GuidancePath)) == current.GuidanceHash,RoutingIssue);
                CheckRoutes();
            }

            void CheckRoutes()
            {
                if (current.RouteProof != null)
                    Require(IntegrationRoutes.Inspect(root,journal.Images,current.GuidanceHash != null,
                        preservesGuidance:journal.PreservesGuidance) == current.RouteProof,
                        "Project instructions or skills changed. Review the integration again.");
            }
        }
        catch (Exception e) when (e is not InterruptedWrite)
        {
            if (begun)
            {
                try { ReportCleanup(Restore(root,current,journal)); }
                catch (Exception restore)
                {
                    throw new IOException($"{e.Message} Recovery pending. {restore.Message}",e);
                }
            }
            else ReportCleanup(Cleanup(history,journal));
            throw;
        }
        TrimRetiredGuidance(root,journal.Images);
        var cleanup = Cleanup(history,journal);
        return copies == null ? cleanup : [$"Local edits saved in {copies}",..cleanup];
    }

    // Clean up only known guidance paths after publication. A nonempty folder, a
    // link or an unavailable folder stays in place. Never enumerate project content.
    private static void TrimRetiredGuidance(string root,Image[] images)
    {
        foreach (var prefix in new[] { KitInventory.LegacyRoot, KitInventory.TopicRoot })
        {
            if (!images.Any(image => image.Path == prefix + "start.md" &&
                image.Before != null && image.After == null)) continue;

            var folders = new HashSet<string>(StringComparer.Ordinal) { prefix.TrimEnd('/') };
            foreach (var image in images)
            {
                if (!image.Path.StartsWith(prefix,StringComparison.Ordinal)) continue;
                var parent = image.Path[..image.Path.LastIndexOf('/')];
                while (folders.Add(parent)) parent = parent[..parent.LastIndexOf('/')];
            }
            foreach (var folder in folders.OrderByDescending(path => path.Length))
            {
                try { Directory.Delete(Resolve(root,folder),recursive:false); }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
            }
        }
    }

    private static void PreserveUnverifiedHistory(string history,HistoryGap record)
    {
        var raw = Read(history,record.Record);
        Require(raw != null && Hash(raw) == record.Digest,"The unverified history changed. Review the project again.");
        var name = $"unverified-{record.Digest}.json";
        var existing = Read(history,name);
        if (existing != null) Check(existing,raw,name);
        else ProjectTransfer.CreateCopy(Resolve(history,name),raw!);
    }

    // Keep an incomplete installation unpublished. The pending journal remains the
    // authoritative recovery record until every restored image has been checked.
    static string[] Restore(string root, Preview current, Journal journal, Action<string,int>? checkpoint = null)
    {
        var checkout = current.Checkout;
        var history = checkout.History;
        void VerifyReturningIntegration()
        {
            if (journal.Images[^1].Before == null)
            {
                IntegrationRoutes.CheckFirstAdoptionRecoveryLinks(root,journal.Images);
                return;
            }
            if (current.SwitchesIntegration || current.Operation == Operation.Recover)
            {
                var declaration = Read(root,ProfilePath);
                Require(ProfileIdentity(root,declaration,ReadProfile(declaration),
                    allowMissingGuide:!current.SwitchesIntegration) == current.ProfileHash,
                    "Project settings changed. Review recovery again.");
            }
            if (current.GuidanceHash != null)
                Require(Digest(Read(root,LegacySkills.GuidancePath)) == current.GuidanceHash,RoutingIssue);
            var proof = IntegrationRoutes.Inspect(root,journal.Images,current.GuidanceHash != null,restoring:true,
                acceptedConflicts:journal.ReturningConflicts,preservesGuidance:current.PreservesGuidance);
            Require(current.RouteProof == null || proof == current.RouteProof,
                "Client instructions changed. Review recovery again.");
        }
        var marker = journal.Images[^1];
        Require(checkout.Accepts(journal.CheckoutId) && Checkout.Inspect(root) == checkout,
            "The working copy changed. Recovery pending.");
        // A normally movable lock must be unpublished even if returning routes
        // now conflict. A legacy in-place lock stays at its path; the pending
        // journal remains authoritative and we verify before any write.
        if (marker.InPlaceFileKey != null) VerifyReturningIntegration();
        DiscardUnpublishedCopies(root,history,journal);
        if (marker.Before != null) Checkout.CheckHistoryBoundary(root);
        var target = Resolve(root,LockPath);
        var old = Slot(history,journal,marker,"old");
        var staged = Slot(history,journal,marker,"new");
        Require(!WithinNestedProject(root,LockPath),"The installation lock is in a nested project.");
        var actual = Read(root,LockPath);
        var state = RecoveryState(history,journal,marker,actual);
        Require(state != Restoration.Conflict,"Missing or changed recovery lock.");
        if (marker.InPlaceFileKey != null) { /* Keep the same file object and republish its original bytes last. */ }
        else if (state == Restoration.ParkPublished) ProjectTransfer.Park(target,staged,marker.After!);
        else if (state == Restoration.AlreadyRestored && marker.Before != null)
        {
            // An external restore can replace a published marker while its original
            // is still parked. Reseed the staged side before unpublishing so even a
            // second interruption leaves the same recoverable state as a normal park.
            if (marker.After != null && !File.Exists(staged))
            {
                var draft = Resolve(history,Guid.NewGuid().ToString("N") + ".tmp");
                ProjectTransfer.CreateCopy(draft,marker.After);
                MoveChecked(draft,staged,marker.After);
            }
            if (!File.Exists(old)) ProjectTransfer.Park(target,old,marker.Before);
            else
            {
                Check(File.ReadAllBytes(old),marker.Before,old);
                var duplicate = Resolve(history,Guid.NewGuid().ToString("N") + ".returned");
                ProjectTransfer.Park(target,duplicate,marker.Before);
                // Keep both copies until the private backup has been rechecked.
                Check(File.ReadAllBytes(old),marker.Before,old);
                Check(File.ReadAllBytes(duplicate),marker.Before,duplicate);
                File.Delete(duplicate);
            }
        }
        checkpoint?.Invoke("recovery-start",journal.Images.Length-1);
        VerifyReturningIntegration();

        List<string> errors = [];
        for (int i = journal.Images.Length-2; i >= 0; --i)
        {
            var image = journal.Images[i];
            if (Digest(image.Before) == Digest(image.After)) continue;
            try
            {
                Require(Checkout.Inspect(root) == checkout,"The working copy changed during recovery.");
                var path = Resolve(root,image.Path);
                Require(!WithinNestedProject(root,image.Path),$"The destination now belongs to a nested Git project. {image.Path}");
                var action = RecoveryState(history,journal,image,Read(root,image.Path));
                if (action == Restoration.AlreadyRestored) continue;
                Require(action != Restoration.Conflict,$"Missing or changed recovery data for {image.Path}.");
                if (image.InPlaceFileKey is { } identity)
                {
                    VerifyReturningIntegration();
                    ProjectTransfer.RestoreExisting(path,Slot(history,journal,image,"old"),image.After!,image.Before!,identity);
                    continue;
                }
                if (action == Restoration.ParkPublished)
                {
                    // A retained document can gain a dependency between two recovery steps.
                    if (marker.Before == null && image.Before == null)
                        IntegrationRoutes.CheckFirstAdoptionRecoveryLinks(root,journal.Images,removing:image.Path);
                    ProjectTransfer.Park(path,Slot(history,journal,image,"new"),image.After!);
                }
                if (image.Before != null)
                {
                    if (image.Path == LegacySkills.GuidancePath || image.Path.EndsWith("/SKILL.md",StringComparison.Ordinal) || image.Path.StartsWith(".claude/",StringComparison.Ordinal))
                        VerifyReturningIntegration();
                    ProjectTransfer.Publish(Slot(history,journal,image,"old"),path,image.Before);
                }
            }
            catch (Exception e) { errors.Add(e.Message); }
            checkpoint?.Invoke("restored",i);
        }
        if (errors.Count != 0) throw new IOException(string.Join(Environment.NewLine,errors));
        Require(Checkout.Inspect(root) == checkout,"Checkout changed before recovery completed.");
        foreach (var image in journal.Images[..^1])
        {
            Require(!WithinNestedProject(root,image.Path),$"New nested project at {image.Path}.");
            Check(Read(root,image.Path),image.Before,image.Path);
        }
        VerifyReturningIntegration();
        if (marker.Before != null)
        {
            Checkout.CheckHistoryBoundary(root);
            Require(!WithinNestedProject(root,LockPath),"The lock now belongs to a nested project.");
            if (marker.InPlaceFileKey is { } identity)
            {
                if (state == Restoration.ParkPublished)
                    ProjectTransfer.RestoreExisting(target,old,marker.After!,marker.Before,identity);
            }
            else ProjectTransfer.Publish(old,Resolve(root,LockPath),marker.Before);
        }
        Check(Read(root,LockPath),marker.Before,LockPath);
        Require(Checkout.Inspect(root) == checkout,"Checkout changed before recovery completed.");
        VerifyReturningIntegration();
        File.Delete(JournalFile(history,true));
        return Cleanup(history,journal);
    }

    private static bool MayMove(Image image) =>
        image.Path == LockPath || Digest(image.Before) != Digest(image.After);

    private static void DiscardUnpublishedCopies(string root,string history,Journal journal)
    {
        foreach (var image in journal.Images)
        {
            if (!MayMove(image)) continue;
            Require(!WithinNestedProject(root,image.Path),$"New nested project at {image.Path}.");
            var path = Resolve(root,image.Path);
            ProjectTransfer.DiscardStage(path,Slot(history,journal,image,"new"),image.After);
            ProjectTransfer.DiscardStage(path,Slot(history,journal,image,"old"),image.Before);
        }
    }

    static string[] Cleanup(string history, Journal journal)
    {
        var warnings = new List<string>();
        foreach (var image in journal.Images)
        foreach (var (suffix,bytes) in new[] { ("old",image.Before),("new",image.After) })
        {
            if (bytes == null) continue;
            var path = Slot(history,journal,image,suffix);
            try
            {
                ProjectTransfer.ForgetProof(path);
                if (!Checkout.Exists(path)) continue;
                if (Digest(File.ReadAllBytes(path)) == Digest(bytes)) File.Delete(path);
                else warnings.Add($"Cleanup retained changed file {path}.");
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException)
            { warnings.Add($"Cleanup incomplete at {path}: {error.Message}"); }
        }
        return [..warnings];
    }

    // Projects commit independently so callers must inspect every outcome.
    /// <summary>Applies confirmed previews independently and returns one outcome per project in input order.</summary>
    /// <remarks>Each project must appear once. Multi-project batches support installation, update and rollback.
    /// Previews that require individual review must be submitted alone. An invalid batch is refused before writing.
    /// A failed project can require recovery and does not undo successful changes in other projects.</remarks>
    public Outcome[] ApplyBatch(IReadOnlyList<Preview> plans)
    {
        Require(plans.Count <= 1 || plans.All(p => !p.RequiresIndividualReview),
            "Use an individual preview for this operation.");
        Require(plans.Select(p => p.Project).Distinct(StringComparer.OrdinalIgnoreCase).Count() == plans.Count,
            "The same project was selected twice.");
        List<Outcome> results = [];
        foreach (var plan in plans)
        {
            try
            {
                var warnings = Execute(plan);
                string detail = plan.Operation switch
                {
                    Operation.Move => $"Moved to {string.Join(" + ",plan.TargetTools)}. Start a fresh client session.",
                    Operation.Recover when plan.SwitchesIntegration => $"Recovered {string.Join(" + ",plan.TargetTools)}. Start a fresh client session.",
                    Operation.Rollback when plan.SwitchesIntegration => $"Restored {string.Join(" + ",plan.TargetTools)}. Start a fresh client session.",
                    Operation.Recover => "Recovered the state before the interruption.",
                    Operation.Uninstall when plan.RestoresOriginalInstallation => "Praxis uninstalled. Original project files restored.",
                    Operation.Uninstall => "Praxis uninstalled.",
                    Operation.Rollback when plan.LegacyFileCount > 0 => "Restored the original engineering skills and guidance.",
                    Operation.Rollback when plan.Target != null => $"Restored {plan.Target}.",
                    _ when plan.Target == null => "Installation removed.",
                    _ => $"Applied {plan.Target}."
                };
                if (warnings.Length != 0) detail += Environment.NewLine + string.Join(Environment.NewLine,warnings);
                results.Add(new(plan.Project,true,detail));
            }
            catch (LocalCopyException error)
            {
                results.Add(new(plan.Project,false,error.Message) { OptionalBackupFailed = true });
            }
            catch (Exception error) { results.Add(new(plan.Project,false,error.Message)); }
        }
        return results.ToArray();
    }
}

// Fault injection stops before the normal exception handler, just as a process exit would.
internal sealed class InterruptedWrite : Exception;
