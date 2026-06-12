using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Adverzia.Sdk.Http;
using Adverzia.Sdk.Models;
using Adverzia.Sdk.Partner.Options;

namespace Adverzia.Sdk.Partner
{
    /// <summary>GET /v1/partner/analytics/* — requires the <c>view_analytics</c> ability.</summary>
    public sealed class AnalyticsClient
    {
        private readonly ApiConnection _connection;

        internal AnalyticsClient(ApiConnection connection) => _connection = connection;

        /// <summary>Per-campaign aggregate counts (participants, clicks, impressions, conversions, commissions).</summary>
        public Task<IReadOnlyList<CampaignAnalytics>> GetCampaignAnalyticsAsync(CancellationToken cancellationToken = default)
            => _connection.GetAsync<IReadOnlyList<CampaignAnalytics>>("v1/partner/analytics/campaigns", null, cancellationToken);

        /// <summary>Daily clicks/impressions/conversions time series (default window: last 3 months).</summary>
        public Task<ClicksVsConversionsReport> GetClicksVsConversionsAsync(AnalyticsRangeOptions? options = null, CancellationToken cancellationToken = default)
            => _connection.GetAsync<ClicksVsConversionsReport>("v1/partner/analytics/clicks-vs-conversions", options?.ToQuery(), cancellationToken);

        /// <summary>Clicks-to-conversions ratio for a period, optionally filtered by conversion metadata.</summary>
        public Task<ConversionRatioReport> GetConversionRatioAsync(ConversionRatioOptions? options = null, CancellationToken cancellationToken = default)
            => _connection.GetAsync<ConversionRatioReport>("v1/partner/analytics/conversion-ratio", options?.ToQuery(), cancellationToken);
    }
}
