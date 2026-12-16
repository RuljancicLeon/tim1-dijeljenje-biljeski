namespace Notes.Api.Lectures;

public sealed class LectureInputValidator
{
    public const int MaxLectureNameLength = 120;
    public const int MaxNoteTitleLength = 120;
    public const int MaxNoteContentLength = 20_000;

    public void ValidateLecture(CreateLectureRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new LectureValidationException("Unesi naziv predavanja.");
        }

        if (request.Name.Trim().Length > MaxLectureNameLength)
        {
            throw new LectureValidationException(
                $"Naziv predavanja može imati najviše {MaxLectureNameLength} znakova.");
        }
    }

    public void ValidateNote(UploadNoteRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Content))
        {
            throw new LectureValidationException("Unesi naslov i sadržaj bilješke.");
        }

        if (request.Title.Trim().Length > MaxNoteTitleLength)
        {
            throw new LectureValidationException(
                $"Naslov bilješke može imati najviše {MaxNoteTitleLength} znakova.");
        }

        if (request.Content.Length > MaxNoteContentLength)
        {
            throw new LectureValidationException(
                $"Sadržaj bilješke može imati najviše {MaxNoteContentLength} znakova.");
        }
    }
}
