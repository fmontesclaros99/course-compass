# API error contract

Every error from the CourseCompass API is a `ProblemDetails` body (`application/problem+json`). This table maps each status to the frontend's `ApiError` kinds in `frontend/src/app/models/api-contract.ts`. The frontend implements it when it switches to this API on Day 8.

| Status | When | Body | Frontend `ApiError` kind |
|---|---|---|---|
| 0 (no response) | The API can't be reached | None | `network` |
| 400 Bad Request | Invalid input, including an unknown category or a `page`/`pageSize` out of range | `ValidationProblemDetails` with `errors` keyed by JSON field name | `validation` |
| 404 Not Found | No course has this id | `ProblemDetails` | `not-found` |
| 409 Conflict | A course with the same title already exists | `ValidationProblemDetails` with `errors.title` | `validation` |
| 5xx | Unhandled server error | `ProblemDetails`, no exception details | `server` |

A duplicate title is a problem with the user's input, so 409 uses the validation shape, and the form can show it next to the title field.
