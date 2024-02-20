namespace HairSaloon.Domain.Entities;
public class User : AuditableEntity
{
    public string UserName { get; set; }
    public string EmailAddress { get; set; }
    public string PhoneNumber { get; set; }
    public string Password { get; set; }
    public string Name { get; set; }
    public Setting Setting { get; set; }
    public ICollection<Appointment> Appointments { get; set; }
}
