using Microsoft.EntityFrameworkCore;
using Notes.Api.Data;

namespace Notes.Api.Lectures;

public sealed class EfLectureRepository(NotesDbContext database) : ILectureRepository
{
    private DbSet<Lecture> Lectures => database.Set<Lecture>();

    // Predavanja se vraćaju redom kojim su stvorena.
    public async Task<IReadOnlyList<Lecture>> ListByCourseAsync(int courseId, CancellationToken cancellationToken) =>
        await Lectures.AsNoTracking()
            .Where(lecture => lecture.CourseId == courseId)
            .OrderBy(lecture => lecture.Id)
            .ToListAsync(cancellationToken);

    public Task<Lecture?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        Lectures.AsNoTracking().SingleOrDefaultAsync(lecture => lecture.Id == id, cancellationToken);

    public async Task<Lecture> AddAsync(Lecture lecture, CancellationToken cancellationToken)
    {
        Lectures.Add(lecture);
        await database.SaveChangesAsync(cancellationToken);
        return lecture;
    }
}
