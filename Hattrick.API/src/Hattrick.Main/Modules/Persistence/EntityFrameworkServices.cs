using System;
using Domaincrafters.Application;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Domain.Authentication;
using Hattrick.Domain.Authentication.Managers;
using Hattrick.Domain.Authentication.Users;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Matches;
using Hattrick.Domain.Players;
using Hattrick.Domain.Seasons;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Vendors;
using Hattrick.Infrastructure.Persistence.EntityFramework.Queries;
using Hattrick.Infrastructure.Persistence.EntityFramework.Repositories;
using Hattrick.Infrastructure.Persistence.EntityFramework.UnitOfWork;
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
            .AddScoped<IFindLeagueByManagerIdQuery, FindLeagueByManagerIdQuery>()
            .AddScoped<IFindClubByIdQuery, FindClubById>()
            .AddScoped<IFindClubWithPlayersByIdQuery, FindClubWithPlayersByIdQuery>()
            .AddScoped<IFindAllLeaguesQuery, FindAllLeaguesQuery>()
            .AddScoped<IGetContractProposalQuery, GetContractProposalQuery>()
            .AddScoped<IFindClubsByLeagueIdQuery, FindClubsByLeagueIdQuery>()
            .AddScoped<IFindStandingsByLeagueIdQuery, FindStandingsByLeagueIdQuery>()
            .AddScoped<IGetTransferListQuery, GetTransferListQuery>()
            .AddScoped<IFindPlayerByIdQuery, FindPlayerByIdQuery>()
            .AddScoped<IFindMatchesByLeagueIdQuery, FindMatchesByLeagueIdQuery>();
    }

    private static IServiceCollection AddDatabaseContext(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        string provider = configuration.GetValue<string>("Database:Provider")!;
        switch (provider)
        {
            case "PostgreSQL":
                services.AddDbContext<DomainContextBase, DomainContextPostgres>();
                services.AddDbContext<QueryContextBase, QueryContextPostgres>();
                break;
            default:
                throw new NotSupportedException($"Database provider '{provider}' is not supported.");
        }

        return services;
    }

    private static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        return services
            .AddScoped<IMatchRepository, MatchRepository>()
            .AddScoped<IUserRepository, UserRepository>()
            .AddScoped<IManagerRepository, ManagerRepository>()
            .AddScoped<IClubSetupPolicy, DefaultClubSetupPolicy>()
            .AddScoped<IClubRepository, ClubRepository>()
            .AddScoped<IRefreshTokenRepository, RefreshTokenRepository>()
            .AddScoped<IPlayerRepository, PlayerRepository>()
            .AddScoped<ISeasonRepository, SeasonRepository>();

    }

    public static WebApplication ApplyMigrations(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context =  scope.ServiceProvider.GetRequiredService<DomainContextBase>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<DomainContextBase>>();

        logger.LogInformation("Dumping Countries and Leagues for debug...");
       
        try
        {
            logger.LogInformation("Applying database migrations...");
            context.Database.Migrate();
            logger.LogInformation("Database migrations applied successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while applying database migrations.");
        }
        return app;
    }
}


