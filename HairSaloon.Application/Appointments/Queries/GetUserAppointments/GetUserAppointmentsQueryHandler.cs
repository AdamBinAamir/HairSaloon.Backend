namespace HairSaloon.Application.Appointments.Queries.GetUserAppointments
{
    public class GetUserAppointmentsQueryHandler : IRequestHandler<GetUserAppointmentsQuery, List<AppointmentDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetUserAppointmentsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<AppointmentDto>> Handle(GetUserAppointmentsQuery request, CancellationToken cancellationToken)
        {
            var appointments = await _unitOfWork.Appointments.GetAll().AsNoTracking()
                .Where(x => x.UserId == request.UserId)
                .ProjectToListAsync<AppointmentDto>(_mapper.ConfigurationProvider);

            return appointments;
        }
    }
}