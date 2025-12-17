using System;
using Domaincrafters.Application;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Domain.Authentication;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Vendors;
using Hattrick.Infrastructure.Persistence.EntityFramework.Queries;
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
            .AddQueries()
            .AddScoped<IUnitOfWork, EntityFrameworkUoW>();

        return services;
    }
    
    private static IServiceCollection AddQueries(
        this IServiceCollection services
    )
    {
        return services
            .AddScoped<IFindPlayersByClubIdQuery, FindPlayersByClubIdQuery>();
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
        services.AddDbContext<QueryContextPostgres>(options =>
            options.UseNpgsql(connectionString));
        
        services.AddScoped<DomainContextBase>(sp =>
            sp.GetRequiredService<DomainContextPostgres>());
        services.AddScoped<QueryContextBase>(sp =>
            sp.GetRequiredService<QueryContextPostgres>());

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

        logger.LogInformation("Dumping Countries and Leagues for debug...");
        //
        // var countries = context.Countries
        //     .Select(c => new { c.Id, c.Name, c.IsoCode })
        //     .ToList();
        //
        // foreach (var c in countries)
        // {
        //     logger.LogInformation($"Country: {c.Name} ({c.IsoCode}) -> Id = {c.Id}");
        // }
        //
        // var leagues = context.Leagues
        //     .Select(l => new { l.Id, l.Name, l.ShortName, l.CountryId })
        //     .ToList();
        //
        // foreach (var l in leagues)
        // {
        //     logger.LogInformation($"League: {l.Name} ({l.ShortName}) -> Id = {l.Id}, CountryId = {l.CountryId}");
        // }
        //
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


