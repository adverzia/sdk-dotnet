using System.Text.Json.Serialization;

namespace Adverzia.Sdk.Models
{
    /// <summary>Report from /v1/partner/analytics/conversion-ratio.</summary>
    public sealed class ConversionRatioReport
    {
        [JsonPropertyName("period")] public DateRangePeriod? Period { get; set; }
        [JsonPropertyName("clicks")] public long Clicks { get; set; }
        [JsonPropertyName("conversions")] public long Conversions { get; set; }

        /// <summary>Conversion rate as a PERCENTAGE rounded to 2 decimals (e.g. 7.35 for 7.35%); 0 when there are no clicks.</summary>
        [JsonPropertyName("ratio")] public double Ratio { get; set; }
    }

    public sealed class DateRangePeriod
    {
        [JsonPropertyName("from")] public string? From { get; set; }
        [JsonPropertyName("to")] public string? To { get; set; }
    }
}
