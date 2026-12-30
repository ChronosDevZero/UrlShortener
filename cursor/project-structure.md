# Project structure

**Last updated:** 2026-12-30

## Git layout

```
UrlShortener/                    ← optional hub wrapper (parent)
  UrlShortener/                  ← git repo root (GitHub Desktop): .git, README, .gitignore
    cursor/
    UrlShortener.slnx
    UrlShortener.csproj
    UrlShortener.Tests/
    Program.cs
    Controllers/
    Properties/launchSettings.json
    appsettings.json
```

## Build & run

From **this folder** (git repo root):

```powershell
dotnet build UrlShortener.slnx
dotnet run --project UrlShortener.csproj
dotnet test UrlShortener.slnx
```

## Notes

- OpenAPI: `AddOpenApi()` / `/openapi/v1.json` in Development when enabled in `Program.cs`.