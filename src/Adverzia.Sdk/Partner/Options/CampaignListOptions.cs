using System.Collections.Generic;

namespace Adverzia.Sdk.Partner.Options
{
    public sealed class CampaignListOptions
    {
        public long? CategoryId { get; set; }
        public bool? Published { get; set; }

        /// <summary>Either <c>fixed</c> or <c>percentage_sale</c>.</summary>
        public string? CommissionType { get; set; }

        internal Dictionary<string, string> ToQuery()
        {
            var query = new Dictionary<string, string>();
            if (CategoryId.HasValue) query["category_id"] = CategoryId.Value.ToString();
            if (Published.HasValue) query["published"] = Published.Value ? "1" : "0";
            if (CommissionType != null) query["commission_type"] = CommissionType;
            return query;
        }
    }
}
