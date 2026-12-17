using System.Net;
using System.Net.Http.Json;
using CourseCompass.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace CourseCompass.Api.Tests;

/// <summary>Read-only paging tests. Don't add tests that create or delete courses here: the total must stay at 6.</summary>
public class CourseListTests : IClassFixture<CourseCompassApiFactory>
{
    private readonly HttpClient _client;

    public CourseListTests(CourseCompassApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetCourses_returns_the_requested_page_and_the_total()
    {
        var page = await _client.GetFromJsonAsync<PagedResult<CourseDto>>("/api/courses?page=2&pageSize=4");

        Assert.Equal(2, page!.Page);
        Assert.Equal(4, page.PageSize);
        Assert.Equal(6, page.TotalCount);
        Assert.Equal(["c-105", "c-106"], page.Items.Select(c => c.Id));
    }

    [Fact]
    public async Task GetCourses_returns_400_for_a_page_size_over_the_limit()
    {
        var response = await _client.GetAsync($"/api/courses?pageSize={CourseListQuery.MaxPageSize + 1}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains("pageSize", problem!.Errors.Keys);
    }
}