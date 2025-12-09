using System;
using Domaincrafters.Application;
using Hattrick.Domain.Authentication;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Repositories;
using Hattrick.Infrastructure.Persistence.EntityFramework.Repositories;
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
        var connectionString = configuration["ConnectionStrings:Database:ConnectionString"];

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

    public static WebApplication ApplyMigrations(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context =  scope.ServiceProvider.GetRequiredService<DomainContextBase>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<DomainContextBase>>();
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        var connectionString = config["ConnectionStrings:Database:ConnectionString"];
        try
        {
            logger.LogInformation("Applying database migrations...");
            context.Database.Migrate();
            logger.LogInformation("Database migrations applied successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while applying database migrations.");
            throw;
        }
        return app;
    }
}


