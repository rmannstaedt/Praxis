using System.Windows.Controls;

namespace Praxis.Desktop;

// Runs assessment reads off the dispatcher and reports waits that outlast the normal quick path.
internal static class AssessmentPreparation
{
    internal const string Working = "Working… preparing assessment…";

    internal static async Task<T> RunAsync<T>(Func<T> prepare,TextBlock status)
    {
        var previous = status.Text;
        using var waiting = new CancellationTokenSource();
        var work = Task.Run(prepare);
        var delay = Task.Delay(TimeSpan.FromSeconds(2),waiting.Token);
        var showProgress = await Task.WhenAny(work,delay) == delay && !work.IsCompleted;
        if (showProgress) status.Text = Working;
        try { return await work; }
        finally
        {
            waiting.Cancel();
            if (showProgress && status.Text == Working) status.Text = previous;
        }
    }
}
