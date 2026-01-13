using Domaincrafters.Application;
using Hattrick.Application.Shared;
using Hattrick.Domain.Authentication;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Finances;
using Hattrick.Domain.Players;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.SquadDashboard;

public sealed record BuyPlayerInput(
    string BuyerManagerId,
    string PlayerId,
    int ContractSeasons,
    int NewShirtNumber,
    string Currency = "EUR"
);

public sealed record BuyPlayerResult(
    string FromClubId,
    string ToClubId

);

// not allowed according to DDD rules, but making a domain event at the moment will take too long
// not allow because there is more than one transaction in one usecase
// ideally we should build an in memory event bus to handle domain events across multiple aggregates within a single use case
public sealed class BuyPlayer(
    IManagerRepository managerRepository,
    IPlayerRepository playerRepository,
    IClubRepository clubRepository,
    IUnitOfWork uow,
    ILogger<BuyPlayer> logger
) : IUseCaseCustom<BuyPlayerInput, Task<BuyPlayerResult>>
{
    public async Task<BuyPlayerResult> Execute(BuyPlayerInput input, CancellationToken ct = default)
    {

        logger.LogInformation("Searching player with ID: {PlayerId} to buy", input.PlayerId);

        if (string.IsNullOrWhiteSpace(input.BuyerManagerId)) throw new ArgumentException("BuyerManagerId is required.");
        if (string.IsNullOrWhiteSpace(input.PlayerId)) throw new ArgumentException("PlayerId is required.");
        if (input.ContractSeasons <= 0) throw new ArgumentOutOfRangeException(input.ContractSeasons.ToString());
        if (input.NewShirtNumber is < 1 or > 99) throw new ArgumentOutOfRangeException(input.NewShirtNumber.ToString());

        var managerOpt = await managerRepository.ById(ManagerId.Create(input.BuyerManagerId));
        if (!managerOpt.HasValue) throw new InvalidOperationException($"Manager not found: {input.BuyerManagerId}");
        var manager = managerOpt.Value;

        manager.EnsureHired();

        var buyerClubOpt = await clubRepository.ById(manager.CurrentClubId!);
        if (!buyerClubOpt.HasValue) throw new InvalidOperationException($"Buyer club not found: {manager.CurrentClubId!.Value}");
        var buyerClub = buyerClubOpt.Value;

        var playerOpt = await playerRepository.ById(PlayerId.Create(input.PlayerId));
        if (!playerOpt.HasValue) throw new InvalidOperationException($"Player not found: {input.PlayerId}");
        var player = playerOpt.Value;

        if (!player.IsOnTransferList)
            throw new InvalidOperationException("Player is not on transfer list.");

        var sellerClubId = player.CurrentClubId ?? throw new InvalidOperationException("Player has no current club.");
        if (sellerClubId == buyerClub.Id)
            throw new InvalidOperationException("Cannot buy player from your own club.");

        var fee = player.MarketValue.Currency == input.Currency
            ? player.MarketValue
            : new Money(player.MarketValue.Amount, input.Currency);

        var isTaken = await playerRepository.IsShirtNumberTaken(buyerClub.Id, input.NewShirtNumber);
        if (isTaken)
            throw new InvalidOperationException($"Shirt number {input.NewShirtNumber} is already taken in club {buyerClub.Name}.");

        buyerClub.SpendTransfer(DateTime.UtcNow, fee, $"Bought player {player.Information.FullName}", referenceId: player.Id.Value);


        var start = DateOnly.FromDateTime(DateTime.UtcNow);
        var end = start.AddMonths(input.ContractSeasons); // keep as-is for now

        var fromClubId = sellerClubId.Value;

        player.TransferTo(buyerClub.Id, start, end, input.NewShirtNumber);

        await playerRepository.Update(player);
        await clubRepository.Update(buyerClub);

        await uow.Do();

        return new BuyPlayerResult(
            FromClubId: fromClubId,
            ToClubId: buyerClub.Id.Value
        );
    }
}