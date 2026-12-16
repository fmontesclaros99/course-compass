using CourseCompass.Api.Data;
using CourseCompass.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseCompass.Api.Services;

public sealed class CategoryService(CourseCompassDbContext db) : ICategoryService
{
    public async Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default) =>
        await db.Categories
            .AsNoTracking()
            .OrderBy(c => c.Label)
            .Select(c => new CategoryDto(c.Slug, c.Label))
            .ToListAsync(cancellationToken);
}