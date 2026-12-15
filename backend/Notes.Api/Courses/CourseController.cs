using Microsoft.AspNetCore.Mvc;

namespace Notes.Api.Courses;

[ApiController]
[Route("api/courses")]
public sealed class CourseController(CourseFacade courseFacade) : ControllerBase
{
    private const string NotFoundMessage = "Predmet nije pronađen.";

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<CourseResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CourseResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var courses = await courseFacade.GetAllAsync(cancellationToken);
        return Ok(courses.Select(CourseResponse.From).ToList());
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<CourseResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CourseResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var course = await courseFacade.GetByIdAsync(id, cancellationToken);
        return course is null
            ? NotFound(new { message = NotFoundMessage })
            : Ok(CourseResponse.From(course));
    }

    [HttpPost]
    [ProducesResponseType<CourseResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CourseResponse>> Create(
        CreateCourseRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var course = await courseFacade.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = course.Id }, CourseResponse.From(course));
        }
        catch (CourseValidationException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    // Primjer: GET /api/courses/search?query=prog  ili  ?query=PI&by=code
    [HttpGet("search")]
    [ProducesResponseType<IReadOnlyList<CourseResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<CourseResponse>>> Search(
        [FromQuery] string? query,
        [FromQuery] string? by,
        CancellationToken cancellationToken)
    {
        try
        {
            var courses = await courseFacade.SearchAsync(query, by, cancellationToken);
            return Ok(courses.Select(CourseResponse.From).ToList());
        }
        catch (CourseValidationException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }
}
