namespace Adverzia.Sdk.Tracking
{
    public enum ConversionTrackingStatus
    {
        /// <summary>The conversion (and its commission) was recorded.</summary>
        Recorded,

        /// <summary>A conversion with this order_id (or a duplicate within 1 minute) was already recorded.</summary>
        DuplicateOrder,

        /// <summary>The campaign's recurring commission limit was reached for this customer.</summary>
        RecurringLimitReached,

        /// <summary>No customer with this customer_id exists — track the customer first.</summary>
        CustomerNotFound,
    }

    /// <summary>Outcome of a conversion tracking call.</summary>
    public sealed class TrackConversionResult
    {
        public ConversionTrackingStatus Status { get; }

        /// <summary>Raw message returned by the API.</summary>
        public string Message { get; }

        /// <summary>True when the conversion was recorded by this call.</summary>
        public bool IsRecorded => Status == ConversionTrackingStatus.Recorded;

        public TrackConversionResult(ConversionTrackingStatus status, string message)
        {
            Status = status;
            Message = message;
        }
    }
}
