using HairSaloon.Application.Common.Interfaces;

namespace HairSaloon.Application.Appointments.Commands.CreateAppointment;
public class CreateAppointmentCommandHandler : IRequestHandler<CreateAppointmentCommand, AppointmentDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    private readonly IEmailSender _emailSender;
    private readonly ILogger<CreateAppointmentCommandHandler> _logger;

    public CreateAppointmentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService,
        IEmailSender emailSender, ILogger<CreateAppointmentCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
        _emailSender = emailSender;
        _logger = logger;
    }

    public async Task<AppointmentDto> Handle(CreateAppointmentCommand request, CancellationToken cancellationToken)
    {
        // The owner always comes from the signed-in user, never from the request body.
        var userId = _currentUserService.Id;

        var stylistBusy = await _unitOfWork.Appointments.GetAll()
            .AnyAsync(a => a.Stylist == request.Stylist
                           && a.Date == request.Date
                           && a.Status == AppointmentDBStatus.Confirmed, cancellationToken);

        if (stylistBusy)
            throw new ConflictException("This stylist is already booked at that time.");

        var appointment = _mapper.Map<Appointment>(request);
        appointment.UserId = userId;
        appointment.Status = AppointmentDBStatus.Confirmed;

        await _unitOfWork.Appointments.CreateAsync(appointment);
        await _unitOfWork.CompleteAsync(cancellationToken);

        await SendConfirmationAsync(appointment);

        return _mapper.Map<AppointmentDto>(appointment);
    }

    // A failed email must not undo a booking that is already saved, so errors are logged and swallowed.
    private async Task SendConfirmationAsync(Appointment appointment)
    {
        try
        {
            var body = $"Hi {appointment.CustomerName}, your {appointment.Service} appointment with {appointment.Stylist} " +
                       $"is confirmed for {appointment.Date:dd MMM yyyy HH:mm} UTC.";
            await _emailSender.SendAsync(new List<string> { appointment.CustomerEmail }, "Appointment confirmed", body, isHtml: false);
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "Could not send confirmation email for appointment {AppointmentId}", appointment.Id);
        }
    }
}
