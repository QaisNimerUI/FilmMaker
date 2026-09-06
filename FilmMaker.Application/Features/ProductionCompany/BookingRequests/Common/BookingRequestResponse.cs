namespace FilmMaker.Application.Features.ProductionCompany.BookingRequests.Common;

public sealed record BookingRequestSummaryResponse(
    long Id,
    long ProjectId,
    string ProjectName,
    long LocationId,
    string LocationName,
    DateOnly StartDate,
    DateOnly EndDate,
    string Status,
    DateTime CreatedAt);

public sealed record BookingRequestResponse(
    long Id,
    long ProjectId,
    string ProjectName,
    long LocationId,
    string LocationName,
    string LocationOwnerName,
    DateOnly StartDate,
    DateOnly EndDate,
    string? RequestDetails,
    string Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
