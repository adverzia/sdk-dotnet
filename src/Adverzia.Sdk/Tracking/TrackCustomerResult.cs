namespace Adverzia.Sdk.Tracking
{
    public enum CustomerTrackingStatus
    {
        /// <summary>The customer was created and linked to the referring participant.</summary>
        Created,

        /// <summary>A customer with this customer_id already exists; nothing was changed.</summary>
        AlreadyExists,
    }

    /// <summary>Outcome of a customer tracking call.</summary>
    public sealed class TrackCustomerResult
    {
        public CustomerTrackingStatus Status { get; }

        /// <summary>Raw message returned by the API.</summary>
        public string Message { get; }

        public TrackCustomerResult(CustomerTrackingStatus status, string message)
        {
            Status = status;
            Message = message;
        }
    }
}
