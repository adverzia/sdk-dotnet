using System.Net;

namespace Adverzia.Sdk.Exceptions
{
    /// <summary>401 — missing, invalid, or revoked API token.</summary>
    public sealed class AdverziaAuthenticationException : AdverziaApiException
    {
        public AdverziaAuthenticationException(string? apiMessage, string? rawBody)
            : base(HttpStatusCode.Unauthorized, apiMessage ?? "Authentication failed. Check the API token.", rawBody) { }
    }
}
