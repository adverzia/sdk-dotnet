using System.Threading;
using System.Threading.Tasks;
using Adverzia.Sdk.Http;
using Adverzia.Sdk.Models;
using Adverzia.Sdk.Partner.Options;

namespace Adverzia.Sdk.Partner
{
    /// <summary>GET /v1/partner/impressions — requires the <c>view_analytics</c> ability.</summary>
    public sealed class ImpressionsClient
    {
        private readonly ApiConnection _connection;

        internal ImpressionsClient(ApiConnection connection) => _connection = connection;

        public Task<PaginatedResponse<Impression>> ListAsync(ImpressionListOptions? options = null, CancellationToken cancellationToken = default)
            => _connection.GetAsync<PaginatedResponse<Impression>>("v1/partner/impressions", options?.ToQuery(), cancellationToken);
    }
}
