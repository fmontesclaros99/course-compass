using CourseCompass.Api.Data;
using CourseCompass.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseCompass.Api.Services;

/// <summary>Read-only course reports. Each method sends one SQL query and lets the database filter and aggregate.</summary>
public sealed class CourseReportService(CourseCompassDbContext db)
{
    /// <summary>Every course with its author and average rating, highest first. Courses with no ratings come last.</summary>
    public async Task<IReadOnlyList<CourseSummary>> GetCourseSummariesWithAuthorsAsync(CancellationToken cancellationToken = default) =>
        await db.Courses
            .AsNoTracking()
            .Select(c => new CourseSummary
            {
                Title = c.Title,
                AuthorName = c.Author.Name,
                // Runs as SQL AVG, which returns NULL when there are no ratings, so nothing throws.
                AverageRating = c.Ratings.Average(r => (double?)r.Stars),
            })
            .OrderByDescending(s => s.AverageRating)
            .ThenBy(s => s.Title)
            .ToListAsync(cancellationToken);

    /// <summary>Courses whose title contains the term, ignoring case. The filter runs in SQL, not in memory.</summary>
    public async Task<IReadOnlyList<CourseDto>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        var lowerTerm = term.ToLower();
        return await db.Courses
            .AsNoTracking()
            .Where(c => c.Title.ToLower().Contains(lowerTerm))
            .OrderBy(c => c.Title)
            .Select(MappingExtensions.ToCourseDto)
            .ToListAsync(cancellationToken);
    }
}