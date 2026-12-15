namespace Notes.Api.Courses;

public sealed record CreateCourseRequest(string? Name, string? Code);

public sealed record CourseResponse(int Id, string Name, string Code)
{
    public static CourseResponse From(Course course) => new(course.Id, course.Name, course.Code);
}

public sealed class CourseValidationException(string message) : Exception(message)
{
}
