using System.Threading;
using System.Threading.Tasks;
using Adverzia.Sdk.Http;
using Adverzia.Sdk.Models;
using Adverzia.Sdk.Partner.Options;

namespace Adverzia.Sdk.Partner
{
    /// <summary>GET /v1/partner/clicks — requires the <c>view_analytics</c> ability.</summary>
    public sealed class ClicksClient
    {
        private readonly ApiConnection _connection;

        internal ClicksClient(ApiConnection connection) => _connection = connection;

        public Task<PaginatedResponse<Click>> ListAsync(ClickListOptions? options = null, CancellationToken cancellationToken = default)
            => _connection.GetAsync<PaginatedResponse<Click>>("v1/partner/clicks", options?.ToQuery(), cancellationToken);
    }
}
