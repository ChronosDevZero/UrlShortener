# Coding practices

**Last updated:** 2026-12-30

Project-wide rules for **UrlShortener**. Hub rule **`csharp-dotnet-dev.mdc`** applies when the portfolio workspace is open.

---

## When user direction conflicts with practices

Explain the trade-off briefly. If the user insists, follow their direction and note the exception in the task MD **Notes**.

---

## Language and style

- **Target:** `net10.0`, C# current with the SDK — match `metadata.md`.
- Nullable reference types **on**; fix nullability on touched code.
- `async`/`await` for I/O; `CancellationToken` on public async APIs where appropriate.
- Controllers and/or minimal endpoints — stay consistent within a feature area.

---

## Project structure and dependencies

- **Current:** single Web API project.
- Prefer ASP.NET Core, EF Core, and BCL before custom frameworks.
- Prefer built-in **rate limiting** and **response caching** before Redis unless an arc requires distributed cache.

---

## Object setup and DI

- Register services in `Program.cs` (or extension methods as the app grows).
- Constructor injection; `IOptions<T>` for configuration sections.
- No service locator or static mutable app state.

---

## Testing

- Add `UrlShortener.Tests` (xUnit) when the first arc includes tests.
- Run `dotnet test` from solution before completing behavior tasks.

---

## Security and secrets

- No production secrets in source; use user secrets / environment variables.
- Use **HTTPS** profile for local dev (`launchSettings.json`).

---

## Line endings

- Repo uses **LF** (`.gitattributes`, `.editorconfig`). Do not rely on `core.autocrlf` alone.