using Microsoft.EntityFrameworkCore;
using Notes.Api.Profiles;

namespace Notes.Api.Data;

public sealed class NotesDbContext(DbContextOptions<NotesDbContext> options)
    : DbContext(options)
{
    public DbSet<StudentProfile> StudentProfiles => Set<StudentProfile>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(NotesDbContext).Assembly);

        modelBuilder.Entity<StudentProfile>(entity =>
        {
            entity.HasKey(profile => profile.Id);
            entity.Property(profile => profile.FullName).HasMaxLength(120).IsRequired();
            entity.Property(profile => profile.Email).HasMaxLength(254).IsRequired();
            entity.Property(profile => profile.StudyProgram).HasMaxLength(120).IsRequired();
        });
    }
}
