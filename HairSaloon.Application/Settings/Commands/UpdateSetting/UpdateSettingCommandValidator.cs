namespace HairSaloon.Application.Settings.Commands.UpdateSetting;
public class UpdateSettingCommandValidator : AbstractValidator<UpdateSettingCommand>
{
    public UpdateSettingCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("SettingId is required.");
        RuleFor(x => x.Language).NotEmpty().WithMessage("Language is required.");
        RuleFor(x => x.UserId).NotEmpty().WithMessage("UserId is required.");
    }
}