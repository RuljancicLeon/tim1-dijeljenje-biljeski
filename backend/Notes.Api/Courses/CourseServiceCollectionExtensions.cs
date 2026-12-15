namespace Notes.Api.Courses;

// Sve registracije modula predmeta na jednom mjestu, kako bi Program.cs
// trebao samo jedan novi redak.
public static class CourseServiceCollectionExtensions
{
    public static IServiceCollection AddCourses(this IServiceCollection services)
    {
        services.AddScoped<ICourseRepository, EfCourseRepository>();
        services.AddSingleton<CourseInputValidator>();
        services.AddSingleton<CourseFactory, StandardCourseFactory>();
        services.AddSingleton<ICourseSearchStrategy, NameCourseSearchStrategy>();
        services.AddSingleton<ICourseSearchStrategy, CodeCourseSearchStrategy>();
        services.AddScoped<CourseFacade>();
        return services;
    }
}
