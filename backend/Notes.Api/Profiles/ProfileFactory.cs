namespace Notes.Api.Profiles;

public abstract class ProfileFactory
{
    public abstract StudentProfile Create(SaveProfileRequest request);
}

public sealed class StudentProfileFactory : ProfileFactory
{
    public override StudentProfile Create(SaveProfileRequest request) => new()
    {
        Id = 1,
        FullName = request.FullName!.Trim(),
        Email = request.Email!.Trim(),
        StudyProgram = request.StudyProgram!.Trim(),
    };
}
