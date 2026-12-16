using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Notes.Api.Courses;

namespace Notes.Api.Lectures;

// Kao i CourseConfiguration, NotesDbContext ove konfiguracije pronalazi preko
// ApplyConfigurationsFromAssembly, pa zajednički DbContext nije mijenjan.
public sealed class LectureConfiguration : IEntityTypeConfiguration<Lecture>
{
    public void Configure(EntityTypeBuilder<Lecture> entity)
    {
        entity.ToTable("Lectures");
        entity.HasKey(lecture => lecture.Id);
        entity.Property(lecture => lecture.Name)
            .HasMaxLength(LectureInputValidator.MaxLectureNameLength)
            .IsRequired();
        entity.HasOne<Course>()
            .WithMany()
            .HasForeignKey(lecture => lecture.CourseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
