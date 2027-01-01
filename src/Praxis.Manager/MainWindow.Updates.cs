using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows;

namespace Praxis.Desktop;

// Owns the optional notification workflow independently of scanning, framework changes and installation.
public partial class MainWindow
{
    private ManagerUpdateCheck updateCheck = null!;
    private bool startupUpdates, startupAttempted, updateBusy, updateClosed;
    private CancellationTokenSource? updateCancellation;
    private Uri? managerReleasePage;

    private void ConfigureUpdateChecks(ManagerUpdateCheck checker)
    {
        updateCheck = checker;
        startupUpdates = store?.LoadUpdatePreference() == true;
        StartupUpdatesItem.IsChecked = startupUpdates;
        StartupUpdatesItem.IsEnabled = store != null;
        ContentRendered += async (_,_) => await CheckStartupUpdateAsync();
        Closed += (_,_) => { updateClosed = true; updateCancellation?.Cancel(); };
    }

    internal Task CheckStartupUpdateAsync()
    {
        if (startupAttempted) return Task.CompletedTask;
        startupAttempted = true;
        return startupUpdates ? CheckManagerUpdateAsync(manual:false) : Task.CompletedTask;
    }

    internal async Task CheckManagerUpdateAsync(bool manual)
    {
        if (updateBusy || updateClosed) return;
        updateBusy = true;
        CheckUpdatesItem.IsEnabled = false;
        using var cancellation = new CancellationTokenSource();
        updateCancellation = cancellation;
        try
        {
            var result = await updateCheck.CheckAsync(ManagerUpdateCheck.RunningVersion,cancellation.Token);
            if (!updateClosed && (manual || result.State == ManagerUpdateState.Available))
            {
                managerReleasePage = result.ReleasePage;
                ManagerUpdateMessage.Text = result.Message;
                ManagerReleasePage.Visibility = managerReleasePage == null ? Visibility.Collapsed : Visibility.Visible;
                ManagerUpdateNotice.Visibility = Visibility.Visible;
            }
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested) { }
        finally
        {
            updateCancellation = null;
            updateBusy = false;
            if (!updateClosed) CheckUpdatesItem.IsEnabled = true;
        }
    }

    internal void SetStartupUpdatePreference(bool enabled)
    {
        if (store == null) throw new IOException("A temporary Manager session cannot save preferences.");
        store.SaveUpdatePreference(enabled);
        startupUpdates = enabled;
        StartupUpdatesItem.IsChecked = startupUpdates;
    }

    private async void CheckUpdatesClick(object sender,RoutedEventArgs e) => await CheckManagerUpdateAsync(manual:true);

    private void StartupUpdatesClick(object sender,RoutedEventArgs e)
    {
        try { SetStartupUpdatePreference(StartupUpdatesItem.IsChecked); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            StartupUpdatesItem.IsChecked = startupUpdates;
            MessageBox.Show(this,$"Could not save your update-check preference. {error.Message}","Check for updates",MessageBoxButton.OK,MessageBoxImage.Warning);
        }
    }

    private void DismissUpdateClick(object sender,RoutedEventArgs e) => ManagerUpdateNotice.Visibility = Visibility.Collapsed;

    private void OpenReleasePageClick(object sender,RoutedEventArgs e)
    {
        if (managerReleasePage == null) return;
        try { Process.Start(new ProcessStartInfo(managerReleasePage.AbsoluteUri) { UseShellExecute = true }); }
        catch (Exception error) when (error is Win32Exception or InvalidOperationException)
        { MessageBox.Show(this,"Could not open the release page in your browser.","Check for updates",MessageBoxButton.OK,MessageBoxImage.Warning); }
    }
}
