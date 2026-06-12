using System;

namespace Adverzia.Sdk
{
    /// <summary>Configuration for <see cref="AdverziaClient"/>.</summary>
    public sealed class AdverziaClientOptions
    {
        /// <summary>API base URL. Defaults to the production API.</summary>
        public string BaseUrl { get; set; } = "https://api.adverzia.it";

        /// <summary>
        /// Personal Access Token used for the Partner API (Bearer auth).
        /// Optional — the tracking endpoints are public and keyed by referral code.
        /// </summary>
        public string? ApiToken { get; set; }

        /// <summary>
        /// Request timeout. Only applied when the SDK creates and owns its own
        /// <see cref="System.Net.Http.HttpClient"/>; ignored for injected clients.
        /// </summary>
        public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);
    }
}
