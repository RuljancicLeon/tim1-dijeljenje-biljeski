namespace Notes.Api.Courses;

public interface ICourseRepository
{
    Task<IReadOnlyList<Course>> ListAsync(CancellationToken cancellationToken);
    Task<Course?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<Course> AddAsync(Course course, CancellationToken cancellationToken);
}
