using Domaincrafters.Application;
using Hattrick.Application.Shared;
using Hattrick.Domain.Authentication;
using Hattrick.Domain.Authentication.Managers;
using Hattrick.Domain.Players;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.SquadManagement;

public sealed record SellPlayerInput(string ManagerId, string PlayerId);

// not allowed according to DDD rules, but making a domain event at the moment will take too long
// not allow because there is more than one transaction in one usecase
// ideally we should build an in memory event bus to handle domain events across multiple aggregates within a single use case
public sealed class SellPlayer(
    IManagerRepository managerRepository,
    IPlayerRepository playerRepository,
    IUnitOfWork uow,
    ILogger<SellPlayer> logger
) : IUseCaseCustom<SellPlayerInput, Task>
{
    public async Task Execute(SellPlayerInput input, CancellationToken ct = default)
    {
        
        logger.LogInformation("Searching player with ID: {PlayerId} to sell", input.PlayerId);

        ValidateInput(input);

        var manager = await RetrieveManager(input);

        manager.EnsureHired();

        var player = await RetrievePlayer(input);

        CheckPermissionToSell(player, manager);

        player.PutOnTransferList();

        await playerRepository.Update(player);
        await uow.Do();

        logger.LogInformation("Player listed for sale. PlayerId={PlayerId}", player.Id.Value);
    }

    private static void CheckPermissionToSell(Player player, Manager manager)
    {
        if (player.CurrentClubId != manager.CurrentClubId)
            throw new UnauthorizedAccessException("You can only sell/list players from your club.");
    }

    private async Task<Player> RetrievePlayer(SellPlayerInput input)
    {
        var playerOpt = await playerRepository.ById(PlayerId.Create(input.PlayerId));
        if (!playerOpt.HasValue) throw new InvalidOperationException($"Player not found: {input.PlayerId}");
        if (playerOpt.Value.IsOnTransferList)
            throw new InvalidOperationException("Player is already on transfer list.");
        
        return playerOpt.Value;
    }

    private async Task<Manager> RetrieveManager(SellPlayerInput input)
    {
        var managerOpt = await managerRepository.ById(ManagerId.Create(input.ManagerId));
        if (!managerOpt.HasValue) throw new InvalidOperationException($"Manager not found: {input.ManagerId}");
        var manager = managerOpt.Value;
        return manager;
    }

    private static void ValidateInput(SellPlayerInput input)
    {
        if (string.IsNullOrWhiteSpace(input.ManagerId)) throw new ArgumentException("ManagerId is required.");
        if (string.IsNullOrWhiteSpace(input.PlayerId)) throw new ArgumentException("PlayerId is required.");
    }
}