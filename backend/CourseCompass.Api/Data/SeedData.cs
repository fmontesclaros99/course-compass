using CourseCompass.Api.Entities;

namespace CourseCompass.Api.Data;

/// <summary>
/// The courses and categories from db.json, so the database starts with the same data as the json-server mock.
/// db.json has no ratings, so the ratings are sample data for the course report. Course c-106 has none on purpose.
/// </summary>
public static class SeedData
{
    public static IReadOnlyList<Category> Categories { get; } =
    [
        new() { Slug = "language", Label = "Languages" },
        new() { Slug = "testing", Label = "Testing" },
        new() { Slug = "backend", Label = "Backend" },
        new() { Slug = "ui", Label = "UI & Styling" },
    ];

    public static IReadOnlyList<Author> Authors { get; } =
    [
        new() { Id = 1, Name = "K. Hari" },
        new() { Id = 2, Name = "Pluralsight" },
        new() { Id = 3, Name = "Internal" },
    ];

    public static IReadOnlyList<Course> Courses { get; } =
    [
        new() { Id = 101, Title = "TypeScript 5 Fundamentals", Level = CourseLevel.Beginner, DurationMins = 241, AuthorId = 1, CategorySlug = "language", Tags = ["typescript", "types", "generics"] },
        new() { Id = 102, Title = "Angular: Unit Testing", Level = CourseLevel.Intermediate, DurationMins = 150, AuthorId = 2, CategorySlug = "testing", Tags = ["testing", "vitest", "angular-testing-library"] },
        new() { Id = 103, Title = "ASP.NET Core Web API Fundamentals", Level = CourseLevel.Intermediate, DurationMins = 210, AuthorId = 2, CategorySlug = "backend", Tags = ["aspnet-core", "web-api", "ef-core"] },
        new() { Id = 104, Title = "Responsive Layouts with Tailwind CSS", Level = CourseLevel.Beginner, DurationMins = 200, AuthorId = 3, CategorySlug = "ui", Tags = ["tailwind", "responsive", "css"] },
        new() { Id = 105, Title = "Multi-tenant Theming with CSS Custom Properties", Level = CourseLevel.Advanced, DurationMins = 220, AuthorId = 3, CategorySlug = "ui", Tags = ["theming", "css", "tokens"] },
        new() { Id = 106, Title = "Entity Framework Core in Action", Level = CourseLevel.Intermediate, DurationMins = 190, AuthorId = 3, CategorySlug = "backend", Tags = ["ef-core", "database", "migrations"] },
    ];

    public static IReadOnlyList<Rating> Ratings { get; } =
    [
        new() { Id = 1, CourseId = 101, Stars = 5 },
        new() { Id = 2, CourseId = 101, Stars = 4 },
        new() { Id = 3, CourseId = 102, Stars = 4 },
        new() { Id = 4, CourseId = 102, Stars = 3 },
        new() { Id = 5, CourseId = 103, Stars = 5 },
        new() { Id = 6, CourseId = 103, Stars = 4 },
        new() { Id = 7, CourseId = 104, Stars = 3 },
        new() { Id = 8, CourseId = 105, Stars = 5 },
    ];
}