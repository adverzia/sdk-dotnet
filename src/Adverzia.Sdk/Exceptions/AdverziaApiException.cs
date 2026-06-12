using System.Net;

namespace Adverzia.Sdk.Exceptions
{
    /// <summary>The API returned a non-success HTTP status code.</summary>
    public class AdverziaApiException : AdverziaException
    {
        /// <summary>HTTP status code of the response.</summary>
        public HttpStatusCode StatusCode { get; }

        /// <summary>
        /// Error message parsed from the JSON response body (the API uses both
        /// an <c>error</c> and a <c>message</c> key depending on the endpoint).
        /// </summary>
        public string? ApiMessage { get; }

        /// <summary>Raw response body, useful for diagnostics.</summary>
        public string? RawBody { get; }

        public AdverziaApiException(HttpStatusCode statusCode, string? apiMessage, string? rawBody)
            : base(apiMessage ?? $"Adverzia API request failed with status {(int)statusCode}.")
        {
            StatusCode = statusCode;
            ApiMessage = apiMessage;
            RawBody = rawBody;
        }
    }
}
