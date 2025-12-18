using Domaincrafters.Application;
using Hattrick.Application.Shared;
using Hattrick.Application.SquadDashboard.Contracts;
using Hattrick.Domain.Players;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.SquadDashboard;

public record RenewPlayerContractRequest(
    string PlayerId,
    int NewContractLengthInMonths
);


public class RenewPlayerContract(
    IPlayerRepository playerRepository,
    IUnitOfWork unitOfWork,
    ILogger<RenewPlayerContract> logger
) : IUseCaseCustom<RenewPlayerContractRequest, Task<RenewPlayerContractResponse>>
{
    public Task<RenewPlayerContractResponse> Execute(RenewPlayerContractRequest input, CancellationToken ct = default)
    {
        var player = playerRepository.ById(PlayerId.Create(input.PlayerId)).Result.Value
            ?? throw new ArgumentException($"Player with id {input.PlayerId} not found.");
        player.RenewContract(input.NewContractLengthInMonths);
        playerRepository.(player);
    }
}