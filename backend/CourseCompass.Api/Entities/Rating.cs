namespace CourseCompass.Api.Entities;

public sealed class Rating
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
    public int Stars { get; set; }
}