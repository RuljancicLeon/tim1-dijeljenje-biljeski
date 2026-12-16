namespace Notes.Api.Lectures;

// Observer: nakon spremanja bilješke Facade objavi NoteUploadedEvent,
// a NoteUploadedPublisher ga proslijedi svim registriranim promatračima.
// Novi promatrač dodaje se novom klasom i jednom registracijom u LectureServiceCollectionExtensions.
public sealed record NoteUploadedEvent(int NoteId, int LectureId, DateTimeOffset UploadedAt);

public interface INoteUploadedObserver
{
    Task OnNoteUploadedAsync(NoteUploadedEvent uploaded, CancellationToken cancellationToken);
}

public sealed class NoteUploadedPublisher(
    IEnumerable<INoteUploadedObserver> observers,
    ILogger<NoteUploadedPublisher> logger)
{
    // Bilješka je u trenutku objave već spremljena, pa greška jednog promatrača
    // ne smije pokvariti odgovor korisniku ni preskočiti ostale promatrače.
    public async Task PublishAsync(NoteUploadedEvent uploaded, CancellationToken cancellationToken)
    {
        foreach (var observer in observers)
        {
            try
            {
                await observer.OnNoteUploadedAsync(uploaded, cancellationToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                logger.LogWarning(
                    exception,
                    "Promatrač {Observer} nije obradio bilješku {NoteId}.",
                    observer.GetType().Name,
                    uploaded.NoteId);
            }
        }
    }
}

public sealed class LoggingNoteUploadedObserver(ILogger<LoggingNoteUploadedObserver> logger)
    : INoteUploadedObserver
{
    public Task OnNoteUploadedAsync(NoteUploadedEvent uploaded, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Učitana je bilješka {NoteId} na predavanje {LectureId}.",
            uploaded.NoteId,
            uploaded.LectureId);
        return Task.CompletedTask;
    }
}
