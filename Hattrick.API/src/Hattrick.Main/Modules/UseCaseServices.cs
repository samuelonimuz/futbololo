using Domaincrafters.Application;
using Hattrick.Application.Authentication;
using Hattrick.Domain.Authentication;
using Hattrick.Application.Authentication.Contracts;
using Hattrick.Application.MatchEngine;
using Hattrick.Application.MatchEngine.Contracts;
using Hattrick.Application.Shared;
using Hattrick.Application.Security;

namespace Hattrick.Main.Modules;

public static class UseCaseServices
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        return services
            .RegisterNewUser()
            .LoginUser()
            .StartMatch();
    }
    
    public static IServiceCollection StartMatch(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCase<StartMatchInput, Task<MatchResultResponse>>>(provider =>
        {
            var logger = provider.GetRequiredService<ILogger<StartMatch>>();
            var matchSimulationService = provider.GetRequiredService<IMatchSimulationService>();
            return new StartMatch( matchSimulationService, logger);
        });
    }

    public static IServiceCollection RegisterNewUser(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCase<RegisterNewUserRequest, Task<string>>>(provider =>
        {
            var userRepo = provider.GetRequiredService<IUserRepository>();
            var passwordHasher = provider.GetRequiredService<IPasswordHashingService>();
            var unitOfWork = provider.GetRequiredService<IUnitOfWork>();
            var logger = provider.GetRequiredService<ILogger<RegisterNewUser>>();
            return new RegisterNewUser(userRepo, passwordHasher, unitOfWork, logger);
        });
    }

    public static IServiceCollection LoginUser(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCaseCustom<LoginUserRequest, Task<AuthenticationResponse>>>(provider =>
        {
            var userRepo = provider.GetRequiredService<IUserRepository>();
            var refreshTokenRepo = provider.GetRequiredService<IRefreshTokenRepository>();
            var passwordHasher = provider.GetRequiredService<IPasswordHashingService>();
            var tokenGenerator = provider.GetRequiredService<ITokenGenerator>();
            var unitOfWork = provider.GetRequiredService<IUnitOfWork>();
            var logger = provider.GetRequiredService<ILogger<LoginUser>>();

            return new LoginUser(userRepo, refreshTokenRepo, passwordHasher, tokenGenerator, unitOfWork, logger);
        });
    }
}
