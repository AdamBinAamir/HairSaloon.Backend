namespace HairSaloon.Application.Appointments.Commands.CancelAppointment;

// Validator for CancelAppointmentCommand
public class CancelAppointmentCommandValidator : AbstractValidator<CancelAppointmentCommand>
{
    // Constructor to set up validation rules
    public CancelAppointmentCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Id is required.");
    }
}
