namespace HairSaloon.Application.CustomerSupports.Commands.CloseCustomerSupport;
public class CloseCustomerSupportCommand : IRequest<CustomerSupportDto>
{
    public Guid Id { get; set; }

    private class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CloseCustomerSupportCommand, CustomerSupport>();
        }
    }
}
