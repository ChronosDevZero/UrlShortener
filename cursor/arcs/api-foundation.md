# Arc: API foundation

**Status:** Completed
**Created:** 2026-12-30
**Completed:** 2026-12-30

---

## Goal

Replace the VS template with a **URL shortener API shell**: no WeatherForecast sample, health + API metadata endpoints, xUnit smoke tests, and README aligned with hub definition of done.

---

## Tasks

| # | Task | Status | Link |
|---|------|--------|------|
| 1 | Remove template; add health + API info | Completed | [remove-template-add-health.md](../tasks/completed/api-foundation/remove-template-add-health.md) |
| 2 | Add xUnit project and smoke tests | Completed | [add-test-project-smoke-tests.md](../tasks/completed/api-foundation/add-test-project-smoke-tests.md) |
| 3 | README and repo hygiene | Completed | [readme-and-repo-hygiene.md](../tasks/completed/api-foundation/readme-and-repo-hygiene.md) |

---

## Architecture / Docs References

- [`../architecture/coding-practices.md`](../architecture/coding-practices.md)
- [`../project-structure.md`](../project-structure.md)

---

## Notes

**Next arc (candidate):** `ShortLink` entity, `POST` create, `GET /{code}` redirect (302), EF Core + SQLite, integration tests.