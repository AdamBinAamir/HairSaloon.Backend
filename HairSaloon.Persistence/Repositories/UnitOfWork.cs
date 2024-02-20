namespace HairSaloon.Persistence.Repositories;
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;
    private IRepository<User>? usersRepository { get; set; }
    private IRepository<Appointment>? appointmentsRepository { get; set; }
    private IRepository<Setting>? settingsRepository { get; set; }

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public IRepository<User> Users
    {
        get
        {
            if (usersRepository is null)
                usersRepository = new EfCoreRepository<User>(_context);

            return usersRepository;
        }
    }

    public IRepository<Appointment> Appointments
    {
        get
        {
            if (appointmentsRepository is null)
                appointmentsRepository = new EfCoreRepository<Appointment>(_context);

            return appointmentsRepository;
        }
    }

    public IRepository<Setting> Settings
    {
        get
        {
            if (settingsRepository is null)
                settingsRepository = new EfCoreRepository<Setting>(_context);

            return settingsRepository;
        }
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is not null)
            await _transaction.CommitAsync(cancellationToken);
    }

    public async Task<int> CompleteAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
