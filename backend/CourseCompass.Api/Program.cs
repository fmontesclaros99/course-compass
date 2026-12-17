using CourseCompass.Api.Data;
using CourseCompass.Api.Services;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<CourseCompassDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("CourseCompass")));
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<CourseReportService>();

// Validation errors use the JSON property names ("title", not "Title"), matching the frontend's fieldErrors.
builder.Services.AddControllers(options =>
    options.ModelMetadataDetailsProviders.Add(new SystemTextJsonValidationMetadataProvider()));

// Every error response (400, 404, 409, 500) is a ProblemDetails body.
builder.Services.AddProblemDetails();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Development only: create or update the local SQLite database on startup, so `dotnet run` just works.
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<CourseCompassDbContext>().Database.Migrate();
}

// First in the pipeline, so it catches exceptions from everything after it: logs them and returns a 500 ProblemDetails.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHttpsRedirection();
}

app.MapControllers();

app.Run();

// Lets the test project start the API with WebApplicationFactory<Program>.
public partial class Program;