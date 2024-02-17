
using HairSaloon.Application.Locations;
using HairSaloon.Application.Locations.Queries.GetAllLocations;

namespace HairSaloon.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class LocationController : ControllerBase
{
    private readonly IMediator _mediator;
    public LocationController(IMediator mediator)
    {
        _mediator = mediator;
    }


    [HttpGet("get-all")]
    public async Task<ActionResult<List<LocationDto>>> GetAll()
    {
        var Locations = await _mediator.Send(new GetAllLocationsQuery());
        return Ok(Locations);
    }

}
