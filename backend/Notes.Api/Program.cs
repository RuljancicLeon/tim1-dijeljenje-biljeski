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
}

app.MapOpenApi();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();
