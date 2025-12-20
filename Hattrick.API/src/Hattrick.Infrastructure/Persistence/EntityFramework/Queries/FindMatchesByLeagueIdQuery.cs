using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Queries;

public class FindMatchesByLeagueIdQuery(
    QueryContextBase context
) : IFindMatchesByLeagueIdQuery
{
    public async Task<List<MatchData>?> Fetch(string leagueId)
    {
       var matches = await context.Matches
            .Join(context.Clubs.Where(c => c.LeagueId == leagueId), 
                  match => match.HomeClubId, 
                  homeClub => homeClub.Id, 
                  (match, homeClub) => new { match, homeClub })
            .Join(context.Clubs, 
                  x => x.match.AwayClubId, 
                  awayClub => awayClub.Id, 
                  (x, awayClub) => new MatchData
                  {
                      Id = x.match.Id,
                      HomeClubId = x.match.HomeClubId,
                      HomeClubName = x.homeClub.Name,
                      AwayClubId = x.match.AwayClubId,
                      AwayClubName = awayClub.Name,
                      IsPlayed = x.match.IsPlayed,
                      HomeGoals = x.match.HomeGoals,
                      AwayGoals = x.match.AwayGoals,
                      RoundNumber = x.match.RoundNumber
                  })
            .ToListAsync();
         
         return matches!;
    }
}