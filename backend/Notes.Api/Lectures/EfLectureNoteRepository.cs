using Microsoft.EntityFrameworkCore;
using Notes.Api.Data;

namespace Notes.Api.Lectures;

public sealed class EfLectureNoteRepository(NotesDbContext database) : ILectureNoteRepository
{
    private DbSet<LectureNote> LectureNotes => database.Set<LectureNote>();

    // Redom učitavanja. Sortira se po Id-u jer SQLite provider ne podržava ORDER BY po DateTimeOffsetu.
    public async Task<IReadOnlyList<LectureNote>> ListByLectureAsync(int lectureId, CancellationToken cancellationToken) =>
        await LectureNotes.AsNoTracking()
            .Where(note => note.LectureId == lectureId)
            .OrderBy(note => note.Id)
            .ToListAsync(cancellationToken);

    public async Task<LectureNote> AddAsync(LectureNote note, CancellationToken cancellationToken)
    {
        LectureNotes.Add(note);
        await database.SaveChangesAsync(cancellationToken);
        return note;
    }
}
