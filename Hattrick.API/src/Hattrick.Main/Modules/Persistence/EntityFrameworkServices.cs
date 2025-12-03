using System;
using Domaincrafters.Application;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Main.Modules.Persistence;

public static class EntityFrameworkServices
{
    public static IServiceCollection AddEntityFrameworkServices(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services
            .AddDatabaseContext(configuration)
            .AddRepositories()
            .AddScoped<IUnitOfWork, EntityFrameworkUoW>();

        return services;
    }

    private static IServiceCollection AddDatabaseContext(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        // Register the Postgres Context
        services.AddDbContext<DomainContextPostgres>(options =>
            options.UseNpgsql(connectionString));

        // Register the Base Context (so Repositories can ask for DomainContextBase)
        services.AddScoped<DomainContextBase>(sp =>
            sp.GetRequiredService<DomainContextPostgres>());

        return services;
    }

    private static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        // new repositories must be registered here
        // services.AddScoped<IPlayerRepository, PlayerRepository>();
        return services;
    }
}


