using System.Diagnostics;
using System.IO;
using System.Text.Json;
using Praxis.Engine;
using static Praxis.Engine.Storage;

namespace Praxis.Tests;

// Tests native discovery in disposable homes to verify routing without sending prompts.
internal sealed class ClientIntegrationVerification(string lab,string codex,string claude)
{
    internal const string InterruptArgument = "--interrupt-client-fixture";
    private string Project => Path.Combine(lab,"Consumer");
    private readonly Manager engine = new(Bundle.BuiltIn);
    private static readonly string[] Expected = Bundle.BuiltIn.Data.Modules.Values.SelectMany(m => m.Skills).Order().ToArray();

    internal static void Run(string codex,string claude)
    {
        var dir = Directory.CreateTempSubdirectory("Praxis clients ");
        using var profile = HistoryLocation.Isolate(dir.FullName);
        Console.WriteLine(dir.FullName);
        var trial = new ClientIntegrationVerification(dir.FullName,Path.GetFullPath(codex),Path.GetFullPath(claude));
        trial.Exercise();
        dir.Delete(true);
    }

    private TestProcess Start(string file,params string[] args)
    {
        var home = Directory.CreateDirectory(Path.Combine(lab,Path.GetFileNameWithoutExtension(file))).FullName;
        var info = new ProcessStartInfo(file)
        {
            WorkingDirectory=Project,UseShellExecute=false,CreateNoWindow=true,
            RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true
        };
        info.Environment.Clear();
        foreach (var name in new[] {"PATH","SystemRoot","COMSPEC","SystemDrive","windir","ProgramFiles","PATHEXT"})
            info.Environment[name] = Environment.GetEnvironmentVariable(name);
        foreach (var name in new[] {"HOME","USERPROFILE","LOCALAPPDATA","APPDATA","TEMP","TMP","CODEX_HOME"})
            info.Environment[name] = home;
        info.Environment["CLAUDE_CONFIG_DIR"] = Directory.CreateDirectory(Path.Combine(home,".claude")).FullName;
        info.Environment["CLAUDE_CODE_DISABLE_NONESSENTIAL_TRAFFIC"] = "1";
        info.Environment["DISABLE_AUTOUPDATER"] = "1";
        info.Environment["ANTHROPIC_BASE_URL"] = "http://127.0.0.1:1";
        foreach (var arg in args) info.ArgumentList.Add(arg);
        var trial = TestProcess.Start(info);
        try
        {
            trial.Host.BeginErrorReadLine();
            return trial;
        }
        catch
        {
            trial.Dispose();
            throw;
        }
    }

    private static void Stop(TestProcess child)
    {
        child.Host.StandardInput.Close();
        child.WaitForExit(TimeSpan.FromSeconds(10),"Coding tool inventory shutdown");
    }

    private string[] Codex()
    {
        using var trial = Start(codex,"app-server");
        var child = trial.Host;
        JsonElement Reply(int id)
        {
            using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            for (int i=0;i<100;i++)
            {
                string? line = child.StandardOutput.ReadLineAsync(deadline.Token).AsTask().WaitAsync(deadline.Token).GetAwaiter().GetResult();
                if (line == null) break;
                var message = JsonSerializer.Deserialize<JsonElement>(line);
                if (message.TryGetProperty("id",out var key) && key.GetInt32() == id) return message.GetProperty("result");
            }
            throw new InvalidDataException("Missing Codex inventory reply.");
        }
        try
        {
            child.StandardInput.WriteLine("""{"id":1,"method":"initialize","params":{"clientInfo":{"name":"praxis-trial","title":"Praxis inventory","version":"1.0.0"}}}""");
            Reply(1);
            child.StandardInput.WriteLine("""{"method":"initialized"}""");
            child.StandardInput.WriteLine(JsonSerializer.Serialize(new { id=2,method="skills/list",
                @params=new { cwds=new[] {Project},forceReload=true } }));
            var data = Reply(2).GetProperty("data")[0];
            Require(data.GetProperty("cwd").GetString() == Project,"Unexpected Codex project.");
            var matches = data.GetProperty("skills").EnumerateArray().Where(s =>
                s.GetProperty("path").GetString()!.StartsWith(Project+"\\",StringComparison.OrdinalIgnoreCase)).ToArray();
            Require(matches.All(s => s.GetProperty("enabled").GetBoolean()),"Disabled project skill.");
            return matches.Select(s => s.GetProperty("name").GetString()!).Order().ToArray();
        }
        finally { Stop(trial); }
    }

    private string[] Claude()
    {
        using var trial = Start(claude,"--print","--verbose","--input-format","stream-json","--output-format","stream-json",
            "--no-session-persistence","--strict-mcp-config","--setting-sources","project","--tools","","--permission-mode","dontAsk");
        var child = trial.Host;
        var output = child.StandardOutput.ReadToEndAsync();
        try
        {
            child.StandardInput.WriteLine("""{"type":"control_request","request_id":"inventory","request":{"subtype":"initialize","hooks":{}}}""");
        }
        finally { Stop(trial); }
        var result = output.WaitAsync(TimeSpan.FromSeconds(10)).GetAwaiter().GetResult().Split('\n',StringSplitOptions.RemoveEmptyEntries)
            .Select(s => JsonSerializer.Deserialize<JsonElement>(s)).Single(s => s.GetProperty("type").GetString()=="control_response")
            .GetProperty("response");
        Require(result.GetProperty("subtype").GetString()=="success" && result.GetProperty("request_id").GetString()=="inventory",
            "Missing Claude Code inventory.");
        // Claude can ship a built-in command with the same name as a project skill.
        return result.GetProperty("response").GetProperty("commands").EnumerateArray()
            .Where(command => !command.TryGetProperty("builtin",out var builtin) || builtin.ValueKind != JsonValueKind.True)
            .Select(command => command.GetProperty("name").GetString()!)
            .Where(Expected.Contains).Order().ToArray();
    }

    private string[] Snapshot() => Directory.EnumerateFiles(Project,"*",SearchOption.AllDirectories)
        .Where(f => !f.StartsWith(Path.Combine(Project,".git") + "\\",StringComparison.OrdinalIgnoreCase))
        .Order(StringComparer.Ordinal).Select(f => f+" "+Hash(File.ReadAllBytes(f))).ToArray();

    private void Verify(string client,string[] files) => Verify([client],files);

    private void Verify(string[] clients,string[] files)
    {
        var status = engine.Inspect(Project);
        Require(status.InstalledTools.SequenceEqual(clients) && status is { Recovery:false,Conflict:null,Issue:null },"Unexpected project state.");
        var first = Codex();
        var second = Claude();
        Require(first.SequenceEqual(clients.Contains(CodingTools.Codex) ? Expected : []) &&
                second.SequenceEqual(clients.Contains(CodingTools.ClaudeCode) ? Expected : []),
            $"Inventory mismatch. Codex {first.Length}, Claude Code {second.Length}.");
        Require(Snapshot().SequenceEqual(files),"Client files changed.");
        Console.WriteLine($"PASS {(clients.Length == 0 ? "uninstalled" : string.Join(" + ",clients))} · Codex {first.Length}, Claude Code {second.Length}, matching bytes");
    }

    internal static void Interrupt(string project,string client)
    {
        var parent = Directory.GetParent(project)!;
        Require(parent.Parent?.FullName == Path.TrimEndingDirectorySeparator(Path.GetTempPath()) &&
            parent.Name.StartsWith("Praxis clients ",StringComparison.Ordinal) && Path.GetFileName(project) == "Consumer",
            "Expected an isolated client test.");
        using var profile = HistoryLocation.Isolate(parent.FullName);
        var manager = new Manager(Bundle.BuiltIn);
        var plan = manager.Move(project,client);
        manager.Execute(plan,(phase,index) =>
        {
            if (phase == "published" && plan.Changes[index].Kind == Change.Retire) Environment.Exit(73);
        });
        throw new InvalidOperationException("Interruption missed.");
    }

    private void CrashAndRecover(string client)
    {
        using var child = TestProcess.Start(new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = Project, UseShellExecute = false, CreateNoWindow = true,
            ArgumentList = { typeof(ClientIntegrationVerification).Assembly.Location,InterruptArgument,client }
        });
        child.WaitForExit(TimeSpan.FromMinutes(1),$"Interrupted move trial in {Project}");
        Require(child.Host.ExitCode == 73 && engine.Inspect(Project).Recovery,"Expected interrupted move.");
        var restarted = new Manager(Bundle.BuiltIn);
        restarted.Apply(restarted.Undo(Project,true));
    }

    private void Exercise()
    {
        Directory.CreateDirectory(Project);
        using (var git = Start("git","init","--template=","--quiet"))
        {
            Stop(git);
            Require(git.Host.ExitCode == 0,"Cannot create test project.");
        }
        File.WriteAllText(Path.Combine(Project,"AGENTS.md"),"Keep local checks.");
        var before = Snapshot();
        engine.Apply(engine.Plan(Project,["wpf"]));
        var first = Snapshot();
        Verify("codex",first);
        CrashAndRecover("claude-code");
        Verify("codex",first);
        engine.Apply(engine.Move(Project,"claude-code"));
        var second = Snapshot();
        Verify("claude-code",second);
        CrashAndRecover("codex");
        Verify("claude-code",second);
        engine.Apply(engine.Move(Project,"codex"));
        Verify("codex",first);
        engine.Apply(engine.Undo(Project));
        Verify("claude-code",second);
        string[] both = [CodingTools.Codex,CodingTools.ClaudeCode];
        engine.Apply(engine.ChangeTools(Project,both));
        Verify(both,Snapshot());
        engine.Apply(engine.Undo(Project));
        Verify("claude-code",second);
        engine.Apply(engine.Uninstall(Project));
        Verify([],before);
        engine.Apply(engine.Plan(Project,["wpf"],both));
        Verify(both,Snapshot());
        engine.Apply(engine.Uninstall(Project));
        Verify([],before);
    }
}
