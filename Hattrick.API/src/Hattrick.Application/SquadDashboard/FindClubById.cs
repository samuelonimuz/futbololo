using Domaincrafters.Application;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Application.Shared;
using Hattrick.Domain.Clubs;
using Howestprime.Movies.Domain.Shared.Exceptions;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.SquadDashboard;

public record FindClubByIdInput(string ManagerId);

public class FindClubById(
    IFindClubByIdQuery findClubByIdQuery,
    ILogger<FindClubById> logger
    ) : IUseCaseCustom<FindClubByIdInput, Task<ClubData>>
{
    public async Task<ClubData> Execute(FindClubByIdInput input, CancellationToken ct = default)
    {
        return await findClubByIdQuery.Fetch(input.ManagerId).ContinueWith(
            task =>
            {
                if (task.Result.Count != 0) return task.Result.First();
                logger.LogWarning("No club found with ID: {ManagerId}", input.ManagerId);
                throw new DomainException($"Club with ID {input.ManagerId} not found.");
            }, ct);
    }
}