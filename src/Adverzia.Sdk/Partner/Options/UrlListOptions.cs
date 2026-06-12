using System.Collections.Generic;

namespace Adverzia.Sdk.Partner.Options
{
    public sealed class UrlListOptions
    {
        public long? CampaignId { get; set; }

        internal Dictionary<string, string> ToQuery()
        {
            var query = new Dictionary<string, string>();
            if (CampaignId.HasValue) query["campaign_id"] = CampaignId.Value.ToString();
            return query;
        }
    }
}
