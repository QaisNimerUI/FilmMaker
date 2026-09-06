namespace FilmMaker.Application.Features.ProductionCompany.ServiceRequests.Common;

public sealed record ServiceRequestSummaryResponse(
    long Id,
    long ProjectId,
    string ProjectName,
    long LocationId,
    string LocationName,
    long ServiceTypeId,
    string ServiceTypeName,
    DateOnly? StartDate,
    DateOnly? EndDate,
    DateTime CreatedAt);

public sealed record ServiceRequestResponse(
    long Id,
    long ProjectId,
    string ProjectName,
    long LocationId,
    string LocationName,
    long ServiceTypeId,
    string ServiceTypeName,
    string? RequestDetails,
    DateOnly? StartDate,
    DateOnly? EndDate,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public sealed record ServiceRequestStateResponse(
    string Message,
    long Id,
    bool IsActive);
