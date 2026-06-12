using System.Net;
using System.Text.Json;
using Adverzia.Sdk.Exceptions;
using Adverzia.Sdk.Tests.Support;
using Adverzia.Sdk.Tracking;

namespace Adverzia.Sdk.Tests;

public class TrackingClientTests
{
    private static TrackCustomerRequest CustomerRequest() => new() { CustomerId = "user-42", Name = "Jane", Email = "jane@example.com" };
    private static TrackConversionRequest ConversionRequest() => new() { CustomerId = "user-42", Amount = 4999, OrderId = "order-1" };

    [Fact]
    public async Task TrackCustomer_posts_to_correct_url_without_auth_header()
    {
        var (client, handler) = TestClientFactory.Create(HttpStatusCode.OK,
            """{"message": "Customer successfully created"}""", apiToken: null);

        await client.Tracking.TrackCustomerAsync("abc123", CustomerRequest());

        var request = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Post, request.Method);
        Assert.Equal($"{TestClientFactory.BaseUrl}/v1/events/customer/abc123", request.RequestUri!.ToString());
        Assert.Null(request.Headers.Authorization);
        Assert.Contains(request.Headers.Accept, h => h.MediaType == "application/json");
    }

    [Fact]
    public async Task TrackCustomer_maps_created_and_already_exists()
    {
        var (created, _) = TestClientFactory.Create(HttpStatusCode.OK, """{"message": "Customer successfully created"}""");
        var result = await created.Tracking.TrackCustomerAsync("abc123", CustomerRequest());
        Assert.Equal(CustomerTrackingStatus.Created, result.Status);

        var (exists, _) = TestClientFactory.Create(HttpStatusCode.OK, """{"message": "Customer already exists"}""");
        result = await exists.Tracking.TrackCustomerAsync("abc123", CustomerRequest());
        Assert.Equal(CustomerTrackingStatus.AlreadyExists, result.Status);
    }

    [Fact]
    public async Task TrackCustomer_invalid_referral_code_throws_not_found()
    {
        var (client, _) = TestClientFactory.Create(HttpStatusCode.NotFound, """{"error": "Invalid referral code"}""");

        var ex = await Assert.ThrowsAsync<AdverziaNotFoundException>(
            () => client.Tracking.TrackCustomerAsync("nope", CustomerRequest()));
        Assert.Equal("Invalid referral code", ex.ApiMessage);
    }

    [Fact]
    public async Task TrackCustomer_flattens_metadata_into_body_root()
    {
        var (client, handler) = TestClientFactory.Create(HttpStatusCode.OK, """{"message": "Customer successfully created"}""");

        var request = CustomerRequest();
        request.Metadata = new Dictionary<string, object?> { ["plan"] = "pro", ["seats"] = 5 };
        await client.Tracking.TrackCustomerAsync("abc123", request);

        using var body = JsonDocument.Parse(handler.RequestBodies[0]!);
        Assert.Equal("user-42", body.RootElement.GetProperty("customer_id").GetString());
        Assert.Equal("pro", body.RootElement.GetProperty("plan").GetString());
        Assert.Equal(5, body.RootElement.GetProperty("seats").GetInt32());
        Assert.False(body.RootElement.TryGetProperty("metadata", out _));
    }

    [Fact]
    public async Task TrackCustomer_reserved_metadata_key_throws_before_http_call()
    {
        var (client, handler) = TestClientFactory.Create(HttpStatusCode.OK, "{}");

        var request = CustomerRequest();
        request.Metadata = new Dictionary<string, object?> { ["email"] = "evil@example.com" };

        await Assert.ThrowsAsync<ArgumentException>(() => client.Tracking.TrackCustomerAsync("abc123", request));
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task TrackCustomer_missing_customer_id_throws_before_http_call()
    {
        var (client, handler) = TestClientFactory.Create(HttpStatusCode.OK, "{}");

        await Assert.ThrowsAsync<ArgumentException>(
            () => client.Tracking.TrackCustomerAsync("abc123", new TrackCustomerRequest()));
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task TrackConversion_serializes_amount_as_integer()
    {
        var (client, handler) = TestClientFactory.Create(HttpStatusCode.OK, """{"message": "Conversion recorded successfully"}""");

        await client.Tracking.TrackConversionAsync("abc123", ConversionRequest());

        var body = handler.RequestBodies[0]!;
        Assert.Contains("\"amount\":4999", body);
        Assert.DoesNotContain("4999.0", body);

        var request = Assert.Single(handler.Requests);
        Assert.Equal($"{TestClientFactory.BaseUrl}/v1/events/conversion/abc123", request.RequestUri!.ToString());
    }

    [Theory]
    [InlineData(200, """{"message": "Conversion recorded successfully"}""", ConversionTrackingStatus.Recorded)]
    [InlineData(409, """{"message": "Conversion already recorded for this order."}""", ConversionTrackingStatus.DuplicateOrder)]
    [InlineData(409, """{"message": "Duplicate conversion detected."}""", ConversionTrackingStatus.DuplicateOrder)]
    [InlineData(409, """{"message": "Recurring commission limit reached for this customer."}""", ConversionTrackingStatus.RecurringLimitReached)]
    [InlineData(422, """{"message": "Use the customer event to create the customer before applying a conversion."}""", ConversionTrackingStatus.CustomerNotFound)]
    public async Task TrackConversion_maps_statuses(int statusCode, string body, ConversionTrackingStatus expected)
    {
        var (client, _) = TestClientFactory.Create((HttpStatusCode)statusCode, body);

        var result = await client.Tracking.TrackConversionAsync("abc123", ConversionRequest());

        Assert.Equal(expected, result.Status);
        Assert.Equal(expected == ConversionTrackingStatus.Recorded, result.IsRecorded);
    }

    [Fact]
    public async Task TrackConversion_invalid_referral_code_throws_not_found()
    {
        var (client, _) = TestClientFactory.Create(HttpStatusCode.NotFound, """{"error": "Invalid referral code"}""");

        await Assert.ThrowsAsync<AdverziaNotFoundException>(
            () => client.Tracking.TrackConversionAsync("nope", ConversionRequest()));
    }

    [Fact]
    public async Task TrackConversion_negative_amount_throws_before_http_call()
    {
        var (client, handler) = TestClientFactory.Create(HttpStatusCode.OK, "{}");

        var request = ConversionRequest();
        request.Amount = -1;

        await Assert.ThrowsAsync<ArgumentException>(() => client.Tracking.TrackConversionAsync("abc123", request));
        Assert.Empty(handler.Requests);
    }
}
