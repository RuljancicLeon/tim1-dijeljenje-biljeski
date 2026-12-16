using Microsoft.Extensions.Logging;
using Notes.Api.Lectures;

namespace Notes.Api.Tests;

public sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}

public sealed class RecordingNoteObserver : INoteUploadedObserver
{
    public List<NoteUploadedEvent> Events { get; } = [];

    public Task OnNoteUploadedAsync(NoteUploadedEvent uploaded, CancellationToken cancellationToken)
    {
        Events.Add(uploaded);
        return Task.CompletedTask;
    }
}

public sealed class FailingNoteObserver : INoteUploadedObserver
{
    public Task OnNoteUploadedAsync(NoteUploadedEvent uploaded, CancellationToken cancellationToken) =>
        throw new InvalidOperationException("Promatrač nije dostupan.");
}

public sealed class ListLogger<T> : ILogger<T>
{
    public List<(LogLevel Level, string Message)> Entries { get; } = [];

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel) => true;

    public void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter) =>
        Entries.Add((logLevel, formatter(state, exception)));
}
