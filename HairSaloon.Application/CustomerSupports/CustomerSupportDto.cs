namespace HairSaloon.Application.CustomerSupports;
public class CustomerSupportDto
{
    public Guid Id { get; set; }
    public string Message { get; set; }
    public string FullName { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public string Purpose { get; set; }
    public CustomerSupportStatus Status { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime CreatedDate { get; set; }

    private class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CustomerSupport, CustomerSupportDto>();
        }
    }
}