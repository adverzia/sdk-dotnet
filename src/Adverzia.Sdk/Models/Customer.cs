using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Adverzia.Sdk.Models
{
    public sealed class Customer
    {
        [JsonPropertyName("id")] public long Id { get; set; }
        [JsonPropertyName("organization_id")] public long? OrganizationId { get; set; }
        [JsonPropertyName("participant_id")] public long? ParticipantId { get; set; }
        [JsonPropertyName("campaign_id")] public long? CampaignId { get; set; }

        // camelCase outlier in the API — every other field is snake_case.
        [JsonPropertyName("underReview")] public bool? UnderReview { get; set; }

        /// <summary>The merchant-supplied business identifier (not the numeric primary key).</summary>
        [JsonPropertyName("customer_id")] public string? CustomerId { get; set; }

        [JsonPropertyName("ip")] public string? Ip { get; set; }
        [JsonPropertyName("email")] public string? Email { get; set; }
        [JsonPropertyName("name")] public string? Name { get; set; }
        [JsonPropertyName("last_login")] public DateTimeOffset? LastLogin { get; set; }
        [JsonPropertyName("metadata")] public JsonElement? Metadata { get; set; }
        [JsonPropertyName("created_at")] public DateTimeOffset? CreatedAt { get; set; }
        [JsonPropertyName("updated_at")] public DateTimeOffset? UpdatedAt { get; set; }

        [JsonExtensionData] public Dictionary<string, JsonElement>? ExtensionData { get; set; }
    }
}
