using System.Net.Mime;
using Hattrick.Infrastructure.WebApi.Controllers;
using Hattrick.Infrastructure.WebApi.Shared.Validators;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;

public static class Routes
{

    public static OpenApiInfo OpenApiInfo { get; } = new OpenApiInfo
    {
        Version = "v1",
        Title = "Football Manager API",
        Description = "Complex API for match simulation and squad management from managers point of view",
        Contact = new OpenApiContact
        {
            Name = "Robert Apostol",
            Email = "robert.apostol@student.howest.be"
        }
    };

    public static WebApplication MapRoutes(this WebApplication app)
    {
        MapHattrickRoutes(app);
        return app;
    }
    private static void MapHattrickRoutes(WebApplication app)
    {
        var authGroup = app.MapGroup("/api/auth")
                            .WithTags("Authentication")
                            .WithDescription("Endpoints related to authentication and authorization")
                            .WithOpenApi();

        var userGroup = app.MapGroup("/api/users")
                            .WithTags("Users")
                            .WithDescription("Endpoints related to user management")
                            .WithOpenApi();
        
        var matchGroup = app.MapGroup("/api/matches")
                            .WithTags("Matches")
                            .WithDescription("Endpoints related to match simulation")
                            .WithOpenApi();

        userGroup.MapPost("/", RegisterNewUserController.Invoke)
            .WithName("RegisterMovie")
            .WithDescription("Registers a new movie in the catalogue")
            .WithMetadata(new ConsumesAttribute(MediaTypeNames.Application.Json))
            .AddEndpointFilter<BodyValidatorFilter<RegisterNewUserBody>>()
            .WithOpenApi();

        authGroup.MapPost("/login", LoginUserController.Invoke)
                        .WithName("LoginUser")
                        .WithDescription("Logs in a user and returns a JWT token")
                        .WithMetadata(new ConsumesAttribute(MediaTypeNames.Application.Json))
                        .AddEndpointFilter<BodyValidatorFilter<LoginUserBody>>()
                        .WithOpenApi();
        
        matchGroup.MapPost("/start", StartMatchController.Invoke)
                        .WithName("StartMatch")
                        .WithDescription("Starts a new match simulation between two lineups")
                        .WithMetadata(new ConsumesAttribute(MediaTypeNames.Application.Json))
                        .AddEndpointFilter<BodyValidatorFilter<StartMatchBody>>()
                        .WithOpenApi();
    }
}
