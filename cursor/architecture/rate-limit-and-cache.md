# Rate limiting and redirect caching

**Last updated:** 2026-12-30

---

## Rate limiting

Built-in **fixed-window** limiter ([Microsoft Learn](https://learn.microsoft.com/aspnet/core/performance/rate-limit)). Two policies:

| Policy | Endpoint | Purpose |
|--------|----------|---------|
| `create-link` | `POST /api/links` | Cap link creation abuse |
| `redirect` | `GET /{code}` | Cap redirect floods |

Configuration section **`RateLimiting`** in `appsettings.json`:

- `CreateLink.PermitLimit`, `CreateLink.WindowSeconds`
- `Redirect.PermitLimit`, `Redirect.WindowSeconds`

Over limit → **429 Too Many Requests**. Health and API metadata are **not** rate limited.

---

## Response caching

**`RedirectCache.DurationSeconds`** configures a MVC cache profile **`redirect`** used on successful redirects.

- Middleware: `AddResponseCaching()` + `UseResponseCaching()` before `UseRateLimiter()`.
- Only **`GET /{code}`** when the action returns **302** is cached (profile on `RedirectController`).
- **404** and JSON APIs are uncached.

Changing a target URL in the database does not invalidate cache until the entry expires — acceptable for this portfolio piece; production would need TTL tuning or cache invalidation.

---

## Tests

- Default factory keeps generous limits so existing tests stay green.
- `RateLimitWebApplicationFactory` lowers `CreateLink` permit count for a **429** assertion.
- Redirect test asserts **`Cache-Control`** includes configured `max-age`.