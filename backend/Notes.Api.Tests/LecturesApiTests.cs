using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Notes.Api.Courses;
using Notes.Api.Lectures;

namespace Notes.Api.Tests;

public sealed class LecturesApiTests : IDisposable
{
    private static readonly DateTimeOffset UploadTime = new(2026, 12, 16, 9, 30, 0, TimeSpan.Zero);

    private readonly CoursesApiFactory _factory = new();
    private readonly RecordingNoteObserver _observer = new();
    private readonly HttpClient _client;

    // Isti API kao u produkciji, uz fiksno vrijeme i dodatnog promatrača koji bilježi događaje.
    public LecturesApiTests()
    {
        _client = _factory
            .WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            {
                services.AddSingleton<TimeProvider>(new FixedTimeProvider(UploadTime));
                services.AddSingleton<INoteUploadedObserver>(_observer);
            }))
            .CreateClient();
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    private sealed record ErrorResponse(string Message);

    private static async Task<string?> ReadMessageAsync(HttpResponseMessage response) =>
        (await response.Content.ReadFromJsonAsync<ErrorResponse>())?.Message;

    private async Task<int> CreateCourseAsync(string name = "Programsko inženjerstvo", string code = "PI")
    {
        var response = await _client.PostAsJsonAsync("/api/courses", new { name, code });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<CourseResponse>())!.Id;
    }

    private async Task<LectureResponse> CreateLectureAsync(int courseId, string name)
    {
        var response = await _client.PostAsJsonAsync($"/api/courses/{courseId}/lectures", new { name });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<LectureResponse>())!;
    }

    private async Task<NoteResponse> UploadNoteAsync(int lectureId, string title, string content = "Sadržaj")
    {
        var response = await _client.PostAsJsonAsync($"/api/lectures/{lectureId}/notes", new { title, content });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<NoteResponse>())!;
    }

    // Predavanja

    [Fact]
    public async Task GetLectures_CourseWithoutLectures_ReturnsEmptyList()
    {
        var courseId = await CreateCourseAsync();

        var lectures = await _client.GetFromJsonAsync<List<LectureResponse>>($"/api/courses/{courseId}/lectures");

        Assert.NotNull(lectures);
        Assert.Empty(lectures);
    }

    [Fact]
    public async Task GetLectures_MissingCourse_Returns404WithMessage()
    {
        var response = await _client.GetAsync("/api/courses/999/lectures");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("Predmet nije pronađen.", await ReadMessageAsync(response));
    }

    [Fact]
    public async Task CreateLecture_Valid_Returns201WithLocationAndTrimmedName()
    {
        var courseId = await CreateCourseAsync();

        var response = await _client.PostAsJsonAsync(
            $"/api/courses/{courseId}/lectures",
            new { name = "  Uvod u UML " });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<LectureResponse>();
        Assert.NotNull(created);
        Assert.True(created.Id > 0);
        Assert.Equal(courseId, created.CourseId);
        Assert.Equal("Uvod u UML", created.Name);
        Assert.Equal($"/api/lectures/{created.Id}", response.Headers.Location?.AbsolutePath);

        var fetched = await _client.GetFromJsonAsync<LectureResponse>($"/api/lectures/{created.Id}");
        Assert.Equal(created, fetched);
    }

    [Fact]
    public async Task GetLectures_ReturnsOnlyLecturesOfThatCourseInCreationOrder()
    {
        var programming = await CreateCourseAsync("Programsko inženjerstvo", "PI");
        var databases = await CreateCourseAsync("Baze podataka", "BP");
        await CreateLectureAsync(programming, "Uvod u UML");
        await CreateLectureAsync(databases, "Relacijski model");
        await CreateLectureAsync(programming, "Dijagram klasa");

        var lectures = await _client.GetFromJsonAsync<List<LectureResponse>>($"/api/courses/{programming}/lectures");

        Assert.Equal(new[] { "Uvod u UML", "Dijagram klasa" }, lectures!.Select(lecture => lecture.Name));
        Assert.All(lectures!, lecture => Assert.Equal(programming, lecture.CourseId));
    }

    [Fact]
    public async Task CreateLecture_MissingCourse_Returns404WithMessage()
    {
        var response = await _client.PostAsJsonAsync("/api/courses/999/lectures", new { name = "Uvod u UML" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("Predmet nije pronađen.", await ReadMessageAsync(response));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData((string?)null)]
    public async Task CreateLecture_MissingName_Returns400(string? name)
    {
        var courseId = await CreateCourseAsync();

        var response = await _client.PostAsJsonAsync($"/api/courses/{courseId}/lectures", new { name });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("Unesi naziv predavanja.", await ReadMessageAsync(response));
    }

    [Fact]
    public async Task CreateLecture_TooLongName_Returns400AndDoesNotSave()
    {
        var courseId = await CreateCourseAsync();

        var response = await _client.PostAsJsonAsync(
            $"/api/courses/{courseId}/lectures",
            new { name = new string('a', LectureInputValidator.MaxLectureNameLength + 1) });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty((await _client.GetFromJsonAsync<List<LectureResponse>>($"/api/courses/{courseId}/lectures"))!);
    }

    [Fact]
    public async Task GetLecture_Missing_Returns404WithMessage()
    {
        var response = await _client.GetAsync("/api/lectures/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("Predavanje nije pronađeno.", await ReadMessageAsync(response));
    }

    // Bilješke

    [Fact]
    public async Task UploadNote_Valid_Returns201WithSavedNote()
    {
        var lecture = await CreateLectureAsync(await CreateCourseAsync(), "Uvod u UML");

        var response = await _client.PostAsJsonAsync(
            $"/api/lectures/{lecture.Id}/notes",
            new { title = "  Bilješke s prvog sata ", content = "Dijagram klasa i veze." });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var note = await response.Content.ReadFromJsonAsync<NoteResponse>();
        Assert.NotNull(note);
        Assert.True(note.Id > 0);
        Assert.Equal(lecture.Id, note.LectureId);
        Assert.Equal("Bilješke s prvog sata", note.Title);
        Assert.Equal("Dijagram klasa i veze.", note.Content);
        Assert.Equal(UploadTime, note.UploadedAt);
        Assert.Equal($"/api/lectures/{lecture.Id}/notes", response.Headers.Location?.AbsolutePath);
    }

    [Fact]
    public async Task GetNotes_LectureWithoutNotes_ReturnsEmptyList()
    {
        var lecture = await CreateLectureAsync(await CreateCourseAsync(), "Uvod u UML");

        var notes = await _client.GetFromJsonAsync<List<NoteResponse>>($"/api/lectures/{lecture.Id}/notes");

        Assert.NotNull(notes);
        Assert.Empty(notes);
    }

    [Fact]
    public async Task GetNotes_ReturnsOnlyNotesOfThatLectureInUploadOrder()
    {
        var courseId = await CreateCourseAsync();
        var uml = await CreateLectureAsync(courseId, "Uvod u UML");
        var classes = await CreateLectureAsync(courseId, "Dijagram klasa");
        var first = await UploadNoteAsync(uml.Id, "Prva bilješka");
        await UploadNoteAsync(classes.Id, "Bilješka drugog predavanja");
        var second = await UploadNoteAsync(uml.Id, "Druga bilješka");

        var notes = await _client.GetFromJsonAsync<List<NoteResponse>>($"/api/lectures/{uml.Id}/notes");

        Assert.Equal(new[] { first, second }, notes);
    }

    [Fact]
    public async Task GetNotes_MissingLecture_Returns404WithMessage()
    {
        var response = await _client.GetAsync("/api/lectures/999/notes");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("Predavanje nije pronađeno.", await ReadMessageAsync(response));
    }

    [Fact]
    public async Task UploadNote_MissingLecture_Returns404AndNotifiesNoObserver()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/lectures/999/notes",
            new { title = "Bilješka", content = "Sadržaj" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("Predavanje nije pronađeno.", await ReadMessageAsync(response));
        Assert.Empty(_observer.Events);
    }

    [Theory]
    [InlineData("", "Sadržaj")]
    [InlineData("   ", "Sadržaj")]
    [InlineData(null, "Sadržaj")]
    [InlineData("Bilješka", "")]
    [InlineData("Bilješka", "  \n ")]
    [InlineData("Bilješka", null)]
    public async Task UploadNote_MissingTitleOrContent_Returns400AndNotifiesNoObserver(string? title, string? content)
    {
        var lecture = await CreateLectureAsync(await CreateCourseAsync(), "Uvod u UML");

        var response = await _client.PostAsJsonAsync($"/api/lectures/{lecture.Id}/notes", new { title, content });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("Unesi naslov i sadržaj bilješke.", await ReadMessageAsync(response));
        Assert.Empty(_observer.Events);
    }

    [Fact]
    public async Task UploadNote_TooLongContent_Returns400AndDoesNotSave()
    {
        var lecture = await CreateLectureAsync(await CreateCourseAsync(), "Uvod u UML");

        var response = await _client.PostAsJsonAsync(
            $"/api/lectures/{lecture.Id}/notes",
            new { title = "Bilješka", content = new string('a', LectureInputValidator.MaxNoteContentLength + 1) });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty((await _client.GetFromJsonAsync<List<NoteResponse>>($"/api/lectures/{lecture.Id}/notes"))!);
    }

    // Observer kroz cijeli API

    [Fact]
    public async Task UploadNote_PublishesEventForSavedNote()
    {
        var lecture = await CreateLectureAsync(await CreateCourseAsync(), "Uvod u UML");

        var note = await UploadNoteAsync(lecture.Id, "Bilješke s prvog sata");

        var uploaded = Assert.Single(_observer.Events);
        Assert.Equal(new NoteUploadedEvent(note.Id, lecture.Id, UploadTime), uploaded);
    }
}
