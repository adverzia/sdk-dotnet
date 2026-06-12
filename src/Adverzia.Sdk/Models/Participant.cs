using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Adverzia.Sdk.Models
{
    public sealed class Participant
    {
        [JsonPropertyName("id")] public long Id { get; set; }
        [JsonPropertyName("created_by")] public long? CreatedBy { get; set; }
        [JsonPropertyName("approved_by")] public long? ApprovedBy { get; set; }
        [JsonPropertyName("campaign_id")] public long? CampaignId { get; set; }
        [JsonPropertyName("name")] public string? Name { get; set; }
        [JsonPropertyName("firstname")] public string? Firstname { get; set; }
        [JsonPropertyName("lastname")] public string? Lastname { get; set; }
        [JsonPropertyName("email")] public string? Email { get; set; }

        /// <summary>The affiliate code used in tracking calls and /r/{code} links.</summary>
        [JsonPropertyName("referral_code")] public string? ReferralCode { get; set; }

        /// <summary>One of: pending, active, suspended, inactive.</summary>
        [JsonPropertyName("status")] public string? Status { get; set; }

        [JsonPropertyName("locale")] public string? Locale { get; set; }

        /// <summary>Integer cents.</summary>
        [JsonPropertyName("awaiting_payout")] public long? AwaitingPayout { get; set; }

        /// <summary>Integer cents.</summary>
        [JsonPropertyName("total_payout")] public long? TotalPayout { get; set; }

        [JsonPropertyName("account_id")] public string? AccountId { get; set; }
        [JsonPropertyName("last_login")] public DateTimeOffset? LastLogin { get; set; }
        [JsonPropertyName("payout_method")] public string? PayoutMethod { get; set; }
        [JsonPropertyName("payout_details")] public JsonElement? PayoutDetails { get; set; }
        [JsonPropertyName("metadata")] public JsonElement? Metadata { get; set; }
        [JsonPropertyName("company")] public JsonElement? Company { get; set; }
        [JsonPropertyName("address")] public JsonElement? Address { get; set; }
        [JsonPropertyName("created_at")] public DateTimeOffset? CreatedAt { get; set; }
        [JsonPropertyName("updated_at")] public DateTimeOffset? UpdatedAt { get; set; }

        [JsonPropertyName("campaign")] public Campaign? Campaign { get; set; }

        [JsonExtensionData] public Dictionary<string, JsonElement>? ExtensionData { get; set; }
    }
}
