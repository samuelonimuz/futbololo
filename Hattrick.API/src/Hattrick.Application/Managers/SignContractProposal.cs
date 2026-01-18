using Domaincrafters.Application;
using Hattrick.Domain.Authentication;
using Hattrick.Domain.Authentication.Managers;
using Hattrick.Domain.Clubs;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.Managers;

public sealed record SignContractProposalInput(string ManagerId, string ClubId);

// not allowed according to DDD rules, but making a domain event at the moment will take too long
// not allow because there is more than one transaction in one usecase
// ideally we should build an in memory event bus to handle domain events across multiple aggregates within a single use case
public sealed class SignContract(
    IManagerRepository managerRepository,
    IClubRepository clubRepository,
    IUnitOfWork uow,
    ILogger<SignContract> logger
) : IUseCase<SignContractProposalInput, Task>
{
    public async Task Execute(SignContractProposalInput input)
    {
        ValidateInput(input);

        var managerId = ManagerId.Create(input.ManagerId);
        var clubId = ClubId.Create(input.ClubId);

        var manager = await RetrieveManager(input, managerId);
        var club = await RetrieveClub(input, clubId);

        manager.SignContract(club.LeagueId, club.Id);

        await uow.Do();

        logger.LogInformation(
            "Contract signed. ManagerId={ManagerId}, ClubId={ClubId}, LeagueId={LeagueId}",
            manager.Id.Value,
            club.Id.Value,
            club.LeagueId.Value
        );
    }

    private async Task<Club> RetrieveClub(SignContractProposalInput input, ClubId clubId)
    {
        var clubOpt = await clubRepository.ById(clubId);
        if (!clubOpt.HasValue)
            throw new InvalidOperationException($"Club not found: {input.ClubId}");
        
        return clubOpt.Value;
    }

    private async Task<Manager> RetrieveManager(SignContractProposalInput input, ManagerId managerId)
    {
        var managerOpt = await managerRepository.ById(managerId);
        if (!managerOpt.HasValue)
            throw new InvalidOperationException($"Manager not found: {input.ManagerId}");
        
        return managerOpt.Value;
    }

    private static void ValidateInput(SignContractProposalInput input)
    {
        if (string.IsNullOrWhiteSpace(input.ManagerId))
            throw new ArgumentException(nameof(input.ManagerId));

        if (string.IsNullOrWhiteSpace(input.ClubId))
            throw new ArgumentException("ClubId is required.", nameof(input.ClubId));
    }
}