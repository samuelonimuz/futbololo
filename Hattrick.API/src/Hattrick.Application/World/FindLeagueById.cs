using Domaincrafters.Application;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Application.Exceptions;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.World;

public sealed record FindLeagueByIdInput(string LeagueId);

public class FindLeagueById(
    IFindLeagueByIdQuery query,
    ILogger<FindLeagueById> logger
) : IUseCase<FindLeagueByIdInput, Task<LeagueData>>
{
    public async Task<LeagueData> Execute(FindLeagueByIdInput input)
    {
        logger.LogInformation($"FindLeagueById UseCase Invoked");
        return await query.Fetch(input.LeagueId) ?? throw new ResourceNotFoundException($"No league found with id {input.LeagueId}");
    }
}