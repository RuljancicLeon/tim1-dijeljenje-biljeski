using Microsoft.Extensions.Logging;
using Notes.Api.Lectures;

namespace Notes.Api.Tests;

public sealed class LecturePatternTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 16, 9, 30, 0, TimeSpan.Zero);
    private static readonly NoteUploadedEvent Uploaded = new(NoteId: 5, LectureId: 3, UploadedAt: Now);

    [Fact]
    public void NoteFactory_SetsLectureAndTime_TrimsTitle_KeepsContent()
    {
        LectureNoteFactory factory = new TextLectureNoteFactory(new FixedTimeProvider(Now));

        var note = factory.Create(3, new UploadNoteRequest("  Uvod u UML ", "  - dijagram klasa\n"));

        Assert.Equal(0, note.Id);
        Assert.Equal(3, note.LectureId);
        Assert.Equal("Uvod u UML", note.Title);
        Assert.Equal("  - dijagram klasa\n", note.Content);
        Assert.Equal(Now, note.UploadedAt);
    }

    [Fact]
    public async Task Publisher_NotifiesEveryObserver()
    {
        var first = new RecordingNoteObserver();
        var second = new RecordingNoteObserver();
        var publisher = new NoteUploadedPublisher([first, second], new ListLogger<NoteUploadedPublisher>());

        await publisher.PublishAsync(Uploaded, CancellationToken.None);

        Assert.Equal(Uploaded, Assert.Single(first.Events));
        Assert.Equal(Uploaded, Assert.Single(second.Events));
    }

    [Fact]
    public async Task Publisher_FailingObserverIsLoggedAndDoesNotStopOthers()
    {
        var recorder = new RecordingNoteObserver();
        var logger = new ListLogger<NoteUploadedPublisher>();
        var publisher = new NoteUploadedPublisher([new FailingNoteObserver(), recorder], logger);

        await publisher.PublishAsync(Uploaded, CancellationToken.None);

        Assert.Equal(Uploaded, Assert.Single(recorder.Events));
        var warning = Assert.Single(logger.Entries);
        Assert.Equal(LogLevel.Warning, warning.Level);
        Assert.Contains(nameof(FailingNoteObserver), warning.Message);
    }

    [Fact]
    public async Task LoggingObserver_WritesBasicNotice()
    {
        var logger = new ListLogger<LoggingNoteUploadedObserver>();

        await new LoggingNoteUploadedObserver(logger).OnNoteUploadedAsync(Uploaded, CancellationToken.None);

        var entry = Assert.Single(logger.Entries);
        Assert.Equal(LogLevel.Information, entry.Level);
        Assert.Equal("Učitana je bilješka 5 na predavanje 3.", entry.Message);
    }
}
