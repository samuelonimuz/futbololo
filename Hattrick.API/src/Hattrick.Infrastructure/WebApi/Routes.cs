using System.Net.Mime;
using Hattrick.Application.Authentication;
using Hattrick.Infrastructure.WebApi.Controllers;
using Hattrick.Infrastructure.WebApi.Shared.Validators;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;

namespace Hattrick.Infrastructure.WebApi;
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
        var clubGroup = app.MapGroup("/api/clubs")
                            .WithTags("Clubs")
                            .WithDescription("Endpoints related to club management")
                            .WithOpenApi();
        
        authGroup.MapPost("/register", RegisterNewUserController.Invoke)
            .WithName("RegisterNewUser")
            .WithDescription("Register a new user")
            .WithMetadata(new ConsumesAttribute(MediaTypeNames.Application.Json))
            .AddEndpointFilter<BodyValidatorFilter<RegisterNewUserBody>>()
            .WithOpenApi();

        authGroup.MapPost("/login", LoginUserController.Invoke)
            .WithName("LoginUser")
            .WithDescription("Logs in a user and returns a JWT token")
            .WithMetadata(new ConsumesAttribute(MediaTypeNames.Application.Json))
            .AddEndpointFilter<BodyValidatorFilter<LoginUserBody>>()
            .WithOpenApi();
        
        authGroup.MapPost("/refresh-token", RequestNewRefreshTokenController.Invoke)
            .WithName("RefreshToken")
            .WithDescription("Uses refreshToken to get a new JWT token")
            .WithMetadata(new ConsumesAttribute(MediaTypeNames.Application.Json))
            .WithOpenApi();

        clubGroup.MapGet("/{clubId}", FindClubByIdController.Invoke)
            .WithName("GetClubById")
            .WithDescription("Retrieves club information by its ID")
            .WithMetadata(new ProducesAttribute(MediaTypeNames.Application.Json))
            .AddEndpointFilter<BodyValidatorFilter<FindClubByIdParameter>>()
            .WithOpenApi();
        
        clubGroup.MapPatch("/players/{playerId}/renew-contract", RenewPlayerContractController.Invoke)
            .WithName("RenewPlayerContract")
            .WithDescription("Renews a player's contract for a specified duration")
            .WithMetadata(new ConsumesAttribute(MediaTypeNames.Application.Json))
            .AddEndpointFilter<BodyValidatorFilter<RenewPlayerContractRequest>>()
            .WithOpenApi();
        
        var seasonGroup = app.MapGroup("/api/seasons")
                            .WithTags("Season")
                            .WithDescription("Endpoints related to season standings")
                            .WithOpenApi();
        seasonGroup.MapGet("/standings/{leagueId}", FindStandingsByLeagueIdController.Invoke)
            .WithName("GetStandingsByLeagueId")
            .WithDescription("Retrieves league standings for a given club ID")
            .WithMetadata(new ProducesAttribute(MediaTypeNames.Application.Json))
            .AddEndpointFilter<BodyValidatorFilter<FindStandingsByLeagueIdParameter>>()
            .WithOpenApi();
        
        seasonGroup.MapGet("/standings/{leagueId}/matches", FindMatchesByLeagueIdController.Invoke)
            .WithName("GetMatchesByLeagueId")
            .WithDescription("Retrieves matches for a given league ID")
            .WithMetadata(new ProducesAttribute(MediaTypeNames.Application.Json))
            .AddEndpointFilter<BodyValidatorFilter<FindMatchesByLeagueIdParameter>>()
            .WithOpenApi();
        
        var userGroup = app.MapGroup("/api/users")
                            .WithTags("Users")
                            .WithDescription("Endpoints related to user management")
                            .WithOpenApi();
        
        userGroup.MapPost("/create", CreateManagerController.Invoke)
            .WithName("CreateManager")
            .WithDescription("Creates a manager profile for a user (status Jobless)")
            .WithMetadata(new ConsumesAttribute(MediaTypeNames.Application.Json))
            .AddEndpointFilter<BodyValidatorFilter<CreateManagerBody>>()
            .WithOpenApi();
        
        var matchGroup = app.MapGroup("/api/matches")
                            .WithTags("Matches")
                            .WithDescription("Endpoints related to match simulation")
                            .WithOpenApi();
        
        matchGroup.MapPost("/start", StartMatchController.Invoke)
                        .WithName("StartMatch")
                        .WithDescription("Starts a new match simulation between two lineups")
                        .WithMetadata(new ConsumesAttribute(MediaTypeNames.Application.Json))
                        .AddEndpointFilter<BodyValidatorFilter<StartMatchBody>>();
                        
        
    }
}
