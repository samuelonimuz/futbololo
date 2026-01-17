using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Application.Shared;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.SquadManagement;

public record FindClubByIdInput(string ClubId);

public class FindClubById(
    IFindClubWithPlayersByIdQuery findClubByIdQuery,
    ILogger<FindClubById> logger
    ) : IUseCaseCustom<FindClubByIdInput, Task<ClubData>>
{
    public async Task<ClubData> Execute(FindClubByIdInput input, CancellationToken ct = default)
    {
        logger.LogInformation("FindClubById Use Case Invoked");
        return await findClubByIdQuery.Fetch(input.ClubId) ?? throw new ArgumentException($"Club with id {input.ClubId} not found");
    }
}