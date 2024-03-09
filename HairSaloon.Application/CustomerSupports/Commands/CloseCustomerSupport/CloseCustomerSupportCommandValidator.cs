namespace HairSaloon.Application.CustomerSupports.Commands.CloseCustomerSupport;

// Validator for CloseCustomerSupportCommand
public class CloseCustomerSupportCommandValidator : AbstractValidator<CloseCustomerSupportCommand>
{
    // Constructor to set up validation rules
    public CloseCustomerSupportCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Id is required.");
    }
}
