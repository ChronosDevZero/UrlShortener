# Short links data & HTTP

**Last updated:** 2026-12-30

## Storage

- SQLite `urlshortener.db` (gitignored), `ConnectionStrings:Default`.
- EF Core 10, migrations in `Data/Migrations/`.
- Development: `Database.Migrate()` on startup.

## Model

`ShortLink`: `Id`, `Code` (unique), `TargetUrl`, `CreatedAt`.

## HTTP

| Method | Path | Behavior |
|--------|------|----------|
| `POST` | `/api/links` | Create link; `201` + body; unique random `Code` |
| `GET` | `/api/links/{code}` | JSON metadata |
| `GET` | `/{code}` | **302** redirect to `TargetUrl`; `404` if unknown |

Reserved codes (`health`, `api`, `openapi`) are not generated.

## Tests

`CustomWebApplicationFactory` → temp SQLite; create + redirect + validation.