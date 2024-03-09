namespace HairSaloon.Application.Appointments.Commands.CancelAppointment;

// Handler for handling the CancelAppointmentCommand
public class CancelAppointmentCommandHandler : IRequestHandler<CancelAppointmentCommand, AppointmentDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    // Constructor to inject dependencies
    public CancelAppointmentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    // Handle method to process the command
    public async Task<AppointmentDto> Handle(CancelAppointmentCommand request, CancellationToken cancellationToken)
    {
        // Retrieve the appointment entity based on the provided Id
        var appointment = await _unitOfWork.Appointments.GetAll()
            .SingleOrDefaultAsync(appointment => appointment.Id == request.Id);

        // Check if the appointment entity exists
        if (appointment == null)
            throw new NotFoundException($"Appointment entity Not Found {request.Id}");

        // Set the status to Cancelled
        appointment.Status = AppointmentDBStatus.Cancelled;

        // Update the appointment entity in the repository
        _unitOfWork.Appointments.Update(appointment);
        await _unitOfWork.CompleteAsync();

        // Retrieve the updated appointment data from the repository
        var appointmentData = await _unitOfWork.Appointments.GetAll()
            .SingleOrDefaultAsync(appointment => appointment.Id == request.Id);

        // Map the updated appointment data to an AppointmentDto and return
        return _mapper.Map<AppointmentDto>(appointmentData);
    }
}
