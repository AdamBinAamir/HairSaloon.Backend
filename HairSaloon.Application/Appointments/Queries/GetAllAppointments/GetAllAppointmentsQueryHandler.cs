namespace HairSaloon.Application.Appointments.Queries.GetAllAppointments;

// Handler for handling the GetAllAppointmentsQuery
public class GetAllAppointmentsQueryHandler : IRequestHandler<GetAllAppointmentsQuery, List<AppointmentDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    // Constructor to inject dependencies
    public GetAllAppointmentsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    // Handle method to process the query
    public async Task<List<AppointmentDto>> Handle(GetAllAppointmentsQuery request, CancellationToken cancellationToken)
    {
        // Retrieve all appointments where the date is greater than or equal to the current UTC time
        return await _unitOfWork.Appointments.GetAll().Where(x => x.Date >= DateTime.UtcNow)
            .ProjectToListAsync<AppointmentDto>(_mapper.ConfigurationProvider);
    }
}
