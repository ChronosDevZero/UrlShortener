# UrlShortener

Portfolio **URL shortener** API — create short codes and **redirect** to long URLs. Includes **fixed-window rate limiting** on create/redirect and **response caching** on successful redirects.

**Hub roadmap slug:** `url-shortener`

## What it demonstrates

- ASP.NET Core routing (`/api/...` + root `GET /{code}` redirect)
- EF Core + SQLite, migrations, integration tests with temp DB
- Named routes (`CreatedAtRoute`) and API **Contracts** vs persistence **Models**
- Built-in **rate limiting** (429) and **response caching** (config-driven)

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

**8** integration tests (health, API info, links, redirect, rate limit, cache headers).

## HTTP API

| Method | Path | Description |
|--------|------|-------------|
| `GET` | `/health` | Liveness |
| `GET` | `/api` | Assembly name and version |
| `POST` | `/api/links` | Create short link (`targetUrl` must be valid URL) → `201`; rate limited |
| `GET` | `/api/links/{code}` | Link metadata (JSON) |
| `GET` | `/{code}` | **302 redirect** to stored URL; `404` if unknown; cached + rate limited |

Over limit → **429 Too Many Requests** (`/health` and `/api` are not rate limited).

## Configuration

`appsettings.json`:

```json
"RateLimiting": {
  "CreateLink": { "PermitLimit": 30, "WindowSeconds": 60 },
  "Redirect": { "PermitLimit": 300, "WindowSeconds": 60 }
},
"RedirectCache": {
  "DurationSeconds": 60
}
```

More detail: `cursor/architecture/rate-limit-and-cache.md` and `cursor/architecture/short-links-data.md`.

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