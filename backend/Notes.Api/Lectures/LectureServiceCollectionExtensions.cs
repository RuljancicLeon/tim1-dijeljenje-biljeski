using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Notes.Api.Lectures;

// Sve registracije modula predavanja i bilješki na jednom mjestu.
// Facade koristi ICourseRepository, pa se ovaj modul registrira uz AddCourses().
public static class LectureServiceCollectionExtensions
{
    public static IServiceCollection AddLecturesAndNotes(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<ILectureRepository, EfLectureRepository>();
        services.AddScoped<ILectureNoteRepository, EfLectureNoteRepository>();
        services.AddSingleton<LectureInputValidator>();
        services.AddSingleton<LectureNoteFactory, TextLectureNoteFactory>();
        services.AddSingleton<INoteUploadedObserver, LoggingNoteUploadedObserver>();
        services.AddScoped<NoteUploadedPublisher>();
        services.AddScoped<LectureFacade>();
        return services;
    }
}
