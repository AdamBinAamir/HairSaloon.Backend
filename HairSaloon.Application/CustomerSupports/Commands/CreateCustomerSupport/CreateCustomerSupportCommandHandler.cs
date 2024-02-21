namespace HairSaloon.Application.CustomerSupports.Commands.CreateCustomerSupport;
public class CreateCustomerSupportCommandHandler : IRequestHandler<CreateCustomerSupportCommand, CustomerSupportDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreateCustomerSupportCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<CustomerSupportDto> Handle(CreateCustomerSupportCommand request, CancellationToken cancellationToken)
    {
        var customerSupport = _mapper.Map<CustomerSupport>(request);
        customerSupport.Status = CustomerSupportStatus.Open;

        await _unitOfWork.CustomerSupports.CreateAsync(customerSupport);
        await _unitOfWork.CompleteAsync();

        return _mapper.Map<CustomerSupportDto>(customerSupport);
    }
}
