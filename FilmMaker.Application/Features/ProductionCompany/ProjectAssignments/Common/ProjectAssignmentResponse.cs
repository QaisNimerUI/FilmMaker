namespace FilmMaker.Application.Features.ProductionCompany.ProjectAssignments.Common;

public sealed record ProjectAssignmentSummaryResponse(
    long Id,
    long ProjectId,
    string ProjectName,
    long LocationManagerId,
    string LocationManagerName,
    string Status,
    DateTime AssignedAt,
    DateTime? RespondedAt);

public sealed record ProjectAssignmentResponse(
    long Id,
    long ProjectId,
    string ProjectName,
    long LocationManagerId,
    string LocationManagerName,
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
