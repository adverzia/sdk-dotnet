# Adverzia .NET SDK

Official .NET server-side SDK for the [Adverzia](https://adverzia.it) affiliate/referral tracking platform.

- **Server-side tracking** — register referred customers and record conversions from your backend (no JavaScript pixel needed)
- **Partner API** — read campaigns, referral URLs, participants, clicks, impressions and analytics with a Personal Access Token
- **Webhook verification** — validate the `X-Adverzia-Signature` header on incoming webhooks

Targets **.NET Standard 2.0** (classic ASP.NET on .NET Framework 4.7.2+) and **.NET 8**.

## Install

```bash
dotnet add package Adverzia.Sdk
```

Or for classic ASP.NET (.NET Framework) projects:

```powershell
Install-Package Adverzia.Sdk
```

## Quick start — conversion tracking

Tracking endpoints are public and keyed by the participant's **referral code** (the `ref` value your customers arrive with). No API token required.

```csharp
using Adverzia.Sdk;
using Adverzia.Sdk.Tracking;

var adverzia = new AdverziaClient(new AdverziaClientOptions());

// 1. When a referred visitor signs up:
var customer = await adverzia.Tracking.TrackCustomerAsync("REFCODE123", new TrackCustomerRequest
{
    CustomerId = "user-42",          // your own identifier — must be unique
    Name = "Jane Doe",
    Email = "jane@example.com",
});
// customer.Status: Created | AlreadyExists

// 2. When that customer completes a purchase:
var conversion = await adverzia.Tracking.TrackConversionAsync("REFCODE123", new TrackConversionRequest
{
    CustomerId = "user-42",
    Amount = 4999,                   // ⚠ integer CENTS — €49.99 is 4999, never 49.99
    OrderId = "order-2026-0001",     // idempotency key: retries can never double-record
});
// conversion.Status: Recorded | DuplicateOrder | RecurringLimitReached | CustomerNotFound
```

> **Money is always integer minor units (cents).** Adverzia stores no floats; passing `49.99` is impossible by design (`Amount` is a `long`).

## ASP.NET Core (DI)

```csharp
// Program.cs
using Adverzia.Sdk.DependencyInjection;

builder.Services.AddAdverzia(options =>
{
    options.ApiToken = builder.Configuration["Adverzia:ApiToken"];
});

// Anywhere in your app:
public class CheckoutService(AdverziaClient adverzia)
{
    public async Task OnOrderPaid(Order order)
    {
        await adverzia.Tracking.TrackConversionAsync(order.ReferralCode, new TrackConversionRequest
        {
            CustomerId = order.UserId,
            Amount = order.TotalCents,
            OrderId = order.Id,
        });
    }
}
```

`AddAdverzia` returns an `IHttpClientBuilder`, so you can chain resilience: `.AddStandardResilienceHandler()`.

## Classic ASP.NET (.NET Framework)

Create **one** client for the application's lifetime (e.g. in `Global.asax` / your composition root) — never one per request:

```csharp
public static class Adverzia
{
    public static readonly AdverziaClient Client = new AdverziaClient(
        apiToken: ConfigurationManager.AppSettings["AdverziaApiToken"]);
}

// In an async controller action:
var result = await Adverzia.Client.Tracking.TrackConversionAsync(refCode, new TrackConversionRequest
{
    CustomerId = userId,
    Amount = totalCents,
    OrderId = orderId,
});
```

## Partner API

Requires a **Personal Access Token** (Adverzia dashboard → Settings → API Tokens, Pro plan). Each endpoint needs the listed token ability.

```csharp
var adverzia = new AdverziaClient("YOUR_API_TOKEN");

// view_campaigns
var campaigns = await adverzia.Campaigns.ListAsync();
var urls = await adverzia.Urls.ListAsync(new UrlListOptions { CampaignId = 1 });

// view_participants
var participants = await adverzia.Participants.ListAsync(new ParticipantListOptions { Status = "active" });

// view_analytics — clicks/impressions are paginated
var page = await adverzia.Clicks.ListAsync(new ClickListOptions { CampaignId = 1, PerPage = 100 });
while (true)
{
    foreach (var click in page.Data) Process(click);
    if (!page.HasNextPage) break;
    page = await adverzia.Clicks.ListAsync(new ClickListOptions { CampaignId = 1, PerPage = 100, Page = page.CurrentPage + 1 });
}

var report = await adverzia.Analytics.GetConversionRatioAsync(new ConversionRatioOptions
{
    From = new DateTime(2026, 1, 1),
    To = new DateTime(2026, 6, 1),
});
```

## Webhook verification

Adverzia signs every outgoing webhook: `X-Adverzia-Signature: sha256=<HMAC-SHA256 hex of the raw body>`, keyed with the `signing_secret` returned **once** when the webhook is created. Always verify against the **raw** request body — re-serializing the JSON invalidates the signature.

ASP.NET Core:

```csharp
app.MapPost("/webhooks/adverzia", async (HttpRequest request) =>
{
    using var reader = new StreamReader(request.Body);
    var rawBody = await reader.ReadToEndAsync();
    var signature = request.Headers[AdverziaWebhookVerifier.SignatureHeaderName].ToString();

    if (!AdverziaWebhookVerifier.IsValid(rawBody, signature, signingSecret))
        return Results.Unauthorized();

    var evt = AdverziaWebhookVerifier.Parse(rawBody, signature, signingSecret);
    // evt.Event: "new_customer", "new_commission", "participant.suspended", ...
    // evt.DataAs<MyPayload>() to deserialize the payload
    return Results.Ok();
});
```

Classic ASP.NET (`IHttpHandler` or Web API): read `Request.InputStream` to a string before any model binding, then call the same `IsValid`/`Parse`.

## Error handling

Tracking methods return result objects — duplicates are normal control flow, not exceptions:

| Result status | Meaning |
|---|---|
| `CustomerTrackingStatus.Created` / `AlreadyExists` | Customer created / already known |
| `ConversionTrackingStatus.Recorded` | Conversion + commission recorded |
| `ConversionTrackingStatus.DuplicateOrder` | `OrderId` already recorded (idempotent retry) |
| `ConversionTrackingStatus.RecurringLimitReached` | Campaign's recurring commission limit hit |
| `ConversionTrackingStatus.CustomerNotFound` | Track the customer before the conversion |

Everything else throws a typed exception:

| Exception | Status | Cause |
|---|---|---|
| `AdverziaAuthenticationException` | 401 | Missing/invalid/revoked token |
| `AdverziaForbiddenException` | 403 | Token lacks the ability, or caller IP not whitelisted |
| `AdverziaNotFoundException` | 404 | Unknown resource or invalid referral code |
| `AdverziaValidationException` | 422 | Validation failure (`Errors` has field details) |
| `AdverziaRateLimitException` | 429 | Rate limit (60 req/min); check `RetryAfter` |
| `AdverziaApiException` | other | Any other API error (`StatusCode`, `ApiMessage`, `RawBody`) |
| `AdverziaConnectionException` | — | DNS/socket/TLS/timeout failure |

## Configuration

| Option | Default | Notes |
|---|---|---|
| `BaseUrl` | `https://api.adverzia.it` | Point at your own instance if self-hosted |
| `ApiToken` | `null` | Required for Partner API; tracking works without it |
| `Timeout` | 30 s | Only applied when the SDK owns its `HttpClient` |

Rate limits: 60 requests/minute on both the tracking and partner surfaces. Tokens can be restricted to specific source IPs in the dashboard.

## Building from source

```bash
dotnet build Adverzia.Sdk.sln -c Release
dotnet test Adverzia.Sdk.sln
dotnet pack src/Adverzia.Sdk -c Release -o artifacts
```

## License

MIT
