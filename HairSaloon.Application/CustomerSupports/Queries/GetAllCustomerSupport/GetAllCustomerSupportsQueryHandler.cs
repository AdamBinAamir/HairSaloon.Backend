namespace HairSaloon.Application.CustomerSupports.Queries.GetAllCustomerSupports;

// Handler for handling the GetAllCustomerSupportsQuery
public class GetAllCustomerSupportsQueryHandler : IRequestHandler<GetAllCustomerSupportsQuery, List<CustomerSupportDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    // Constructor to inject dependencies
    public GetAllCustomerSupportsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    // Handle method to process the query
    public async Task<List<CustomerSupportDto>> Handle(GetAllCustomerSupportsQuery request, CancellationToken cancellationToken)
    {
        // Retrieve all customer supports and project them to CustomerSupportDto
        return await _unitOfWork.CustomerSupports.GetAll()
            .ProjectToListAsync<CustomerSupportDto>(_mapper.ConfigurationProvider);
    }
}
