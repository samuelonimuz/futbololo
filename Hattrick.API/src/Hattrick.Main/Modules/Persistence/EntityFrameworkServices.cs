using System;
using Domaincrafters.Application;
using Hattrick.Domain.Authentication;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Repositories;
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
        string provider = configuration.GetValue<string>("Database:Provider")!;
        var connectionString = configuration.GetConnectionString("Database:ConnectionString");

        Console.WriteLine($"🔧 Using database provider: {provider}");
        Console.WriteLine($"🔧 Using connection string: {connectionString}");

        services.AddDbContext<DomainContextPostgres>(options =>
            options.UseNpgsql(connectionString));
        services.AddDbContext<QuerycontextPostgres>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<DomainContextBase>(sp =>
            sp.GetRequiredService<DomainContextPostgres>());
        services.AddScoped<QueryContextBase>(sp =>
            sp.GetRequiredService<QuerycontextPostgres>());

        return services;
    }

    private static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        return services
            .AddScoped<IUserRepository, UserRepository>()
            .AddScoped<IManagerRepository, ManagerRepository>()
            .AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
    }
}


