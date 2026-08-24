using System.ComponentModel.DataAnnotations;
using FilmMaker.Application.Common.Results;

namespace FilmMaker.Application.Features.Auth.Common;

internal static class AuthValidation
{
    public static IReadOnlyList<ApplicationError> Signup(Signup.SignupRequest request)
    {
        var errors = new List<ApplicationError>();

        ValidateEmail(request.Email, errors);
        ValidatePassword(request.Password, errors, enforceMinimumLength: true);
        ValidatePhoneNumber(request.PhoneNumber, errors);

        if (string.IsNullOrWhiteSpace(request.Role))
        {
            errors.Add(new ApplicationError(ApplicationErrorType.Validation, "Role is required.", nameof(request.Role)));
        }
        else if (request.Role.Trim().Length > 50)
        {
            errors.Add(new ApplicationError(ApplicationErrorType.Validation, "Role cannot exceed 50 characters.", nameof(request.Role)));
        }

        return errors;
    }

    public static IReadOnlyList<ApplicationError> Login(Login.LoginRequest request)
    {
        var errors = new List<ApplicationError>();

        ValidateEmail(request.Email, errors);
        ValidatePassword(request.Password, errors, enforceMinimumLength: false);

        return errors;
    }

    private static void ValidateEmail(string? email, List<ApplicationError> errors)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            errors.Add(new ApplicationError(ApplicationErrorType.Validation, "Email is required.", nameof(email)));
            return;
        }

        if (email.Trim().Length > 320)
        {
            errors.Add(new ApplicationError(ApplicationErrorType.Validation, "Email cannot exceed 320 characters.", nameof(email)));
            return;
        }

        if (!new EmailAddressAttribute().IsValid(email))
        {
            errors.Add(new ApplicationError(ApplicationErrorType.Validation, "Email format is invalid.", nameof(email)));
        }
    }

    private static void ValidatePassword(
        string? password,
        List<ApplicationError> errors,
        bool enforceMinimumLength)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            errors.Add(new ApplicationError(ApplicationErrorType.Validation, "Password is required.", nameof(password)));
            return;
        }

        if (enforceMinimumLength && password.Length < 8)
        {
            errors.Add(new ApplicationError(ApplicationErrorType.Validation, "Password must be at least 8 characters.", nameof(password)));
        }
    }

    private static void ValidatePhoneNumber(string? phoneNumber, List<ApplicationError> errors)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            errors.Add(new ApplicationError(ApplicationErrorType.Validation, "Phone number is required.", nameof(phoneNumber)));
            return;
        }

        if (phoneNumber.Trim().Length > 30)
        {
            errors.Add(new ApplicationError(ApplicationErrorType.Validation, "Phone number cannot exceed 30 characters.", nameof(phoneNumber)));
        }
    }
}
