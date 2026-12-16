using Microsoft.EntityFrameworkCore;
using Notes.Api.Courses;
using Notes.Api.Data;
using Notes.Api.Lectures;
using Notes.Api.Profiles;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? "Data Source=notes.db";

builder.Services.AddDbContext<NotesDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddScoped<IProfileRepository, EfProfileRepository>();
builder.Services.AddSingleton<ProfileInputValidator>();
builder.Services.AddSingleton<ProfileFactory, StudentProfileFactory>();
builder.Services.AddScoped<IProfileSaveStrategy, CreateProfileSaveStrategy>();
builder.Services.AddScoped<IProfileSaveStrategy, UpdateProfileSaveStrategy>();
builder.Services.AddScoped<ProfileFacade>();
builder.Services.AddCourses();
builder.Services.AddLecturesAndNotes();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var database = scope.ServiceProvider.GetRequiredService<NotesDbContext>();
    await database.Database.EnsureCreatedAsync();
    await EnsureCurrentSchemaAsync(database);
}

app.MapOpenApi();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();


static async Task EnsureCurrentSchemaAsync(NotesDbContext database)
{
    // EnsureCreated does not add tables to a database that already contains older tables.
    // These idempotent statements let existing profile databases gain the newer modules
    // without deleting their saved data.
    await database.Database.ExecuteSqlRawAsync("""
        CREATE TABLE IF NOT EXISTS "Courses" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_Courses" PRIMARY KEY AUTOINCREMENT,
            "Name" TEXT NOT NULL,
            "Code" TEXT NOT NULL
        );
        CREATE TABLE IF NOT EXISTS "Lectures" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_Lectures" PRIMARY KEY AUTOINCREMENT,
            "CourseId" INTEGER NOT NULL,
            "Name" TEXT NOT NULL,
            CONSTRAINT "FK_Lectures_Courses_CourseId"
                FOREIGN KEY ("CourseId") REFERENCES "Courses" ("Id") ON DELETE CASCADE
        );
        CREATE TABLE IF NOT EXISTS "LectureNotes" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_LectureNotes" PRIMARY KEY AUTOINCREMENT,
            "LectureId" INTEGER NOT NULL,
            "Title" TEXT NOT NULL,
            "Content" TEXT NOT NULL,
            "UploadedAt" TEXT NOT NULL,
            CONSTRAINT "FK_LectureNotes_Lectures_LectureId"
                FOREIGN KEY ("LectureId") REFERENCES "Lectures" ("Id") ON DELETE CASCADE
        );
        """);
}
