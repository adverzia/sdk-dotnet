using System.Net;
using System.Text;

namespace Adverzia.Sdk.Tests.Support;

/// <summary>
/// Delegate-based HttpMessageHandler that records every request (including
/// its body, read eagerly before disposal) and replays canned responses.
/// </summary>
public sealed class MockHttpMessageHandler : HttpMessageHandler
{
    private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;

    public List<HttpRequestMessage> Requests { get; } = new();
    public List<string?> RequestBodies { get; } = new();

    public MockHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
        => _responder = responder;

    public MockHttpMessageHandler(HttpStatusCode statusCode, string body, string mediaType = "application/json")
        : this(_ => Respond(statusCode, body, mediaType)) { }

    public static HttpResponseMessage Respond(HttpStatusCode statusCode, string body, string mediaType = "application/json")
        => new(statusCode) { Content = new StringContent(body, Encoding.UTF8, mediaType) };

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Requests.Add(request);
        RequestBodies.Add(request.Content == null ? null : await request.Content.ReadAsStringAsync(cancellationToken));
        return _responder(request);
    }
}
