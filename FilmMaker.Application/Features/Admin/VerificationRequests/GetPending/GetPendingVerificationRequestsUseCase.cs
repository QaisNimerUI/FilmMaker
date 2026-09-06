using FilmMaker.Application.Abstractions.Authentication;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.Admin.VerificationRequests.Common;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.Admin.VerificationRequests.GetPending;

public sealed class GetPendingVerificationRequestsUseCase
{
    private readonly IFilmMakerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetPendingVerificationRequestsUseCase(
        IFilmMakerDbContext context,
        ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ApplicationResult<IReadOnlyList<PendingVerificationRequestResponse>>> ExecuteAsync(
        CancellationToken cancellationToken)
    {
        var adminResult = await AdminVerificationReviewGuard.EnsureCurrentUserIsActiveAdminAsync(
            _context,
            _currentUserService,
            cancellationToken);

        if (!adminResult.IsSuccess)
        {
            return ApplicationResult<IReadOnlyList<PendingVerificationRequestResponse>>.Failure(adminResult.Errors.ToArray());
        }

        var pendingRequests = await _context.VerificationRequests
            .AsNoTracking()
            .Where(verificationRequest => verificationRequest.IsActive
                && verificationRequest.Status == VerificationRequestStatuses.Pending)
            .OrderBy(verificationRequest => verificationRequest.SubmittedAt)
            .Select(verificationRequest => new PendingVerificationRequestResponse(
                verificationRequest.Id,
                verificationRequest.UserId,
                verificationRequest.User.Email,
                verificationRequest.User.Role,
                verificationRequest.IdentityDocumentUrl,
                verificationRequest.IbanDocumentUrl,
                verificationRequest.Status,
                verificationRequest.SubmittedAt))
            .ToListAsync(cancellationToken);

        return ApplicationResult<IReadOnlyList<PendingVerificationRequestResponse>>.Success(pendingRequests);
    }
}
