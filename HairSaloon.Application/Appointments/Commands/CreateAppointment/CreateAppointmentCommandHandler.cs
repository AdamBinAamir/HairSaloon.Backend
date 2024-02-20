namespace HairSaloon.Application.Appointments.Commands.CreateAppointment;
public class CreateAppointmentCommandHandler : IRequestHandler<CreateAppointmentCommand, AppointmentDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreateAppointmentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<AppointmentDto> Handle(CreateAppointmentCommand request, CancellationToken cancellationToken)
    {
        var appointment = _mapper.Map<Appointment>(request);
        appointment.Status = AppointmentDBStatus.Confirmed;

        await _unitOfWork.Appointments.CreateAsync(appointment);
        await _unitOfWork.CompleteAsync();

        return _mapper.Map<AppointmentDto>(appointment);
    }
}
