using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Adverzia.Sdk.Models
{
    public sealed class ReferralUrl
    {
        [JsonPropertyName("id")] public long Id { get; set; }
        [JsonPropertyName("organization_id")] public long? OrganizationId { get; set; }
        [JsonPropertyName("user_id")] public long? UserId { get; set; }
        [JsonPropertyName("campaign_id")] public long? CampaignId { get; set; }
        [JsonPropertyName("participant_id")] public long? ParticipantId { get; set; }

        /// <summary>The short link, e.g. <c>https://advz.it/r/{code}</c>.</summary>
        [JsonPropertyName("shortened_url")] public string? ShortenedUrl { get; set; }

        [JsonPropertyName("original_url")] public string? OriginalUrl { get; set; }
        [JsonPropertyName("fb_shares")] public long? FbShares { get; set; }
        [JsonPropertyName("twitter_shares")] public long? TwitterShares { get; set; }
        [JsonPropertyName("email_shares")] public long? EmailShares { get; set; }
        [JsonPropertyName("linkedin_shares")] public long? LinkedinShares { get; set; }
        [JsonPropertyName("whatsapp_shares")] public long? WhatsappShares { get; set; }
        [JsonPropertyName("clicks_count")] public long? ClicksCount { get; set; }
        [JsonPropertyName("impressions_count")] public long? ImpressionsCount { get; set; }
        [JsonPropertyName("conversions_count")] public long? ConversionsCount { get; set; }
        [JsonPropertyName("created_at")] public DateTimeOffset? CreatedAt { get; set; }
        [JsonPropertyName("updated_at")] public DateTimeOffset? UpdatedAt { get; set; }

        [JsonPropertyName("campaign")] public Campaign? Campaign { get; set; }
        [JsonPropertyName("participant")] public Participant? Participant { get; set; }

        [JsonExtensionData] public Dictionary<string, JsonElement>? ExtensionData { get; set; }
    }
}
