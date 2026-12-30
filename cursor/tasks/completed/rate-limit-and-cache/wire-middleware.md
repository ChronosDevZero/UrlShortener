# Task: Wire rate limiter + response cache

**Arc:** [Rate limit and cache](../../arcs/rate-limit-and-cache.md)
**Status:** Completed
**Priority:** Normal
**Created:** 2026-12-30
**Completed:** 2026-12-30

---

## Description

Register services/middleware in `Program.cs`, apply `[EnableRateLimiting]` on create/redirect actions, and `[ResponseCache]` profile on redirect.

---

## Steps

- [x] `AddRateLimiter`, `AddResponseCaching`, middleware order
- [x] Controller attributes
- [x] Cache profile from configuration

---

## Relevant Links

- [`../../architecture/rate-limit-and-cache.md`](../../architecture/rate-limit-and-cache.md)

---

## Notes

—

---

## Blockers

—