using System.IO;
using System.Windows;
using Praxis.Engine;

namespace Praxis.Desktop;

// Connects framework workflow results to the shell's prompts and project scan.
public partial class MainWindow
{
    internal string CurrentFrameworkVersion => manager.Kit.Version;
    internal string? GetFrameworkAlias(string version) => FrameworkLibrary.GetFrameworkAlias(version);

    internal FrameworkManagerWindow CreateFrameworkManagerWindow() => new(FrameworkLibrary,
        new(() => manager,() => CanSelectIncluded,(known,owner) => OpenFrameworkAsync(known,owner),
            PublishFrameworkChangeAsync,UpdateFrameworkLabel));

    private void ManageFrameworksClick(object sender,RoutedEventArgs e)
    {
        var dialog = CreateFrameworkManagerWindow();
        dialog.Owner = this;
        dialog.ShowDialog();
    }

    private async Task<Bundle> OpenFrameworkAsync(KitRegistration? known,Window? owner = null,CancellationToken cancel = default)
    {
        if (known != null) return await Task.Run(known.Open,cancel);
        try
        {
            var kit = await Task.Run(readIncluded,cancel);
            cancel.ThrowIfCancellationRequested();
            FrameworkLibrary.AcceptIncluded(kit,() => confirmIncluded?.Invoke(kit) ?? MessageBox.Show(owner ?? this,
                $"The files in framework {kit.Version} have changed. Use the files now in this folder?\n\n{Path.GetDirectoryName(kit.Source)}",
                "Use changed framework files?",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No) == MessageBoxResult.Yes);
            return kit;
        }
        catch (Exception error) when (error is not OperationCanceledException && (UsingIncludedFramework || manager.Kit.Source == null))
        {
            MarkProjectListStale();
            includedUnavailable = true;
            UpdateFrameworkLabel();
            throw;
        }
    }

    internal async Task SelectKitAsync(KitRegistration? known) => await PublishFrameworkChangeAsync(
        await FrameworkLibrary.SelectAsync(known,registration => OpenFrameworkAsync(registration)));

    private async Task PublishFrameworkChangeAsync(FrameworkChange change)
    {
        if (!change.Rescan)
        {
            change.Save();
            return;
        }
        await LoadAsync(change.Manager,cancellable:false,beforePublish:() =>
        {
            change.Save();
            savedFrameworkIssue = null;
        });
    }
}
