using CourseCompass.Api.Models;
using CourseCompass.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CourseCompass.Api.Controllers;

[ApiController]
[Route("api/courses")]
public sealed class CoursesController(ICourseService courses, ICategoryService categories) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<PagedResult<CourseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<CourseDto>>> GetCourses([FromQuery] CourseListQuery query, CancellationToken cancellationToken)
    {
        return Ok(await courses.GetCoursesAsync(query, cancellationToken));
    }

    [HttpGet("{id}")]
    [ProducesResponseType<CourseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CourseDto>> GetCourse(string id, CancellationToken cancellationToken)
    {
        var course = await courses.GetCourseAsync(id, cancellationToken);
        return course is null ? NotFound() : Ok(course);
    }

    [HttpPost]
    [ProducesResponseType<CourseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CourseDto>> CreateCourse(CreateCourseDto course, CancellationToken cancellationToken)
    {
        var knownCategories = await categories.GetCategoriesAsync(cancellationToken);
        if (!knownCategories.Any(c => c.Slug == course.Category))
        {
            ModelState.AddModelError("category", $"Category must be one of: {string.Join(", ", knownCategories.Select(c => c.Slug))}.");
            return ValidationProblem(ModelState);
        }

        var created = await courses.CreateCourseAsync(course, cancellationToken);
        if (created is null)
        {
            // 409 uses the validation shape, so the frontend shows it next to the title field (see docs/api-error-contract.md).
            ModelState.AddModelError("title", $"A course titled '{course.Title.Trim()}' already exists.");
            return ValidationProblem(
                title: "Course already exists",
                statusCode: StatusCodes.Status409Conflict,
                modelStateDictionary: ModelState);
        }

        return CreatedAtAction(nameof(GetCourse), new { id = created.Id }, created);
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteCourse(string id, CancellationToken cancellationToken)
    {
        return await courses.DeleteCourseAsync(id, cancellationToken) ? NoContent() : NotFound();
    }
}