using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Adverzia.Sdk.Exceptions;

namespace Adverzia.Sdk.Http
{
    /// <summary>
    /// Internal HTTP layer shared by all resource clients: builds requests,
    /// applies auth/headers per request, and maps error responses to the
    /// SDK exception hierarchy.
    /// </summary>
    internal sealed class ApiConnection
    {
        private static readonly string UserAgent =
            "adverzia-dotnet/" + (typeof(ApiConnection).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "0.0.0");

        private readonly HttpClient _httpClient;
        private readonly Uri _baseUri;
        private readonly string? _apiToken;

        internal ApiConnection(HttpClient httpClient, AdverziaClientOptions options)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            if (options == null) throw new ArgumentNullException(nameof(options));
            if (string.IsNullOrWhiteSpace(options.BaseUrl))
                throw new ArgumentException("BaseUrl must be set.", nameof(options));

            _baseUri = new Uri(options.BaseUrl.TrimEnd('/') + "/", UriKind.Absolute);
            _apiToken = options.ApiToken;
        }

        internal async Task<T> GetAsync<T>(string path, IReadOnlyDictionary<string, string>? query, CancellationToken ct)
        {
            using (var request = BuildRequest(HttpMethod.Get, path, query, body: null, requiresAuth: true))
            using (var response = await SendAsync(request, ct).ConfigureAwait(false))
            {
                var body = await ReadBodyAsync(response).ConfigureAwait(false);

                if (!response.IsSuccessStatusCode)
                    throw MapError(response, body);

                try
                {
                    return JsonSerializer.Deserialize<T>(body, AdverziaJson.Options)
                        ?? throw new AdverziaApiException(response.StatusCode, "Empty response body.", body);
                }
                catch (JsonException ex)
                {
                    throw new AdverziaApiException(response.StatusCode, "Failed to parse API response: " + ex.Message, body);
                }
            }
        }

        /// <summary>
        /// POST returning the raw response — the tracking endpoints encode their
        /// outcome in (status code, message) pairs the caller maps itself.
        /// </summary>
        internal async Task<(HttpStatusCode StatusCode, string Body)> PostAsync(string path, object body, CancellationToken ct)
        {
            using (var request = BuildRequest(HttpMethod.Post, path, query: null, body: body, requiresAuth: false))
            using (var response = await SendAsync(request, ct).ConfigureAwait(false))
            {
                var responseBody = await ReadBodyAsync(response).ConfigureAwait(false);
                return (response.StatusCode, responseBody);
            }
        }

        internal AdverziaApiException MapErrorResponse(HttpStatusCode statusCode, string body, TimeSpan? retryAfter = null)
        {
            var (message, errors) = ParseErrorBody(body);

            switch ((int)statusCode)
            {
                case 401: return new AdverziaAuthenticationException(message, body);
                case 403: return new AdverziaForbiddenException(message, body);
                case 404: return new AdverziaNotFoundException(message, body);
                case 422: return new AdverziaValidationException(message, body, errors);
                case 429: return new AdverziaRateLimitException(message, body, retryAfter);
                default:  return new AdverziaApiException(statusCode, message, body);
            }
        }

        private HttpRequestMessage BuildRequest(HttpMethod method, string path, IReadOnlyDictionary<string, string>? query, object? body, bool requiresAuth)
        {
            var uri = new Uri(_baseUri, BuildPathAndQuery(path, query));
            var request = new HttpRequestMessage(method, uri);

            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            request.Headers.TryAddWithoutValidation("User-Agent", UserAgent);

            // Auth is set per-request so a shared/factory HttpClient is never mutated.
            if (_apiToken != null)
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiToken);
            else if (requiresAuth)
                throw new InvalidOperationException(
                    "This endpoint requires a Personal Access Token. Set AdverziaClientOptions.ApiToken.");

            if (body != null)
            {
                var json = JsonSerializer.Serialize(body, AdverziaJson.Options);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
            }

            return request;
        }

        private static string BuildPathAndQuery(string path, IReadOnlyDictionary<string, string>? query)
        {
            var trimmed = path.TrimStart('/');
            if (query == null || query.Count == 0) return trimmed;

            var sb = new StringBuilder(trimmed);
            var first = true;
            foreach (var pair in query)
            {
                sb.Append(first ? '?' : '&');
                sb.Append(Uri.EscapeDataString(pair.Key)).Append('=').Append(Uri.EscapeDataString(pair.Value));
                first = false;
            }
            return sb.ToString();
        }

        private async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            try
            {
                return await _httpClient.SendAsync(request, HttpCompletionOption.ResponseContentRead, ct).ConfigureAwait(false);
            }
            catch (HttpRequestException ex)
            {
                throw new AdverziaConnectionException("Could not reach the Adverzia API: " + ex.Message, ex);
            }
            catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
            {
                // HttpClient timeout surfaces as TaskCanceledException without user cancellation.
                throw new AdverziaConnectionException("The Adverzia API request timed out.", ex);
            }
        }

        private static async Task<string> ReadBodyAsync(HttpResponseMessage response)
        {
            if (response.Content == null) return string.Empty;
            return await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        }

        private AdverziaApiException MapError(HttpResponseMessage response, string body)
        {
            TimeSpan? retryAfter = null;
            var delta = response.Headers.RetryAfter?.Delta;
            if (delta.HasValue) retryAfter = delta.Value;

            return MapErrorResponse(response.StatusCode, body, retryAfter);
        }

        /// <summary>
        /// The API is inconsistent about its error key: 404s use <c>error</c>,
        /// most other statuses use <c>message</c>. Read both; tolerate non-JSON
        /// bodies (e.g. HTML error pages).
        /// </summary>
        internal static (string? Message, IReadOnlyDictionary<string, string[]>? Errors) ParseErrorBody(string body)
        {
            if (string.IsNullOrWhiteSpace(body)) return (null, null);

            try
            {
                using (var doc = JsonDocument.Parse(body))
                {
                    if (doc.RootElement.ValueKind != JsonValueKind.Object) return (null, null);

                    string? message = null;
                    if (doc.RootElement.TryGetProperty("message", out var m) && m.ValueKind == JsonValueKind.String)
                        message = m.GetString();
                    else if (doc.RootElement.TryGetProperty("error", out var e) && e.ValueKind == JsonValueKind.String)
                        message = e.GetString();

                    Dictionary<string, string[]>? errors = null;
                    if (doc.RootElement.TryGetProperty("errors", out var errs) && errs.ValueKind == JsonValueKind.Object)
                    {
                        errors = new Dictionary<string, string[]>();
                        foreach (var field in errs.EnumerateObject())
                        {
                            if (field.Value.ValueKind != JsonValueKind.Array) continue;
                            var list = new List<string>();
                            foreach (var item in field.Value.EnumerateArray())
                                if (item.ValueKind == JsonValueKind.String) list.Add(item.GetString()!);
                            errors[field.Name] = list.ToArray();
                        }
                    }

                    return (message, errors);
                }
            }
            catch (JsonException)
            {
                return (null, null);
            }
        }
    }
}
