namespace CourseCompass.Api.Entities;

public sealed class Author
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public List<Course> Courses { get; set; } = [];
}