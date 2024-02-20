namespace HairSaloon.Application.Appointments.Queries.GetUserAppointments;
public class GetUserAppointmentsQuery : IRequest<List<AppointmentDto>>
{
    public Guid UserId { get; set; }
}
