using Hattrick.Domain.Clubs;
using Hattrick.Domain.Matches;
using Hattrick.Domain.World;

namespace Hattrick.Domain.Services;

public class FixtureSchedulingService
{
    public List<Match> GenerateFixtures(SeasonId seasonId, List<ClubId> clubIds)
    {
        List<Match> matches = new();
        int numberOfClubs = clubIds.Count;

        for (int i = 0; i < numberOfClubs; i++)
        {
            for (int j = 0; j < numberOfClubs; j++)
            {
                if (i != j)
                {
                    ClubId homeClubId = clubIds[i];
                    ClubId awayClubId = clubIds[j];
                    Match match = Match.Create(homeClubId, awayClubId, roundNumber: i + 1);
                    matches.Add(match);
                }
            }
        }

        return matches;
    }
}