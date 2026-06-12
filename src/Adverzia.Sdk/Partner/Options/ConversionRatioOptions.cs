using System.Collections.Generic;

namespace Adverzia.Sdk.Partner.Options
{
    public sealed class ConversionRatioOptions : AnalyticsRangeOptions
    {
        /// <summary>
        /// Conversion metadata filters, sent as <c>filter[key]=value</c>.
        /// Keys must be alphanumeric/underscore (server-enforced).
        /// </summary>
        public IDictionary<string, string>? MetadataFilter { get; set; }

        internal override Dictionary<string, string> ToQuery()
        {
            var query = base.ToQuery();
            if (MetadataFilter != null)
                foreach (var pair in MetadataFilter)
                    query[$"filter[{pair.Key}]"] = pair.Value;
            return query;
        }
    }
}
