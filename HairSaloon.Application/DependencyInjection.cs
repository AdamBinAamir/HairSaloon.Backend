namespace HairSaloon.Application;

// Dependency injection extension methods for adding application-related services
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Add MediatR with assembly scanning for handlers and behaviors
        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            configuration.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));
            configuration.AddBehavior(typeof(IPipelineBehavior<,>), typeof(LoggingBehaviour<,>));
        });

        // Add AutoMapper with assembly scanning for profiles
        services.AddAutoMapper(Assembly.GetExecutingAssembly());

        // Add Validators with assembly scanning for validation classes
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // Add distributed memory cache
        services.AddDistributedMemoryCache();

        // Add Quartz for job scheduling
        services.AddQuartz(q =>
        {
            q.UseInMemoryStore();
        });

        // Add Quartz hosted service
        services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

        return services;
    }
}
