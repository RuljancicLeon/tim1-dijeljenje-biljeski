namespace Notes.Api.Lectures;

public interface ILectureRepository
{
    Task<IReadOnlyList<Lecture>> ListByCourseAsync(int courseId, CancellationToken cancellationToken);
    Task<Lecture?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<Lecture> AddAsync(Lecture lecture, CancellationToken cancellationToken);
}
