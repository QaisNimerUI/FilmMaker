namespace FilmMaker.Application.Features.Admin.VerificationRequests.Common;

public sealed record PendingVerificationRequestResponse(
    long Id,
    long UserId,
    string UserEmail,
    string UserRole,
    string IdentityDocumentUrl,
    string IbanDocumentUrl,
    string Status,
    DateTime SubmittedAt);
