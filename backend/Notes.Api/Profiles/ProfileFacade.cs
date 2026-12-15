namespace Notes.Api.Profiles;

public sealed class ProfileFacade(
    IProfileRepository repository,
    ProfileInputValidator validator,
    IEnumerable<IProfileSaveStrategy> saveStrategies)
{
    public Task<StudentProfile?> GetAsync(CancellationToken cancellationToken) =>
        repository.GetAsync(cancellationToken);

    public async Task<StudentProfile> SaveAsync(
        SaveProfileRequest request,
        CancellationToken cancellationToken)
    {
        validator.Validate(request);
        var existingProfile = await repository.GetAsync(cancellationToken);
        var strategy = saveStrategies.SingleOrDefault(item => item.CanHandle(existingProfile))
            ?? throw new InvalidOperationException("Nije pronađena strategija za spremanje profila.");

        return await strategy.SaveAsync(request, existingProfile, cancellationToken);
    }
}
