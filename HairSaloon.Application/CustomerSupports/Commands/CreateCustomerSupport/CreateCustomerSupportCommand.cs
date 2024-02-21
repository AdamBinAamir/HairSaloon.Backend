namespace HairSaloon.Application.CustomerSupports.Commands.CreateCustomerSupport;
public class CreateCustomerSupportCommand : IRequest<CustomerSupportDto>
{
    public string Message { get; set; }
    public string FullName { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public string Purpose { get; set; }
    private class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateCustomerSupportCommand, CustomerSupport>();
        }
    }
}
