using System.Collections.Generic;
using System.Net;

namespace Adverzia.Sdk.Exceptions
{
    /// <summary>422 — the request body failed server-side validation.</summary>
    public sealed class AdverziaValidationException : AdverziaApiException
    {
        private static readonly IReadOnlyDictionary<string, string[]> Empty =
            new Dictionary<string, string[]>();

        /// <summary>Per-field validation errors, as returned by Laravel's <c>errors</c> object.</summary>
        public IReadOnlyDictionary<string, string[]> Errors { get; }

        public AdverziaValidationException(string? apiMessage, string? rawBody, IReadOnlyDictionary<string, string[]>? errors)
            : base((HttpStatusCode)422, apiMessage ?? "Validation failed.", rawBody)
        {
            Errors = errors ?? Empty;
        }
    }
}
