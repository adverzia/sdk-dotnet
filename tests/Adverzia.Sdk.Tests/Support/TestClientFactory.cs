using System.Net;

namespace Adverzia.Sdk.Tests.Support;

public static class TestClientFactory
{
    public const string BaseUrl = "https://api.test.local";

    public static (AdverziaClient Client, MockHttpMessageHandler Handler) Create(
        HttpStatusCode statusCode, string body, string? apiToken = "test-token")
    {
        var handler = new MockHttpMessageHandler(statusCode, body);
        return (Wrap(handler, apiToken), handler);
    }

    public static (AdverziaClient Client, MockHttpMessageHandler Handler) Create(
        Func<HttpRequestMessage, HttpResponseMessage> responder, string? apiToken = "test-token")
    {
        var handler = new MockHttpMessageHandler(responder);
        return (Wrap(handler, apiToken), handler);
    }

    public static (AdverziaClient Client, MockHttpMessageHandler Handler) CreateWithFixture(
        string fixtureName, string? apiToken = "test-token")
        => Create(HttpStatusCode.OK, Fixture(fixtureName), apiToken);

    public static string Fixture(string name)
        => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", name));

    private static AdverziaClient Wrap(MockHttpMessageHandler handler, string? apiToken)
        => new(new HttpClient(handler), new AdverziaClientOptions { BaseUrl = BaseUrl, ApiToken = apiToken });
}
