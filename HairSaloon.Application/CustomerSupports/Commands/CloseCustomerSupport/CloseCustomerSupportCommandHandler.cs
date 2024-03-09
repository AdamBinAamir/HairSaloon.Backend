namespace HairSaloon.Application.CustomerSupports.Commands.CloseCustomerSupport;

// Handler for handling the CloseCustomerSupportCommand
public class CloseCustomerSupportCommandHandler : IRequestHandler<CloseCustomerSupportCommand, CustomerSupportDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    // Constructor to inject dependencies
    public CloseCustomerSupportCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    // Handle method to process the command
    public async Task<CustomerSupportDto> Handle(CloseCustomerSupportCommand request, CancellationToken cancellationToken)
    {
        // Retrieve the customer support entity based on the provided Id
        var customerSupport = await _unitOfWork.CustomerSupports.GetAll()
            .SingleOrDefaultAsync(customerSupport => customerSupport.Id == request.Id);

        // Check if the customer support entity exists
        if (customerSupport == null)
            throw new NotFoundException($"CustomerSupport entity Not Found {request.Id}");

        // Set the status to Closed
        customerSupport.Status = CustomerSupportStatus.Closed;

        // Update the customer support entity in the repository
        _unitOfWork.CustomerSupports.Update(customerSupport);
        await _unitOfWork.CompleteAsync();

        // Retrieve the updated customer support data from the repository
        var customerSupportData = await _unitOfWork.CustomerSupports.GetAll()
            .SingleOrDefaultAsync(customerSupport => customerSupport.Id == request.Id);

        // Map the updated customer support data to a CustomerSupportDto and return
        return _mapper.Map<CustomerSupportDto>(customerSupportData);
    }
}
