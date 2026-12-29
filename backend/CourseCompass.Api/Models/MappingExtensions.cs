using System.Linq.Expressions;
using CourseCompass.Api.Entities;

namespace CourseCompass.Api.Models;

public static class MappingExtensions
{
    private const string CourseIdPrefix = "c-";

    /// <summary>
    /// Used inside EF Core queries, so only the columns the DTO needs are read.
    /// The id and level are formatted after the row is read, in the final projection.
    /// </summary>
    public static readonly Expression<Func<Course, CourseDto>> ToCourseDto = course => new CourseDto(
        ToApiId(course.Id),
        course.Title,
        ToApiValue(course.Level),
        course.DurationMins,
        course.Author.Name,
        course.CategorySlug,
        course.Tags);

    public static string ToApiId(int id) => $"{CourseIdPrefix}{id}";

    /// <returns>False for anything that isn't "c-" followed by a number, so the caller can return 404.</returns>
    public static bool TryParseApiId(string apiId, out int id)
    {
        id = 0;
        return apiId.StartsWith(CourseIdPrefix, StringComparison.Ordinal) && int.TryParse(apiId[CourseIdPrefix.Length..], out id);
    }

    public static string ToApiValue(CourseLevel level) => level.ToString().ToLowerInvariant();

    public static bool TryParseLevel(string value, out CourseLevel level)
    {
        foreach (var candidate in Enum.GetValues<CourseLevel>())
        {
            if (ToApiValue(candidate) == value)
            {
                level = candidate;
                return true;
            }
        }

        level = default;
        return false;
    }
}