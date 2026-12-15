using System.ComponentModel.DataAnnotations;

namespace Notes.Api.Profiles;

public sealed class ProfileInputValidator
{
    private readonly EmailAddressAttribute _emailValidator = new();

    public void Validate(SaveProfileRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FullName)
            || string.IsNullOrWhiteSpace(request.Email)
            || string.IsNullOrWhiteSpace(request.StudyProgram))
        {
            throw new ProfileValidationException("Ispuni sva polja profila.");
        }

        if (!_emailValidator.IsValid(request.Email.Trim()))
        {
            throw new ProfileValidationException("Unesi ispravnu e-mail adresu.");
        }

        if (request.FullName.Trim().Length > 120
            || request.Email.Trim().Length > 254
            || request.StudyProgram.Trim().Length > 120)
        {
            throw new ProfileValidationException("Jedno od polja je predugo.");
        }
    }
}
