namespace Notes.Api.Courses;

public sealed class CourseInputValidator
{
    public const int MaxNameLength = 120;
    public const int MaxCodeLength = 20;

    public void ValidateCreate(CreateCourseRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Code))
        {
            throw new CourseValidationException("Unesi naziv i oznaku predmeta.");
        }

        if (request.Name.Trim().Length > MaxNameLength)
        {
            throw new CourseValidationException($"Naziv predmeta može imati najviše {MaxNameLength} znakova.");
        }

        if (request.Code.Trim().Length > MaxCodeLength)
        {
            throw new CourseValidationException($"Oznaka predmeta može imati najviše {MaxCodeLength} znakova.");
        }
    }

    public void ValidateSearch(string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            throw new CourseValidationException("Unesi pojam za pretraživanje.");
        }

        if (query.Trim().Length > MaxNameLength)
        {
            throw new CourseValidationException($"Pojam za pretraživanje može imati najviše {MaxNameLength} znakova.");
        }
    }
}
