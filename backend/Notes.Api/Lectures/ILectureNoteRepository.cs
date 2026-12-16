namespace Notes.Api.Lectures;

public interface ILectureNoteRepository
{
    Task<IReadOnlyList<LectureNote>> ListByLectureAsync(int lectureId, CancellationToken cancellationToken);
    Task<LectureNote> AddAsync(LectureNote note, CancellationToken cancellationToken);
}
