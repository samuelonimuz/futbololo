using Domaincrafters.Application;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Domain.Authentication;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.World;

public sealed record GetAllLeaguesInput(
    string ManagerId
);

public sealed class GetAllLeagues(
    IFindAllLeaguesQuery query,
    IManagerRepository managerRepository,
    ILogger<GetAllLeagues> logger
) : IUseCase<GetAllLeaguesInput, Task<IReadOnlyList<LeagueData>>>
{
    public Task<IReadOnlyList<LeagueData>> Execute(
        GetAllLeaguesInput input
    )
    {
        if (string.IsNullOrWhiteSpace(input.ManagerId))
            throw new ArgumentException("ManagerId is required.", nameof(input.ManagerId));

        var managerId = ManagerId.Create(input.ManagerId);

        // 🔐 Validate manager exists
        var manager =  managerRepository.ById(managerId);
        if (manager is null)
            throw new InvalidOperationException("Manager not found.");

        logger.LogInformation(
            "Fetching leagues for manager {ManagerId}",
            input.ManagerId
        );

        return query.Fetch();
    }
    
}