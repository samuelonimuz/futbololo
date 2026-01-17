using Aornis;
using Domaincrafters.Application;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Shared;
using Hattrick.Application.SquadDashboard.Contracts;
using Hattrick.Domain.Authentication;
using Hattrick.Domain.Authentication.Managers;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Finances;
using Hattrick.Domain.Players;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.SquadManagement;

public record RenewPlayerContractInput(
    string ManagerId,
    string PlayerId,
    int NewContractLengthInMonths
);

// not allowed according to DDD rules, but making a domain event at the moment will take too long
// not allow because there is more than one transaction in one usecase
// ideally we should build an in memory event bus to handle domain events across multiple aggregates within a single use case
public class RenewPlayerContract(
    IPlayerRepository playerRepository,
    IManagerRepository managerRepository,
    IClubRepository clubRepository,
    IUnitOfWork unitOfWork,
    ILogger<RenewPlayerContract> logger
) : IUseCaseCustom<RenewPlayerContractInput, Task<RenewPlayerContractResult>>
{
    public async Task<RenewPlayerContractResult> Execute(RenewPlayerContractInput input, CancellationToken ct = default)
    {
        logger.LogInformation("Searching player with ID: {PlayerId} to renew contract", input.PlayerId);

        var player = await GetPlayerById(input.PlayerId);
        var manager = await GetManagerById(input.ManagerId);

        CheckManagerPermission(manager, player);

        var club = await GetClubById(manager.CurrentClubId?.Value);

        var renewalCost = player.CalculateContractRenewalCost(input.NewContractLengthInMonths);

        var cost = new Money(renewalCost.Amount, club.Finances.WageBudget.Currency);

        CheckBudget(club.Finances.WageBudget, cost);

        player.RenewContract(input.NewContractLengthInMonths);

        club.Finances.SpendWage(cost);

        await playerRepository.Update(player);
        await clubRepository.Update(club);

        await unitOfWork.Do();

        logger.LogInformation("Player contract renewed. PlayerId={PlayerId}, Months={Months}", input.PlayerId, input.NewContractLengthInMonths);

        return new RenewPlayerContractResult(BuildPlayer(player), club.Finances.WageBudget.Amount);
    }
    private async Task<Club> GetClubById(string? clubId)
    {
        var clubResult = await clubRepository.ById(ClubId.Create(clubId!));
        await unitOfWork.Do();
        CheckClubExists(clubResult);
        return clubResult.Value;
    }
    private async Task<Player> GetPlayerById(string playerId)
    {
        var playerResult = await playerRepository.ById(PlayerId.Create(playerId));
        await unitOfWork.Do();
        CheckPlayerExists(playerResult);
        return playerResult.Value;
    }
    private async Task<Manager> GetManagerById(string managerId)
    {
        var managerResult = await managerRepository.ById(ManagerId.Create(managerId));
        await unitOfWork.Do();
        CheckManagerExists(managerResult);
        return managerResult.Value;
    }
    private static void CheckClubExists(Optional<Club> clubResult)
    {
        if (!clubResult.HasValue)
        {
            throw new ArgumentException("Club with give ID not found");
        }
    }

    private static void CheckBudget(Money wageBudget, Money renewalCost)
    {
        if (renewalCost.Currency != wageBudget.Currency)
            throw new InvalidOperationException("Currency mismatch.");

        if (renewalCost.Amount > wageBudget.Amount)
            throw new InvalidOperationException("Insufficient wage budget to renew the player's contract.");
    }

    private static void CheckManagerPermission(Manager manager, Player player)
    {
        if (manager.CurrentClubId != player.CurrentClubId)
        {
            throw new UnauthorizedAccessException("Manager does not have permission to renew the contract of a player who is not in their club.");
        }
    }
    private static void CheckManagerExists(Optional<Manager> managerResult)
    {
        if (!managerResult.HasValue)
        {
            throw new ArgumentException("Manager with give ID not found");
        }
    }

    private static void CheckPlayerExists(Optional<Player> playerResult)
    {
        if (!playerResult.HasValue)
        {
            throw new ArgumentException("Player with give ID not found");
        }
    }

    private PlayerData BuildPlayer(Player player)
    {
        CountryData? country = new CountryData();
        country.Name = player.Information.Nationality.Name;
        country.IsoCode = player.Information.Nationality.IsoCode;
        country.FlagUrl = player.Information.Nationality.FlagUrl;

        return new PlayerData
        {
            Id = player.Id.Value,
            Information = BuildPlayerInformation(player),
            TrainingLevel = player.TrainingLevel,
            CurrentClubId = player.CurrentClubId?.Value,
            OverallRating = player.OverallRating,
            ContractDurationSeasons = (int)player.ContractDurationSeasons,
            ContractStart = (DateOnly)player.ContractStart,
            ContractEnd = (DateOnly)player.ContractEnd,
            IsOnTransferList = player.IsOnTransferList,
            MarketValueAmount = player.MarketValue.Amount,
            MarketValueCurrency = player.MarketValue.Currency,
            ShirtNumber = player.ShirtNumber,
            Titles = player.Titles,
            Stats = BuildPlayerStats(player)
        };
    }

    private PlayerInformationData BuildPlayerInformation(Player player)
    {
        CountryData? country = new CountryData();
        country.Name = player.Information.Nationality.Name;
        country.IsoCode = player.Information.Nationality.IsoCode;
        country.FlagUrl = player.Information.Nationality.FlagUrl;

        return new PlayerInformationData
        {
            FullName = player.Information.FullName,
            FaceUrl = player.Information.FaceUrl,
            DateOfBirth = player.Information.DateOfBirth,
            Nationality = country,
            HeightCm = (int)player.Information.HeightCm,
            WeightKg = (int)player.Information.WeightKg,
            NaturalPosition = player.Information.NaturalPosition,
            SecondaryPosition = player.Information.SecondaryPosition,
            PreferredFoot = player.Information.PreferredFoot,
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