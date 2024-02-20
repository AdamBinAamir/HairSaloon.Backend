namespace HairSaloon.Application.Settings;
public class SettingDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Language { get; set; }
    private class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Setting, SettingDto>();
        }
    }
}
