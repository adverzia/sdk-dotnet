using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Adverzia.Sdk.Models
{
    /// <summary>Time-series report from /v1/partner/analytics/clicks-vs-conversions.</summary>
    public sealed class ClicksVsConversionsReport
    {
        [JsonPropertyName("clicks")] public IReadOnlyList<DailyCount> Clicks { get; set; } = new List<DailyCount>();
        [JsonPropertyName("impressions")] public IReadOnlyList<DailyCount> Impressions { get; set; } = new List<DailyCount>();
        [JsonPropertyName("conversions")] public IReadOnlyList<DailyCount> Conversions { get; set; } = new List<DailyCount>();
    }

    public sealed class DailyCount
    {
        /// <summary>Date as <c>yyyy-MM-dd</c>.</summary>
        [JsonPropertyName("date")] public string Date { get; set; } = string.Empty;

        [JsonPropertyName("count")] public long Count { get; set; }
    }
}
