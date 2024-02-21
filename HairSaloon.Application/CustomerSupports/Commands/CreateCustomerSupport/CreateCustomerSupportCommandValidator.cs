namespace HairSaloon.Application.CustomerSupports.Commands.CreateCustomerSupport;
public class CreateCustomerSupportCommandValidator : AbstractValidator<CreateCustomerSupportCommand>
{
    public CreateCustomerSupportCommandValidator()
    {
        RuleFor(x => x.Message).NotEmpty().WithMessage("Message is required.");

        RuleFor(x => x.Phone).NotEmpty().WithMessage("Phone is required.")
            .Must(ValidationHelper.BeValidPhoneNumber).WithMessage("Phone is Invalid")
            .MaximumLength(20).WithMessage("Phone should have Max 20 Characters");

        RuleFor(x => x.Email).NotEmpty().WithMessage("Email is required.")
            .Must(ValidationHelper.BeValidEmailAddress).WithMessage("Email Address is Invalid")
            .MaximumLength(50).WithMessage("Email Address should have Max 50 Characters");

        RuleFor(x => x.FullName).NotEmpty().WithMessage("FullName is required.");

        RuleFor(x => x.Purpose).NotEmpty().WithMessage("Purpose is required.");
    }
}