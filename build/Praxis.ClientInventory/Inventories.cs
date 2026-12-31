using System.Diagnostics;
using System.Text.Json;

namespace Praxis.ClientInventory;

// Retains the raw fixture entries, including names, aliases, enabled state and distinct source paths where available.
internal sealed record Inventory(JsonElement[] Entries,int OtherCount);

// Implements only the two local inventory protocols, without sending model or work prompts.
internal static class Inventories
{
    internal static Task<Inventory> ReadAsync(string client,string exe,Fixture fixture) => client == "codex"
        ? ClientProcess.RunAsync(exe,fixture.Cwd,fixture.Home("inventory"),["app-server"],
            (child,token) => CodexAsync(child,token,fixture))
        : ClientProcess.RunAsync(exe,fixture.Cwd,fixture.Home("inventory"),
            ["--print","--verbose","--input-format","stream-json","--output-format","stream-json","--no-session-persistence",
             "--strict-mcp-config","--setting-sources","project","--tools","","--permission-mode","dontAsk",
             ..(fixture.ExtraDirectory is { } extra ? new[] {"--add-dir",extra} : Array.Empty<string>())],ClaudeAsync);

    private static async Task<Inventory> CodexAsync(Process child,CancellationToken token,Fixture fixture)
    {
        await SendAsync(child,token,"""{"id":1,"method":"initialize","params":{"clientInfo":{"name":"praxis-inventory","title":"Praxis client inventory","version":"1.0.0"}}}""");
        await ReplyAsync(child,token,1);
        await SendAsync(child,token,"""{"method":"initialized"}""");
        await SendAsync(child,token,JsonSerializer.Serialize(new { id = 2, method = "skills/list",
            @params = new { cwds = new[] {fixture.Cwd}, forceReload = true } }));
        return CodexResult(await ReplyAsync(child,token,2),fixture.Projects,fixture.Cwd);
    }

    private static async Task SendAsync(Process child,CancellationToken token,string message)
    {
        await child.StandardInput.WriteLineAsync(message.AsMemory(),token);
        await child.StandardInput.FlushAsync(token);
    }

    private static async Task<JsonElement> ReplyAsync(Process child,CancellationToken token,int id)
    {
        for (int i = 0; i < 100; i++)
        {
            string? line = await child.StandardOutput.ReadLineAsync(token);
            if (line == null) break;
            if (line.Length > 1024 * 1024) throw new InvalidDataException("Oversized Codex response.");
            var message = JsonSerializer.Deserialize<JsonElement>(line);
            if (!message.TryGetProperty("id",out var key) || key.ValueKind != JsonValueKind.Number || key.GetInt32() != id) continue;
            if (message.TryGetProperty("error",out var error)) throw new InvalidDataException("Codex inventory error: " + error);
            return message.GetProperty("result");
        }
        throw new InvalidDataException($"Missing Codex response {id}.");
    }

    internal static Inventory CodexResult(JsonElement response,string projects,string cwd)
    {
        var data = response.GetProperty("data").EnumerateArray().Single();
        if (!Path.GetFullPath(data.GetProperty("cwd").GetString()!).Equals(cwd,StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Codex returned a different working directory.");
        var errors = data.GetProperty("errors");
        if (errors.GetArrayLength() != 0) throw new InvalidDataException("Codex reported inventory errors: " + errors);
        var skills = data.GetProperty("skills").EnumerateArray().ToArray();
        // Keep the entire fixture tree, not just descendants of the selected working directory.
        var entries = skills.Where(s => Path.GetFullPath(s.GetProperty("path").GetString()!)
            .StartsWith(projects + Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)).ToArray();
        return new Inventory(entries,skills.Length - entries.Length);
    }

    private static async Task<Inventory> ClaudeAsync(Process child,CancellationToken token)
    {
        await SendAsync(child,token,"""{"type":"control_request","request_id":"inventory","request":{"subtype":"initialize","hooks":{}}}""");
        child.StandardInput.Close();
        return ClaudeResult(await ClientProcess.ReadTextAsync(child.StandardOutput,token));
    }

    internal static Inventory ClaudeResult(string output)
    {
        // An assistant, user, result or other unexpected message is not a successful inventory.
        string[] lines = output.Split('\n',StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (lines.Length != 1) throw new InvalidDataException($"Expected one Claude inventory response; received {lines.Length} messages.");
        var message = JsonSerializer.Deserialize<JsonElement>(lines[0]);
        if (message.GetProperty("type").GetString() != "control_response")
            throw new InvalidDataException("Unexpected Claude inventory response.");
        var response = message.GetProperty("response");
        if (response.GetProperty("subtype").GetString() != "success" || response.GetProperty("request_id").GetString() != "inventory")
            throw new InvalidDataException("Claude inventory was not acknowledged: " + response);
        var commands = response.GetProperty("response").GetProperty("commands").EnumerateArray().ToArray();
        var entries = commands.Where(IsFixtureCommand).ToArray();
        return new Inventory(entries,commands.Length - entries.Length);
    }

    private static bool IsFixtureCommand(JsonElement command) =>
        command.GetProperty("name").GetString()!.StartsWith("px-",StringComparison.Ordinal) ||
        (command.TryGetProperty("description",out var description) && description.GetString() is { } text &&
            text.StartsWith("Praxis disposable ",StringComparison.Ordinal)) ||
        (command.TryGetProperty("aliases",out var aliases) && aliases.EnumerateArray().Any(a => a.GetString()!.StartsWith("px-",StringComparison.Ordinal)));
}
