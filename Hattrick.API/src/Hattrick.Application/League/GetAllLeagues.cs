using Domaincrafters.Application;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Domain.Authentication;
using Hattrick.Domain.Authentication.Managers;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.League;

public sealed record GetAllLeaguesInput(
    string ManagerId
);

public sealed class GetAllLeagues(
    IFindAllLeaguesQuery query,
    IManagerRepository managerRepository,
    ILogger<GetAllLeagues> logger
) : IUseCase<GetAllLeaguesInput, Task<IReadOnlyList<LeagueData>>>
{
    // TODO manager is redunant here, when time delete from this use case
    public Task<IReadOnlyList<LeagueData>> Execute(
        GetAllLeaguesInput input
    )
    {
        if (string.IsNullOrWhiteSpace(input.ManagerId))
            throw new ArgumentException("ManagerId is required.", input.ManagerId);

        var managerId = ManagerId.Create(input.ManagerId);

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