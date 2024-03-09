namespace HairSaloon.Application.Appointments.Commands.CreateAppointment;

// Handler for handling the CreateAppointmentCommand
public class CreateAppointmentCommandHandler : IRequestHandler<CreateAppointmentCommand, AppointmentDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    // Constructor to inject dependencies
    public CreateAppointmentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    // Handle method to process the command
    public async Task<AppointmentDto> Handle(CreateAppointmentCommand request, CancellationToken cancellationToken)
    {
        // Map the CreateAppointmentCommand to an Appointment entity
        var appointment = _mapper.Map<Appointment>(request);

        // Set the status of the appointment to Confirmed
        appointment.Status = AppointmentDBStatus.Confirmed;

        // Create the appointment in the repository
        await _unitOfWork.Appointments.CreateAsync(appointment);
        await _unitOfWork.CompleteAsync();

        // Map the created appointment entity to an AppointmentDto for the response
        return _mapper.Map<AppointmentDto>(appointment);
    }
}
