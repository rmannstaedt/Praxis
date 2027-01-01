using Praxis.Desktop;
using Praxis.Engine;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text.Json;
using Xunit;

namespace Praxis.Tests;

// Checks local preference persistence without relying on the user's settings.
public sealed class WorkspaceTests : IDisposable
{
    private readonly string lab = Directory.CreateTempSubdirectory("Praxis preferences ").FullName;

    [Fact]
    public void BrandedProfileImportsRecognisedPreferencesWithoutTakingOverTheFormerDirectory()
    {
        var old = new WorkspaceStore(Path.Combine(lab,"Praxis","Manager"));
        old.Load();
        old.Save(WorkspaceSettings.Empty with { Folders = [lab] });
        old.SaveUpdatePreference(true);
        var other = Path.Combine(lab,"Praxis","unrelated.txt");
        File.WriteAllText(other,"Unrelated data");
        var saved = File.ReadAllBytes(old.Location);
        using var identity = WindowsIdentity.GetCurrent();
        foreach (var formerPath in new[] { old.Location,old.UpdatePreferenceLocation })
        {
            var oldAccess = new FileSecurity();
            oldAccess.SetAccessRuleProtection(true,false);
            oldAccess.AddAccessRule(new FileSystemAccessRule(identity.User!,FileSystemRights.FullControl,AccessControlType.Allow));
            oldAccess.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.AnonymousSid,null),
                FileSystemRights.ReadData,AccessControlType.Deny));
            var preference = new FileInfo(formerPath);
            preference.SetAccessControl(oldAccess);
            Assert.True(preference.GetAccessControl().AreAccessRulesProtected);
        }

        var branded = WorkspaceStore.ForProfile(lab);
        Assert.Equal(Path.Combine(lab,"Praxis by Mannstaedt","Manager","workspaces.json"),branded.Location);
        Assert.Equal([lab],branded.Load().Folders);
        Assert.True(branded.LoadUpdatePreference());
        Assert.Equal(saved,File.ReadAllBytes(branded.Location));
        Assert.False(new FileInfo(branded.Location).GetAccessControl().AreAccessRulesProtected);
        Assert.False(new FileInfo(branded.UpdatePreferenceLocation).GetAccessControl().AreAccessRulesProtected);
        branded.Save(WorkspaceSettings.Empty);
        branded.SaveUpdatePreference(false);
        Assert.Empty(WorkspaceStore.ForProfile(lab).Load().Folders);
        Assert.False(WorkspaceStore.ForProfile(lab).LoadUpdatePreference());
        Assert.Equal(saved,File.ReadAllBytes(old.Location));
        Assert.True(old.LoadUpdatePreference());
        Assert.Equal("Unrelated data",File.ReadAllText(other));
    }

    [Fact]
    public void BrandedProfileDoesNotFollowAJunctionInTheFormerNamespace()
    {
        var foreign = new WorkspaceStore(Path.Combine(lab,"Other program","Manager"));
        foreign.Load();
        foreign.Save(WorkspaceSettings.Empty with { Folders = [lab] });
        foreign.SaveUpdatePreference(true);
        var link = Path.Combine(lab,"Praxis");
        Junction.Create(link,Path.GetDirectoryName(Path.GetDirectoryName(foreign.Location)!)!);
        try
        {
            var branded = WorkspaceStore.ForProfile(lab);
            Assert.Empty(branded.Load().Folders);
            Assert.False(branded.LoadUpdatePreference());
            Assert.Null(branded.LegacyAssessmentLocation);
            Assert.False(File.Exists(branded.Location));
            Assert.Equal([lab],foreign.Load().Folders);
        }
        finally { Directory.Delete(link); }
    }

    [Fact]
    public void StartupUpdatesAreOptInAndDoNotChangeWorkspace()
    {
        var store = new WorkspaceStore(lab);
        Assert.False(store.LoadUpdatePreference());
        store.SaveUpdatePreference(true);
        Assert.True(new WorkspaceStore(lab).LoadUpdatePreference());
        Assert.False(File.Exists(store.Location));
        store.SaveUpdatePreference(false);
        Assert.False(new WorkspaceStore(lab).LoadUpdatePreference());
        File.WriteAllText(store.UpdatePreferenceLocation,"invalid");
        Assert.False(store.LoadUpdatePreference());
        store.Load();
        store.Save(WorkspaceSettings.Empty with { Folders = [lab] });
        var existing = File.ReadAllBytes(store.Location);
        store.SaveUpdatePreference(true);
        Assert.Equal(existing,File.ReadAllBytes(store.Location));
        Assert.Equal([lab],new WorkspaceStore(lab).Load().Folders);
        using var locked = File.Open(store.UpdatePreferenceLocation,FileMode.Open,FileAccess.ReadWrite,FileShare.None);
        Assert.False(new WorkspaceStore(lab).LoadUpdatePreference());
    }
    public void Dispose()
    {
        if (Directory.GetParent(lab)?.FullName != Path.TrimEndingDirectorySeparator(Path.GetTempPath()) ||
            !Path.GetFileName(lab).StartsWith("Praxis preferences ",StringComparison.Ordinal)) throw new InvalidOperationException();
        Directory.Delete(lab,true);
    }

    [Fact]
    public void FirstRunDoesNotScanAParentOrCreatePreferencesAndOnlyChoicesRoundTrip()
    {
        var store = new WorkspaceStore(Path.Combine(lab,"Profile"));
        var empty = store.Load();
        Assert.Empty(empty.Folders);
        Assert.Empty(Directory.GetFileSystemEntries(lab));
        var settings = empty with
        {
            Folders = [Path.Combine(lab,"Projects with spaces")],
            Projects = [Path.Combine(lab,"Manual")],
            Excluded = [Path.Combine(lab,"Removed")]
        };
        store.Save(settings);
        var saved = new WorkspaceStore(Path.Combine(lab,"Profile")).Load();
        Assert.Equal(settings.Folders,saved.Folders);
        Assert.Equal(settings.Projects,saved.Projects);
        Assert.Equal(settings.Excluded,saved.Excluded);
        Assert.False(Directory.Exists(saved.Projects[0]));
        Assert.Throws<InvalidDataException>(() => store.Save(empty with { Folders = ["relative"] }));
        Assert.Throws<InvalidDataException>(() => store.Save(settings with { Projects = settings.Excluded }));
        Assert.Throws<InvalidDataException>(() => store.Save(empty with { Folders = [lab,lab] }));
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("null")]
    [InlineData("{")]
    [InlineData("{\"schemaVersion\":2,\"folders\":[],\"projects\":[],\"excluded\":[]}")]
    [InlineData("{\"schemaVersion\":1,\"folders\":[null],\"projects\":[],\"excluded\":[]}")]
    public void BadSettingsCanBePreservedAndResetExplicitly(string broken)
    {
        var store = new WorkspaceStore(lab);
        File.WriteAllText(store.Location,broken);
        var error = Record.Exception(() => store.Load());
        Assert.True(error is JsonException or InvalidDataException);
        Assert.Throws<IOException>(() => store.Save(WorkspaceSettings.Empty));
        Assert.Equal(broken,File.ReadAllText(store.Location));
        var backup = store.Save(WorkspaceSettings.Empty,archive:true);
        Assert.Equal(broken,File.ReadAllText(backup!));
        Assert.Empty(new WorkspaceStore(lab).Load().Folders);
    }

    [Fact]
    public void InterruptionAndStaleWritersNeverDiscardOtherChoices()
    {
        var store = new WorkspaceStore(lab);
        var other = new WorkspaceStore(lab);
        var empty = store.Load();
        other.Load();
        store.Save(empty);
        Assert.Throws<IOException>(() => other.Save(empty));
        other.Load();
        var before = File.ReadAllBytes(store.Location);
        var selected = empty with { Folders = [lab] };
        Assert.Throws<IOException>(() => store.Save(selected,staged:() => throw new IOException("interrupted")));
        Assert.Equal(before,File.ReadAllBytes(store.Location));
        Assert.Empty(Directory.EnumerateFiles(lab,"*.tmp"));
        Assert.Throws<IOException>(() => store.Save(selected,staged:() => other.Save(selected)));
        store.Save(selected);
        Assert.Throws<IOException>(() => other.Save(empty));
        Assert.Equal([lab],other.Load().Folders);
        File.Delete(store.Location);
        Assert.Throws<IOException>(() => other.Save(empty));
        Assert.False(File.Exists(store.Location));
    }

    [Fact]
    public async Task FrameworkSelectionPublishesSettingsOnlyAfterAWinningSave()
    {
        var location = Path.Combine(lab,"Profile");
        var store = new WorkspaceStore(location);
        var kit = FrameworkDraft.Create(Bundle.BuiltIn,lab).Review(InstallerTests.NextRelease).Save();
        var registration = KitRegistration.Verify(kit,kit.Id);
        var settings = store.Load() with { Kits = [registration] };
        store.Save(settings);
        Exception? saveError = null;
        var workflow = new FrameworkWorkspace(store,() => settings,next => settings = next,() => false,error => saveError = error);
        var change = await workflow.SelectAsync(registration,_ => Task.FromResult(kit));
        var beforeConflict = settings;
        var competitor = new WorkspaceStore(location);
        competitor.Save(competitor.Load() with { Folders = [lab] });
        Assert.Throws<IOException>(() => change.Save());
        Assert.Same(beforeConflict,settings);
        Assert.NotNull(saveError);

        settings = store.Load();
        var prepared = await workflow.SelectAsync(registration,_ => Task.FromResult(kit));
        settings = settings with { Excluded = [Path.Combine(lab,"old")] };
        Assert.Throws<IOException>(() => prepared.Save());
        var retry = await workflow.SelectAsync(registration,_ => Task.FromResult(kit));
        retry.Save();
        Assert.Equal(kit.Id,settings.CurrentFrameworkId);
        Assert.Equal(kit.Id,new WorkspaceStore(location).Load().CurrentFrameworkId);

        var same = await workflow.SelectAsync(registration,_ => Task.FromResult(kit));
        competitor.Save(competitor.Load() with { CurrentFrameworkId = null });
        Assert.Throws<IOException>(() => same.Save());
        Assert.Null(new WorkspaceStore(location).Load().CurrentFrameworkId);
    }
}
