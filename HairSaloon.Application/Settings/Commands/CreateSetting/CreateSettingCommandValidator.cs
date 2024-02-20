namespace HairSaloon.Application.Settings.Commands.CreateSetting;
public class CreateSettingCommandValidator : AbstractValidator<CreateSettingCommand>
{
    IUnitOfWork _unitOfWork;
    public CreateSettingCommandValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(x => x.Language).NotEmpty().WithMessage("Language is required.");
        RuleFor(x => x.UserId).NotEmpty().WithMessage("UserId is required.")
            .MustAsync(BeUniqueSetting).WithMessage("Setting already exists.");
    }

    private async Task<bool> BeUniqueSetting(Guid userId, CancellationToken cancellationToken)
    {
        return await _unitOfWork.Settings.GetAll()
            .AllAsync(l => l.UserId != userId && l.IsDeleted != true, cancellationToken);
    }
}