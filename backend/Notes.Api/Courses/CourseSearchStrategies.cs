namespace Notes.Api.Courses;

// Strategy: svaki način pretraživanja ima svoju klasu s istim sučeljem.
// Facade bira strategiju prema parametru "by", a novi način dodaje se novom klasom.
public interface ICourseSearchStrategy
{
    string Criterion { get; }

    bool Matches(Course course, string term);
}

public sealed class NameCourseSearchStrategy : ICourseSearchStrategy
{
    public string Criterion => "name";

    public bool Matches(Course course, string term) =>
        course.Name.Contains(term, StringComparison.OrdinalIgnoreCase);
}

public sealed class CodeCourseSearchStrategy : ICourseSearchStrategy
{
    public string Criterion => "code";

    public bool Matches(Course course, string term) =>
        course.Code.StartsWith(term, StringComparison.OrdinalIgnoreCase);
}
