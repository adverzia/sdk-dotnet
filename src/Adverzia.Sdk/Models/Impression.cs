using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Adverzia.Sdk.Models
{
    public sealed class Impression
    {
        [JsonPropertyName("id")] public long Id { get; set; }
        [JsonPropertyName("organization_id")] public long? OrganizationId { get; set; }
        [JsonPropertyName("participant_id")] public long? ParticipantId { get; set; }
        [JsonPropertyName("campaign_id")] public long? CampaignId { get; set; }
        [JsonPropertyName("url_id")] public long? UrlId { get; set; }
        [JsonPropertyName("ip")] public string? Ip { get; set; }
        [JsonPropertyName("location")] public JsonElement? Location { get; set; }
        [JsonPropertyName("url")] public string? Url { get; set; }
        [JsonPropertyName("metadata")] public JsonElement? Metadata { get; set; }
        [JsonPropertyName("created_at")] public DateTimeOffset? CreatedAt { get; set; }
        [JsonPropertyName("updated_at")] public DateTimeOffset? UpdatedAt { get; set; }

        [JsonPropertyName("participant")] public Participant? Participant { get; set; }
        [JsonPropertyName("campaign")] public Campaign? Campaign { get; set; }

        [JsonExtensionData] public Dictionary<string, JsonElement>? ExtensionData { get; set; }
    }
}
