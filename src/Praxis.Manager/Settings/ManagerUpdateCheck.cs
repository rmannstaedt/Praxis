using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Praxis.Desktop;

// Separates downloadable releases from ordinary versions and unavailable metadata.
internal enum ManagerUpdateState { Current, Available, NoInstaller, Unavailable }

// Carries a notification only; a release page is offered solely for a verified downloadable release.
internal sealed record ManagerUpdateResult(ManagerUpdateState State,Version Installed,Version? Published,string? Detail,Uri? ReleasePage)
{
    internal string Message => State switch
    {
        ManagerUpdateState.Available => $"Praxis Manager {Published} is available. You have {Installed}. Open the release page to download the installer manually.",
        ManagerUpdateState.Current => $"You have Praxis Manager {Installed}. Latest published release: {Published}. No newer update is available.",
        ManagerUpdateState.NoInstaller => $"You have Praxis Manager {Installed}. Release {Published} does not have a matching downloadable Windows installer.",
        _ => $"Could not check for Manager updates. Installed version: {Installed}. {Detail}"
    };
}

// Fetches public stable-release metadata only, never an installer, credentials or project data.
internal sealed class ManagerUpdateCheck(HttpClient http)
{
    internal static readonly Uri Latest = new("https://api.github.com/repos/rmannstaedt/Praxis/releases/latest");
    private const string ReleasePrefix = "https://github.com/rmannstaedt/Praxis/releases/tag/";
    private static readonly HttpClient PublicClient = new(new HttpClientHandler { AllowAutoRedirect = false })
    {
        Timeout = TimeSpan.FromSeconds(8), MaxResponseContentBufferSize = 1024 * 1024
    };
    internal static ManagerUpdateCheck Public { get; } = new(PublicClient);
    internal static Version RunningVersion => new(typeof(AboutWindow).Assembly.GetName().Version!.ToString(3));

    internal async Task<ManagerUpdateResult> CheckAsync(Version installed,CancellationToken cancellation = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get,Latest);
        request.Headers.UserAgent.ParseAdd($"PraxisManager/{installed}");
        request.Headers.Accept.ParseAdd("application/vnd.github+json");
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
        timeout.CancelAfter(TimeSpan.FromSeconds(8));
        try
        {
            using var response = await http.SendAsync(request,timeout.Token).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
                return Unavailable(installed,$"GitHub returned HTTP {(int)response.StatusCode}.");
            using var json = JsonDocument.Parse(await response.Content.ReadAsByteArrayAsync(timeout.Token).ConfigureAwait(false));
            return Interpret(installed,json.RootElement);
        }
        catch (OperationCanceledException) when (!cancellation.IsCancellationRequested)
        { return Unavailable(installed,"The request timed out."); }
        catch (Exception error) when (error is HttpRequestException or JsonException or InvalidDataException or IOException or InvalidOperationException)
        { return Unavailable(installed,"Release metadata is unavailable or invalid."); }
    }

    internal static ManagerUpdateResult Interpret(Version installed,JsonElement release)
    {
        if (release.ValueKind != JsonValueKind.Object || !False(release,"draft") || !False(release,"prerelease") ||
            !release.TryGetProperty("tag_name",out var tagValue) || tagValue.ValueKind != JsonValueKind.String)
            return Unavailable(installed,"No valid stable published release was returned.");
        string tag = tagValue.GetString()!;
        if (!Regex.IsMatch(tag,@"\Av?[0-9]+\.[0-9]+\.[0-9]+\z",RegexOptions.NonBacktracking) ||
            !Version.TryParse(tag.TrimStart('v'),out var published))
            return Unavailable(installed,"The published version is invalid.");
        if (published <= installed) return new(ManagerUpdateState.Current,installed,published,null,null);
        if (!release.TryGetProperty("assets",out var assets) || assets.ValueKind != JsonValueKind.Array)
            return Unavailable(installed,"The release asset list is invalid.");
        string expected = $"PraxisManager-{published.ToString(3)}-x64.exe";
        if (!assets.EnumerateArray().Any(asset => TextEquals(asset,"name",expected) && TextEquals(asset,"state","uploaded") &&
            asset.TryGetProperty("size",out var size) && size.ValueKind == JsonValueKind.Number && size.TryGetInt64(out long bytes) && bytes > 0))
            return new(ManagerUpdateState.NoInstaller,installed,published,null,null);
        // Never follow a remote-supplied link; verify it and construct the exact canonical page from the numeric tag.
        string page = ReleasePrefix + tag;
        if (!TextEquals(release,"html_url",page)) return Unavailable(installed,"The release page is not the expected Praxis repository.");
        return new(ManagerUpdateState.Available,installed,published,null,new Uri(page));
    }

    private static bool False(JsonElement value,string name) => value.TryGetProperty(name,out var property) && property.ValueKind == JsonValueKind.False;
    private static bool TextEquals(JsonElement value,string name,string expected) => value.ValueKind == JsonValueKind.Object &&
        value.TryGetProperty(name,out var property) && property.ValueKind == JsonValueKind.String && property.GetString() == expected;

    private static ManagerUpdateResult Unavailable(Version installed,string detail) => new(ManagerUpdateState.Unavailable,installed,null,detail,null);
}
