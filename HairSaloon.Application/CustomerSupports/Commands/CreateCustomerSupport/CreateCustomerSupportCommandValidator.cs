namespace HairSaloon.Application.CustomerSupports.Commands.CreateCustomerSupport;

// Validator for CreateCustomerSupportCommand
public class CreateCustomerSupportCommandValidator : AbstractValidator<CreateCustomerSupportCommand>
{
    // Constructor to set up validation rules
    public CreateCustomerSupportCommandValidator()
    {
        RuleFor(x => x.Message)
            .NotEmpty().WithMessage("Message is required.");

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Phone is required.")
            .Must(ValidationHelper.BeValidPhoneNumber).WithMessage("Phone is invalid")
            .MaximumLength(20).WithMessage("Phone should have a maximum of 20 characters");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .Must(ValidationHelper.BeValidEmailAddress).WithMessage("Email Address is invalid")
            .MaximumLength(50).WithMessage("Email Address should have a maximum of 50 characters");

        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("FullName is required.");

        RuleFor(x => x.Purpose)
            .NotEmpty().WithMessage("Purpose is required.");
    }
}
