using System;
using System.Collections.Generic;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Adverzia.Sdk.Http;

namespace Adverzia.Sdk.Tracking
{
    /// <summary>
    /// Server-side tracking against the public event endpoints. These are keyed
    /// by the participant's referral code — no API token required.
    /// </summary>
    public sealed class TrackingClient
    {
        private readonly ApiConnection _connection;

        internal TrackingClient(ApiConnection connection) => _connection = connection;

        /// <summary>
        /// Registers a referred customer (POST /v1/events/customer/{referral_code}).
        /// Call this when a user who arrived through a referral link signs up.
        /// </summary>
        /// <exception cref="Exceptions.AdverziaNotFoundException">The referral code is invalid or the participant is not active.</exception>
        public async Task<TrackCustomerResult> TrackCustomerAsync(string referralCode, TrackCustomerRequest request, CancellationToken cancellationToken = default)
        {
            ValidateReferralCode(referralCode);
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (string.IsNullOrWhiteSpace(request.CustomerId))
                throw new ArgumentException("CustomerId is required.", nameof(request));

            var body = BuildBody(
                new Dictionary<string, object?>
                {
                    ["customer_id"] = request.CustomerId,
                    ["name"] = request.Name,
                    ["email"] = request.Email,
                },
                request.Metadata);

            var (status, responseBody) = await _connection
                .PostAsync($"v1/events/customer/{Uri.EscapeDataString(referralCode)}", body, cancellationToken)
                .ConfigureAwait(false);

            var (message, _) = ApiConnection.ParseErrorBody(responseBody);
            message = message ?? string.Empty;

            if (status == HttpStatusCode.OK)
            {
                // The API answers 200 both for "created" and "already exists";
                // only the message distinguishes them.
                var trackingStatus = message.IndexOf("already exists", StringComparison.OrdinalIgnoreCase) >= 0
                    ? CustomerTrackingStatus.AlreadyExists
                    : CustomerTrackingStatus.Created;
                return new TrackCustomerResult(trackingStatus, message);
            }

            throw _connection.MapErrorResponse(status, responseBody);
        }

        /// <summary>
        /// Records a conversion and its commission (POST /v1/events/conversion/{referral_code}).
        /// The customer must have been tracked first. Pass <see cref="TrackConversionRequest.OrderId"/>
        /// so retries are idempotent.
        /// </summary>
        /// <exception cref="Exceptions.AdverziaNotFoundException">The referral code is invalid.</exception>
        public async Task<TrackConversionResult> TrackConversionAsync(string referralCode, TrackConversionRequest request, CancellationToken cancellationToken = default)
        {
            ValidateReferralCode(referralCode);
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (string.IsNullOrWhiteSpace(request.CustomerId))
                throw new ArgumentException("CustomerId is required.", nameof(request));
            if (request.Amount < 0)
                throw new ArgumentException("Amount cannot be negative.", nameof(request));

            var body = BuildBody(
                new Dictionary<string, object?>
                {
                    ["customer_id"] = request.CustomerId,
                    ["amount"] = request.Amount,
                    ["order_id"] = request.OrderId,
                },
                request.Metadata);

            var (status, responseBody) = await _connection
                .PostAsync($"v1/events/conversion/{Uri.EscapeDataString(referralCode)}", body, cancellationToken)
                .ConfigureAwait(false);

            var (message, _) = ApiConnection.ParseErrorBody(responseBody);
            message = message ?? string.Empty;

            switch ((int)status)
            {
                case 200:
                    return new TrackConversionResult(ConversionTrackingStatus.Recorded, message);

                case 409:
                    var conversionStatus = message.IndexOf("recurring", StringComparison.OrdinalIgnoreCase) >= 0
                        ? ConversionTrackingStatus.RecurringLimitReached
                        : ConversionTrackingStatus.DuplicateOrder;
                    return new TrackConversionResult(conversionStatus, message);

                case 422:
                    return new TrackConversionResult(ConversionTrackingStatus.CustomerNotFound, message);

                default:
                    throw _connection.MapErrorResponse(status, responseBody);
            }
        }

        private static void ValidateReferralCode(string referralCode)
        {
            if (string.IsNullOrWhiteSpace(referralCode))
                throw new ArgumentException("Referral code is required.", nameof(referralCode));
        }

        /// <summary>
        /// The API stores any non-reserved body field as metadata, so metadata
        /// is flattened into the JSON root rather than nested.
        /// </summary>
        private static Dictionary<string, object?> BuildBody(Dictionary<string, object?> reserved, IDictionary<string, object?>? metadata)
        {
            var body = new Dictionary<string, object?>();
            foreach (var pair in reserved)
                if (pair.Value != null) body[pair.Key] = pair.Value;

            if (metadata != null)
            {
                foreach (var pair in metadata)
                {
                    if (reserved.ContainsKey(pair.Key))
                        throw new ArgumentException($"Metadata key '{pair.Key}' collides with a reserved field.", nameof(metadata));
                    body[pair.Key] = pair.Value;
                }
            }

            return body;
        }
    }
}
