using System.Security.Cryptography;
using System.Text;
using Adverzia.Sdk.Exceptions;
using Adverzia.Sdk.Webhooks;

namespace Adverzia.Sdk.Tests;

public class WebhookVerifierTests
{
    private const string Secret = "whsec_test_0123456789abcdef";
    private const string Body = """{"event":"new_commission","timestamp":"2026-06-12T10:00:00.000000Z","data":{"id":1,"amount":1000}}""";

    private static string Sign(string body, string secret)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        return "sha256=" + Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(body))).ToLowerInvariant();
    }

    [Fact]
    public void Valid_signature_passes()
        => Assert.True(AdverziaWebhookVerifier.IsValid(Body, Sign(Body, Secret), Secret));

    [Fact]
    public void Prefix_is_optional()
    {
        var bare = Sign(Body, Secret).Substring("sha256=".Length);
        Assert.True(AdverziaWebhookVerifier.IsValid(Body, bare, Secret));
    }

    [Fact]
    public void Uppercase_hex_is_accepted()
        => Assert.True(AdverziaWebhookVerifier.IsValid(Body, Sign(Body, Secret).ToUpperInvariant(), Secret));

    [Fact]
    public void Tampered_body_fails()
        => Assert.False(AdverziaWebhookVerifier.IsValid(Body.Replace("1000", "9999"), Sign(Body, Secret), Secret));

    [Fact]
    public void Wrong_secret_fails()
        => Assert.False(AdverziaWebhookVerifier.IsValid(Body, Sign(Body, "other-secret"), Secret));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("sha256=")]
    [InlineData("sha256=nothex!!")]
    [InlineData("sha256=abc")] // odd length
    [InlineData("garbage")]
    public void Garbage_header_returns_false_without_throwing(string? header)
        => Assert.False(AdverziaWebhookVerifier.IsValid(Body, header, Secret));

    [Fact]
    public void Parse_round_trips_the_envelope()
    {
        var evt = AdverziaWebhookVerifier.Parse(Body, Sign(Body, Secret), Secret);

        Assert.Equal("new_commission", evt.Event);
        Assert.Equal(new DateTimeOffset(2026, 6, 12, 10, 0, 0, TimeSpan.Zero), evt.Timestamp);
        Assert.Equal(1000, evt.Data.GetProperty("amount").GetInt64());

        var payload = evt.DataAs<Dictionary<string, long>>();
        Assert.Equal(1, payload!["id"]);
    }

    [Fact]
    public void Parse_throws_on_invalid_signature()
        => Assert.Throws<AdverziaWebhookSignatureException>(
            () => AdverziaWebhookVerifier.Parse(Body, Sign(Body, "other-secret"), Secret));

    [Fact]
    public void Byte_overload_matches_string_overload()
    {
        var bytes = Encoding.UTF8.GetBytes(Body);
        Assert.True(AdverziaWebhookVerifier.IsValid(bytes, Sign(Body, Secret), Secret));
    }

    [Fact]
    public void Empty_secret_throws_argument_exception()
        => Assert.Throws<ArgumentException>(() => AdverziaWebhookVerifier.IsValid(Body, "sha256=ab", ""));
}
