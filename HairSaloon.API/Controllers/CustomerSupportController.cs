namespace HairSaloon.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CustomerSupportController : ControllerBase
{
    private readonly IMediator _mediator;
    public CustomerSupportController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("create")]
    public async Task<ActionResult<CustomerSupportDto>> Create(CreateCustomerSupportCommand command)
    {
        var customerSupport = await _mediator.Send(command);
        return Ok(customerSupport);
    }

    [HttpPost("close")]
    public async Task<ActionResult<CustomerSupportDto>> Cancel([FromQuery] CloseCustomerSupportCommand command)
    {
        var customerSupport = await _mediator.Send(command);
        return Ok(customerSupport);
    }

    [HttpGet("get-all")]
    public async Task<ActionResult<List<CustomerSupportDto>>> GetAll()
    {
        var customerSupports = await _mediator.Send(new GetAllCustomerSupportsQuery());
        return Ok(customerSupports);
    }
}
