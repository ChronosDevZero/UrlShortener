# UrlShortener

Portfolio **URL shortener** API — create short codes and **redirect** to long URLs with **rate limiting** and short **redirect caching** (`url-shortener`).

## Stack

- ASP.NET Core Web API (.NET 10)
- EF Core 10 + SQLite
- Controllers, OpenAPI in Development
- xUnit + `WebApplicationFactory` integration tests

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) 10.x

## Run

From this folder (git repo root — add **this** folder in GitHub Desktop):

```powershell
dotnet run --project UrlShortener.csproj
```

| Profile | URL |
|---------|-----|
| HTTP | `http://localhost:5219` |
| HTTPS | `https://localhost:7188` |

SQLite file `urlshortener.db` is created and migrated on first run in Development.

### Try it

```http
POST http://localhost:5219/api/links
Content-Type: application/json

{ "targetUrl": "https://example.com" }
```

Response includes `code` — open `http://localhost:5219/{code}` in a browser to redirect.

See **`UrlShortener.http`** for health, create, metadata, and redirect examples.

OpenAPI (Development): `GET http://localhost:5219/openapi/v1.json`

## Test

```powershell
dotnet test UrlShortener.slnx
```

## HTTP API

| Method | Path | Description |
|--------|------|-------------|
| `GET` | `/health` | Liveness |
| `GET` | `/api` | Assembly name and version |
| `POST` | `/api/links` | Create short link (`targetUrl` must be valid URL) → `201`; rate limited |
| `GET` | `/api/links/{code}` | Link metadata (JSON) |
| `GET` | `/{code}` | **302 redirect** to stored URL; `404` if unknown; cached + rate limited |

### Rate limiting and cache (config)

`appsettings.json` sections **`RateLimiting`** (fixed window per minute) and **`RedirectCache`** (`DurationSeconds` for successful redirects). See `cursor/architecture/rate-limit-and-cache.md`.

## Migrations

```powershell
dotnet ef migrations add YourName --output-dir Data/Migrations
dotnet ef database update
```

Requires `dotnet tool install --global dotnet-ef`.

## Repo layout

- **This folder** — git root (solution, source, tests, `cursor/`).
- **Parent** `../` — optional hub wrapper only.

## Line endings

LF in repo (`.gitattributes`, `.editorconfig`). Prefer `git config core.autocrlf false` on Windows.