using Domaincrafters.Application;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Application.Exceptions;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.World;

public sealed record AddFindLeagueByManagerIdInput(string ManagerId);

public class FindLeagueByManagerId(
    IFindLeagueByManagerIdQuery query,
    ILogger<FindLeagueByManagerId> logger
) : IUseCase<AddFindLeagueByManagerIdInput, Task<LeagueData>>
{
    public async Task<LeagueData> Execute(AddFindLeagueByManagerIdInput input)
    {
        logger.LogInformation($"FindLeagueById UseCase Invoked");
        return await query.Fetch(input.ManagerId) ?? throw new ResourceNotFoundException($"No league found with manager id {input.ManagerId}");
    }
}