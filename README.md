# UrlShortener

Portfolio **URL shortener** API — create short codes, redirect to long URLs, caching, and rate limiting (roadmap slug: `url-shortener`).

## Stack

- ASP.NET Core Web API (.NET 10)
- Controllers, OpenAPI in Development
- xUnit + `WebApplicationFactory` integration tests

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) 10.x (or matching `TargetFramework`)

## Run

From this folder (git repo root — add **this** folder in GitHub Desktop):

```powershell
dotnet run --project UrlShortener.csproj
```

| Profile | URL |
|---------|-----|
| HTTP | `http://localhost:5219` |
| HTTPS | `https://localhost:7188` |

### Try it

```http
GET http://localhost:5219/health
GET http://localhost:5219/api
```

OpenAPI JSON (Development): `GET http://localhost:5219/openapi/v1.json`

See **`UrlShortener.http`** in Visual Studio for the same requests.

## Test

```powershell
dotnet test UrlShortener.slnx
```

## HTTP API (arc 1)

| Method | Path | Description |
|--------|------|-------------|
| `GET` | `/health` | Liveness (`{ "status": "healthy" }`) |
| `GET` | `/api` | Assembly name and version |

Short link create/redirect endpoints come in the next arc.

## Repo layout

- **This folder** — solution, source, tests, `cursor/` workflow, **git root**.
- **Parent** `../` — optional hub wrapper; not used for Git.

## Line endings

Text files use **LF** (`.gitattributes`, `.editorconfig`). Prefer `git config core.autocrlf false` (or `input`) on Windows when working in this repo.