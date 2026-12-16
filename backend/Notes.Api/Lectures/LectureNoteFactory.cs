namespace Notes.Api.Lectures;

// Factory Method: LectureNoteFactory određuje kako se traži nova bilješka,
// a konkretna tvornica odlučuje kako se ulazni podaci pretvaraju u bilješku.
// Facade ovisi samo o apstraktnoj tvornici.
public abstract class LectureNoteFactory
{
    public abstract LectureNote Create(int lectureId, UploadNoteRequest request);
}

public sealed class TextLectureNoteFactory(TimeProvider timeProvider) : LectureNoteFactory
{
    // Id dodjeljuje baza. Naslov se čisti od razmaka, a sadržaj se sprema onako kako je poslan.
    public override LectureNote Create(int lectureId, UploadNoteRequest request) => new()
    {
        LectureId = lectureId,
        Title = request.Title!.Trim(),
        Content = request.Content!,
        UploadedAt = timeProvider.GetUtcNow(),
    };
}
