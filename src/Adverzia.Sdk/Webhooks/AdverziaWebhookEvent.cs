using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Adverzia.Sdk.Http;

namespace Adverzia.Sdk.Webhooks
{
    /// <summary>
    /// Envelope of every Adverzia webhook:
    /// <c>{"event": "...", "timestamp": "...", "data": {...}}</c>.
    /// </summary>
    public sealed class AdverziaWebhookEvent
    {
        /// <summary>Event name, e.g. <c>new_customer</c>, <c>new_commission</c>, <c>participant.suspended</c>.</summary>
        [JsonPropertyName("event")]
        public string Event { get; set; } = string.Empty;

        [JsonPropertyName("timestamp")]
        public DateTimeOffset Timestamp { get; set; }

        /// <summary>Event payload; shape depends on the event type.</summary>
        [JsonPropertyName("data")]
        public JsonElement Data { get; set; }

        /// <summary>Deserializes <see cref="Data"/> into a concrete type.</summary>
        public T? DataAs<T>() => Data.ValueKind == JsonValueKind.Undefined
            ? default
            : Data.Deserialize<T>(AdverziaJson.Options);
    }
}
