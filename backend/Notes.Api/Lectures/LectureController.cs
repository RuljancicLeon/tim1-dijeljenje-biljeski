using Microsoft.AspNetCore.Mvc;

namespace Notes.Api.Lectures;

[ApiController]
public sealed class LectureController(LectureFacade lectureFacade) : ControllerBase
{
    [HttpGet("api/courses/{courseId:int}/lectures")]
    [ProducesResponseType<IReadOnlyList<LectureResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<ActionResult<IReadOnlyList<LectureResponse>>> GetLectures(
        int courseId,
        CancellationToken cancellationToken) =>
        HandleAsync<IReadOnlyList<LectureResponse>>(async () =>
        {
            var lectures = await lectureFacade.GetLecturesForCourseAsync(courseId, cancellationToken);
            return Ok(lectures.Select(LectureResponse.From).ToList());
        });

    [HttpPost("api/courses/{courseId:int}/lectures")]
    [ProducesResponseType<LectureResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<ActionResult<LectureResponse>> CreateLecture(
        int courseId,
        CreateLectureRequest request,
        CancellationToken cancellationToken) =>
        HandleAsync<LectureResponse>(async () =>
        {
            var lecture = await lectureFacade.CreateLectureAsync(courseId, request, cancellationToken);
            return CreatedAtAction(nameof(GetLecture), new { id = lecture.Id }, LectureResponse.From(lecture));
        });

    [HttpGet("api/lectures/{id:int}")]
    [ProducesResponseType<LectureResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LectureResponse>> GetLecture(int id, CancellationToken cancellationToken)
    {
        var lecture = await lectureFacade.GetLectureAsync(id, cancellationToken);
        return lecture is null
            ? NotFound(new { message = LectureFacade.LectureNotFoundMessage })
            : Ok(LectureResponse.From(lecture));
    }

    [HttpGet("api/lectures/{lectureId:int}/notes")]
    [ProducesResponseType<IReadOnlyList<NoteResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<ActionResult<IReadOnlyList<NoteResponse>>> GetNotes(
        int lectureId,
        CancellationToken cancellationToken) =>
        HandleAsync<IReadOnlyList<NoteResponse>>(async () =>
        {
            var notes = await lectureFacade.GetNotesAsync(lectureId, cancellationToken);
            return Ok(notes.Select(NoteResponse.From).ToList());
        });

    [HttpPost("api/lectures/{lectureId:int}/notes")]
    [ProducesResponseType<NoteResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<ActionResult<NoteResponse>> UploadNote(
        int lectureId,
        UploadNoteRequest request,
        CancellationToken cancellationToken) =>
        HandleAsync<NoteResponse>(async () =>
        {
            var note = await lectureFacade.UploadNoteAsync(lectureId, request, cancellationToken);
            return CreatedAtAction(nameof(GetNotes), new { lectureId }, NoteResponse.From(note));
        });

    // Greške iz Facadea pretvaraju se u isti oblik odgovora kao kod profila i predmeta: { "message": "..." }.
    private async Task<ActionResult<T>> HandleAsync<T>(Func<Task<ActionResult<T>>> action)
    {
        try
        {
            return await action();
        }
        catch (LectureValidationException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
        catch (LectureResourceNotFoundException exception)
        {
            return NotFound(new { message = exception.Message });
        }
    }
}
