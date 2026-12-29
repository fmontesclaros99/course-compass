namespace CourseCompass.Api.Models;

/// <summary>One row of the course report. <see cref="AverageRating"/> is null for a course with no ratings.</summary>
public sealed class CourseSummary
{
    public required string Title { get; init; }
    public required string AuthorName { get; init; }
    public double? AverageRating { get; init; }
}