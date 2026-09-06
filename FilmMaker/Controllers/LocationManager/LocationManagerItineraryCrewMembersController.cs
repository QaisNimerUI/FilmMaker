using FilmMaker.Application.Common.Security;
using FilmMaker.Application.Features.LocationManager.Itineraries.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.CrewMembers.Add;
using FilmMaker.Application.Features.LocationManager.Itineraries.CrewMembers.Common;
using FilmMaker.Application.Features.LocationManager.Itineraries.CrewMembers.Delete;
using FilmMaker.Application.Features.LocationManager.Itineraries.CrewMembers.GetList;
using FilmMaker.Application.Features.LocationManager.Itineraries.CrewMembers.Update;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FilmMaker.API.Controllers.LocationManager;

[ApiController]
[Authorize(Roles = UserRoles.LocationManager)]
[Route("api/location-manager/itineraries")]
public sealed class LocationManagerItineraryCrewMembersController : ControllerBase
{
    private readonly AddCrewMemberUseCase _add;
    private readonly GetCrewMembersUseCase _getList;
    private readonly UpdateCrewMemberUseCase _update;
    private readonly DeleteCrewMemberUseCase _delete;

    public LocationManagerItineraryCrewMembersController(
        AddCrewMemberUseCase add,
        GetCrewMembersUseCase getList,
        UpdateCrewMemberUseCase update,
        DeleteCrewMemberUseCase delete)
    {
        _add = add;
        _getList = getList;
        _update = update;
        _delete = delete;
    }

    [HttpPost("{itineraryId:long}/crew-members")]
    public async Task<ActionResult<CrewMemberResponse>> Add(
        long itineraryId,
        AddCrewMemberRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _add.ExecuteAsync(itineraryId, request, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("{itineraryId:long}/crew-members")]
    public async Task<ActionResult<IReadOnlyList<CrewMemberResponse>>> GetList(
        long itineraryId,
        CancellationToken cancellationToken)
    {
        var result = await _getList.ExecuteAsync(itineraryId, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPut("{itineraryId:long}/crew-members/{crewMemberId:long}")]
    public async Task<ActionResult<CrewMemberResponse>> Update(
        long itineraryId,
        long crewMemberId,
        UpdateCrewMemberRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _update.ExecuteAsync(itineraryId, crewMemberId, request, cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpDelete("{itineraryId:long}/crew-members/{crewMemberId:long}")]
    public async Task<ActionResult<ItineraryStateResponse>> Delete(
        long itineraryId,
        long crewMemberId,
        CancellationToken cancellationToken)
    {
        var result = await _delete.ExecuteAsync(itineraryId, crewMemberId, cancellationToken);

        return this.ToActionResult(result);
    }
}
