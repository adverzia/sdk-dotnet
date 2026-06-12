using System;
using System.Net.Http;
using Adverzia.Sdk.Http;
using Adverzia.Sdk.Partner;
using Adverzia.Sdk.Tracking;

namespace Adverzia.Sdk
{
    /// <summary>
    /// Entry point for the Adverzia API.
    /// </summary>
    /// <remarks>
    /// Tracking endpoints are public (keyed by referral code); the Partner API
    /// requires a Personal Access Token created in the Adverzia dashboard
    /// (Settings → API Tokens, Pro plan).
    /// Reuse one instance for the lifetime of the application — do not create
    /// a client per request.
    /// </remarks>
    public sealed class AdverziaClient : IDisposable
    {
        private readonly HttpClient? _ownedHttpClient;

        /// <summary>
        /// Creates a client over an externally managed <see cref="HttpClient"/>
        /// (e.g. from IHttpClientFactory). The HttpClient is not mutated and
        /// not disposed by this instance.
        /// </summary>
        public AdverziaClient(HttpClient httpClient, AdverziaClientOptions options)
            : this(httpClient, options, ownsClient: false) { }

        /// <summary>Convenience constructor for Partner API + tracking usage; owns its HttpClient.</summary>
        public AdverziaClient(string apiToken, string baseUrl = "https://api.adverzia.it")
            : this(new AdverziaClientOptions { ApiToken = apiToken, BaseUrl = baseUrl }) { }

        /// <summary>Convenience constructor; owns its HttpClient. Leave ApiToken null for tracking-only usage.</summary>
        public AdverziaClient(AdverziaClientOptions options)
            : this(CreateHttpClient(options), options, ownsClient: true) { }

        private AdverziaClient(HttpClient httpClient, AdverziaClientOptions options, bool ownsClient)
        {
            if (ownsClient) _ownedHttpClient = httpClient;

            var connection = new ApiConnection(httpClient, options);

            Tracking = new TrackingClient(connection);
            Campaigns = new CampaignsClient(connection);
            Urls = new UrlsClient(connection);
            Participants = new ParticipantsClient(connection);
            Clicks = new ClicksClient(connection);
            Impressions = new ImpressionsClient(connection);
            Analytics = new AnalyticsClient(connection);
        }

        /// <summary>Server-side customer/conversion tracking (no token required).</summary>
        public TrackingClient Tracking { get; }

        public CampaignsClient Campaigns { get; }
        public UrlsClient Urls { get; }
        public ParticipantsClient Participants { get; }
        public ClicksClient Clicks { get; }
        public ImpressionsClient Impressions { get; }
        public AnalyticsClient Analytics { get; }

        private static HttpClient CreateHttpClient(AdverziaClientOptions options)
        {
            if (options == null) throw new ArgumentNullException(nameof(options));
            return new HttpClient { Timeout = options.Timeout };
        }

        public void Dispose() => _ownedHttpClient?.Dispose();
    }
}
