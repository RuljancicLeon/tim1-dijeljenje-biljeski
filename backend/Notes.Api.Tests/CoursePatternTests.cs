using Notes.Api.Courses;

namespace Notes.Api.Tests;

public sealed class CoursePatternTests
{
    private static readonly Course Course = new() { Id = 1, Name = "Programsko inženjerstvo", Code = "PI-101" };

    [Fact]
    public void Factory_TrimsNameAndNormalizesCode()
    {
        CourseFactory factory = new StandardCourseFactory();

        var course = factory.Create(new CreateCourseRequest("  Baze podataka ", " bp-201 "));

        Assert.Equal("Baze podataka", course.Name);
        Assert.Equal("BP-201", course.Code);
        Assert.Equal(0, course.Id);
    }

    [Theory]
    [InlineData("inženj", true)]
    [InlineData("PROGRAMSKO", true)]
    [InlineData("PI-101", false)]
    public void NameStrategy_MatchesPartOfNameOnly(string term, bool expected)
    {
        Assert.Equal(expected, new NameCourseSearchStrategy().Matches(Course, term));
    }

    [Theory]
    [InlineData("pi", true)]
    [InlineData("PI-101", true)]
    [InlineData("101", false)]
    [InlineData("Programsko", false)]
    public void CodeStrategy_MatchesBeginningOfCodeOnly(string term, bool expected)
    {
        Assert.Equal(expected, new CodeCourseSearchStrategy().Matches(Course, term));
    }
}
