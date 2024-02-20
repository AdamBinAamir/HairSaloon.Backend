namespace HairSaloon.Application.Appointments.Commands.CancelAppointment;
public class CancelAppointmentCommandHandler : IRequestHandler<CancelAppointmentCommand, AppointmentDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CancelAppointmentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<AppointmentDto> Handle(CancelAppointmentCommand request, CancellationToken cancellationToken)
    {
        var appointment = await _unitOfWork.Appointments.GetAll()
            .SingleOrDefaultAsync(appointment => appointment.Id == request.Id);

        if (appointment == null)
            throw new NotFoundException($"Appointment entity Not Found {request.Id}");

        appointment.Status = AppointmentDBStatus.Cancelled;

        _unitOfWork.Appointments.Update(appointment);
        await _unitOfWork.CompleteAsync();

        var appointmentData = await _unitOfWork.Appointments.GetAll()
            .SingleOrDefaultAsync(appointment => appointment.Id == request.Id);

        return _mapper.Map<AppointmentDto>(appointmentData);
    }
}
