using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Adverzia.Sdk.Models
{
    /// <summary>Campaign record with aggregate counts, from /v1/partner/analytics/campaigns.</summary>
    public sealed class CampaignAnalytics
    {
        [JsonPropertyName("id")] public long Id { get; set; }
        [JsonPropertyName("name")] public string? Name { get; set; }
        [JsonPropertyName("slug")] public string? Slug { get; set; }
        [JsonPropertyName("published")] public bool? Published { get; set; }
        [JsonPropertyName("commission_type")] public string? CommissionType { get; set; }
        [JsonPropertyName("participants_count")] public long? ParticipantsCount { get; set; }
        [JsonPropertyName("clicks_count")] public long? ClicksCount { get; set; }
        [JsonPropertyName("impressions_count")] public long? ImpressionsCount { get; set; }
        [JsonPropertyName("conversions_count")] public long? ConversionsCount { get; set; }
        [JsonPropertyName("commissions_count")] public long? CommissionsCount { get; set; }

        /// <summary>Sum of commission amounts in integer cents. May arrive as a numeric string from the API.</summary>
        [JsonPropertyName("commissions_sum_amount")] public long? CommissionsSumAmount { get; set; }

        [JsonPropertyName("created_at")] public DateTimeOffset? CreatedAt { get; set; }
        [JsonPropertyName("updated_at")] public DateTimeOffset? UpdatedAt { get; set; }

        [JsonExtensionData] public Dictionary<string, JsonElement>? ExtensionData { get; set; }
    }
}
