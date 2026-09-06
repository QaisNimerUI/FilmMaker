using System.Linq.Expressions;
using FilmMaker.Domain.Models;

namespace FilmMaker.Application.Features.LocationOwner.ManagementRequests.Common;

internal static class OwnerManagementRequestProjections
{
    public static readonly Expression<Func<LocationManagementAssignment, OwnerManagementRequestSummaryResponse>> ToSummary =
        assignment => new OwnerManagementRequestSummaryResponse(
            assignment.Id,
            assignment.LocationId,
            assignment.Location.Name,
            assignment.LocationManagerId,
            assignment.LocationManager.FullName,
            assignment.Status,
            assignment.RequestedAt);

    public static readonly Expression<Func<LocationManagementAssignment, OwnerManagementRequestResponse>> ToDetail =
        assignment => new OwnerManagementRequestResponse(
            assignment.Id,
            assignment.LocationId,
            assignment.Location.Name,
            assignment.LocationManagerId,
            assignment.LocationManager.FullName,
            assignment.RequestMessage,
            assignment.Status,
            assignment.RequestedAt,
            assignment.ApprovedAt,
            assignment.RejectedAt,
            assignment.CreatedAt,
            assignment.UpdatedAt);
}
