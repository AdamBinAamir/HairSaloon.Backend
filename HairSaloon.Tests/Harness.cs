using AutoMapper;
using HairSaloon.Application.Appointments;
using HairSaloon.Application.Common.Interfaces;
using HairSaloon.Persistence;
using HairSaloon.Persistence.Interceptors;
using HairSaloon.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HairSaloon.Tests;

public class FakeCurrentUser : ICurrentUserService
{
    public Guid Id { get; set; } = Guid.NewGuid();
}

public class RecordingEmailSender : IEmailSender
{
    public bool Fail { get; set; }
    public List<string> Sent { get; } = new();

    public Task SendAsync(List<string> recepients, string subject, string body, bool isHtml = true)
    {
        if (Fail) throw new InvalidOperationException("SMTP is down");
        Sent.AddRange(recepients);
        return Task.CompletedTask;
    }
}

public class Harness : IDisposable
{
    public FakeCurrentUser CurrentUser { get; } = new();
    public RecordingEmailSender Email { get; } = new();
    public ApplicationDbContext Db { get; }
    public IUnitOfWork UnitOfWork { get; }
    public IMapper Mapper { get; }

    public Harness()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .AddInterceptors(new AuditableEntityInterceptor(CurrentUser), new SoftDeleteInterceptor())
            .Options;

        Db = new ApplicationDbContext(options);
        UnitOfWork = new UnitOfWork(Db);
        Mapper = new MapperConfiguration(cfg => cfg.AddMaps(typeof(AppointmentDto).Assembly)).CreateMapper();
    }

    public void Dispose() => Db.Dispose();
}
