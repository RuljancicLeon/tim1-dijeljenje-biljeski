namespace Notes.Api.Courses;

// Facade: kontroler poziva samo ove četiri operacije. Iza njih Facade
// povezuje provjeru unosa, tvornicu, pohranu i odabir strategije pretraživanja.
public sealed class CourseFacade(
    ICourseRepository repository,
    CourseInputValidator validator,
    CourseFactory factory,
    IEnumerable<ICourseSearchStrategy> searchStrategies)
{
    public const string DefaultSearchCriterion = "name";

    public Task<IReadOnlyList<Course>> GetAllAsync(CancellationToken cancellationToken) =>
        repository.ListAsync(cancellationToken);

    public Task<Course?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        repository.GetByIdAsync(id, cancellationToken);

    public Task<Course> CreateAsync(CreateCourseRequest request, CancellationToken cancellationToken)
    {
        validator.ValidateCreate(request);
        var course = factory.Create(request);
        return repository.AddAsync(course, cancellationToken);
    }

    public async Task<IReadOnlyList<Course>> SearchAsync(
        string? query,
        string? criterion,
        CancellationToken cancellationToken)
    {
        validator.ValidateSearch(query);
        var strategy = FindStrategy(criterion ?? DefaultSearchCriterion);
        var term = query!.Trim();

        var courses = await repository.ListAsync(cancellationToken);
        return courses.Where(course => strategy.Matches(course, term)).ToList();
    }

    private ICourseSearchStrategy FindStrategy(string criterion)
    {
        var strategy = searchStrategies.SingleOrDefault(item =>
            string.Equals(item.Criterion, criterion.Trim(), StringComparison.OrdinalIgnoreCase));

        if (strategy is not null)
        {
            return strategy;
        }

        var supported = string.Join(", ", searchStrategies.Select(item => item.Criterion));
        throw new CourseValidationException($"Nepoznat način pretraživanja. Podržano: {supported}.");
    }
}
