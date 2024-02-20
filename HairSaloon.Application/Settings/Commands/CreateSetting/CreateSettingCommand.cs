namespace HairSaloon.Application.Settings.Commands.CreateSetting;
public class CreateSettingCommand : IRequest<SettingDto>
{
    public Guid UserId { get; set; }
    public string Language { get; set; }
    private class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateSettingCommand, Setting>();
        }
    }
}
