using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Notes.Api.Courses;

// NotesDbContext pronalazi ovu konfiguraciju preko ApplyConfigurationsFromAssembly,
// pa zajednički DbContext nije trebalo mijenjati.
public sealed class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> entity)
    {
        entity.ToTable("Courses");
        entity.HasKey(course => course.Id);
        entity.Property(course => course.Name)
            .HasMaxLength(CourseInputValidator.MaxNameLength)
            .IsRequired();
        entity.Property(course => course.Code)
            .HasMaxLength(CourseInputValidator.MaxCodeLength)
            .IsRequired();
    }
}
