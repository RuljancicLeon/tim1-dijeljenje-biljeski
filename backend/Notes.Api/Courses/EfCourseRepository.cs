using Microsoft.EntityFrameworkCore;
using Notes.Api.Data;

namespace Notes.Api.Courses;

public sealed class EfCourseRepository(NotesDbContext database) : ICourseRepository
{
    private DbSet<Course> Courses => database.Set<Course>();

    public async Task<IReadOnlyList<Course>> ListAsync(CancellationToken cancellationToken) =>
        await Courses.AsNoTracking()
            .OrderBy(course => course.Name)
            .ThenBy(course => course.Id)
            .ToListAsync(cancellationToken);

    public Task<Course?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        Courses.AsNoTracking().SingleOrDefaultAsync(course => course.Id == id, cancellationToken);

    public async Task<Course> AddAsync(Course course, CancellationToken cancellationToken)
    {
        Courses.Add(course);
        await database.SaveChangesAsync(cancellationToken);
        return course;
    }
}
