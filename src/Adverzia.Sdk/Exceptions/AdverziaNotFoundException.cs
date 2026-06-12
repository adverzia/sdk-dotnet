using System.Net;

namespace Adverzia.Sdk.Exceptions
{
    /// <summary>404 — resource not found, or an invalid/inactive referral code.</summary>
    public sealed class AdverziaNotFoundException : AdverziaApiException
    {
        public AdverziaNotFoundException(string? apiMessage, string? rawBody)
            : base(HttpStatusCode.NotFound, apiMessage ?? "Not found.", rawBody) { }
    }
}
