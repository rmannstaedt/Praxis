using System.IO;
using System.Windows;
using System.Windows.Threading;

namespace Praxis.Tests;

// Reuses WPF's single application on an STA while giving every offscreen case its own files and windows.
public sealed class DesktopFixture : IDisposable
{
    private readonly Thread thread;
    private readonly Dispatcher dispatcher;

    public DesktopFixture()
    {
        var ready = new TaskCompletionSource<Dispatcher>(TaskCreationOptions.RunContinuationsAsynchronously);
        thread = new Thread(() =>
        {
            try
            {
                var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
                app.Resources.MergedDictionaries.Add(new ResourceDictionary
                {
                    Source = new Uri("/Praxis.Manager;component/Theme.xaml",UriKind.Relative)
                });
                var current = Dispatcher.CurrentDispatcher;
                SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext(current));
                ready.TrySetResult(current);
                Dispatcher.Run();
            }
            catch (Exception error) { ready.TrySetException(error); }
        }) { IsBackground = true, Name = "Praxis offscreen WPF" };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        dispatcher = ready.Task.WaitAsync(TimeSpan.FromSeconds(15)).GetAwaiter().GetResult();
    }

    internal void Run(Action<string> scenario)
    {
        var operation = dispatcher.InvokeAsync(() =>
        {
            const string prefix = "Praxis GUI ";
            var lab = Directory.CreateTempSubdirectory(prefix);
            using var profile = Praxis.Engine.HistoryLocation.Isolate(lab.FullName);
            try { scenario(lab.FullName); }
            finally
            {
                foreach (var window in Application.Current.Windows.Cast<Window>().Reverse().ToArray()) window.Close();
                dispatcher.Invoke(() => { },DispatcherPriority.ApplicationIdle);
                if (lab.Parent?.FullName == Path.TrimEndingDirectorySeparator(Path.GetTempPath()) &&
                    lab.Name.StartsWith(prefix,StringComparison.Ordinal)) lab.Delete(recursive:true);
            }
        });
        operation.Task.WaitAsync(TimeSpan.FromSeconds(60)).GetAwaiter().GetResult();
    }

    public void Dispose()
    {
        dispatcher.BeginInvokeShutdown(DispatcherPriority.Normal);
        if (!thread.Join(TimeSpan.FromSeconds(10))) throw new TimeoutException("The offscreen WPF dispatcher did not stop.");
    }
}
