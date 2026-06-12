using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Adverzia.Sdk.Models
{
    public sealed class Campaign
    {
        [JsonPropertyName("id")] public long Id { get; set; }
        [JsonPropertyName("organization_id")] public long? OrganizationId { get; set; }
        [JsonPropertyName("user_id")] public long? UserId { get; set; }
        [JsonPropertyName("category_id")] public long? CategoryId { get; set; }
        [JsonPropertyName("name")] public string? Name { get; set; }
        [JsonPropertyName("slug")] public string? Slug { get; set; }
        [JsonPropertyName("description")] public string? Description { get; set; }
        [JsonPropertyName("share_text")] public string? ShareText { get; set; }
        [JsonPropertyName("landing_page")] public string? LandingPage { get; set; }
        [JsonPropertyName("reward_type")] public string? RewardType { get; set; }

        /// <summary>Either <c>fixed</c> or <c>percentage_sale</c>.</summary>
        [JsonPropertyName("commission_type")] public string? CommissionType { get; set; }

        [JsonPropertyName("reward")] public string? Reward { get; set; }
        [JsonPropertyName("private_campaign")] public bool? PrivateCampaign { get; set; }

        /// <summary>
        /// Integer minor units (cents) for fixed commissions; for
        /// <c>percentage_sale</c> the percentage is stored multiplied by 100.
        /// </summary>
        [JsonPropertyName("reward_price")] public long? RewardPrice { get; set; }

        [JsonPropertyName("auto_approve")] public bool? AutoApprove { get; set; }

        /// <summary>Referral cookie lifetime in minutes.</summary>
        [JsonPropertyName("cookie_life")] public long? CookieLife { get; set; }

        [JsonPropertyName("published")] public bool? Published { get; set; }
        [JsonPropertyName("payout_terms")] public string? PayoutTerms { get; set; }

        /// <summary>Integer cents.</summary>
        [JsonPropertyName("minimum_cash_payout")] public long? MinimumCashPayout { get; set; }

        [JsonPropertyName("trial_period_days")] public long? TrialPeriodDays { get; set; }
        [JsonPropertyName("enable_recurring")] public bool? EnableRecurring { get; set; }
        [JsonPropertyName("recurring_limit")] public long? RecurringLimit { get; set; }
        [JsonPropertyName("recurring_end_date")] public DateTimeOffset? RecurringEndDate { get; set; }
        [JsonPropertyName("created_at")] public DateTimeOffset? CreatedAt { get; set; }
        [JsonPropertyName("updated_at")] public DateTimeOffset? UpdatedAt { get; set; }

        [JsonPropertyName("category")] public CampaignCategory? Category { get; set; }
        [JsonPropertyName("user")] public UserSummary? User { get; set; }

        [JsonExtensionData] public Dictionary<string, JsonElement>? ExtensionData { get; set; }
    }
}
