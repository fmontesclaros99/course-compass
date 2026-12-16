using CourseCompass.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace CourseCompass.Api.Data;

public sealed class CourseCompassDbContext(DbContextOptions<CourseCompassDbContext> options) : DbContext(options)
{
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Rating> Ratings => Set<Rating>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(category =>
        {
            category.HasKey(c => c.Slug);
            category.Property(c => c.Slug).HasMaxLength(50);
            category.Property(c => c.Label).HasMaxLength(100);
            category.HasData(SeedData.Categories);
        });

        modelBuilder.Entity<Author>(author =>
        {
            author.Property(a => a.Name).HasMaxLength(100);
            author.HasIndex(a => a.Name).IsUnique();
            author.HasData(SeedData.Authors);
        });

        modelBuilder.Entity<Course>(course =>
        {
            course.Property(c => c.Title).HasMaxLength(200);
            course.HasIndex(c => c.Title).IsUnique();
            // Stored as text ("Beginner"), so the database is readable and adding a level doesn't renumber rows.
            course.Property(c => c.Level).HasConversion<string>().HasMaxLength(20);
            // Deleting an author or a category must not delete their courses.
            course.HasOne(c => c.Author).WithMany(a => a.Courses).OnDelete(DeleteBehavior.Restrict);
            course.HasOne(c => c.Category).WithMany().HasForeignKey(c => c.CategorySlug).OnDelete(DeleteBehavior.Restrict);
            course.HasData(SeedData.Courses);
        });

        modelBuilder.Entity<Rating>(rating =>
        {
            rating.ToTable(r => r.HasCheckConstraint("CK_Ratings_Stars", "Stars BETWEEN 1 AND 5"));
            rating.HasData(SeedData.Ratings);
        });
    }
}