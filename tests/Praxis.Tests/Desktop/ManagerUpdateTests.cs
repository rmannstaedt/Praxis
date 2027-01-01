using System.IO;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using Praxis.Desktop;
using Xunit;

namespace Praxis.Tests;

// Verifies notification-only release checks with controlled responses, never a network request.
public sealed class ManagerUpdateTests
{
    [Theory]
    [InlineData("1.9.9", "1.9.10", true, "Available")]
    [InlineData("1.9.10", "1.9.10", true, "Current")]
    [InlineData("1.10.0", "1.9.10", true, "Current")]
    [InlineData("1.9.9", "1.9.10", false, "NoInstaller")]
    public async Task ChecksOnlyPublishedInstallerMetadata(string installed,string published,bool installer,string expected)
    {
        using var handler = new Reply(HttpStatusCode.OK,Release(published,installer));
        using var http = new HttpClient(handler);
        var result = await new ManagerUpdateCheck(http).CheckAsync(Version.Parse(installed),TestContext.Current.CancellationToken);
        Assert.Equal(expected,result.State.ToString());
        Assert.Equal(1,handler.Requests);
        Assert.Equal(expected == "Available",result.ReleasePage != null);
    }

    [Theory]
    [InlineData(true,false)]
    [InlineData(false,true)]
    public async Task IgnoresDraftAndPrerelease(bool draft,bool prerelease)
    {
        using var handler = new Reply(HttpStatusCode.OK,Release("1.9.10",true,draft,prerelease));
        using var http = new HttpClient(handler);
        var result = await new ManagerUpdateCheck(http).CheckAsync(new(1,9,9),TestContext.Current.CancellationToken);
        Assert.Equal(ManagerUpdateState.Unavailable,result.State);
        Assert.Null(result.ReleasePage);
    }

    [Theory]
    [InlineData(HttpStatusCode.Forbidden,"{}")]
    [InlineData(HttpStatusCode.TooManyRequests,"{}")]
    [InlineData(HttpStatusCode.OK,"not json")]
    public async Task UnavailableMetadataNeverOffersDownload(HttpStatusCode status,string content)
    {
        using var handler = new Reply(status,content);
        using var http = new HttpClient(handler);
        var result = await new ManagerUpdateCheck(http).CheckAsync(new(1,9,9),TestContext.Current.CancellationToken);
        Assert.Equal(ManagerUpdateState.Unavailable,result.State);
        Assert.Null(result.ReleasePage);
    }

    [Theory]
    [InlineData("new",123,"NoInstaller")]
    [InlineData("uploaded",0,"NoInstaller")]
    public async Task InstallerMustBeUploadedAndNonempty(string state,int size,string expected)
    {
        string content = Release("1.9.10",true).Replace("\"uploaded\"",$"\"{state}\"").Replace("123",size.ToString(System.Globalization.CultureInfo.InvariantCulture));
        using var handler = new Reply(HttpStatusCode.OK,content);
        using var http = new HttpClient(handler);
        var result = await new ManagerUpdateCheck(http).CheckAsync(new(1,9,9),TestContext.Current.CancellationToken);
        Assert.Equal(expected,result.State.ToString());
        Assert.Null(result.ReleasePage);
    }

    [Fact]
    public async Task MismatchedReleasePageIsNeverOffered()
    {
        using var handler = new Reply(HttpStatusCode.OK,Release("1.9.10",true).Replace("rmannstaedt/Praxis","example/other"));
        using var http = new HttpClient(handler);
        var result = await new ManagerUpdateCheck(http).CheckAsync(new(1,9,9),TestContext.Current.CancellationToken);
        Assert.Equal(ManagerUpdateState.Unavailable,result.State);
        Assert.Null(result.ReleasePage);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task OfflineOrTimeoutReturnsUnavailable(bool timeout)
    {
        using var handler = new FailedReply(timeout);
        using var http = new HttpClient(handler);
        var result = await new ManagerUpdateCheck(http).CheckAsync(new(1,9,9),TestContext.Current.CancellationToken);
        Assert.Equal(ManagerUpdateState.Unavailable,result.State);
        Assert.Null(result.ReleasePage);
    }

    private static string Release(string version,bool installer,bool draft = false,bool prerelease = false) =>
        JsonSerializer.Serialize(new { tag_name = "v"+version, draft, prerelease,
            html_url = "https://github.com/rmannstaedt/Praxis/releases/tag/v"+version,
            assets = new[] { new { name = installer ? $"PraxisManager-{version}-x64.exe" : "source.zip", state = "uploaded", size = 123 } } });

    // Responds to exactly the public metadata request; any additional request is visible to the test.
    private sealed class Reply(HttpStatusCode status,string content) : HttpMessageHandler
    {
        internal int Requests { get; private set; }
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken cancellationToken)
        {
            Requests++;
            Assert.Equal(HttpMethod.Get,request.Method);
            Assert.Equal(ManagerUpdateCheck.Latest,request.RequestUri);
            Assert.Null(request.Headers.Authorization);
            return Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(content) });
        }
    }

    // Simulates transport failures without the network or a real timeout delay.
    private sealed class FailedReply(bool timeout) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken cancellationToken) =>
            Task.FromException<HttpResponseMessage>(timeout ? new TaskCanceledException() : new HttpRequestException("Offline"));
    }
}
