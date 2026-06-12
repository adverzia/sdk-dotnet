using System.Net;
using Adverzia.Sdk.Exceptions;
using Adverzia.Sdk.Tests.Support;

namespace Adverzia.Sdk.Tests;

public class ErrorHandlingTests
{
    [Fact]
    public async Task Unauthorized_throws_authentication_exception()
    {
        var (client, _) = TestClientFactory.Create(HttpStatusCode.Unauthorized, """{"message": "Unauthenticated."}""");

        var ex = await Assert.ThrowsAsync<AdverziaAuthenticationException>(() => client.Campaigns.ListAsync());
        Assert.Equal("Unauthenticated.", ex.ApiMessage);
    }

    [Theory]
    [InlineData("""{"message": "Invalid ability provided."}""", "Invalid ability provided.")]
    [InlineData("""{"message": "IP not whitelisted for this token"}""", "IP not whitelisted for this token")]
    public async Task Forbidden_throws_forbidden_exception(string body, string expectedMessage)
    {
        var (client, _) = TestClientFactory.Create(HttpStatusCode.Forbidden, body);

        var ex = await Assert.ThrowsAsync<AdverziaForbiddenException>(() => client.Campaigns.ListAsync());
        Assert.Equal(expectedMessage, ex.ApiMessage);
    }

    [Fact]
    public async Task Validation_error_exposes_field_errors()
    {
        var (client, _) = TestClientFactory.Create((HttpStatusCode)422,
            """{"message": "The given data was invalid.", "errors": {"campaign_id": ["The campaign id field is required.", "Other"]}}""");

        var ex = await Assert.ThrowsAsync<AdverziaValidationException>(() => client.Campaigns.ListAsync());
        Assert.Equal(2, ex.Errors["campaign_id"].Length);
    }

    [Fact]
    public async Task Rate_limit_exposes_retry_after()
    {
        var (client, _) = TestClientFactory.Create(request =>
        {
            var response = MockHttpMessageHandler.Respond((HttpStatusCode)429, """{"message": "Too Many Attempts."}""");
            response.Headers.Add("Retry-After", "30");
            return response;
        });

        var ex = await Assert.ThrowsAsync<AdverziaRateLimitException>(() => client.Campaigns.ListAsync());
        Assert.Equal(TimeSpan.FromSeconds(30), ex.RetryAfter);
    }

    [Fact]
    public async Task Html_error_body_does_not_crash_the_parser()
    {
        var (client, _) = TestClientFactory.Create(HttpStatusCode.InternalServerError,
            "<html><body>Server Error</body></html>");

        var ex = await Assert.ThrowsAsync<AdverziaApiException>(() => client.Campaigns.ListAsync());
        Assert.Equal(HttpStatusCode.InternalServerError, ex.StatusCode);
        Assert.Null(ex.ApiMessage);
        Assert.Contains("Server Error", ex.RawBody);
    }

    [Fact]
    public async Task Socket_failure_wraps_in_connection_exception()
    {
        var (client, _) = TestClientFactory.Create(_ => throw new HttpRequestException("Connection refused"));

        var ex = await Assert.ThrowsAsync<AdverziaConnectionException>(() => client.Campaigns.ListAsync());
        Assert.IsType<HttpRequestException>(ex.InnerException);
    }

    [Fact]
    public async Task User_cancellation_propagates_as_operation_canceled()
    {
        using var cts = new CancellationTokenSource();
        var (client, _) = TestClientFactory.Create(_ =>
        {
            cts.Cancel();
            cts.Token.ThrowIfCancellationRequested();
            throw new InvalidOperationException("unreachable");
        });

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => client.Campaigns.ListAsync(null, cts.Token));
    }

    [Fact]
    public async Task Error_key_and_message_key_are_both_parsed()
    {
        var (errorKey, _) = TestClientFactory.Create(HttpStatusCode.NotFound, """{"error": "Invalid referral code"}""");
        var ex1 = await Assert.ThrowsAsync<AdverziaNotFoundException>(() => errorKey.Campaigns.ListAsync());
        Assert.Equal("Invalid referral code", ex1.ApiMessage);

        var (messageKey, _) = TestClientFactory.Create(HttpStatusCode.NotFound, """{"message": "Not found."}""");
        var ex2 = await Assert.ThrowsAsync<AdverziaNotFoundException>(() => messageKey.Campaigns.ListAsync());
        Assert.Equal("Not found.", ex2.ApiMessage);
    }
}
