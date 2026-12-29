# Day 7: CourseReportService before and after

Captured with `Microsoft.EntityFrameworkCore.Database.Command` logging (Development), against the seed data (6 courses; c-106 has no ratings).

## GetCourseSummariesWithAuthors

**Before:** 13 SQL commands (1 for the courses, then 1 author query and 1 ratings query per course), then HTTP 500: `InvalidOperationException: Sequence contains no elements` on the course with no ratings.

```sql
-- 1. All courses, every column
SELECT "c"."Id", "c"."AuthorId", "c"."CategorySlug", "c"."DurationMins", "c"."Level", "c"."Tags", "c"."Title"
FROM "Courses" AS "c"

-- 2. The author of the first course
SELECT "a"."Id", "a"."Name"
FROM "Authors" AS "a"
WHERE "a"."Id" = @__c_AuthorId_0
LIMIT 1

-- 3. The ratings of the first course
SELECT "r"."Id", "r"."CourseId", "r"."Stars"
FROM "Ratings" AS "r"
WHERE "r"."CourseId" = @__c_Id_0

-- … queries 2 and 3 repeat for each of the 6 courses (13 commands in all),
-- then Average() throws on c-106, which has no ratings.
```

**After:** 1 SQL command. The author comes from a JOIN and the average from SQL AVG, which returns NULL for c-106.

```sql
SELECT "c"."Title", "a"."Name" AS "AuthorName", (
    SELECT AVG(CAST("r0"."Stars" AS REAL))
    FROM "Ratings" AS "r0"
    WHERE "c"."Id" = "r0"."CourseId") AS "AverageRating"
FROM "Courses" AS "c"
INNER JOIN "Authors" AS "a" ON "c"."AuthorId" = "a"."Id"
ORDER BY (
    SELECT AVG(CAST("r"."Stars" AS REAL))
    FROM "Ratings" AS "r"
    WHERE "c"."Id" = "r"."CourseId") DESC, "c"."Title"
```

## Search

**Before:** every column of every course is loaded, then filtered in C#. No WHERE clause.

```sql
SELECT "c"."Id", "c"."AuthorId", "c"."CategorySlug", "c"."DurationMins", "c"."Level", "c"."Tags", "c"."Title"
FROM "Courses" AS "c"
```

**After:** the filter and the projection run in SQL.

```sql
SELECT "c"."Id", "c"."Title", "c"."Level", "c"."DurationMins", "a"."Name", "c"."CategorySlug", "c"."Tags"
FROM "Courses" AS "c"
INNER JOIN "Authors" AS "a" ON "c"."AuthorId" = "a"."Id"
WHERE instr(lower("c"."Title"), @__lowerTerm_0) > 0
ORDER BY "c"."Title"
```
