namespace HairSaloon.Application.Appointments.Queries.GetUserAppointments;

// Handler for handling the GetUserAppointmentsQuery
public class GetUserAppointmentsQueryHandler : IRequestHandler<GetUserAppointmentsQuery, List<AppointmentDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    // Constructor to inject dependencies
    public GetUserAppointmentsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    // Handle method to process the query
    public async Task<List<AppointmentDto>> Handle(GetUserAppointmentsQuery request, CancellationToken cancellationToken)
    {
        // Retrieve appointments for the specified user ID
        var appointments = await _unitOfWork.Appointments.GetAll().AsNoTracking()
            .Where(x => x.UserId == request.UserId)
            .ProjectToListAsync<AppointmentDto>(_mapper.ConfigurationProvider);

        return appointments;
    }
}
