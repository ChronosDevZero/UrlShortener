# Task: Add xUnit project and smoke tests

**Arc:** [API foundation](../../arcs/api-foundation.md)
**Status:** Completed
**Priority:** Normal
**Created:** 2026-12-30
**Completed:** 2026-12-30

---

## Steps

- [x] `UrlShortener.Tests` + `Microsoft.AspNetCore.Mvc.Testing`
- [x] Exclude tests from web project compile globs
- [x] Tests for `/health` and `/api`
- [x] `dotnet test UrlShortener.slnx` green (2 tests)