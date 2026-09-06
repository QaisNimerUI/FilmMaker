using System.Linq.Expressions;
using FilmMaker.Domain.Models;

namespace FilmMaker.Application.Features.LocationManager.ManagementRequests.Common;

internal static class ManagementRequestProjections
{
    public static readonly Expression<Func<LocationManagementAssignment, ManagementRequestSummaryResponse>> ToSummary =
        assignment => new ManagementRequestSummaryResponse(
            assignment.Id,
            assignment.LocationId,
            assignment.Location.Name,
            assignment.Status,
            assignment.RequestedAt,
            assignment.ApprovedAt,
            assignment.RejectedAt);

    public static readonly Expression<Func<LocationManagementAssignment, ManagementRequestResponse>> ToDetail =
        assignment => new ManagementRequestResponse(
            assignment.Id,
            assignment.LocationId,
            assignment.Location.Name,
            assignment.Location.LocationOwner.FullName,
            assignment.RequestMessage,
            assignment.Status,
            assignment.RequestedAt,
            assignment.ApprovedAt,
            assignment.RejectedAt,
            assignment.CreatedAt,
            assignment.UpdatedAt);
}
