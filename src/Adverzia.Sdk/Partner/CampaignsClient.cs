using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Adverzia.Sdk.Http;
using Adverzia.Sdk.Models;
using Adverzia.Sdk.Partner.Options;

namespace Adverzia.Sdk.Partner
{
    /// <summary>GET /v1/partner/campaigns — requires the <c>view_campaigns</c> ability.</summary>
    public sealed class CampaignsClient
    {
        private readonly ApiConnection _connection;

        internal CampaignsClient(ApiConnection connection) => _connection = connection;

        public Task<IReadOnlyList<Campaign>> ListAsync(CampaignListOptions? options = null, CancellationToken cancellationToken = default)
            => _connection.GetAsync<IReadOnlyList<Campaign>>("v1/partner/campaigns", options?.ToQuery(), cancellationToken);
    }
}
