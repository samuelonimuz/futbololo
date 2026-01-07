using Domaincrafters.Application;
using Hattrick.Application.Clubs;
using Hattrick.Application.Contracts.Data;
using Hattrick.Infrastructure.WebApi.Controllers.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Hattrick.Infrastructure.WebApi.Controllers;

public static class FindClubByManagerIdController
{
    public static async Task<Results<Ok<ClubResponse>, NotFound>> Invoke(
        [FromRoute] string managerId,
        [FromServices] IUseCase<FindClubByManagerIdInput, Task<ClubData?>> useCase
    )
    {
        FindClubByManagerIdInput input = new(managerId);
        
        ClubData? data = await useCase.Execute(input);
        if (data == null) return TypedResults.NotFound();

        return TypedResults.Ok(BuildResponse(data));
    }

    private static ClubResponse BuildResponse(ClubData data)
    {
        return MapFromClubData(data);
    }

    private static ClubResponse MapFromClubData(ClubData clubData)
    {
        return new ClubResponse(
            Id: clubData.Id,
            Name: clubData.Name,
            ShieldUrl: clubData.ShieldUrl,
            LeagueId: clubData.LeagueId,
            Tier: clubData.Tier.ToString(),
            TShirtColor: clubData.tShirtColor,
            StadiumName: clubData.StadiumName,
            PlayerCount: clubData.PlayerCount,
            IsBackgroundClub: clubData.IsBackgroundClub,
            Players: clubData.Players?.Select(MapPlayer).ToList(),
            TransferBudget: clubData.TransferBudget,
            WageBudget: clubData.WageBudget,
            SeasonGoal: clubData.SeasonGoal,
            Finances: new ClubFinancesResponse(
                TransferBudget: clubData.TransferBudget,
                WageBudget: clubData.WageBudget,
                Balance: clubData.Balance,
                Currency: clubData.Currency
            )
        );
    }
    
    private static PlayerResponse MapPlayer(PlayerData playerData)
    {
        return new PlayerResponse(
            Id: playerData.Id,
            FullName: playerData.Information.FullName,
            FaceUrl: playerData.Information.FaceUrl,
            DateOfBirth: playerData.Information.DateOfBirth,
            Age: playerData.Age,
            TrainingLevel: playerData.TrainingLevel,
            Nationality: (playerData.Information.Nationality != null 
                ? new CountryResponse(
                    Name: playerData.Information.Nationality.Name,
                    IsoCode: playerData.Information.Nationality.IsoCode,
                    FlagUrl: playerData.Information.Nationality.FlagUrl)
                : null)!,
            HeightCm: playerData.Information.HeightCm,
            WeightKg: playerData.Information.WeightKg,
            PreferredFoot: playerData.Information.PreferredFoot.ToString(),
            NaturalPosition: playerData.Information.NaturalPosition.ToString(),
            SecondaryPosition: playerData.Information.SecondaryPosition.HasValue 
                ? playerData.Information.SecondaryPosition.Value.ToString() 
                : null,
            CurrentClubId: playerData.CurrentClubId,
            OverallRating: playerData.OverallRating,
            ContractDurationSeasons: playerData.ContractDurationSeasons,
            ContractStart: playerData.ContractStart,
            ContractEnd: playerData.ContractEnd,
            IsOnTransferList: playerData.IsOnTransferList,
            MarketValue: playerData.MarketValueAmount,
            ShirtNumber: playerData.ShirtNumber,
            Titles: playerData.Titles ?? new List<string>(),
            Stats: (playerData.Stats != null 
                ? new PlayerStatsResponse(
                    Attacking: playerData.Stats.Attacking,
                    Defending: playerData.Stats.Defending,
                    Passing: playerData.Stats.Passing,
                    Dribbling: playerData.Stats.Dribbling,
                    Pace: playerData.Stats.Pace,
                    Stamina: playerData.Stats.Stamina,
                    Goalkeeping: playerData.Stats.Goalkeeping,
                    Mental: playerData.Stats.Mental)
                : null)!
        );
    }
}