namespace Notes.Api.Courses;

// Factory Method: CourseFactory određuje kako se predmet stvara,
// a konkretna tvornica odlučuje kako se ulazni podaci pretvaraju u predmet.
public abstract class CourseFactory
{
    public abstract Course Create(CreateCourseRequest request);
}

public sealed class StandardCourseFactory : CourseFactory
{
    // Id dodjeljuje baza. Oznaka se sprema velikim slovima kako bi "pi-101" i "PI-101" bili isti zapis.
    public override Course Create(CreateCourseRequest request) => new()
    {
        Name = request.Name!.Trim(),
        Code = request.Code!.Trim().ToUpperInvariant(),
    };
}
