using HairSaloon.Application.CustomerSupports.Commands.CloseCustomerSupport;

namespace HairSaloon.API.Controllers;

// Define the route for the controller
[Route("api/[controller]")]
// Indicate that this controller is an API controller
[ApiController]
// Authorize attribute ensures that only authenticated users can access these endpoints
[Authorize]
public class CustomerSupportController : ControllerBase
{
    // Mediator for handling commands and queries
    private readonly IMediator _mediator;

    // Constructor to inject the Mediator dependency
    public CustomerSupportController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // Endpoint for creating a new customer support request
    [HttpPost("create")]
    public async Task<ActionResult<CustomerSupportDto>> Create(CreateCustomerSupportCommand command)
    {
        // Send the command to the mediator for processing
        var customerSupport = await _mediator.Send(command);
        // Return the result as an OK response
        return Ok(customerSupport);
    }

    // Endpoint for closing an existing customer support request
    [HttpPost("close")]
    public async Task<ActionResult<CustomerSupportDto>> Cancel([FromQuery] CloseCustomerSupportCommand command)
    {
        // Send the command to the mediator for processing
        var customerSupport = await _mediator.Send(command);
        // Return the result as an OK response
        return Ok(customerSupport);
    }

    // Endpoint for retrieving all customer support requests
    [HttpGet("get-all")]
    public async Task<ActionResult<List<CustomerSupportDto>>> GetAll()
    {
        // Send a query to the mediator to get all customer support requests
        var customerSupports = await _mediator.Send(new GetAllCustomerSupportsQuery());
        // Return the result as an OK response
        return Ok(customerSupports);
    }
}
