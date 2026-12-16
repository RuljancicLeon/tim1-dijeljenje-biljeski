namespace Notes.Api.Lectures;

public sealed class LectureNote
{
    public int Id { get; set; }
    public int LectureId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTimeOffset UploadedAt { get; set; }
}
