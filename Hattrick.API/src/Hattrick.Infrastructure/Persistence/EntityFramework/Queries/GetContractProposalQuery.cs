using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Domain.Clubs;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Queries;

public sealed class GetContractProposalQuery(
    QueryContextBase context,
    IClubSetupPolicy goalPolicy)
    : IGetContractProposalQuery
{
    public async Task<ContractProposalData?> Fetch(
        string clubId,
        CancellationToken ct = default)
    {
        var club = await context.Clubs
            .AsNoTracking()
            .Where(c => c.Id == clubId)
            .Select(c => new
            {
                c.Id,
                c.LeagueId,
                c.Name,
                c.StadiumName,
                c.ShieldUrl,
                c.Tier,
                c.Balance,
                c.TransferBudget,
                c.WageBudget,
                c.Currency
                
            })
            .FirstOrDefaultAsync(ct);

        if (club is null)
            return null;

        return new ContractProposalData
        {
            ClubId = club.Id,
            LeagueId = club.LeagueId,
            ClubName = club.Name,
            StadiumName = club.StadiumName,
            ShieldUrl = club.ShieldUrl,
            Tier = club.Tier,
            Balance = club.Balance,
            Currency = club.Currency,
            TransferBudget = club.TransferBudget,
            WageBudget = club.WageBudget,
            SeasonGoal = goalPolicy.GetSeasonGoal(club.Tier)
        };
    }
}