using Microsoft.EntityFrameworkCore;
using Notes.Api.Data;

namespace Notes.Api.Profiles;

public sealed class EfProfileRepository(NotesDbContext database) : IProfileRepository
{
    public Task<StudentProfile?> GetAsync(CancellationToken cancellationToken) =>
        database.StudentProfiles.AsNoTracking()
            .SingleOrDefaultAsync(profile => profile.Id == 1, cancellationToken);

    public async Task<StudentProfile> SaveAsync(
        StudentProfile profile,
        CancellationToken cancellationToken)
    {
        var storedProfile = await database.StudentProfiles
            .SingleOrDefaultAsync(item => item.Id == profile.Id, cancellationToken);

        if (storedProfile is null)
        {
            database.StudentProfiles.Add(profile);
        }
        else
        {
            storedProfile.FullName = profile.FullName;
            storedProfile.Email = profile.Email;
            storedProfile.StudyProgram = profile.StudyProgram;
        }

        await database.SaveChangesAsync(cancellationToken);
        return profile;
    }
}
