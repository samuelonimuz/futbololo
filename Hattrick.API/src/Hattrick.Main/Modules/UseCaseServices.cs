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
            .AddScoped<IUseCaseCustom<RegisterNewUserRequest, Task<AuthenticationResult>>>(provider =>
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
            .AddScoped<IUseCaseCustom<LoginUserRequest, Task<AuthenticationResult>>>(provider =>
        {
            var userRepo = provider.GetRequiredService<IUserRepository>();
            var passwordHasher = provider.GetRequiredService<IPasswordHashingService>();
            var authService = provider.GetRequiredService<IAuthService>();
            var unitOfWork = provider.GetRequiredService<IUnitOfWork>();
            var logger = provider.GetRequiredService<ILogger<LoginUser>>();

            return new LoginUser(userRepo, passwordHasher, authService, unitOfWork, logger);
        });
    }
}
