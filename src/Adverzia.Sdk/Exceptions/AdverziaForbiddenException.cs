using System.Net;

namespace Adverzia.Sdk.Exceptions
{
    /// <summary>
    /// 403 — the token lacks the required ability for this endpoint, or the
    /// caller's IP is not on the token's IP whitelist.
    /// </summary>
    public sealed class AdverziaForbiddenException : AdverziaApiException
    {
        public AdverziaForbiddenException(string? apiMessage, string? rawBody)
            : base(HttpStatusCode.Forbidden, apiMessage ?? "Forbidden. The token may lack the required ability or the caller IP is not whitelisted.", rawBody) { }
    }
}
