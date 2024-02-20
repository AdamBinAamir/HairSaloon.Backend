namespace HairSaloon.Application.Appointments.Commands.CreateAppointment;
public class CreateAppointmentCommand : IRequest<AppointmentDto>
{
    public Guid UserId { get; set; }
    public string Service { get; set; }
    public string Stylist { get; set; }
    public string AppointmentFor { get; set; }
    public string Language { get; set; }
    public string? ExtraInfo { get; set; }
    public string CustomerName { get; set; }
    public string CustomerPhone { get; set; }
    public string CustomerEmail { get; set; }
    public DateTime Date { get; set; }
    private class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateAppointmentCommand, Appointment>();
        }
    }
}
