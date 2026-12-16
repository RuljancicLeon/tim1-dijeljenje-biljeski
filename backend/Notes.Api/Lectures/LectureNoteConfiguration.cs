using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Notes.Api.Lectures;

public sealed class LectureNoteConfiguration : IEntityTypeConfiguration<LectureNote>
{
    public void Configure(EntityTypeBuilder<LectureNote> entity)
    {
        entity.ToTable("LectureNotes");
        entity.HasKey(note => note.Id);
        entity.Property(note => note.Title)
            .HasMaxLength(LectureInputValidator.MaxNoteTitleLength)
            .IsRequired();
        entity.Property(note => note.Content)
            .HasMaxLength(LectureInputValidator.MaxNoteContentLength)
            .IsRequired();
        entity.HasOne<Lecture>()
            .WithMany()
            .HasForeignKey(note => note.LectureId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
