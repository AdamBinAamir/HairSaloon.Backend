namespace HairSaloon.Application.CustomerSupports.Queries.GetAllCustomerSupports;
public class GetAllCustomerSupportsQueryHandler : IRequestHandler<GetAllCustomerSupportsQuery, List<CustomerSupportDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetAllCustomerSupportsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<List<CustomerSupportDto>> Handle(GetAllCustomerSupportsQuery request, CancellationToken cancellationToken)
    {
        return await _unitOfWork.CustomerSupports.GetAll()
            .ProjectToListAsync<CustomerSupportDto>(_mapper.ConfigurationProvider);
    }
}
