using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Adverzia.Sdk.Http;
using Adverzia.Sdk.Models;
using Adverzia.Sdk.Partner.Options;

namespace Adverzia.Sdk.Partner
{
    /// <summary>GET /v1/partner/urls — requires the <c>view_campaigns</c> ability.</summary>
    public sealed class UrlsClient
    {
        private readonly ApiConnection _connection;

        internal UrlsClient(ApiConnection connection) => _connection = connection;

        public Task<IReadOnlyList<ReferralUrl>> ListAsync(UrlListOptions? options = null, CancellationToken cancellationToken = default)
            => _connection.GetAsync<IReadOnlyList<ReferralUrl>>("v1/partner/urls", options?.ToQuery(), cancellationToken);
    }
}
