using System.ComponentModel.DataAnnotations;
using CourseCompass.Api.Models;
using CourseCompass.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CourseCompass.Api.Controllers;

[ApiController]
[Route("api/reports")]
public sealed class ReportsController(CourseReportService reports) : ControllerBase
{
    [HttpGet("course-summaries")]
    [ProducesResponseType<IReadOnlyList<CourseSummary>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CourseSummary>>> GetCourseSummaries(CancellationToken cancellationToken)
    {
        return Ok(await reports.GetCourseSummariesWithAuthorsAsync(cancellationToken));
    }

    [HttpGet("search")]
    [ProducesResponseType<IReadOnlyList<CourseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<CourseDto>>> Search(
        [FromQuery, Required, StringLength(100)] string term,
        CancellationToken cancellationToken)
    {
        return Ok(await reports.SearchAsync(term, cancellationToken));
    }
}