using Domaincrafters.Application;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Application.Shared;
using Hattrick.Domain.Clubs;
using Howestprime.Movies.Domain.Shared.Exceptions;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.SquadDashboard;

public record FindClubByManagerIdRequest(string ManagerId);

public class FindClubByManagerId(
    IFindClubByManagerIdQuery findClubByManagerIdQuery,
    ILogger<FindClubByManagerId> logger
    ) : IUseCaseCustom<FindClubByManagerIdRequest, Task<ClubData>>
{
    public async Task<ClubData> Execute(FindClubByManagerIdRequest input, CancellationToken ct = default)
    {
        return await findClubByManagerIdQuery.Fetch(input.ManagerId).ContinueWith(
            task =>
            {
                if (task.Result.Count != 0) return task.Result.First();
                logger.LogWarning("No club found with ID: {ManagerId}", input.ManagerId);
                throw new DomainException($"Club with ID {input.ManagerId} not found.");
            }, ct);
    }
}