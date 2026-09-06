namespace FilmMaker.Application.Features.LocationManager.ManagementRequests.Common;

public sealed record ManagementRequestSummaryResponse(
    long Id,
    long LocationId,
    string LocationName,
    string Status,
    DateTime RequestedAt,
    DateTime? ApprovedAt,
    DateTime? RejectedAt);

public sealed record ManagementRequestResponse(
    long Id,
    long LocationId,
    string LocationName,
    string LocationOwnerName,
    string? RequestMessage,
    string Status,
    DateTime RequestedAt,
    DateTime? ApprovedAt,
    DateTime? RejectedAt,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

/// <summary>Returned by the cancel endpoint when only the new state matters.</summary>
public sealed record ManagementRequestStateResponse(string Message, long Id, string Status);
