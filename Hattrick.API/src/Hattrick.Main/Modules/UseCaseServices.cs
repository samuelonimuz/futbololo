using Domaincrafters.Application;
using Hattrick.Application.Authentication;
using Hattrick.Domain.Authentication;
using Hattrick.Application.Authentication.Contracts;
using Hattrick.Application.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Hattrick.Application.Security;

namespace Hattrick.Main.Modules;

public static class UseCaseServices
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        return services
            .RegisterNewUser()
            .LoginUser();
    }

    public static IServiceCollection RegisterNewUser(this IServiceCollection services)
    {
        return services
            .AddScoped<IUseCaseCustom<RegisterNewUserRequest, Task<AuthenticationResponse>>>(provider =>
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
            .AddScoped<IUseCaseCustom<LoginUserRequest, Task<AuthenticationResponse>>>(provider =>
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
