using HairSaloon.Domain.Common.Enums;

namespace HairSaloon.Domain.Entities;
public class CustomerSupport : AuditableEntity
{
    public string Message { get; set; }
    public string FullName { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public string Purpose { get; set; }
    public CustomerSupportStatus Status { get; set; }
}
