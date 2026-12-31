using System.Text.Json;

namespace Praxis.ClientInventory;

// Exercises the fixture and response controls without accessing either installed client.
internal static class InventoryChecks
{
    internal static async Task RunAsync(string root)
    {
        var fixture = await Fixture.CreateAsync(root,"codex","plain-child");
        string parent = Path.Combine(fixture.Projects,"top",".agents","skills","px-shared","SKILL.md");
        string child = Path.Combine(fixture.Cwd,".agents","skills","px-shared","SKILL.md");
        Require(File.Exists(parent) && File.Exists(child),"Missing parent or child fixture.");
        var before = fixture.Snapshot();
        File.AppendAllText(parent,"Changed");
        Require(!before.SequenceEqual(fixture.Snapshot()),"Fixture mutation went undetected.");
        string marked = Directory.CreateDirectory(Path.Combine(root,"marked")).FullName;
        Directory.CreateDirectory(Path.Combine(marked,".claude"));
        try { DisposableDirectory.CheckAncestors(Path.Combine(marked,"child")); }
        catch (IOException ex) when (ex.Message.Contains("real discovery marker",StringComparison.Ordinal)) { marked = ""; }
        Require(marked.Length == 0,"A real ancestor marker was not rejected.");

        var skills = new[]
        {
            new { name = "px-shared", path = parent, enabled = true },
            new { name = "px-shared", path = child, enabled = false },
            new { name = "outside", path = Path.Combine(root,"outside","SKILL.md"), enabled = true }
        };
        JsonElement Reply(string cwd,string[] errors) => JsonSerializer.SerializeToElement(new
        { data = new[] { new { cwd, skills, errors } } });
        var inventory = Inventories.CodexResult(Reply(fixture.Cwd,[]),fixture.Projects,fixture.Cwd);
        Require(inventory.Entries.Length == 2 && inventory.OtherCount == 1 &&
            inventory.Entries[0].GetProperty("path").GetString() == parent &&
            !inventory.Entries[1].GetProperty("enabled").GetBoolean(),"Lost a parent, duplicate or disabled entry.");
        Reject(() => Inventories.CodexResult(Reply(root,[]),fixture.Projects,fixture.Cwd));
        Reject(() => Inventories.CodexResult(Reply(fixture.Cwd,["unreadable"]),fixture.Projects,fixture.Cwd));

        const string claude = """{"type":"control_response","response":{"subtype":"success","request_id":"inventory","response":{"commands":[{"name":"px-declared","aliases":["px-folder"],"source":"project"},{"name":"control"}]}}}""";
        var commands = Inventories.ClaudeResult(claude);
        Require(commands.Entries.Length == 1 && commands.OtherCount == 1 &&
            commands.Entries[0].GetProperty("aliases")[0].GetString() == "px-folder","Lost Claude alias or control count.");
        var qualified = Inventories.ClaudeResult("""{"type":"control_response","response":{"subtype":"success","request_id":"inventory","response":{"commands":[{"name":"app:px-shared","description":"Praxis disposable inventory child-shared"}]}}}""");
        Require(qualified.Entries.Length == 1,"Lost Claude's qualified fixture command.");
        Reject(() => Inventories.ClaudeResult(claude.Replace("success","error",StringComparison.Ordinal)));
        Reject(() => Inventories.ClaudeResult(claude + "\n" + """{"type":"assistant"}"""));
        var empty = Inventories.ClaudeResult("""{"type":"control_response","response":{"subtype":"success","request_id":"inventory","response":{"commands":[]}}}""");
        Require(empty.Entries.Length == 0 && empty.OtherCount == 0,"Empty inventory misclassified.");
    }

    private static void Reject(Func<Inventory> run)
    {
        try { run(); }
        catch (Exception ex) when (ex is InvalidDataException or InvalidOperationException) { return; }
        throw new InvalidDataException("Invalid response was accepted.");
    }

    private static void Require(bool condition,string message)
    {
        if (!condition) throw new InvalidDataException(message);
    }
}
