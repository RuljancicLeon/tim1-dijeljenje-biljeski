namespace Notes.Api.Lectures;

public sealed class Lecture
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public string Name { get; set; } = string.Empty;
}
