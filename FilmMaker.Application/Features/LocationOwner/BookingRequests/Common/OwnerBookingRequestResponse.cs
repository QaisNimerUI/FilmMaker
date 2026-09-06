namespace FilmMaker.Application.Features.LocationOwner.BookingRequests.Common;

public sealed record OwnerBookingRequestSummaryResponse(
    long Id,
    long LocationId,
    string LocationName,
    long ProjectId,
    string ProjectName,
    string ProductionCompanyName,
    DateOnly StartDate,
    DateOnly EndDate,
    string Status,
    DateTime CreatedAt);

public sealed record OwnerBookingRequestResponse(
    long Id,
    long LocationId,
    string LocationName,
    long ProjectId,
    string ProjectName,
    string ProductionCompanyName,
    string RequestedByEmail,
    DateOnly StartDate,
    DateOnly EndDate,
    string? RequestDetails,
    string Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
