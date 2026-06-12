using System;
using System.Net;

namespace Adverzia.Sdk.Exceptions
{
    /// <summary>429 — rate limit exceeded (60 requests/minute per surface).</summary>
    public sealed class AdverziaRateLimitException : AdverziaApiException
    {
        /// <summary>Value of the Retry-After header, when the server sent one.</summary>
        public TimeSpan? RetryAfter { get; }

        public AdverziaRateLimitException(string? apiMessage, string? rawBody, TimeSpan? retryAfter)
            : base((HttpStatusCode)429, apiMessage ?? "Rate limit exceeded.", rawBody)
        {
            RetryAfter = retryAfter;
        }
    }
}
