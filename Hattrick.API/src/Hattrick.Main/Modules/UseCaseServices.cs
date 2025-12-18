using Domaincrafters.Application;
using Hattrick.Application.Authentication;
using Hattrick.Domain.Authentication;
using Hattrick.Application.MatchEngine;
using Hattrick.Application.MatchEngine.Contracts;
using Hattrick.Application.Shared;
using Hattrick.Application.Authentication.ResultDTOs;
using Hattrick.Application.Contracts;
using Hattrick.Application.Contracts.Ports;

namespace Hattrick.Main.Modules;

public static class UseCaseServices
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        return services
            .RegisterNewUser()
            .LoginUser()
            .CreateManager()
            .StartMatch();
    }
    
    public static IServiceCollection StartMatch(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCase<StartMatchInput, Task<MatchResultResponse>>>(provider =>
        {
            var playerQuery = provider.GetRequiredService<IFindPlayersByClubIdQuery>();
            var logger = provider.GetRequiredService<ILogger<StartMatch>>();
            var matchSimulationService = provider.GetRequiredService<IMatchSimulationService>();
            return new StartMatch(playerQuery, matchSimulationService, logger);
        })
            .AskNewRefreshToken();
    }

    public static IServiceCollection RegisterNewUser(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCaseCustom<RegisterNewUserInput, Task<AuthenticationResult>>>(provider =>
        {
            var userRepo = provider.GetRequiredService<IUserRepository>();
            var passwordHasher = provider.GetRequiredService<IPasswordHashingService>();
            var authService = provider.GetRequiredService<IAuthService>();
            var unitOfWork = provider.GetRequiredService<IUnitOfWork>();
            var logger = provider.GetRequiredService<ILogger<RegisterNewUser>>();
            return new RegisterNewUser(userRepo, passwordHasher, authService, unitOfWork, logger);
        });
    }

    public static IServiceCollection LoginUser(this IServiceCollection services)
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

    public static IServiceCollection AskNewRefreshToken(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCaseCustom<RefreshTokenRequest, Task<AuthenticationResult>>>(provider =>
            {
                var refreshTokenRepository = provider.GetRequiredService<IRefreshTokenRepository>();
                var userRepo = provider.GetRequiredService<IUserRepository>();
                var unitOfWork = provider.GetRequiredService<IUnitOfWork>();
                var authService = provider.GetRequiredService<IAuthService>();
                var logger = provider.GetRequiredService<ILogger<RequestNewRefreshToken>>();
                return new RequestNewRefreshToken(refreshTokenRepository, userRepo, authService, unitOfWork, logger);
            });
    }
    
    public static IServiceCollection CreateManager(this IServiceCollection services)
    {
        return services.AddScoped<IUseCase<CreateManagerInput, Task<string>>>(provider =>
        {
            var repo = provider.GetRequiredService<IManagerRepository>();
            var uow = provider.GetRequiredService<IUnitOfWork>();
            var logger = provider.GetRequiredService<ILogger<CreateManager>>();
            return new CreateManager(repo, uow, logger);
        });
    }
}
