using HairSaloon.Domain.Common.Enums;

namespace HairSaloon.Domain.Entities;
public class Appointment : AuditableEntity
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
    public AppointmentDBStatus Status { get; set; }
    public User User { get; set; }
}
