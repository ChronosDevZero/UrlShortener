# Arc: Rate limit and cache

**Status:** Completed
**Created:** 2026-12-30
**Completed:** 2026-12-30

---

## Goal

Protect **`POST /api/links`** and hot **`GET /{code}`** redirects with **ASP.NET Core rate limiting**, and cache redirect responses briefly with **response caching** so repeat hits avoid redundant DB work.

---

## Tasks

| # | Task | Status | Link |
|---|------|--------|------|
| 1 | Options, appsettings, architecture doc | Completed | [options-and-architecture.md](../tasks/completed/rate-limit-and-cache/options-and-architecture.md) |
| 2 | Wire rate limiter + response cache | Completed | [wire-middleware.md](../tasks/completed/rate-limit-and-cache/wire-middleware.md) |
| 3 | Tests and README | Completed | [tests-and-readme.md](../tasks/completed/rate-limit-and-cache/tests-and-readme.md) |

---

## Architecture / Docs References

- [`../architecture/rate-limit-and-cache.md`](../architecture/rate-limit-and-cache.md)
- [`../architecture/coding-practices.md`](../architecture/coding-practices.md)
- [Rate limiting middleware](https://learn.microsoft.com/aspnet/core/performance/rate-limit)
- [Response caching](https://learn.microsoft.com/aspnet/core/performance/caching/middleware)

---

## Notes

- Built-in **fixed-window** rate limiting (no Redis) — matches portfolio scope.
- Integration tests: **8** total (`appsettings.Testing.json` + `Testing` environment for 429 test).