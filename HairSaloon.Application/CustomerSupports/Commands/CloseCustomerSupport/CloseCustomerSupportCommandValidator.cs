namespace HairSaloon.Application.CustomerSupports.Commands.CancelCustomerSupport;
public class CancelCustomerSupportCommandValidator : AbstractValidator<CloseCustomerSupportCommand>
{
    public CancelCustomerSupportCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
    }
}