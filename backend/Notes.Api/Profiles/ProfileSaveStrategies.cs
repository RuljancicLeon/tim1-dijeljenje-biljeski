namespace Notes.Api.Profiles;

public interface IProfileSaveStrategy
{
    bool CanHandle(StudentProfile? existingProfile);

    Task<StudentProfile> SaveAsync(
        SaveProfileRequest request,
        StudentProfile? existingProfile,
        CancellationToken cancellationToken);
}

public sealed class CreateProfileSaveStrategy(
    IProfileRepository repository,
    ProfileFactory factory) : IProfileSaveStrategy
{
    public bool CanHandle(StudentProfile? existingProfile) => existingProfile is null;

    public Task<StudentProfile> SaveAsync(
        SaveProfileRequest request,
        StudentProfile? existingProfile,
        CancellationToken cancellationToken)
    {
        var profile = factory.Create(request);
        return repository.SaveAsync(profile, cancellationToken);
    }
}

public sealed class UpdateProfileSaveStrategy(IProfileRepository repository)
    : IProfileSaveStrategy
{
    public bool CanHandle(StudentProfile? existingProfile) => existingProfile is not null;

    public Task<StudentProfile> SaveAsync(
        SaveProfileRequest request,
        StudentProfile? existingProfile,
        CancellationToken cancellationToken)
    {
        var profile = existingProfile
            ?? throw new InvalidOperationException("Za ažuriranje profila potreban je postojeći profil.");

        profile.FullName = request.FullName!.Trim();
        profile.Email = request.Email!.Trim();
        profile.StudyProgram = request.StudyProgram!.Trim();

        return repository.SaveAsync(profile, cancellationToken);
    }
}
