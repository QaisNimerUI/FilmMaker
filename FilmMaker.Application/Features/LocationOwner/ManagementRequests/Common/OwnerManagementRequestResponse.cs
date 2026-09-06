namespace FilmMaker.Application.Features.LocationOwner.ManagementRequests.Common;

public sealed record OwnerManagementRequestSummaryResponse(
    long Id,
    long LocationId,
    string LocationName,
    long LocationManagerId,
    string LocationManagerName,
    string Status,
    DateTime RequestedAt);

public sealed record OwnerManagementRequestResponse(
    long Id,
    long LocationId,
    string LocationName,
    long LocationManagerId,
    string LocationManagerName,
    string? RequestMessage,
    string Status,
    DateTime RequestedAt,
    DateTime? ApprovedAt,
    DateTime? RejectedAt,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
