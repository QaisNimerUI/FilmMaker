using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Application.Common.Results;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Application.Features.ServiceProviderRequests.Common;

internal static class OwnedServiceRequest
{
    /// <summary>
    /// Loads a tracked <see cref="ServiceRequest"/> the current user created. A missing service
    /// request and one created by someone else both return the same <c>NotFound</c>. The buyer is
    /// whoever created the service request (<see cref="ServiceRequest.RequestedByUserId"/>) - this
    /// is role-agnostic, so production companies and location managers share it.
    /// </summary>
    public static async Task<ApplicationResult<ServiceRequest>> LoadAsync(
        IFilmMakerDbContext context,
        long serviceRequestId,
        long currentUserId,
        CancellationToken cancellationToken)
    {
        var serviceRequest = await context.ServiceRequests
            .FirstOrDefaultAsync(request => request.Id == serviceRequestId, cancellationToken);

        if (serviceRequest is null || serviceRequest.RequestedByUserId != currentUserId)
        {
            return ApplicationResult<ServiceRequest>.Failure(
                new ApplicationError(ApplicationErrorType.NotFound, "Service request was not found."));
        }

        return ApplicationResult<ServiceRequest>.Success(serviceRequest);
    }
}
