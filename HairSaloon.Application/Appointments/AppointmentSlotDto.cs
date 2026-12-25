namespace HairSaloon.Application.Appointments;

/// <summary>
/// Public view of an upcoming confirmed appointment. It has no customer details and no owner id,
/// so the public list shows what is taken without exposing who booked it.
/// </summary>
public class AppointmentSlotDto
{
    public Guid Id { get; set; }
    public string Stylist { get; set; }
    public string Service { get; set; }
    public DateTime Date { get; set; }

    private class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Appointment, AppointmentSlotDto>();
        }
    }
}
