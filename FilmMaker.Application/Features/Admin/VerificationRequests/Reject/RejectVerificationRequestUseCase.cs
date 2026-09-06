using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Admin.VerificationRequests.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Admin.VerificationRequests.Reject;

public sealed record RejectVerificationRequestRequest(string? RejectionReason);

public sealed class RejectVerificationRequestUseCase
{
    private const int MaxRejectionReasonLength = 1000;

    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public RejectVerificationRequestUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<VerificationRequestReviewResponse>> ExecuteAsync(
        long verificationRequestId,
        RejectVerificationRequestRequest request,
        CancellationToken cancellationToken)
    {
        var adminResult = await AdminVerificationReviewGuard.EnsureCurrentUserIsActiveAdminAsync(
            _context,
            _currentUserService,
            cancellationToken);

        if (!adminResult.IsSuccess)
        {
            return ApplicationResult<VerificationRequestReviewResponse>.Failure(adminResult.Errors.ToArray());
        }

        var admin = adminResult.Value!;

        var rejectionReason = request.RejectionReason?.Trim();

        if (string.IsNullOrWhiteSpace(rejectionReason))
        {
            return ApplicationResult<VerificationRequestReviewResponse>.Failure(
                new ApplicationError(
                    ApplicationErrorType.Validation,
                    "Rejection reason is required.",
                    nameof(request.RejectionReason)));
        }

        if (rejectionReason.Length > MaxRejectionReasonLength)
        {
            return ApplicationResult<VerificationRequestReviewResponse>.Failure(
                new ApplicationError(
                    ApplicationErrorType.Validation,
                    $"Rejection reason cannot exceed {MaxRejectionReasonLength} characters.",
                    nameof(request.RejectionReason)));
        }

        var verificationRequest = await _context.VerificationRequests
            .FirstOrDefaultAsync(
                verificationRequest => verificationRequest.Id == verificationRequestId && verificationRequest.IsActive,
                cancellationToken);

        if (verificationRequest is null)
        {
            return ApplicationResult<VerificationRequestReviewResponse>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Verification request was not found."));
        }

        if (!string.Equals(verificationRequest.Status, VerificationRequestStatuses.Pending, StringComparison.Ordinal))
        {
            return ApplicationResult<VerificationRequestReviewResponse>.Failure(
                new ApplicationError(ApplicationErrorType.Conflict, "Verification request has already been reviewed."));
        }

        var reviewedAt = DateTime.UtcNow;

        verificationRequest.Status = VerificationRequestStatuses.Rejected;
        verificationRequest.RejectionReason = rejectionReason;
        verificationRequest.ReviewedByAdminId = admin.Id;
        verificationRequest.ReviewedAt = reviewedAt;
        verificationRequest.UpdatedAt = reviewedAt;
        verificationRequest.UpdatedBy = admin.Id;

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<VerificationRequestReviewResponse>.Success(
            new VerificationRequestReviewResponse(
                "Verification request rejected successfully.",
                verificationRequest.Id,
                verificationRequest.UserId,
                verificationRequest.Status,
                admin.Id,
                reviewedAt,
                rejectionReason));
    }
}
