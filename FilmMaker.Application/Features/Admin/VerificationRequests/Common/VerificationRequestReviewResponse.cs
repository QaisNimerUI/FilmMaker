namespace FilmMaker.Application.Features.Admin.VerificationRequests.Common;

public sealed record VerificationRequestReviewResponse(
    string Message,
    long VerificationRequestId,
    long UserId,
    string Status,
    long ReviewedByAdminId,
    DateTime ReviewedAt,
    string? RejectionReason);
