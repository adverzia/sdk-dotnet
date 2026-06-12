using System.Text.Json;
using Adverzia.Sdk.Partner.Options;
using Adverzia.Sdk.Tests.Support;

namespace Adverzia.Sdk.Tests;

public class PartnerClientsTests
{
    [Fact]
    public async Task Campaigns_list_deserializes_array_with_nested_relations()
    {
        var (client, handler) = TestClientFactory.CreateWithFixture("campaigns.json");

        var campaigns = await client.Campaigns.ListAsync();

        Assert.Equal(2, campaigns.Count);
        var first = campaigns[0];
        Assert.Equal(1, first.Id);
        Assert.Equal("Summer Referrals", first.Name);
        Assert.Equal("fixed", first.CommissionType);
        Assert.Equal(1000, first.RewardPrice);
        Assert.True(first.Published);
        Assert.Equal("SaaS", first.Category!.Name);
        Assert.Equal("admin@example.com", first.User!.Email);

        // Unknown fields land in extension data instead of breaking deserialization.
        Assert.True(first.ExtensionData!.ContainsKey("some_future_field"));

        var request = Assert.Single(handler.Requests);
        Assert.Equal($"{TestClientFactory.BaseUrl}/v1/partner/campaigns", request.RequestUri!.ToString());
        Assert.Equal("Bearer", request.Headers.Authorization!.Scheme);
        Assert.Equal("test-token", request.Headers.Authorization.Parameter);
    }

    [Fact]
    public async Task Campaigns_list_builds_query_from_options()
    {
        var (client, handler) = TestClientFactory.CreateWithFixture("campaigns.json");

        await client.Campaigns.ListAsync(new CampaignListOptions
        {
            CategoryId = 3,
            Published = true,
            CommissionType = "fixed",
        });

        Assert.Equal(
            $"{TestClientFactory.BaseUrl}/v1/partner/campaigns?category_id=3&published=1&commission_type=fixed",
            handler.Requests[0].RequestUri!.ToString());
    }

    [Fact]
    public async Task Urls_list_deserializes_share_and_tracking_counts()
    {
        var (client, _) = TestClientFactory.CreateWithFixture("urls.json");

        var urls = await client.Urls.ListAsync(new UrlListOptions { CampaignId = 1 });

        var url = Assert.Single(urls);
        Assert.Equal("https://advz.it/r/abc123", url.ShortenedUrl);
        Assert.Equal(3, url.FbShares);
        Assert.Equal(42, url.ClicksCount);
        Assert.Equal(5, url.ConversionsCount);
        Assert.Equal("abc123", url.Participant!.ReferralCode);
    }

    [Fact]
    public async Task Participants_list_deserializes_json_object_fields()
    {
        var (client, handler) = TestClientFactory.CreateWithFixture("participants.json");

        var participants = await client.Participants.ListAsync(new ParticipantListOptions { Status = "active", Locale = "it" });

        Assert.Equal(2, participants.Count);
        var alice = participants[0];
        Assert.Equal("Alice", alice.Firstname);
        Assert.Equal("abc123", alice.ReferralCode);
        Assert.Equal(2500, alice.AwaitingPayout);
        Assert.Equal("bank_transfer", alice.PayoutMethod);
        Assert.Equal("IT60X0542811101000000123456", alice.PayoutDetails!.Value.GetProperty("iban").GetString());
        Assert.Equal("Summer Referrals", alice.Campaign!.Name);

        Assert.Contains("status=active", handler.Requests[0].RequestUri!.Query);
        Assert.Contains("locale=it", handler.Requests[0].RequestUri!.Query);
    }

    [Fact]
    public async Task Clicks_list_deserializes_flat_paginator_envelope()
    {
        var (client, handler) = TestClientFactory.CreateWithFixture("clicks-page1.json");

        var page = await client.Clicks.ListAsync(new ClickListOptions { CampaignId = 1, PerPage = 25, Page = 1 });

        Assert.Equal(1, page.CurrentPage);
        Assert.Equal(3, page.LastPage);
        Assert.Equal(51, page.Total);
        Assert.Equal(25, page.PerPage);
        Assert.True(page.HasNextPage);
        Assert.Equal(2, page.Data.Count);

        var click = page.Data[0];
        Assert.Equal(100, click.Id);
        Assert.False(click.Fraud);
        Assert.Equal("Chrome 125", click.Metadata!.Value.GetProperty("browser").GetString());
        Assert.Equal("user-42", click.Customer!.CustomerId);
        Assert.False(click.Customer.UnderReview); // camelCase outlier mapped correctly

        var fraudClick = page.Data[1];
        Assert.True(fraudClick.Fraud);
        Assert.Equal("Duplicate IP within 60 minutes", fraudClick.FraudMessage);

        Assert.Contains("campaign_id=1", handler.Requests[0].RequestUri!.Query);
        Assert.Contains("per_page=25", handler.Requests[0].RequestUri!.Query);
    }

    [Fact]
    public async Task Impressions_list_deserializes_last_page()
    {
        var (client, _) = TestClientFactory.CreateWithFixture("impressions-page1.json");

        var page = await client.Impressions.ListAsync();

        Assert.False(page.HasNextPage);
        var impression = Assert.Single(page.Data);
        Assert.Equal(200, impression.Id);
        Assert.Equal("Alice Rossi", impression.Participant!.Name);
    }

    [Fact]
    public async Task Clicks_options_reject_out_of_range_per_page()
    {
        var (client, handler) = TestClientFactory.Create(System.Net.HttpStatusCode.OK, "{}");

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => client.Clicks.ListAsync(new ClickListOptions { PerPage = 101 }));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => client.Impressions.ListAsync(new ImpressionListOptions { PerPage = 0 }));
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task Analytics_campaigns_reads_sum_from_numeric_string_and_null()
    {
        var (client, _) = TestClientFactory.CreateWithFixture("analytics-campaigns.json");

        var analytics = await client.Analytics.GetCampaignAnalyticsAsync();

        Assert.Equal(25000, analytics[0].CommissionsSumAmount);
        Assert.Null(analytics[1].CommissionsSumAmount);
        Assert.Equal(340, analytics[0].ClicksCount);
    }

    [Fact]
    public async Task Analytics_clicks_vs_conversions_formats_date_range()
    {
        var (client, handler) = TestClientFactory.CreateWithFixture("clicks-vs-conversions.json");

        var report = await client.Analytics.GetClicksVsConversionsAsync(new AnalyticsRangeOptions
        {
            CampaignId = 1,
            From = new DateTime(2026, 6, 1),
            To = new DateTime(2026, 6, 2),
        });

        Assert.Equal(2, report.Clicks.Count);
        Assert.Equal("2026-06-01", report.Clicks[0].Date);
        Assert.Equal(12, report.Clicks[0].Count);

        var query = handler.Requests[0].RequestUri!.Query;
        Assert.Contains("from=2026-06-01", query);
        Assert.Contains("to=2026-06-02", query);
    }

    [Fact]
    public async Task Analytics_conversion_ratio_encodes_metadata_filter()
    {
        var (client, handler) = TestClientFactory.CreateWithFixture("conversion-ratio.json");

        var report = await client.Analytics.GetConversionRatioAsync(new ConversionRatioOptions
        {
            MetadataFilter = new Dictionary<string, string> { ["plan"] = "pro" },
        });

        Assert.Equal(7.35, report.Ratio, precision: 2);
        Assert.Equal("2026-03-12", report.Period!.From);
        Assert.Contains("filter%5Bplan%5D=pro", handler.Requests[0].RequestUri!.Query);
    }

    [Fact]
    public async Task Partner_call_without_token_fails_fast_without_http_call()
    {
        var (client, handler) = TestClientFactory.Create(System.Net.HttpStatusCode.OK, "[]", apiToken: null);

        await Assert.ThrowsAsync<InvalidOperationException>(() => client.Campaigns.ListAsync());
        Assert.Empty(handler.Requests);
    }
}
