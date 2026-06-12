using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Adverzia.Sdk.Exceptions;
using Adverzia.Sdk.Http;

namespace Adverzia.Sdk.Webhooks
{
    /// <summary>
    /// Verifies the <c>X-Adverzia-Signature</c> header sent with every outgoing
    /// Adverzia webhook: <c>sha256=&lt;hex HMAC-SHA256 of the raw request body&gt;</c>,
    /// keyed with the webhook's signing secret (returned once at webhook creation).
    /// </summary>
    public static class AdverziaWebhookVerifier
    {
        /// <summary>Name of the signature header on incoming webhook requests.</summary>
        public const string SignatureHeaderName = "X-Adverzia-Signature";

        private const string Prefix = "sha256=";

        /// <summary>
        /// Returns true when the signature header matches the raw request body.
        /// IMPORTANT: pass the raw body exactly as received — re-serializing the
        /// JSON (even whitespace changes) invalidates the signature.
        /// </summary>
        public static bool IsValid(string rawBody, string? signatureHeader, string signingSecret)
        {
            if (rawBody == null) throw new ArgumentNullException(nameof(rawBody));
            return IsValid(Encoding.UTF8.GetBytes(rawBody), signatureHeader, signingSecret);
        }

        /// <summary>Byte-level overload for callers that buffered the body as bytes.</summary>
        public static bool IsValid(byte[] rawBody, string? signatureHeader, string signingSecret)
        {
            if (rawBody == null) throw new ArgumentNullException(nameof(rawBody));
            if (string.IsNullOrEmpty(signingSecret)) throw new ArgumentException("Signing secret must be set.", nameof(signingSecret));
            if (string.IsNullOrWhiteSpace(signatureHeader)) return false;

            var provided = signatureHeader!.Trim();
            if (provided.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase))
                provided = provided.Substring(Prefix.Length);

            byte[] providedBytes;
            try
            {
                providedBytes = HexToBytes(provided);
            }
            catch (FormatException)
            {
                return false;
            }

            byte[] computed;
            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(signingSecret)))
            {
                computed = hmac.ComputeHash(rawBody);
            }

            return FixedTimeEquals(computed, providedBytes);
        }

        /// <summary>
        /// Verifies the signature and deserializes the webhook envelope.
        /// Throws <see cref="AdverziaWebhookSignatureException"/> on mismatch.
        /// </summary>
        public static AdverziaWebhookEvent Parse(string rawBody, string? signatureHeader, string signingSecret)
        {
            if (!IsValid(rawBody, signatureHeader, signingSecret))
                throw new AdverziaWebhookSignatureException();

            return JsonSerializer.Deserialize<AdverziaWebhookEvent>(rawBody, AdverziaJson.Options)
                ?? throw new AdverziaWebhookSignatureException();
        }

        private static byte[] HexToBytes(string hex)
        {
            if (hex.Length % 2 != 0) throw new FormatException("Odd-length hex string.");
            var bytes = new byte[hex.Length / 2];
            for (var i = 0; i < bytes.Length; i++)
                bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            return bytes;
        }

        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
#if NET8_0_OR_GREATER
            return CryptographicOperations.FixedTimeEquals(a, b);
#else
            // Constant-time comparison: always walk the full computed hash and
            // fold length differences into the accumulator instead of branching.
            if (b.Length == 0) return false;
            var diff = a.Length ^ b.Length;
            for (var i = 0; i < a.Length; i++)
                diff |= a[i] ^ b[i % b.Length];
            return diff == 0;
#endif
        }
    }
}
