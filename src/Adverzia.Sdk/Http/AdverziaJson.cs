using System.Text.Json;
using System.Text.Json.Serialization;

namespace Adverzia.Sdk.Http
{
    internal static class AdverziaJson
    {
        /// <summary>
        /// Shared serializer options. DTO properties carry explicit
        /// [JsonPropertyName] attributes, so no naming policy is set.
        /// AllowReadingFromString covers Laravel aggregates that serialize
        /// as numeric strings depending on the DB driver.
        /// </summary>
        internal static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            NumberHandling = JsonNumberHandling.AllowReadingFromString,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        };
    }
}
