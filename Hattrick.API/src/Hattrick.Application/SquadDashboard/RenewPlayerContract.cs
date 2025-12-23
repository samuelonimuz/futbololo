using Aornis;
using Domaincrafters.Application;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Shared;
using Hattrick.Application.SquadDashboard.Contracts;
using Hattrick.Domain.Authentication;
using Hattrick.Domain.Players;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.SquadDashboard;

public record RenewPlayerContractInput(
    string ManagerId,
    string PlayerId,
    int NewContractLengthInMonths
);


public class RenewPlayerContract(
    IPlayerRepository playerRepository,
    IManagerRepository managerRepository,
    
    IUnitOfWork unitOfWork,
    ILogger<RenewPlayerContract> logger
) : IUseCaseCustom<RenewPlayerContractInput, Task<RenewPlayerContractResult>>
{
    public async Task<RenewPlayerContractResult> Execute(RenewPlayerContractInput input, CancellationToken ct = default)
    {
        var playerResult = await playerRepository.ById(PlayerId.Create(input.PlayerId));
        var managerResult = await managerRepository.ById(ManagerId.Create(input.ManagerId));
        
        CheckPlayerExists(playerResult);
        CheckManagerExists(managerResult);
        
        CheckManagerPermission(managerResult.Value, playerResult.Value);
        
        var player = playerResult.Value;
        
        player.RenewContract(input.NewContractLengthInMonths);
        await playerRepository.Update(player);
        await unitOfWork.Do();
        
        logger.LogInformation($"Player contract renewed for player ID: {input.PlayerId}, extended with: {input.NewContractLengthInMonths} months");
        
        return new RenewPlayerContractResult(BuildPlayer(player));
    }
    private void CheckManagerPermission(Manager manager, Player player)
    {
        if (manager.CurrentClubId != player.CurrentClubId)
        {
            throw new UnauthorizedAccessException("Manager does not have permission to renew the contract of a player who is not in their club.");
        }
    }
    private void CheckManagerExists(Optional<Manager> managerResult)
    {
        if (!managerResult.HasValue)
        {
            throw new ArgumentException($"Manager with give ID not found");
        }
    }

    private void CheckPlayerExists(Optional<Player> playerResult)
    {
        if (!playerResult.HasValue)
        {
            throw new ArgumentException($"Player with give ID not found");
        }
    }

    private PlayerData BuildPlayer(Player player)
    {
        CountryData? country = new CountryData();
        country.Name = player.Nationality.Name;
        country.IsoCode = player.Nationality.IsoCode;
        country.FlagUrl = player.Nationality.FlagUrl;

        return new PlayerData
        {
            Id = player.Id.Value,
            FullName = player.FullName,
            FaceUrl = player.FaceUrl,
            DateOfBirth = player.DateOfBirth,
            TrainingLevel = player.TrainingLevel,
            Nationality = country,
            HeightCm = (int)player.HeightCm,
            WeightKg = (int)player.WeightKg,
            PreferredFoot = player.PreferredFoot,
            NaturalPosition = player.NaturalPosition,
            SecondaryPosition = player.SecondaryPosition,
            CurrentClubId = player.CurrentClubId?.Value,
            OverallRating = player.OverallRating,
            ContractDurationSeasons = (int)player.ContractDurationSeasons,
            ContractStart = (DateOnly)player.ContractStart,
            ContractEnd = (DateOnly)player.ContractEnd,
            IsOnTransferList = player.IsOnTransferList,
            MarketValue = player.MarketValue,
            ShirtNumber = player.ShirtNumber,
            Titles = player.Titles,
            Stats = BuildPlayerStats(player)
        };
    }

    private PlayerStatsData BuildPlayerStats(Player player)
    {
        return new PlayerStatsData
        {
            Attacking = player.Stats.Attacking,
            Defending = player.Stats.Defending,
            Passing = player.Stats.Passing,
            Dribbling = player.Stats.Dribbling,
            Pace = player.Stats.Pace,
            Stamina = player.Stats.Stamina,
            Goalkeeping = player.Stats.Goalkeeping,
            Mental = player.Stats.Mental
        };
    }
}