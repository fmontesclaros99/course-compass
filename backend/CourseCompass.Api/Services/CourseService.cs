using CourseCompass.Api.Data;
using CourseCompass.Api.Entities;
using CourseCompass.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseCompass.Api.Services;

/// <summary>Reads and writes courses with EF Core. Reads use AsNoTracking and project straight to DTOs.</summary>
public sealed class CourseService(CourseCompassDbContext db) : ICourseService
{
    public async Task<PagedResult<CourseDto>> GetCoursesAsync(CourseListQuery query, CancellationToken cancellationToken = default)
    {
        var totalCount = await db.Courses.CountAsync(cancellationToken);
        var items = await db.Courses
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(MappingExtensions.ToCourseDto)
            .ToListAsync(cancellationToken);

        return new PagedResult<CourseDto>(items, query.Page, query.PageSize, totalCount);
    }

    public async Task<CourseDto?> GetCourseAsync(string id, CancellationToken cancellationToken = default)
    {
        if (!MappingExtensions.TryParseApiId(id, out var courseId))
        {
            return null;
        }

        return await db.Courses
            .AsNoTracking()
            .Where(c => c.Id == courseId)
            .Select(MappingExtensions.ToCourseDto)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<CourseDto?> CreateCourseAsync(CreateCourseDto course, CancellationToken cancellationToken = default)
    {
        var title = course.Title.Trim();
        if (await db.Courses.AnyAsync(c => c.Title.ToLower() == title.ToLower(), cancellationToken))
        {
            return null;
        }

        MappingExtensions.TryParseLevel(course.Level, out var level);
        var authorName = course.Author.Trim();
        var author = await db.Authors.SingleOrDefaultAsync(a => a.Name == authorName, cancellationToken)
            ?? new Author { Name = authorName };

        var created = new Course
        {
            Title = title,
            Level = level,
            DurationMins = course.DurationMins,
            Author = author,
            CategorySlug = course.Category,
            Tags = [.. course.Tags],
        };
        db.Courses.Add(created);
        await db.SaveChangesAsync(cancellationToken);

        return new CourseDto(
            MappingExtensions.ToApiId(created.Id),
            created.Title,
            MappingExtensions.ToApiValue(created.Level),
            created.DurationMins,
            author.Name,
            created.CategorySlug,
            created.Tags);
    }

    public async Task<bool> DeleteCourseAsync(string id, CancellationToken cancellationToken = default)
    {
        if (!MappingExtensions.TryParseApiId(id, out var courseId))
        {
            return false;
        }

        // One DELETE statement; ratings are removed with the course (cascade delete).
        return await db.Courses.Where(c => c.Id == courseId).ExecuteDeleteAsync(cancellationToken) > 0;
    }
}