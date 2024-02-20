namespace HairSaloon.Application.Appointments.Commands.CancelAppointment;
public class CancelAppointmentCommand : IRequest<AppointmentDto>
{
    public Guid Id { get; set; }

    private class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CancelAppointmentCommand, Appointment>();
        }
    }
}
