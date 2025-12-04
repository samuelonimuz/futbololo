using Domaincrafters.Application;
using Hattrick.Application.Authentication;
using Hattrick.Domain.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Hattrick.Application.Security;

namespace Hattrick.Main.Modules;

public static class UseCaseServices
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<IUseCase<RegisterNewUserRequest, Task<string>>>(provider =>
        {
            var userRepo = provider.GetRequiredService<IUserRepository>();
            var passwordHasher = provider.GetRequiredService<IPasswordHashingService>();
            var unitOfWork = provider.GetRequiredService<IUnitOfWork>();
            var logger = provider.GetRequiredService<ILogger<RegisterNewUser>>();
            return new RegisterNewUser(userRepo, passwordHasher, unitOfWork, logger);
        });
        return services;
    }
}
