using Notes.Api.Courses;

namespace Notes.Api.Lectures;

// Facade: kontroler poziva samo ovih pet operacija. Iza njih Facade provjerava
// postoji li predmet ili predavanje, provjerava unos, stvara bilješku preko tvornice,
// sprema podatke i nakon učitavanja bilješke obavještava promatrače.
public sealed class LectureFacade(
    ICourseRepository courses,
    ILectureRepository lectures,
    ILectureNoteRepository notes,
    LectureInputValidator validator,
    LectureNoteFactory noteFactory,
    NoteUploadedPublisher noteUploadedPublisher)
{
    public const string CourseNotFoundMessage = "Predmet nije pronađen.";
    public const string LectureNotFoundMessage = "Predavanje nije pronađeno.";

    public async Task<IReadOnlyList<Lecture>> GetLecturesForCourseAsync(
        int courseId,
        CancellationToken cancellationToken)
    {
        await EnsureCourseExistsAsync(courseId, cancellationToken);
        return await lectures.ListByCourseAsync(courseId, cancellationToken);
    }

    public async Task<Lecture> CreateLectureAsync(
        int courseId,
        CreateLectureRequest request,
        CancellationToken cancellationToken)
    {
        await EnsureCourseExistsAsync(courseId, cancellationToken);
        validator.ValidateLecture(request);

        var lecture = new Lecture { CourseId = courseId, Name = request.Name!.Trim() };
        return await lectures.AddAsync(lecture, cancellationToken);
    }

    public Task<Lecture?> GetLectureAsync(int id, CancellationToken cancellationToken) =>
        lectures.GetByIdAsync(id, cancellationToken);

    public async Task<IReadOnlyList<LectureNote>> GetNotesAsync(
        int lectureId,
        CancellationToken cancellationToken)
    {
        await EnsureLectureExistsAsync(lectureId, cancellationToken);
        return await notes.ListByLectureAsync(lectureId, cancellationToken);
    }

    public async Task<LectureNote> UploadNoteAsync(
        int lectureId,
        UploadNoteRequest request,
        CancellationToken cancellationToken)
    {
        await EnsureLectureExistsAsync(lectureId, cancellationToken);
        validator.ValidateNote(request);

        var note = await notes.AddAsync(noteFactory.Create(lectureId, request), cancellationToken);

        await noteUploadedPublisher.PublishAsync(
            new NoteUploadedEvent(note.Id, note.LectureId, note.UploadedAt),
            cancellationToken);

        return note;
    }

    private async Task EnsureCourseExistsAsync(int courseId, CancellationToken cancellationToken)
    {
        if (await courses.GetByIdAsync(courseId, cancellationToken) is null)
        {
            throw new LectureResourceNotFoundException(CourseNotFoundMessage);
        }
    }

    private async Task EnsureLectureExistsAsync(int lectureId, CancellationToken cancellationToken)
    {
        if (await lectures.GetByIdAsync(lectureId, cancellationToken) is null)
        {
            throw new LectureResourceNotFoundException(LectureNotFoundMessage);
        }
    }
}
