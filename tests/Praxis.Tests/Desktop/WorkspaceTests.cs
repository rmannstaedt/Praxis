using Praxis.Desktop;
using Praxis.Engine;
using System.IO;
using System.Text.Json;
using Xunit;

namespace Praxis.Tests;

// Checks local preference persistence without relying on the user's settings.
public sealed class WorkspaceTests : IDisposable
{
    private readonly string lab = Directory.CreateTempSubdirectory("Praxis preferences ").FullName;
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
