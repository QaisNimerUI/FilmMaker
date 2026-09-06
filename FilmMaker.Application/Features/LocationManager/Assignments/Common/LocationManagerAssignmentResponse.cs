namespace FilmMaker.Application.Features.LocationManager.Assignments.Common;

public sealed record LocationManagerAssignmentSummaryResponse(
    long Id,
    long ProjectId,
    string ProjectName,
    string ProductionCompanyName,
    string Status,
    DateTime AssignedAt);

public sealed record LocationManagerAssignmentResponse(
    long Id,
    long ProjectId,
    string ProjectName,
    string ProductionCompanyName,
    string Status,
    string? AssignmentMessage,
    DateTime AssignedAt,
    DateTime? RespondedAt,
    DateTime? AcceptedAt,
    DateTime? RejectedAt,
    DateTime? EndedAt,
    string? RejectionReason,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
