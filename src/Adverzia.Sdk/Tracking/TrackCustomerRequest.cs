using System.Collections.Generic;

namespace Adverzia.Sdk.Tracking
{
    /// <summary>Payload for registering a referred customer.</summary>
    public sealed class TrackCustomerRequest
    {
        /// <summary>
        /// Required. Your own business identifier for the customer (e.g. your
        /// user id or order email hash). Must be unique — the same id sent
        /// twice returns <see cref="CustomerTrackingStatus.AlreadyExists"/>.
        /// </summary>
        public string CustomerId { get; set; } = string.Empty;

        public string? Name { get; set; }

        public string? Email { get; set; }

        /// <summary>
        /// Extra fields stored on the customer's metadata. Keys must not collide
        /// with the reserved fields (customer_id, name, email).
        /// </summary>
        public IDictionary<string, object?>? Metadata { get; set; }
    }
}
