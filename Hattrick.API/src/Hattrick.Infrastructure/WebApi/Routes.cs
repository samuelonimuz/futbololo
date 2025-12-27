using System.Net.Mime;
using Hattrick.Application.Authentication;
using Hattrick.Infrastructure.Persistence.EntityFramework.Queries;
using Hattrick.Infrastructure.WebApi.Controllers;
using Hattrick.Infrastructure.WebApi.Controllers.Responses;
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

        
        
        var clubGroup = app.MapGroup("/api/clubs")
                            .WithTags("Clubs")
                            .WithDescription("Endpoints related to club management")
                            .WithOpenApi();
        
        clubGroup.MapGet("/{managerId}/club", FindClubByManagerIdController.Invoke)
            .WithName("FindClubByManagerId")
            .WithDescription("Retrieves club information by its manager ID")
            .WithMetadata(new ProducesAttribute(MediaTypeNames.Application.Json))
            .WithOpenApi();
            
        clubGroup.MapGet("/{clubId}/contract-proposal", GetContractProposalController.Invoke)
            .WithName("GetContractProposal")
            .WithDescription("Retrieves a contract proposal for a specific club")
            .WithMetadata(new ProducesAttribute(MediaTypeNames.Application.Json))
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
        
        var playersGroup = app.MapGroup("/api/players")
                            .WithTags("Players")
                            .WithDescription("Endpoints related to player management")
                            .WithOpenApi();
        
        playersGroup.MapGet("/{playerId}", FindPlayerByIdController.Invoke)
            .WithName("GetPlayerById")
            .WithDescription("Retrieves player information by its ID")
            .WithMetadata(new ProducesAttribute(MediaTypeNames.Application.Json))
            .WithOpenApi();
        
        
        var transferGroup = app.MapGroup("/api/transfers")
                            .WithTags("Transfers")
                            .WithDescription("Endpoints related to player transfers")
                            .WithOpenApi();
        
        transferGroup.MapGet("/players", GetTransferListController.Invoke)
            .WithName("GetTransferList")
            .WithDescription("Retrieves the transfer list for a specific club")
            .WithMetadata(new ProducesAttribute(MediaTypeNames.Application.Json))
            .WithOpenApi();
        
        transferGroup.MapPost("/managers/{managerId}/players/{playerId}/sell", SellPlayerController.Invoke)
            .WithName("SellPlayer")
            .WithDescription("Lists a player for transfer from the manager's club")
            .WithMetadata(new ProducesAttribute(MediaTypeNames.Application.Json))
            .WithOpenApi();
            

        transferGroup.MapPost("/managers/{managerId}/players/{playerId}/buy", BuyPlayerController.Invoke)
            .WithName("BuyPlayer")
            .WithDescription("Buys a player from the transfer list for the manager's club")
            .WithMetadata(new ConsumesAttribute(MediaTypeNames.Application.Json))
            .AddEndpointFilter<BodyValidatorFilter<BuyPlayerBody>>()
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
        
        var managerGroup = app.MapGroup("/api/managers")
                            .WithTags("Managers")
                            .WithDescription("Endpoints related to manager profiles")
                            .WithOpenApi();
        
        managerGroup.MapPost("/create", CreateManagerController.Invoke)
            .WithName("CreateManager")
            .WithDescription("Creates a manager profile for a user (status Jobless)")
            .WithMetadata(new ConsumesAttribute(MediaTypeNames.Application.Json))
            .AddEndpointFilter<BodyValidatorFilter<CreateManagerBody>>()
            .WithOpenApi();
        
        managerGroup.MapGet("/{managerId}/leagues", GetAllLeaguesController.Invoke)
            .WithName("GetAllLeagues")
            .WithDescription("Retrieves all leagues available for a manager")
            .WithMetadata(new ProducesAttribute(MediaTypeNames.Application.Json))
            .WithOpenApi();
        
        managerGroup.MapGet("/{managerId}/league", FindLeagueByManagerIdController.Invoke)
            .WithName("FindLeagueByManagerId")
            .WithDescription("Retrieves the league of a manager by managerID")
            .WithMetadata(new ProducesAttribute(MediaTypeNames.Application.Json))
            .WithOpenApi();
        
        managerGroup.MapGet("/{managerId}/leagues/{leagueId}/clubs", GetClubsByLeagueController.Invoke)
            .WithName("GetClubsByLeague")
            .WithDescription("Retrieves all clubs from a specific league for a manager")
            .Produces<IReadOnlyList<ClubByLeagueResponse>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status400BadRequest)
            .WithOpenApi();
        
        managerGroup.MapPost("/{managerId}/contracts/{clubId}/sign", SignContractProposalController.Invoke)
            .WithName("SignContract")
            .WithDescription("Signs a contract for a manager with a club (sets Manager.Status=Hired and fills LeagueId/ClubId)")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound)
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
