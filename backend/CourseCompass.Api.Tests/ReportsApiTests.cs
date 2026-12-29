using System.Net.Http.Json;
using CourseCompass.Api.Models;

namespace CourseCompass.Api.Tests;

/// <summary>The fixed CourseReportService: correct results, and one SQL query per request.</summary>
public class ReportsApiTests : IClassFixture<CourseCompassApiFactory>
{
    private readonly CourseCompassApiFactory _factory;
    private readonly HttpClient _client;

    public ReportsApiTests(CourseCompassApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CourseSummaries_use_one_query_and_handle_a_course_with_no_ratings()
    {
        _factory.SqlCommands.Reset();

        var summaries = await _client.GetFromJsonAsync<List<CourseSummary>>("/api/reports/course-summaries");

        Assert.Single(_factory.SqlCommands.Commands);
        Assert.Equal(6, summaries!.Count);
        Assert.Equal("Multi-tenant Theming with CSS Custom Properties", summaries[0].Title);
        Assert.Equal(5, summaries[0].AverageRating);
        var unrated = Assert.Single(summaries, s => s.AverageRating is null);
        Assert.Equal("Entity Framework Core in Action", unrated.Title);
        Assert.Equal("Internal", unrated.AuthorName);
    }

    [Fact]
    public async Task Search_filters_in_sql_and_ignores_case()
    {
        _factory.SqlCommands.Reset();

        var courses = await _client.GetFromJsonAsync<List<CourseDto>>("/api/reports/search?term=CORE");

        var sql = Assert.Single(_factory.SqlCommands.Commands);
        Assert.Contains("WHERE", sql);
        Assert.Equal(["c-103", "c-106"], courses!.Select(c => c.Id));
    }
}