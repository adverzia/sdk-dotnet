using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Adverzia.Sdk.Models
{
    /// <summary>
    /// Laravel's flat paginator envelope, as returned by the clicks and
    /// impressions endpoints.
    /// </summary>
    public sealed class PaginatedResponse<T>
    {
        [JsonPropertyName("current_page")] public int CurrentPage { get; set; }
        [JsonPropertyName("data")] public IReadOnlyList<T> Data { get; set; } = new List<T>();
        [JsonPropertyName("first_page_url")] public string? FirstPageUrl { get; set; }
        [JsonPropertyName("from")] public int? From { get; set; }
        [JsonPropertyName("last_page")] public int LastPage { get; set; }
        [JsonPropertyName("last_page_url")] public string? LastPageUrl { get; set; }
        [JsonPropertyName("links")] public IReadOnlyList<PaginationLink>? Links { get; set; }
        [JsonPropertyName("next_page_url")] public string? NextPageUrl { get; set; }
        [JsonPropertyName("path")] public string? Path { get; set; }
        [JsonPropertyName("per_page")] public int PerPage { get; set; }
        [JsonPropertyName("prev_page_url")] public string? PrevPageUrl { get; set; }
        [JsonPropertyName("to")] public int? To { get; set; }
        [JsonPropertyName("total")] public int Total { get; set; }

        /// <summary>True when another page can be fetched with <c>Page = CurrentPage + 1</c>.</summary>
        [JsonIgnore] public bool HasNextPage => NextPageUrl != null;

        [JsonExtensionData] public Dictionary<string, JsonElement>? ExtensionData { get; set; }
    }

    public sealed class PaginationLink
    {
        [JsonPropertyName("url")] public string? Url { get; set; }
        [JsonPropertyName("label")] public string? Label { get; set; }
        [JsonPropertyName("active")] public bool Active { get; set; }
    }
}
