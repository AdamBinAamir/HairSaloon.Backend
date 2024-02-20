namespace HairSaloon.Application.Settings.Commands.UpdateSetting;
public class UpdateSettingCommand : IRequest<SettingDto>
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Language { get; set; }
    private class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<UpdateSettingCommand, Setting>();
        }
    }
}
