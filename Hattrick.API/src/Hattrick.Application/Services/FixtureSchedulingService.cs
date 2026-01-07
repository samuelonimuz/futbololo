using Hattrick.Domain.Clubs;
using Hattrick.Domain.Matches;
using Hattrick.Domain.World;

namespace Hattrick.Application.Services;

public class FixtureSchedulingService
{
    public static List<Match> GenerateFixtures(List<ClubId> clubIds)
    {
        int n = clubIds.Count;
        if (n % 2 != 0)
            throw new ArgumentException("Aantal clubs moet even zijn");

        List<Match> matches = new();
        List<ClubId> teams = new(clubIds);

        int roundsPerLeg = n - 1;
        int matchesPerRound = n / 2;

        for (int round = 0; round < roundsPerLeg; round++)
        {
            for (int match = 0; match < matchesPerRound; match++)
            {
                int homeIndex = match;
                int awayIndex = n - 1 - match;

                ClubId home = teams[homeIndex];
                ClubId away = teams[awayIndex];

                matches.Add(Match.Create(home, away, round + 1));

                matches.Add(Match.Create(away, home, round + 1 + roundsPerLeg));
            }

            var last = teams[^1];
            teams.RemoveAt(n - 1);
            teams.Insert(1, last);
        }

        return matches;
    }
}