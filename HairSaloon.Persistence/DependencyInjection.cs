namespace HairSaloon.Persistence;

// Dependency injection extension methods for adding persistence-related services
public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        // Add DbContext with SQL Server and migration assembly configuration
        services.AddDbContext<ApplicationDbContext>((builder, options) =>
        {
            options.UseSqlServer(configuration.GetConnectionString("HairSaloonSqlConnection"),
                builder => builder.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName));
            options.AddInterceptors(builder.GetServices<ISaveChangesInterceptor>());
        });

        // Add Unit of Work and Generic Repository
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IRepository<>), typeof(EfCoreRepository<>));

        // Add SaveChanges interceptors
        services.AddScoped<ISaveChangesInterceptor, DispatchDomainEventsInterceptor>();
        services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();
        services.AddScoped<ISaveChangesInterceptor, SoftDeleteInterceptor>();

        // Add DbContext initializer
        services.AddScoped<ApplicationDbContextInitializer>();

        return services;
    }
}
