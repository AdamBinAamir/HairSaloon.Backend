using HairSaloon.Application.Appointments;
﻿namespace HairSaloon.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class AppointmentController : ControllerBase
{
    private readonly IMediator _mediator;
    public AppointmentController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("create")]
    public async Task<ActionResult<AppointmentDto>> Create(CreateAppointmentCommand command)
    {
        var appointment = await _mediator.Send(command);
        return Ok(appointment);
    }

    [HttpPost("cancel")]
    public async Task<ActionResult<AppointmentDto>> Cancel([FromQuery] CancelAppointmentCommand command)
    {
        var appointment = await _mediator.Send(command);
        return Ok(appointment);
    }

    [HttpGet("get-all")]
    public async Task<ActionResult<List<AppointmentSlotDto>>> GetAll()
    {
        var appointments = await _mediator.Send(new GetAllAppointmentsQuery());
        return Ok(appointments);
    }

    [HttpGet("get-user-appointments")]
    public async Task<ActionResult<List<AppointmentDto>>> GetUserAppointments([FromQuery] GetUserAppointmentsQuery query)
    {
        var appointments = await _mediator.Send(query);
        return Ok(appointments);
    }
}
