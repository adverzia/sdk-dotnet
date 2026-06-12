using System.Collections.Generic;

namespace Adverzia.Sdk.Partner.Options
{
    public sealed class ParticipantListOptions
    {
        public long? CampaignId { get; set; }

        /// <summary>One of: pending, active, suspended, inactive.</summary>
        public string? Status { get; set; }

        public string? Locale { get; set; }

        internal Dictionary<string, string> ToQuery()
        {
            var query = new Dictionary<string, string>();
            if (CampaignId.HasValue) query["campaign_id"] = CampaignId.Value.ToString();
            if (Status != null) query["status"] = Status;
            if (Locale != null) query["locale"] = Locale;
            return query;
        }
    }
}
