namespace FilmMaker.Application.Features.ProductionCompany.VisitRequests.Common;

public sealed record VisitRequestSummaryResponse(
    long Id,
    long ProjectId,
    string ProjectName,
    long LocationId,
    string LocationName,
    DateTime RequestedDate,
    string Status,
    DateTime CreatedAt);

public sealed record VisitRequestResponse(
    long Id,
    long ProjectId,
    string ProjectName,
    long LocationId,
    string LocationName,
    string LocationOwnerName,
    DateTime RequestedDate,
    string? RequestDetails,
    string Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
