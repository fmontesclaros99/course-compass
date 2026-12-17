using System.Net;
using System.Net.Http.Json;
using CourseCompass.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace CourseCompass.Api.Tests;

/// <summary>Starts the API with an in-memory database and sends real HTTP requests to it.</summary>
public class CoursesApiTests : IClassFixture<CourseCompassApiFactory>
{
    private const string ProblemJson = "application/problem+json";

    private readonly HttpClient _client;

    public CoursesApiTests(CourseCompassApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetCourses_returns_200_with_the_first_page()
    {
        var response = await _client.GetAsync("/api/courses");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var page = await response.Content.ReadFromJsonAsync<PagedResult<CourseDto>>();
        Assert.Equal(1, page!.Page);
        Assert.Equal(CourseListQuery.DefaultPageSize, page.PageSize);
        Assert.Contains(page.Items, c => c.Id == "c-101");
    }

    [Fact]
    public async Task GetCourse_returns_200_with_the_course()
    {
        var response = await _client.GetAsync("/api/courses/c-101");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var course = await response.Content.ReadFromJsonAsync<CourseDto>();
        Assert.Equal("c-101", course!.Id);
        Assert.Equal("TypeScript 5 Fundamentals", course.Title);
        Assert.Equal("beginner", course.Level);
    }

    [Fact]
    public async Task GetCourse_returns_404_ProblemDetails_for_an_unknown_id()
    {
        var response = await _client.GetAsync("/api/courses/c-999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(ProblemJson, response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal(404, problem!.Status);
    }

    [Fact]
    public async Task CreateCourse_returns_201_for_a_valid_course()
    {
        var course = new { title = "Testing ASP.NET Core APIs", level = "beginner", durationMins = 90, author = "Internal", category = "backend" };

        var response = await _client.PostAsJsonAsync("/api/courses", course);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
    }

    [Fact]
    public async Task CreateCourse_returns_400_with_field_errors_for_an_invalid_course()
    {
        var course = new { title = "", level = "expert", durationMins = 0, author = "Internal", category = "backend" };

        var response = await _client.PostAsJsonAsync("/api/courses", course);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains("title", problem!.Errors.Keys);
        Assert.Contains("level", problem.Errors.Keys);
    }
    
    [Fact]
    public async Task CreateCourse_returns_400_with_a_category_error_for_an_unknown_category()
    {
        var course = new { title = "Misfiled Course", level = "beginner", durationMins = 30, author = "Internal", category = "bakcend" };

        var response = await _client.PostAsJsonAsync("/api/courses", course);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(ProblemJson, response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains("category", problem!.Errors.Keys);
    }

    [Fact]
    public async Task CreateCourse_returns_409_with_a_title_error_for_a_duplicate_title()
    {
        var course = new { title = "TypeScript 5 Fundamentals", level = "beginner", durationMins = 90, author = "Internal", category = "language" };

        var response = await _client.PostAsJsonAsync("/api/courses", course);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(ProblemJson, response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains("title", problem!.Errors.Keys);
    }

    [Fact]
    public async Task DeleteCourse_returns_204_and_the_course_is_gone()
    {
        var course = new { title = "Course to delete", level = "beginner", durationMins = 30, author = "Internal", category = "backend" };
        var createResponse = await _client.PostAsJsonAsync("/api/courses", course);
        var created = await createResponse.Content.ReadFromJsonAsync<CourseDto>();

        var deleted = await _client.DeleteAsync($"/api/courses/{created!.Id}");
        var afterDelete = await _client.GetAsync($"/api/courses/{created.Id}");

        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, afterDelete.StatusCode);
    }

    [Fact]
    public async Task CreateCourse_never_reuses_a_deleted_id()
    {
        var first = await CreateCourseAsync("Id reuse check 1");
        await _client.DeleteAsync($"/api/courses/{first.Id}");

        var second = await CreateCourseAsync("Id reuse check 2");

        Assert.NotEqual(first.Id, second.Id);
    }

    private async Task<CourseDto> CreateCourseAsync(string title)
    {
        var course = new { title, level = "beginner", durationMins = 30, author = "Internal", category = "backend" };
        var response = await _client.PostAsJsonAsync("/api/courses", course);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<CourseDto>())!;
    }
}