namespace Notes.Api.Profiles;

public sealed record SaveProfileRequest(
    string? FullName,
    string? Email,
    string? StudyProgram);

public sealed record ProfileResponse(
    int Id,
    string FullName,
    string Email,
    string StudyProgram)
{
    public static ProfileResponse From(StudentProfile profile) => new(
        profile.Id,
        profile.FullName,
        profile.Email,
        profile.StudyProgram);
}

public sealed class ProfileValidationException(string message) : Exception(message)
{
}
