using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Admin.VerificationRequests.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Admin.VerificationRequests.Approve;

public sealed class ApproveVerificationRequestUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public ApproveVerificationRequestUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<VerificationRequestReviewResponse>> ExecuteAsync(
        long verificationRequestId,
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

        var verificationRequest = await _context.VerificationRequests
            .Include(verificationRequest => verificationRequest.User)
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

        verificationRequest.Status = VerificationRequestStatuses.Approved;
        verificationRequest.ReviewedByAdminId = admin.Id;
        verificationRequest.ReviewedAt = reviewedAt;
        verificationRequest.UpdatedAt = reviewedAt;
        verificationRequest.UpdatedBy = admin.Id;

        verificationRequest.User.IsVerified = true;
        verificationRequest.User.UpdatedAt = reviewedAt;
        verificationRequest.User.UpdatedBy = admin.Id;

        await _context.SaveChangesAsync(cancellationToken);

        return ApplicationResult<VerificationRequestReviewResponse>.Success(
            new VerificationRequestReviewResponse(
                "Verification request approved successfully.",
                verificationRequest.Id,
                verificationRequest.UserId,
                verificationRequest.Status,
                admin.Id,
                reviewedAt,
                null));
    }
}
