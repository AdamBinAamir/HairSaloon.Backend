namespace HairSaloon.Domain.Entities;
public class Setting : AuditableEntity
{
    public Guid UserId { get; set; }
    public string Language { get; set; }
    public User User { get; set; }
}