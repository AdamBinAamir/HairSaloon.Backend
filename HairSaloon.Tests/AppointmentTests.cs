using HairSaloon.Application.Appointments;
using HairSaloon.Application.Common.Enums;
using HairSaloon.Application.Appointments.Commands.CancelAppointment;
using HairSaloon.Application.Appointments.Commands.CreateAppointment;
using HairSaloon.Application.Appointments.Queries.GetAllAppointments;
using HairSaloon.Application.Appointments.Queries.GetUserAppointments;
using HairSaloon.Application.Common.Exceptions;
using HairSaloon.Domain.Common.Enums;
using HairSaloon.Domain.Entities;
using ValidationException = HairSaloon.Application.Common.Exceptions.ValidationException;

namespace HairSaloon.Tests;

public class AppointmentTests
{
    private static CreateAppointmentCommand Booking(DateTime when, string stylist = "Sara") => new()
    {
        Service = "Haircut",
        Stylist = stylist,
        AppointmentFor = "Self",
        Language = "English",
        CustomerName = "Ali Khan",
        CustomerPhone = "+923001234567",
        CustomerEmail = "ali@example.com",
        Date = when,
    };

    private static CreateAppointmentCommandHandler CreateHandler(Harness h) =>
        new(h.UnitOfWork, h.Mapper, h.CurrentUser, h.Email,
            Microsoft.Extensions.Logging.Abstractions.NullLogger<CreateAppointmentCommandHandler>.Instance);

    [Fact]
    public async Task Owner_comes_from_the_signed_in_user()
    {
        using var h = new Harness();
        var when = DateTime.UtcNow.AddDays(2);

        var created = await CreateHandler(h).Handle(Booking(when), default);

        Assert.Equal(h.CurrentUser.Id, created.UserId);
    }

    [Fact]
    public async Task Same_stylist_cannot_be_booked_twice_at_the_same_time()
    {
        using var h = new Harness();
        var when = DateTime.UtcNow.AddDays(2);
        var handler = CreateHandler(h);
        await handler.Handle(Booking(when), default);

        await Assert.ThrowsAsync<ConflictException>(() => handler.Handle(Booking(when), default));
    }

    [Fact]
    public async Task Booking_still_saves_when_the_confirmation_email_fails()
    {
        using var h = new Harness();
        h.Email.Fail = true;
        var when = DateTime.UtcNow.AddDays(2);

        var created = await CreateHandler(h).Handle(Booking(when), default);

        Assert.Equal(AppointmentStatus.Confirmed, created.Status);
        Assert.Single(h.Db.Appointments);
    }

    [Fact]
    public async Task Owner_can_cancel_their_own_future_appointment()
    {
        using var h = new Harness();
        var created = await CreateHandler(h).Handle(Booking(DateTime.UtcNow.AddDays(2)), default);

        var cancelled = await new CancelAppointmentCommandHandler(h.UnitOfWork, h.Mapper, h.CurrentUser)
            .Handle(new CancelAppointmentCommand { Id = created.Id }, default);

        Assert.Equal(AppointmentStatus.Cancelled, cancelled.Status);
    }

    [Fact]
    public async Task Another_user_cannot_cancel_someone_elses_appointment()
    {
        using var h = new Harness();
        var created = await CreateHandler(h).Handle(Booking(DateTime.UtcNow.AddDays(2)), default);

        h.CurrentUser.Id = Guid.NewGuid();
        var handler = new CancelAppointmentCommandHandler(h.UnitOfWork, h.Mapper, h.CurrentUser);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.Handle(new CancelAppointmentCommand { Id = created.Id }, default));
    }

    [Fact]
    public async Task Public_list_hides_cancelled_appointments_and_customer_details()
    {
        using var h = new Harness();
        var handler = CreateHandler(h);
        var kept = await handler.Handle(Booking(DateTime.UtcNow.AddDays(2), "Sara"), default);
        var cancelled = await handler.Handle(Booking(DateTime.UtcNow.AddDays(3), "Omar"), default);
        await new CancelAppointmentCommandHandler(h.UnitOfWork, h.Mapper, h.CurrentUser)
            .Handle(new CancelAppointmentCommand { Id = cancelled.Id }, default);

        var slots = await new GetAllAppointmentsQueryHandler(h.UnitOfWork, h.Mapper)
            .Handle(new GetAllAppointmentsQuery(), default);

        var slot = Assert.Single(slots);
        Assert.Equal(kept.Id, slot.Id);
        Assert.Null(typeof(AppointmentSlotDto).GetProperty("CustomerEmail"));
        Assert.Null(typeof(AppointmentSlotDto).GetProperty("UserId"));
    }

    [Fact]
    public async Task User_appointments_are_only_the_signed_in_users()
    {
        using var h = new Harness();
        var handler = CreateHandler(h);
        await handler.Handle(Booking(DateTime.UtcNow.AddDays(2), "Sara"), default);

        h.CurrentUser.Id = Guid.NewGuid();
        await CreateHandler(h).Handle(Booking(DateTime.UtcNow.AddDays(3), "Omar"), default);

        var mine = await new GetUserAppointmentsQueryHandler(h.UnitOfWork, h.Mapper, h.CurrentUser)
            .Handle(new GetUserAppointmentsQuery(), default);

        var only = Assert.Single(mine);
        Assert.Equal("Omar", only.Stylist);
    }

    [Fact]
    public void Booking_in_the_past_fails_validation()
    {
        var validator = new CreateAppointmentCommandValidator();
        var result = validator.Validate(Booking(DateTime.UtcNow.AddDays(-1)));

        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateAppointmentCommand.Date));
    }
}
