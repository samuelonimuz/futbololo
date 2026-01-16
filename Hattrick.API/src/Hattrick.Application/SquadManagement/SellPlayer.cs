using Domaincrafters.Application;
using Hattrick.Application.Shared;
using Hattrick.Domain.Authentication;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Finances;
using Hattrick.Domain.Players;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.SquadDashboard;


public sealed record SellPlayerInput(string ManagerId, string PlayerId);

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

        if (string.IsNullOrWhiteSpace(input.ManagerId)) throw new ArgumentException("ManagerId is required.");
        if (string.IsNullOrWhiteSpace(input.PlayerId)) throw new ArgumentException("PlayerId is required.");

        var managerOpt = await managerRepository.ById(ManagerId.Create(input.ManagerId));
        if (!managerOpt.HasValue) throw new InvalidOperationException($"Manager not found: {input.ManagerId}");
        var manager = managerOpt.Value;

        manager.EnsureHired();

        var playerOpt = await playerRepository.ById(PlayerId.Create(input.PlayerId));
        if (!playerOpt.HasValue) throw new InvalidOperationException($"Player not found: {input.PlayerId}");
        var player = playerOpt.Value;

        if (player.CurrentClubId != manager.CurrentClubId)
            throw new UnauthorizedAccessException("You can only sell/list players from your club.");

        if (player.IsOnTransferList)
            throw new InvalidOperationException("Player is already on transfer list.");

        player.PutOnTransferList();

        await playerRepository.Update(player);
        await uow.Do();

        logger.LogInformation("Player listed for sale. PlayerId={PlayerId}", player.Id.Value);
    }
}