using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Adverzia.Sdk.Models
{
    /// <summary>Minimal user record nested in campaign responses.</summary>
    public sealed class UserSummary
    {
        [JsonPropertyName("id")] public long Id { get; set; }
        [JsonPropertyName("organization_id")] public long? OrganizationId { get; set; }
        [JsonPropertyName("name")] public string? Name { get; set; }
        [JsonPropertyName("email")] public string? Email { get; set; }
        [JsonPropertyName("created_at")] public DateTimeOffset? CreatedAt { get; set; }
        [JsonPropertyName("updated_at")] public DateTimeOffset? UpdatedAt { get; set; }

        /// <summary>Any fields added by newer API versions land here instead of breaking deserialization.</summary>
        [JsonExtensionData] public Dictionary<string, JsonElement>? ExtensionData { get; set; }
    }
}
