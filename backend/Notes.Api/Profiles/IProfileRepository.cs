namespace Notes.Api.Profiles;

public interface IProfileRepository
{
    Task<StudentProfile?> GetAsync(CancellationToken cancellationToken);
    Task<StudentProfile> SaveAsync(StudentProfile profile, CancellationToken cancellationToken);
}
