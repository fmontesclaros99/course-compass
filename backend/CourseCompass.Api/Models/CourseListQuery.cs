using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace CourseCompass.Api.Models;

/// <summary>Query string for GET /api/courses, for example ?page=2&amp;pageSize=10. Errors use these lowercase names.</summary>
public sealed class CourseListQuery
{
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 50;

    [FromQuery(Name = "page"), Range(1, int.MaxValue, ErrorMessage = "Page must be 1 or more.")]
    public int Page { get; init; } = 1;

    [FromQuery(Name = "pageSize"), Range(1, MaxPageSize, ErrorMessage = "Page size must be between {1} and {2}.")]
    public int PageSize { get; init; } = DefaultPageSize;
}