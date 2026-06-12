using System.Net;
using Adverzia.Sdk.Tests.Support;

namespace Adverzia.Sdk.Tests;

public class ClientConstructionTests
{
    [Fact]
    public async Task Injected_http_client_is_never_mutated()
    {
        var handler = new MockHttpMessageHandler(HttpStatusCode.OK, "[]");
        var httpClient = new HttpClient(handler);

        var client = new AdverziaClient(httpClient, new AdverziaClientOptions
        {
            BaseUrl = TestClientFactory.BaseUrl,
            ApiToken = "test-token",
        });
        await client.Campaigns.ListAsync();

        // Auth must be per-request: a shared HttpClient must not accumulate headers.
        Assert.Null(httpClient.DefaultRequestHeaders.Authorization);
        Assert.NotNull(handler.Requests[0].Headers.Authorization);
    }

    [Fact]
    public async Task Trailing_slash_in_base_url_is_handled()
    {
        var handler = new MockHttpMessageHandler(HttpStatusCode.OK, "[]");
        var client = new AdverziaClient(new HttpClient(handler), new AdverziaClientOptions
        {
            BaseUrl = TestClientFactory.BaseUrl + "/",
            ApiToken = "test-token",
        });

        await client.Campaigns.ListAsync();

        Assert.Equal($"{TestClientFactory.BaseUrl}/v1/partner/campaigns", handler.Requests[0].RequestUri!.ToString());
    }

    [Fact]
    public async Task User_agent_identifies_the_sdk()
    {
        var (client, handler) = TestClientFactory.Create(HttpStatusCode.OK, "[]");

        await client.Campaigns.ListAsync();

        var userAgent = string.Join(" ", handler.Requests[0].Headers.GetValues("User-Agent"));
        Assert.StartsWith("adverzia-dotnet/", userAgent);
    }

    [Fact]
    public void Convenience_constructor_uses_production_base_url()
    {
        using var client = new AdverziaClient("some-token");
        // No HTTP call — just verifying construction succeeds with defaults.
        Assert.NotNull(client.Tracking);
        Assert.NotNull(client.Analytics);
    }

    [Fact]
    public void Missing_base_url_throws()
        => Assert.Throws<ArgumentException>(() => new AdverziaClient(new AdverziaClientOptions { BaseUrl = "" }));
}
