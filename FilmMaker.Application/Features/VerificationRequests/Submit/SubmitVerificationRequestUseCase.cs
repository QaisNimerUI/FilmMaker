using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Abstractions.Storage;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.VerificationRequests.Submit;

public sealed record SubmitVerificationRequestRequest(
    AssetFile? IdentityDocumentFile,
    AssetFile? IbanDocumentFile);

public sealed record VerificationRequestSubmittedResponse(
    string Message,
    long VerificationRequestId,
    long UserId,
    string Status,
    string IdentityDocumentUrl,
    string IbanDocumentUrl);

public sealed class SubmitVerificationRequestUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAssetFileStorage _assetFileStorage;

    public SubmitVerificationRequestUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService,
        IAssetFileStorage assetFileStorage)
    {
        _context = context;
        _currentUserService = currentUserService;
        _assetFileStorage = assetFileStorage;
    }

    public async Task<ApplicationResult<VerificationRequestSubmittedResponse>> ExecuteAsync(
        SubmitVerificationRequestRequest request,
        CancellationToken cancellationToken)
    {
        var validationError = Validate(request);
        if (validationError is not null)
        {
            return ApplicationResult<VerificationRequestSubmittedResponse>.Failure(validationError);
        }

        var user = await _context.Users
            .FirstOrDefaultAsync(
                user => user.Id == _currentUserService.UserId && user.IsActive,
                cancellationToken);

        if (user is null)
        {
            return ApplicationResult<VerificationRequestSubmittedResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Unauthorized, "Current user was not found or is inactive."));
        }

        if (string.Equals(user.Role, UserRoles.Admin, StringComparison.Ordinal))
        {
            return ApplicationResult<VerificationRequestSubmittedResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Forbidden, "Admin users review verification requests and cannot submit one."));
        }

        if (user.IsVerified)
        {
            return ApplicationResult<VerificationRequestSubmittedResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "Current user is already verified."));
        }

        var hasPendingRequest = await _context.VerificationRequests
            .AnyAsync(
                verificationRequest => verificationRequest.UserId == user.Id
                    && verificationRequest.IsActive
                    && verificationRequest.Status == VerificationRequestStatuses.Pending,
                cancellationToken);

        if (hasPendingRequest)
        {
            return ApplicationResult<VerificationRequestSubmittedResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "Current user already has a pending verification request."));
        }

        var identityDocumentFile = request.IdentityDocumentFile!;
        var ibanDocumentFile = request.IbanDocumentFile!;

        var identityDocumentUrl = await _assetFileStorage.SaveVerificationIdentityDocumentAsync(
            identityDocumentFile,
            cancellationToken);

        var ibanDocumentUrl = await _assetFileStorage.SaveVerificationIbanDocumentAsync(
            ibanDocumentFile,
            cancellationToken);

        var verificationRequest = new VerificationRequest
        {
            UserId = user.Id,
            IdentityDocumentUrl = identityDocumentUrl,
            IbanDocumentUrl = ibanDocumentUrl,
            Status = VerificationRequestStatuses.Pending,
            IsActive = true,
            CreatedBy = user.Id
        };

        _context.VerificationRequests.Add(verificationRequest);
        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<VerificationRequestSubmittedResponse>.Success(
            new VerificationRequestSubmittedResponse(
                "Verification request submitted successfully.",
                verificationRequest.Id,
                user.Id,
                verificationRequest.Status,
                verificationRequest.IdentityDocumentUrl,
                verificationRequest.IbanDocumentUrl));
    }

    private static ApplicationError? Validate(SubmitVerificationRequestRequest request)
    {
        return ValidateDocumentFile(request.IdentityDocumentFile, nameof(request.IdentityDocumentFile))
            ?? ValidateDocumentFile(request.IbanDocumentFile, nameof(request.IbanDocumentFile));
    }

    private static ApplicationError? ValidateDocumentFile(AssetFile? file, string fieldName)
    {
        if (file is null)
        {
            return new ApplicationError(ApplicationErrorType.Validation, $"{fieldName} is required.", fieldName);
        }

        const long maxDocumentSizeInBytes = 5 * 1024 * 1024;
        string[] allowedContentTypes =
        [
            "application/pdf",
            "image/jpeg",
            "image/png",
            "image/webp"
        ];

        if (file.Length <= 0)
        {
            return new ApplicationError(
                ApplicationErrorType.Validation,
                $"{fieldName} cannot be empty.",
                fieldName);
        }

        if (file.Length > maxDocumentSizeInBytes)
        {
            return new ApplicationError(
                ApplicationErrorType.Validation,
                $"{fieldName} size cannot exceed 5 MB.",
                fieldName);
        }

        if (!allowedContentTypes.Contains(file.ContentType, StringComparer.OrdinalIgnoreCase))
        {
            return new ApplicationError(
                ApplicationErrorType.Validation,
                $"{fieldName} must be a PDF, JPG, PNG, or WebP file.",
                fieldName);
        }

        return null;
    }
}
