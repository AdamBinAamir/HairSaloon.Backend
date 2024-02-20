namespace HairSaloon.Application.Appointments;
public class AppointmentDto
{
    public Guid Id { get; set; }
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
    public Guid CreatedBy { get; set; }
    public AppointmentStatus Status { get; set; }

    private class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Appointment, AppointmentDto>()
                .ForMember(dest => dest.Status, config => config.MapFrom(
                    src => src.Status == AppointmentDBStatus.Cancelled ? AppointmentStatus.Cancelled :
                    src.Date < DateTime.UtcNow ? AppointmentStatus.Expired :
                    AppointmentStatus.Confirmed));
        }
    }
}