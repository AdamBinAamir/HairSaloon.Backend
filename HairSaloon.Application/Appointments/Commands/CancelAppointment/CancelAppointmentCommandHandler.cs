using HairSaloon.Application.Common.Interfaces;

namespace HairSaloon.Application.Appointments.Commands.CancelAppointment;
public class CancelAppointmentCommandHandler : IRequestHandler<CancelAppointmentCommand, AppointmentDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public CancelAppointmentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<AppointmentDto> Handle(CancelAppointmentCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.Id;

        // Only the owner can cancel. Anyone else gets "not found" so ids cannot be probed.
        var appointment = await _unitOfWork.Appointments.GetAll()
            .SingleOrDefaultAsync(a => a.Id == request.Id && a.UserId == userId, cancellationToken);

        if (appointment == null)
            throw new NotFoundException($"Appointment entity Not Found {request.Id}");

        if (appointment.Status == AppointmentDBStatus.Cancelled)
            throw new ConflictException("This appointment is already cancelled.");

        if (appointment.Date < DateTime.UtcNow)
            throw new ValidationException("Past appointments cannot be cancelled.");

        appointment.Status = AppointmentDBStatus.Cancelled;
        _unitOfWork.Appointments.Update(appointment);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return _mapper.Map<AppointmentDto>(appointment);
    }
}
