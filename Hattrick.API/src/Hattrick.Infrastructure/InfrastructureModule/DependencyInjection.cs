using System;
using Hattrick.Application.Contracts;
using Hattrick.Application.Services;
using Hattrick.Infrastructure.Security;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace Hattrick.Infrastructure.InfrastructureModule;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IPasswordHashingService, PasswordHashingService>();

        services.AddScoped<IPasswordHasher<object>, PasswordHasher<object>>();

        services.AddScoped<ITokenGenerator, JwtTokenGenerator>();
        services.AddScoped<IAuthService, AuthService>();
        

        return services;
    }
}