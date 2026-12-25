namespace HairSaloon.Application.Appointments.Queries.GetAllAppointments;
public class GetAllAppointmentsQueryHandler : IRequestHandler<GetAllAppointmentsQuery, List<AppointmentSlotDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetAllAppointmentsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<List<AppointmentSlotDto>> Handle(GetAllAppointmentsQuery request, CancellationToken cancellationToken)
    {
        return await _unitOfWork.Appointments.GetAll().AsNoTracking()
            .Where(x => x.Date >= DateTime.UtcNow && x.Status == AppointmentDBStatus.Confirmed)
            .OrderBy(x => x.Date)
            .ProjectToListAsync<AppointmentSlotDto>(_mapper.ConfigurationProvider);
    }
}
