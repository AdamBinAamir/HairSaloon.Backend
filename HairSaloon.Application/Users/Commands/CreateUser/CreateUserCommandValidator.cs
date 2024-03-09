namespace HairSaloon.Application.Users.Commands.CreateUser;

// Validator for CreateUserCommand
public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    // Constructor to inject dependencies
    public CreateUserCommandValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        // Validation rules for CreateUserCommand properties
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .Must(ValidationHelper.BeLettersAndDigitsOnly).WithMessage("Name is invalid");

        RuleFor(x => x.UserName)
            .NotEmpty().WithMessage("Username is required.")
            .MustAsync(BeUniqueUserName).WithMessage("Username already exists");

        RuleFor(x => x.EmailAddress)
            .NotEmpty().WithMessage("Email Address is required.")
            .MustAsync(BeUniqueEmail).WithMessage("Email Address already exists")
            .Must(ValidationHelper.BeValidEmailAddress).WithMessage("Email Address is invalid")
            .MaximumLength(50).WithMessage("Email Address should have a maximum of 50 characters");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("PhoneNumber is required.")
            .MustAsync(BeUniquePhone).WithMessage("Phone Number already exists")
            .Must(ValidationHelper.BeValidPhoneNumber).WithMessage("Phone Number is invalid")
            .MaximumLength(20).WithMessage("PhoneNumber should have a maximum of 20 characters");
    }

    // Custom asynchronous validation methods
    private async Task<bool> BeUniqueUserName(string userName, CancellationToken cancellationToken)
    {
        return !await _unitOfWork.Users.GetAll()
            .AnyAsync(l => l.UserName == userName, cancellationToken);
    }

    private async Task<bool> BeUniqueEmail(string email, CancellationToken cancellationToken)
    {
        return !await _unitOfWork.Users.GetAll()
            .AnyAsync(l => l.EmailAddress == email, cancellationToken);
    }

    private async Task<bool> BeUniquePhone(string phone, CancellationToken cancellationToken)
    {
        return !await _unitOfWork.Users.GetAll()
            .AnyAsync(l => l.PhoneNumber == phone, cancellationToken);
    }
}
