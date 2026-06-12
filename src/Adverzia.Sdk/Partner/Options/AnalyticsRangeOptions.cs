using System;
using System.Collections.Generic;
using System.Globalization;

namespace Adverzia.Sdk.Partner.Options
{
    public class AnalyticsRangeOptions
    {
        public long? CampaignId { get; set; }

        /// <summary>Start of the reporting window (date part only; API default: 3 months ago).</summary>
        public DateTime? From { get; set; }

        /// <summary>End of the reporting window (date part only; API default: today).</summary>
        public DateTime? To { get; set; }

        internal virtual Dictionary<string, string> ToQuery()
        {
            var query = new Dictionary<string, string>();
            if (CampaignId.HasValue) query["campaign_id"] = CampaignId.Value.ToString();
            if (From.HasValue) query["from"] = From.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            if (To.HasValue) query["to"] = To.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            return query;
        }
    }
}
