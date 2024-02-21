namespace HairSaloon.Application.CustomerSupports.Commands.CancelCustomerSupport;
public class CancelCustomerSupportCommandHandler : IRequestHandler<CloseCustomerSupportCommand, CustomerSupportDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CancelCustomerSupportCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<CustomerSupportDto> Handle(CloseCustomerSupportCommand request, CancellationToken cancellationToken)
    {
        var customerSupport = await _unitOfWork.CustomerSupports.GetAll()
            .SingleOrDefaultAsync(customerSupport => customerSupport.Id == request.Id);

        if (customerSupport == null)
            throw new NotFoundException($"CustomerSupport entity Not Found {request.Id}");

        customerSupport.Status = CustomerSupportStatus.Closed;

        _unitOfWork.CustomerSupports.Update(customerSupport);
        await _unitOfWork.CompleteAsync();

        var customerSupportData = await _unitOfWork.CustomerSupports.GetAll()
            .SingleOrDefaultAsync(customerSupport => customerSupport.Id == request.Id);

        return _mapper.Map<CustomerSupportDto>(customerSupportData);
    }
}
