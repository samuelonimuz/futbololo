using Domaincrafters.Application;
using Hattrick.Application.Authentication;
using Hattrick.Domain.Authentication;
using Hattrick.Application.MatchEngine;
using Hattrick.Application.MatchEngine.Contracts;
using Hattrick.Application.Shared;
using Hattrick.Application.Authentication.ResultDTOs;
using Hattrick.Application.Clubs;
using Hattrick.Application.Contracts;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Application.League;
using Hattrick.Application.Managers;
using Hattrick.Application.SquadDashboard;
using Hattrick.Application.SquadDashboard.Contracts;
using Hattrick.Application.SquadManagement;
using Hattrick.Application.World;
using Hattrick.Domain.Clubs;
using Hattrick.Application.Standings;
using Hattrick.Application.Standings.Contracts;
using Hattrick.Domain.Authentication.Managers;
using Hattrick.Domain.Authentication.Users;
using Hattrick.Domain.Matches;
using Hattrick.Domain.Players;
using Hattrick.Domain.Seasons;
using GetTransferListInput = Hattrick.Application.SquadManagement.GetTransferListInput;

namespace Hattrick.Main.Modules;

public static class UseCaseServices
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        return services
            .AddFindLeagueByManagerId()
            .AddFindClubByManagerId()
            .AddRegisterNewUser()
            .AddLoginUser()
            .AddStartMatch()
            .AddCreateManager()
            .AddGetAllLeagues()
            .AddFindClubById()
            .AddSignContractProposal()
            .AddRenewPlayerContract()
            .AddRenewPlayerContract()
            .AddFindStandingsByLeagueId()
            .AddFindPlayerById()
            .AddGetTransferList()
            .AddTransfers()
            .AddFindMatchesByLeagueId();
    }

    public static IServiceCollection AddFindLeagueByManagerId(this IServiceCollection services)
    {
        return services.AddScoped<IUseCase<AddFindLeagueByManagerIdInput, Task<LeagueData>>>(provider =>
        {
            var query = provider.GetRequiredService<IFindLeagueByManagerIdQuery>();
            var logger = provider.GetRequiredService<ILogger<FindLeagueByManagerId>>();
            return new FindLeagueByManagerId(query, logger);
        });
    }

    public static IServiceCollection AddFindClubByManagerId(this IServiceCollection services)
    {
        return services.AddScoped<IUseCase<FindClubByManagerIdInput, Task<ClubData>>>(provider =>
        {
            var managerRepo = provider.GetRequiredService<IManagerRepository>();
            var query = provider.GetRequiredService<IFindClubWithPlayersByIdQuery>();
            var logger = provider.GetRequiredService<ILogger<FindClubByManagerId>>();
            return new FindClubByManagerId(managerRepo, query, logger);
        });
    }
    
    public static IServiceCollection AddStartMatch(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCase<StartMatchInput, Task<MatchResultResponse>>>(provider =>
        {
            var repo =  provider.GetRequiredService<IMatchRepository>();
            var seasonRepo = provider.GetRequiredService<ISeasonRepository>();
            var unitOfWork = provider.GetRequiredService<IUnitOfWork>();
            var playerQuery = provider.GetRequiredService<IFindClubWithPlayersByIdQuery>();
            var logger = provider.GetRequiredService<ILogger<StartMatch>>();
            var matchSimulationService = provider.GetRequiredService<IMatchSimulationService>();
            return new StartMatch(repo, seasonRepo, unitOfWork, playerQuery, matchSimulationService, logger);
        })
            .AddRequestNewRefreshToken();
    }

    public static IServiceCollection AddRegisterNewUser(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCaseCustom<RegisterNewUserInput, Task<AuthenticationResult>>>(provider =>
        {
            var userRepo = provider.GetRequiredService<IUserRepository>();
            var passwordHasher = provider.GetRequiredService<IPasswordHashingService>();
            var authService = provider.GetRequiredService<IAuthService>();
            var unitOfWork = provider.GetRequiredService<IUnitOfWork>();
            var logger = provider.GetRequiredService<ILogger<RegisterUser>>();
            return new RegisterUser(userRepo, passwordHasher, authService, unitOfWork, logger);
        });
    }

    public static IServiceCollection AddLoginUser(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCaseCustom<LoginUserInput, Task<AuthenticationResult>>>(provider =>
        {
            var userRepo = provider.GetRequiredService<IUserRepository>();
            var passwordHasher = provider.GetRequiredService<IPasswordHashingService>();
            var authService = provider.GetRequiredService<IAuthService>();
            var unitOfWork = provider.GetRequiredService<IUnitOfWork>();
            var logger = provider.GetRequiredService<ILogger<LoginUser>>();

            return new LoginUser(userRepo, passwordHasher, authService, unitOfWork, logger);
        });
    }

    public static IServiceCollection AddRequestNewRefreshToken(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCaseCustom<RefreshTokenRequest, Task<AuthenticationResult>>>(provider =>
            {
                var refreshTokenRepository = provider.GetRequiredService<IRefreshTokenRepository>();
                var userRepo = provider.GetRequiredService<IUserRepository>();
                var unitOfWork = provider.GetRequiredService<IUnitOfWork>();
                var authService = provider.GetRequiredService<IAuthService>();
                var logger = provider.GetRequiredService<ILogger<RequestRefreshToken>>();
                return new RequestRefreshToken(refreshTokenRepository, userRepo, authService, unitOfWork, logger);
            });
    }
    
    public static IServiceCollection AddCreateManager(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCase<CreateManagerInput, Task<ManagerCreationResult>>>(provider =>
            {
                var repo = provider.GetRequiredService<IManagerRepository>();
                var uow = provider.GetRequiredService<IUnitOfWork>();
                var logger = provider.GetRequiredService<ILogger<CreateManager>>();
                return new CreateManager(repo, uow, logger);
            });
    }
    
    public static IServiceCollection AddGetAllLeagues(this IServiceCollection services)
    {
        return services.AddScoped<
            IUseCase<GetAllLeaguesInput, Task<IReadOnlyList<LeagueData>>>>(provider =>
        {
            var query = provider.GetRequiredService<IFindAllLeaguesQuery>();
            var managerRepo = provider.GetRequiredService<IManagerRepository>();
            var logger = provider.GetRequiredService<ILogger<GetAllLeagues>>();
            return new GetAllLeagues(query, managerRepo, logger);
        });
    }

    
    public static IServiceCollection AddFindClubById(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCaseCustom<FindClubByIdInput, Task<ClubData>>>(provider =>
        {
            var clubQuery = provider.GetRequiredService<IFindClubWithPlayersByIdQuery>();
            var logger = provider.GetRequiredService<ILogger<FindClubById>>();
            return new FindClubById(clubQuery, logger);
        });
    }
    public static IServiceCollection AddRenewPlayerContract(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCaseCustom<RenewPlayerContractInput, Task<RenewPlayerContractResult>>>(provider =>
        {
            var playerRepository = provider.GetRequiredService<IPlayerRepository>();
            var managerRepository = provider.GetRequiredService<IManagerRepository>();
            var clubRepository = provider.GetRequiredService<IClubRepository>();
            var unitOfWork = provider.GetRequiredService<IUnitOfWork>();
            var logger = provider.GetRequiredService<ILogger<RenewPlayerContract>>();
            return new RenewPlayerContract(playerRepository,managerRepository, clubRepository, unitOfWork, logger);
        });
    }
    
    public static IServiceCollection AddSignContractProposal(this IServiceCollection services)
    {
        return services.AddScoped<IUseCase<SignContractProposalInput, Task>>(sp =>
        {
            var managerRepo = sp.GetRequiredService<IManagerRepository>();
            var clubRepo = sp.GetRequiredService<IClubRepository>();
            var uow = sp.GetRequiredService<IUnitOfWork>();
            var logger = sp.GetRequiredService<ILogger<SignContract>>();
            return new SignContract(managerRepo, clubRepo, uow, logger);
        });
    }
    
    public static IServiceCollection AddFindStandingsByLeagueId(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCaseCustom<FindStandingsByLeagueIdInput, Task<FindStandingsByLeagueIdResult>>>(provider =>
        {
            var standingsQuery = provider.GetRequiredService<IFindStandingsByLeagueIdQuery>();
            var logger = provider.GetRequiredService<ILogger<FindStandingsByLeagueId>>();
            return new FindStandingsByLeagueId(standingsQuery, logger);
        });
    }
    public static IServiceCollection AddFindMatchesByLeagueId(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCaseCustom<FindMatchesByLeagueIdInput, Task<FindFixturesByLeagueIdResult>>>(provider =>
        {
            var matchesQuery = provider.GetRequiredService<IFindMatchesByLeagueIdQuery>();
            var logger = provider.GetRequiredService<ILogger<FindMatchesByLeagueId>>();
            return new FindMatchesByLeagueId(matchesQuery, logger);
        });
    }
    
    public static IServiceCollection AddGetTransferList(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCase<GetTransferListInput, Task<GetTransferListResult>>>(provider =>
            {
                var query = provider.GetRequiredService<IGetTransferListQuery>();
                var logger = provider.GetRequiredService<ILogger<GetTransferList>>();
                return new GetTransferList(query, logger);
            });
    }
    
    public static IServiceCollection AddFindPlayerById(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCase<FindPlayerByIdInput, Task<PlayerData>>>(provider =>
            {
                var query = provider.GetRequiredService<IFindPlayerByIdQuery>();
                var logger = provider.GetRequiredService<ILogger<FindPlayerById>>();
                return new FindPlayerById(query, logger);
            });

    }
    
    
    public static IServiceCollection AddTransfers(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCaseCustom<SellPlayerInput, Task>>(sp =>
                new SellPlayer(
                    sp.GetRequiredService<IManagerRepository>(),
                    sp.GetRequiredService<IPlayerRepository>(),
                    sp.GetRequiredService<IUnitOfWork>(),
                    sp.GetRequiredService<ILogger<SellPlayer>>()
                ))
            .AddScoped<IUseCaseCustom<BuyPlayerInput, Task<BuyPlayerResult>>>(sp =>
                new BuyPlayer(
                    sp.GetRequiredService<IManagerRepository>(),
                    sp.GetRequiredService<IPlayerRepository>(),
                    sp.GetRequiredService<IClubRepository>(),
                    sp.GetRequiredService<IUnitOfWork>(),
                    sp.GetRequiredService<ILogger<BuyPlayer>>()
                ));
    }
}
