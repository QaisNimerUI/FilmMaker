namespace FilmMaker.Application.Features.ServiceProviderRequests.Common;

/// <summary>Row shape for the provider's inbox and the buyer's "requests I sent" list.</summary>
public sealed record ServiceProviderRequestSummaryResponse(
    long Id,
    long ServiceRequestId,
    long ServiceProviderId,
    string ServiceProviderName,
    long ServiceId,
    string ServiceName,
    string SentByRole,
    string Status,
    DateTime SentAt,
    DateTime? RespondedAt);

/// <summary>
/// Full detail with the surrounding context a provider needs to decide: the project, the location,
/// the production company, and who sent the request.
/// </summary>
public sealed record ServiceProviderRequestResponse(
    long Id,
    long ServiceRequestId,
    long ServiceProviderId,
    string ServiceProviderName,
    long ServiceId,
    string ServiceName,
    long SentByUserId,
    string SentByRole,
    string Status,
    string? RejectionReason,
    DateTime SentAt,
    DateTime? RespondedAt,
    long ProjectId,
    string ProjectName,
    long LocationId,
    string LocationName,
    long ProductionCompanyId,
    string ProductionCompanyName,
    string? ServiceRequestDetails,
    DateOnly? StartDate,
    DateOnly? EndDate,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

/// <summary>Returned by cancel / accept / reject when only the new state matters.</summary>
public sealed record ServiceProviderRequestStateResponse(string Message, long Id, string Status);
