using HairSaloon.Application.Common.Interfaces;

namespace HairSaloon.Application.Appointments.Queries.GetUserAppointments
{
    public class GetUserAppointmentsQueryHandler : IRequestHandler<GetUserAppointmentsQuery, List<AppointmentDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService;

        public GetUserAppointmentsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _currentUserService = currentUserService;
        }

        public async Task<List<AppointmentDto>> Handle(GetUserAppointmentsQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.Id;

            return await _unitOfWork.Appointments.GetAll().AsNoTracking()
                .Where(x => x.UserId == userId)
                .ProjectToListAsync<AppointmentDto>(_mapper.ConfigurationProvider);
        }
    }
}
