using System.Collections.Generic;

namespace Adverzia.Sdk.Tracking
{
    /// <summary>Payload for recording a conversion (sale).</summary>
    public sealed class TrackConversionRequest
    {
        /// <summary>
        /// Required. The same business identifier previously sent via
        /// <see cref="TrackingClient.TrackCustomerAsync"/> — the customer must
        /// exist before a conversion can be recorded.
        /// </summary>
        public string CustomerId { get; set; } = string.Empty;

        /// <summary>
        /// Conversion amount in INTEGER MINOR UNITS (cents). Adverzia never
        /// uses floats for money: a €49.99 sale is <c>4999</c>.
        /// </summary>
        public long Amount { get; set; }

        /// <summary>
        /// Your order/invoice identifier. Strongly recommended — it acts as an
        /// idempotency key, so retries can never double-record a conversion.
        /// </summary>
        public string? OrderId { get; set; }

        /// <summary>
        /// Extra fields stored on the conversion's metadata. Keys must not
        /// collide with the reserved fields (customer_id, amount, order_id).
        /// </summary>
        public IDictionary<string, object?>? Metadata { get; set; }
    }
}
