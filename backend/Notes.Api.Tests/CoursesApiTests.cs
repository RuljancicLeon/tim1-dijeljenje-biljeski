using System.Net;
using System.Net.Http.Json;
using Notes.Api.Courses;

namespace Notes.Api.Tests;

public sealed class CoursesApiTests : IDisposable
{
    private readonly CoursesApiFactory _factory = new();
    private readonly HttpClient _client;

    public CoursesApiTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    private async Task<CourseResponse> CreateAsync(string name, string code)
    {
        var response = await _client.PostAsJsonAsync("/api/courses", new { name, code });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<CourseResponse>())!;
    }

    private sealed record ErrorResponse(string Message);

    private static async Task<string?> ReadMessageAsync(HttpResponseMessage response) =>
        (await response.Content.ReadFromJsonAsync<ErrorResponse>())?.Message;

    [Fact]
    public async Task GetAll_WithoutCourses_ReturnsEmptyList()
    {
        var courses = await _client.GetFromJsonAsync<List<CourseResponse>>("/api/courses");

        Assert.NotNull(courses);
        Assert.Empty(courses);
    }

    [Fact]
    public async Task Create_ValidCourse_Returns201WithLocationAndCleanedValues()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/courses",
            new { name = "  Programsko inženjerstvo ", code = " pi-101 " });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<CourseResponse>();
        Assert.NotNull(created);
        Assert.True(created.Id > 0);
        Assert.Equal("Programsko inženjerstvo", created.Name);
        Assert.Equal("PI-101", created.Code);
        Assert.Equal($"/api/courses/{created.Id}", response.Headers.Location?.AbsolutePath);
    }

    [Fact]
    public async Task GetAll_ReturnsCreatedCoursesSortedByName()
    {
        await CreateAsync("Programsko inženjerstvo", "PI");
        await CreateAsync("Baze podataka", "BP");

        var courses = await _client.GetFromJsonAsync<List<CourseResponse>>("/api/courses");

        Assert.Equal(new[] { "Baze podataka", "Programsko inženjerstvo" }, courses!.Select(course => course.Name));
    }

    [Fact]
    public async Task GetById_ExistingCourse_ReturnsCourse()
    {
        var created = await CreateAsync("Baze podataka", "BP");

        var course = await _client.GetFromJsonAsync<CourseResponse>($"/api/courses/{created.Id}");

        Assert.Equal(created, course);
    }

    [Fact]
    public async Task GetById_MissingCourse_Returns404WithMessage()
    {
        var response = await _client.GetAsync("/api/courses/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("Predmet nije pronađen.", await ReadMessageAsync(response));
    }

    [Theory]
    [InlineData("", "PI")]
    [InlineData("   ", "PI")]
    [InlineData("Programsko inženjerstvo", "")]
    [InlineData(null, "PI")]
    [InlineData("Programsko inženjerstvo", null)]
    public async Task Create_MissingNameOrCode_Returns400(string? name, string? code)
    {
        var response = await _client.PostAsJsonAsync("/api/courses", new { name, code });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("Unesi naziv i oznaku predmeta.", await ReadMessageAsync(response));
    }

    [Fact]
    public async Task Create_TooLongName_Returns400AndDoesNotSave()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/courses",
            new { name = new string('a', CourseInputValidator.MaxNameLength + 1), code = "PI" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty((await _client.GetFromJsonAsync<List<CourseResponse>>("/api/courses"))!);
    }

    [Fact]
    public async Task Search_ByNameIsDefault_IgnoresCaseAndMatchesPartOfName()
    {
        await CreateAsync("Programsko inženjerstvo", "PI");
        await CreateAsync("Programiranje 1", "P1");
        await CreateAsync("Baze podataka", "BP");

        var courses = await _client.GetFromJsonAsync<List<CourseResponse>>("/api/courses/search?query=PROGRAM");

        Assert.Equal(new[] { "Programiranje 1", "Programsko inženjerstvo" }, courses!.Select(course => course.Name));
    }

    [Fact]
    public async Task Search_ByName_MatchesCroatianLettersIgnoringCase()
    {
        await CreateAsync("Programsko inženjerstvo", "PI");

        var courses = await _client.GetFromJsonAsync<List<CourseResponse>>($"/api/courses/search?query={Uri.EscapeDataString("INŽENJ")}&by=name");

        Assert.Single(courses!);
    }

    [Fact]
    public async Task Search_ByCode_MatchesBeginningOfCode()
    {
        await CreateAsync("Programsko inženjerstvo", "PI-101");
        await CreateAsync("Baze podataka", "BP-201");

        var courses = await _client.GetFromJsonAsync<List<CourseResponse>>("/api/courses/search?query=pi&by=code");

        Assert.Equal(new[] { "PI-101" }, courses!.Select(course => course.Code));
    }

    [Fact]
    public async Task Search_NoMatches_ReturnsEmptyList()
    {
        await CreateAsync("Baze podataka", "BP");

        var courses = await _client.GetFromJsonAsync<List<CourseResponse>>("/api/courses/search?query=fizika");

        Assert.Empty(courses!);
    }

    [Theory]
    [InlineData("/api/courses/search")]
    [InlineData("/api/courses/search?query=%20%20")]
    public async Task Search_WithoutQuery_Returns400(string url)
    {
        var response = await _client.GetAsync(url);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("Unesi pojam za pretraživanje.", await ReadMessageAsync(response));
    }

    [Fact]
    public async Task Search_UnknownCriterion_Returns400ListingSupportedOnes()
    {
        var response = await _client.GetAsync("/api/courses/search?query=pi&by=professor");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("Nepoznat način pretraživanja. Podržano: name, code.", await ReadMessageAsync(response));
    }

    [Fact]
    public async Task ProfileApi_StillWorksAlongsideCourses()
    {
        var response = await _client.GetAsync("/api/profile");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
