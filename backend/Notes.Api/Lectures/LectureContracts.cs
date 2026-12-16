namespace Notes.Api.Lectures;

public sealed record CreateLectureRequest(string? Name);

public sealed record LectureResponse(int Id, int CourseId, string Name)
{
    public static LectureResponse From(Lecture lecture) => new(lecture.Id, lecture.CourseId, lecture.Name);
}

public sealed record UploadNoteRequest(string? Title, string? Content);

public sealed record NoteResponse(int Id, int LectureId, string Title, string Content, DateTimeOffset UploadedAt)
{
    public static NoteResponse From(LectureNote note) =>
        new(note.Id, note.LectureId, note.Title, note.Content, note.UploadedAt);
}

public sealed class LectureValidationException(string message) : Exception(message)
{
}

// Predmet ili predavanje iz putanje ne postoji; kontroler to vraća kao 404.
public sealed class LectureResourceNotFoundException(string message) : Exception(message)
{
}
