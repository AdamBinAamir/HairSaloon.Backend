namespace HairSaloon.API.Controllers;

// Define the route for the controller
[Route("api/[controller]")]
// Indicate that this controller is an API controller
[ApiController]
// Authorize attribute ensures that only authenticated users can access these endpoints
[Authorize]
public class AppointmentController : ControllerBase
{
    // Mediator for handling commands and queries
    private readonly IMediator _mediator;

    // Constructor to inject the Mediator dependency
    public AppointmentController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // Endpoint for creating a new appointment
    [HttpPost("create")]
    public async Task<ActionResult<AppointmentDto>> Create(CreateAppointmentCommand command)
    {
        // Send the command to the mediator for processing
        var appointment = await _mediator.Send(command);
        // Return the result as an OK response
        return Ok(appointment);
    }

    // Endpoint for canceling an existing appointment
    [HttpPost("cancel")]
    public async Task<ActionResult<AppointmentDto>> Cancel([FromQuery] CancelAppointmentCommand command)
    {
        // Send the command to the mediator for processing
        var appointment = await _mediator.Send(command);
        // Return the result as an OK response
        return Ok(appointment);
    }

    // Endpoint for retrieving all appointments
    [HttpGet("get-all")]
    public async Task<ActionResult<List<AppointmentDto>>> GetAll()
    {
        // Send a query to the mediator to get all appointments
        var appointments = await _mediator.Send(new GetAllAppointmentsQuery());
        // Return the result as an OK response
        return Ok(appointments);
    }

    // Endpoint for retrieving appointments specific to a user
    [HttpGet("get-user-appointments")]
    public async Task<ActionResult<List<AppointmentDto>>> GetUserAppointments([FromQuery] GetUserAppointmentsQuery query)
    {
        // Send the query to the mediator to get appointments for a specific user
        var appointments = await _mediator.Send(query);
        // Return the result as an OK response
        return Ok(appointments);
    }
}
