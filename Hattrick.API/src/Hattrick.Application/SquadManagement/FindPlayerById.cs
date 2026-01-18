using Domaincrafters.Application;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.SquadManagement;


public sealed record FindPlayerByIdInput(string PlayerId);

public sealed class FindPlayerById(
    IFindPlayerByIdQuery query,
    ILogger<FindPlayerById> logger
) : IUseCase<FindPlayerByIdInput, Task<PlayerData>>
{
    public Task<PlayerData?> Execute(FindPlayerByIdInput input)
    {
        logger.LogInformation("FindPlayerById Use Case Invoked");
        if (string.IsNullOrWhiteSpace(input.PlayerId))
            throw new ArgumentException("PlayerId is required.");

        return query.Fetch(input.PlayerId);
    }
}