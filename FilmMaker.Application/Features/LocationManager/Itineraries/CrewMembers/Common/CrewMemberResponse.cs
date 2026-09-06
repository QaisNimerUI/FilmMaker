using System.Linq.Expressions;
using FilmMaker.Domain.Models;

namespace FilmMaker.Application.Features.LocationManager.Itineraries.CrewMembers.Common;

public sealed record CrewMemberResponse(
    long Id,
    long ItineraryId,
    string FullName,
    long JobTitleId,
    string JobTitleName,
    string? PhoneNumber,
    string? Notes,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

internal static class CrewMemberProjections
{
    public static readonly Expression<Func<ItineraryCrewMember, CrewMemberResponse>> ToResponse =
        crewMember => new CrewMemberResponse(
            crewMember.Id,
            crewMember.ItineraryId,
            crewMember.FullName,
            crewMember.JobTitleId,
            crewMember.JobTitle.Name,
            crewMember.PhoneNumber,
            crewMember.Notes,
            crewMember.CreatedAt,
            crewMember.UpdatedAt);
}
