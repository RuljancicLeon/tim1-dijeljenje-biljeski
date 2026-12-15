namespace Notes.Api.Profiles;

public sealed class StudentProfile
{
    public int Id { get; set; } = 1;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string StudyProgram { get; set; } = string.Empty;
}
