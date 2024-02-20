namespace HairSaloon.Application.Appointments.Queries.GetAllAppointments;
public class GetAllAppointmentsQueryHandler : IRequestHandler<GetAllAppointmentsQuery, List<AppointmentDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetAllAppointmentsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<List<AppointmentDto>> Handle(GetAllAppointmentsQuery request, CancellationToken cancellationToken)
    {
        return await _unitOfWork.Appointments.GetAll().Where(x => x.Date >= DateTime.UtcNow)
            .ProjectToListAsync<AppointmentDto>(_mapper.ConfigurationProvider);
    }
}
