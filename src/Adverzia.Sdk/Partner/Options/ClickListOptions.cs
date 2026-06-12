using System;
using System.Collections.Generic;

namespace Adverzia.Sdk.Partner.Options
{
    public sealed class ClickListOptions
    {
        public long? CampaignId { get; set; }
        public long? ParticipantId { get; set; }

        /// <summary>Filter on the fraud flag.</summary>
        public bool? Fraud { get; set; }

        /// <summary>Page size, 1–100 (API default 25).</summary>
        public int? PerPage { get; set; }

        public int? Page { get; set; }

        internal Dictionary<string, string> ToQuery()
        {
            if (PerPage.HasValue && (PerPage.Value < 1 || PerPage.Value > 100))
                throw new ArgumentOutOfRangeException(nameof(PerPage), "PerPage must be between 1 and 100.");

            var query = new Dictionary<string, string>();
            if (CampaignId.HasValue) query["campaign_id"] = CampaignId.Value.ToString();
            if (ParticipantId.HasValue) query["participant_id"] = ParticipantId.Value.ToString();
            if (Fraud.HasValue) query["fraud"] = Fraud.Value ? "1" : "0";
            if (PerPage.HasValue) query["per_page"] = PerPage.Value.ToString();
            if (Page.HasValue) query["page"] = Page.Value.ToString();
            return query;
        }
    }
}
