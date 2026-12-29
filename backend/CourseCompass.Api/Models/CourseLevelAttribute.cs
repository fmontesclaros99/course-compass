using System.ComponentModel.DataAnnotations;
using CourseCompass.Api.Entities;

namespace CourseCompass.Api.Models;

/// <summary>Accepts only the lowercase names in <see cref="CourseLevel"/>, so the enum is the one list of levels.</summary>
public sealed class CourseLevelAttribute : ValidationAttribute
{
    private static readonly string AllowedLevels =
        string.Join(", ", Enum.GetValues<CourseLevel>().Select(MappingExtensions.ToApiValue));

    public CourseLevelAttribute()
        : base($"Level must be one of: {AllowedLevels}.")
    {
    }

    public override bool IsValid(object? value) =>
        value is string level && MappingExtensions.TryParseLevel(level, out _);
}