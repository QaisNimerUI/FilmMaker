namespace FilmMaker.Application.Features.LocationOwner.VisitRequests.Common;

public sealed record OwnerVisitRequestSummaryResponse(
    long Id,
    long LocationId,
    string LocationName,
    long ProjectId,
    string ProjectName,
    string ProductionCompanyName,
    DateTime RequestedDate,
    string Status,
    DateTime CreatedAt);

public sealed record OwnerVisitRequestResponse(
    long Id,
    long LocationId,
    string LocationName,
    long ProjectId,
    string ProjectName,
    string ProductionCompanyName,
    string RequestedByEmail,
    DateTime RequestedDate,
    string? RequestDetails,
    string Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
