using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Adverzia.Sdk.Http;
using Adverzia.Sdk.Models;
using Adverzia.Sdk.Partner.Options;

namespace Adverzia.Sdk.Partner
{
    /// <summary>GET /v1/partner/participants — requires the <c>view_participants</c> ability.</summary>
    public sealed class ParticipantsClient
    {
        private readonly ApiConnection _connection;

        internal ParticipantsClient(ApiConnection connection) => _connection = connection;

        public Task<IReadOnlyList<Participant>> ListAsync(ParticipantListOptions? options = null, CancellationToken cancellationToken = default)
            => _connection.GetAsync<IReadOnlyList<Participant>>("v1/partner/participants", options?.ToQuery(), cancellationToken);
    }
}
