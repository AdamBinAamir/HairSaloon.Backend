namespace HairSaloon.Application.Appointments.Commands.CreateAppointment;
public class CreateAppointmentCommandValidator : AbstractValidator<CreateAppointmentCommand>
{
    public CreateAppointmentCommandValidator()
    {
        RuleFor(x => x.AppointmentFor).NotEmpty().WithMessage("AppointmentFor is required.");

        RuleFor(x => x.CustomerPhone).NotEmpty().WithMessage("PhoneNumber is required.")
            .Must(ValidationHelper.BeValidPhoneNumber).WithMessage("Phone Number is Invalid")
            .MaximumLength(20).WithMessage("PhoneNumber should have Max 20 Characters");

        RuleFor(x => x.CustomerEmail).NotEmpty().WithMessage("Email is required.")
            .Must(ValidationHelper.BeValidEmailAddress).WithMessage("Email Address is Invalid")
            .MaximumLength(50).WithMessage("Email Address should have Max 50 Characters");

        RuleFor(x => x.Stylist).NotEmpty().WithMessage("Stylist is required.");

        RuleFor(x => x.Date).NotEmpty().WithMessage("Date is required.")
            .GreaterThan(DateTime.UtcNow).WithMessage("Appointment date must be in the future.");

        RuleFor(x => x.CustomerName).NotEmpty().WithMessage("CustomerName is required.");

        RuleFor(x => x.Service).NotEmpty().WithMessage("Service is required.");

        RuleFor(x => x.Language).NotEmpty().WithMessage("Language is required.");
    }
}
