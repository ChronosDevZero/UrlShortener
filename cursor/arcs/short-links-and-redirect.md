# Arc: Short links and redirect

**Status:** Completed
**Created:** 2026-12-30
**Completed:** 2026-12-30

---

## Goal

Persist **short links** (EF Core + SQLite), **`POST /api/links`** to create a code, and **`GET /{code}`** → **302** to the target URL. Integration tests with temp database.

---

## Tasks

| # | Task | Status | Link |
|---|------|--------|------|
| 1 | EF model, migration, `AppDbContext` | Completed | [ef-short-link-model.md](../tasks/completed/short-links-and-redirect/ef-short-link-model.md) |
| 2 | Create + redirect API | Completed | [short-links-api.md](../tasks/completed/short-links-and-redirect/short-links-api.md) |
| 3 | Integration tests | Completed | [short-links-integration-tests.md](../tasks/completed/short-links-and-redirect/short-links-integration-tests.md) |

---

## Architecture / Docs References

- [`../architecture/short-links-data.md`](../architecture/short-links-data.md)
- [`../architecture/coding-practices.md`](../architecture/coding-practices.md)

---

## Notes

**Next arc (candidate):** rate limiting + response caching (roadmap card).