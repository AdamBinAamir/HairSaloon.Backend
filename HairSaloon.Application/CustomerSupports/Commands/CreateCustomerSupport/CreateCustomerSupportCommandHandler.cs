namespace HairSaloon.Application.CustomerSupports.Commands.CreateCustomerSupport;

// Handler for handling the CreateCustomerSupportCommand
public class CreateCustomerSupportCommandHandler : IRequestHandler<CreateCustomerSupportCommand, CustomerSupportDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    // Constructor to inject dependencies
    public CreateCustomerSupportCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    // Handle method to process the command
    public async Task<CustomerSupportDto> Handle(CreateCustomerSupportCommand request, CancellationToken cancellationToken)
    {
        // Map the CreateCustomerSupportCommand to a CustomerSupport entity
        var customerSupport = _mapper.Map<CustomerSupport>(request);

        // Set the default status to Open
        customerSupport.Status = CustomerSupportStatus.Open;

        // Create the customer support in the repository
        await _unitOfWork.CustomerSupports.CreateAsync(customerSupport);
        await _unitOfWork.CompleteAsync();

        // Map the created customer support to a CustomerSupportDto and return
        return _mapper.Map<CustomerSupportDto>(customerSupport);
    }
}
