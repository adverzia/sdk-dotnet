using Adverzia.Sdk;
using Adverzia.Sdk.Partner.Options;
using Adverzia.Sdk.Tracking;

var baseUrl = "http://api.adverzia.test";
var token = args[0];
var refCode = args[1];
var runId = args[2]; // unique per run so reruns start clean

using var adverzia = new AdverziaClient(new AdverziaClientOptions { BaseUrl = baseUrl, ApiToken = token });

// ── tracking ──────────────────────────────────────────────────────────────
var customerId = $"sdk-smoke-{runId}";

var c1 = await adverzia.Tracking.TrackCustomerAsync(refCode, new TrackCustomerRequest
{
    CustomerId = customerId,
    Name = "SDK Smoke",
    Email = $"sdk-smoke-{runId}@example.com",
    Metadata = new Dictionary<string, object?> { ["source"] = "sdk-smoke-test" },
});
Console.WriteLine($"customer #1: {c1.Status} ({c1.Message})");

var c2 = await adverzia.Tracking.TrackCustomerAsync(refCode, new TrackCustomerRequest { CustomerId = customerId });
Console.WriteLine($"customer #2: {c2.Status} ({c2.Message})");

var v1 = await adverzia.Tracking.TrackConversionAsync(refCode, new TrackConversionRequest
{
    CustomerId = customerId,
    Amount = 4999,
    OrderId = $"sdk-smoke-order-{runId}",
});
Console.WriteLine($"conversion #1: {v1.Status} ({v1.Message})");

var v2 = await adverzia.Tracking.TrackConversionAsync(refCode, new TrackConversionRequest
{
    CustomerId = customerId,
    Amount = 4999,
    OrderId = $"sdk-smoke-order-{runId}",
});
Console.WriteLine($"conversion #2: {v2.Status} ({v2.Message})");

// ── partner reads ─────────────────────────────────────────────────────────
var campaigns = await adverzia.Campaigns.ListAsync();
Console.WriteLine($"campaigns: {campaigns.Count} (first: {campaigns.FirstOrDefault()?.Name})");

var participants = await adverzia.Participants.ListAsync(new ParticipantListOptions { Status = "active" });
Console.WriteLine($"active participants: {participants.Count}");

var clicks = await adverzia.Clicks.ListAsync(new ClickListOptions { PerPage = 5 });
Console.WriteLine($"clicks: page {clicks.CurrentPage}/{clicks.LastPage}, total {clicks.Total}, hasNext={clicks.HasNextPage}");

var analytics = await adverzia.Analytics.GetCampaignAnalyticsAsync();
Console.WriteLine($"analytics campaigns: {analytics.Count} (first: {analytics.FirstOrDefault()?.Name}, conversions: {analytics.FirstOrDefault()?.ConversionsCount})");

var ratio = await adverzia.Analytics.GetConversionRatioAsync();
Console.WriteLine($"conversion ratio: {ratio.Conversions}/{ratio.Clicks} = {ratio.Ratio}");

Console.WriteLine("SMOKE TEST OK");
