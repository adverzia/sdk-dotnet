# Changelog

## 0.1.0 (unreleased)

Initial release.

- Server-side tracking: `TrackCustomerAsync` / `TrackConversionAsync` against the public event endpoints (referral-code keyed, `order_id` idempotency, integer-cents amounts)
- Partner API clients (Personal Access Token auth): campaigns, referral URLs, participants, clicks, impressions, analytics (campaign aggregates, clicks-vs-conversions, conversion ratio)
- Webhook signature verification (`X-Adverzia-Signature`, HMAC-SHA256, constant-time comparison)
- Typed exception hierarchy incl. rate-limit `Retry-After` and validation field errors
- Targets `netstandard2.0` (classic ASP.NET / .NET Framework 4.7.2+) and `net8.0` (incl. `AddAdverzia()` DI extension)
