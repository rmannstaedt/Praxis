using System.Diagnostics;
using System.Text;

namespace Praxis.ClientInventory;

// Starts only the selected executable in a disposable environment and owns its bounded lifetime.
internal static class ClientProcess
{
    private const int OutputLimit = 1024 * 1024;

    internal static string? FindExecutable(string name,string? specified = null)
    {
        if (specified != null)
            return Path.IsPathFullyQualified(specified) && Path.GetExtension(specified).Equals(".exe",StringComparison.OrdinalIgnoreCase) &&
                File.Exists(specified) ? Path.GetFullPath(specified) : null;

        string file = name + ".exe";
        var candidates = (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator,StringSplitOptions.RemoveEmptyEntries)
            .Select(p => p.Trim('"')).Where(Path.IsPathFullyQualified).Select(p => Path.Combine(p,file));
        var user = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        // Check the known native installations, not shell shims or a recursive machine-wide search.
        return candidates.Concat(new[]
        {
            Path.Combine(user,".local","bin",file),
            Path.Combine(appData,"npm","node_modules","@openai","codex","node_modules","@openai","codex-win32-x64",
                "vendor","x86_64-pc-windows-msvc","codex",file),
            Path.Combine(appData,"npm","node_modules","@openai","codex","vendor","x86_64-pc-windows-msvc","codex",file)
        }).FirstOrDefault(p => Path.IsPathFullyQualified(p) && File.Exists(p));
    }

    internal static Task<string> TextAsync(string exe,string cwd,string home,string[] args) =>
        RunAsync(exe,cwd,home,args,async (child,token) =>
        {
            child.StandardInput.Close();
            return await ReadTextAsync(child.StandardOutput,token);
        });

    internal static async Task<T> RunAsync<T>(string exe,string cwd,string home,string[] args,
        Func<Process,CancellationToken,Task<T>> exchange)
    {
        var info = IsolatedStart(exe,cwd,home,args);
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        using var child = Process.Start(info) ?? throw new IOException("Could not start the inventory process.");
        var errors = ReadTextAsync(child.StandardError,deadline.Token);
        Task<T>? operation = null;
        Task<string>? drain = null;
        try
        {
            // WaitAsync bounds the caller even if a platform pipe read does not honour its own token.
            operation = exchange(child,deadline.Token);
            T value = await operation.WaitAsync(deadline.Token);
            child.StandardInput.Close();
            // Drain remaining notifications before waiting for normal exit, so a full pipe cannot deadlock it.
            drain = ReadTextAsync(child.StandardOutput,deadline.Token);
            await drain.WaitAsync(deadline.Token);
            await child.WaitForExitAsync(deadline.Token);
            string diagnostics = await errors.WaitAsync(deadline.Token);
            if (child.ExitCode != 0) throw new IOException($"{Path.GetFileName(exe)} exited {child.ExitCode}: {diagnostics}");
            if (diagnostics.Length > 0) Console.Error.WriteLine($"Client diagnostics: {diagnostics.Trim()}");
            return value;
        }
        catch (OperationCanceledException) when (deadline.IsCancellationRequested)
        {
            throw new TimeoutException($"{Path.GetFileName(exe)} exceeded the 30-second inventory deadline.");
        }
        finally
        {
            using var stop = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            if (!child.HasExited)
            {
                // End only the owned child tree; never enumerate or terminate other client sessions.
                try { child.Kill(entireProcessTree:true); }
                catch (InvalidOperationException) when (child.HasExited) { /* Exit raced with cancellation. */ }
                await child.WaitForExitAsync(stop.Token);
            }
            await deadline.CancelAsync();
            try { await Task.WhenAll(errors,operation ?? Task.CompletedTask,drain ?? Task.CompletedTask).WaitAsync(stop.Token); }
            catch (Exception ex)
            { Console.Error.WriteLine($"Diagnostic stream: {ex.Message}"); }
        }
    }

    private static ProcessStartInfo IsolatedStart(string exe,string cwd,string home,string[] args)
    {
        var info = new ProcessStartInfo(exe)
        {
            WorkingDirectory = cwd, UseShellExecute = false, CreateNoWindow = true,
            RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true,
            StandardInputEncoding = new UTF8Encoding(false), StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8
        };
        info.Environment.Clear();
        foreach (var name in new[] {"PATH","SystemRoot","COMSPEC","SystemDrive","windir","ProgramFiles","ProgramFiles(x86)","PATHEXT","PROCESSOR_ARCHITECTURE"})
            if (Environment.GetEnvironmentVariable(name) is { } value) info.Environment[name] = value;
        foreach (var name in new[] {"HOME","USERPROFILE","LOCALAPPDATA","APPDATA","TEMP","TMP","CODEX_HOME"})
            info.Environment[name] = home;
        info.Environment["CLAUDE_CONFIG_DIR"] = Directory.CreateDirectory(Path.Combine(home,".claude")).FullName;
        foreach (var name in new[] {"CLAUDE_CODE_DISABLE_NONESSENTIAL_TRAFFIC","DISABLE_AUTOUPDATER","DISABLE_TELEMETRY","DISABLE_ERROR_REPORTING","GIT_CONFIG_NOSYSTEM"})
            info.Environment[name] = "1";
        // Inventory has no model request or credentials. Also direct the model endpoints to an unreachable loopback port.
        info.Environment["ANTHROPIC_BASE_URL"] = "http://127.0.0.1:1";
        info.Environment["OPENAI_BASE_URL"] = "http://127.0.0.1:1";
        info.Environment["GIT_CONFIG_GLOBAL"] = Path.Combine(home,"gitconfig");
        info.Environment["GIT_TERMINAL_PROMPT"] = "0";
        foreach (var arg in args) info.ArgumentList.Add(arg);
        return info;
    }

    internal static async Task<string> ReadTextAsync(StreamReader reader,CancellationToken token)
    {
        var text = new StringBuilder();
        var buffer = new char[4096];
        int count;
        while ((count = await reader.ReadAsync(buffer.AsMemory(),token)) != 0)
        {
            if (text.Length + count > OutputLimit) throw new IOException("Inventory output exceeded the limit.");
            text.Append(buffer,0,count);
        }
        return text.ToString();
    }
}
