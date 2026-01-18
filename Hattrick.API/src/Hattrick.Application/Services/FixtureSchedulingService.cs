using Hattrick.Domain.Clubs;
using Hattrick.Domain.Matches;
using Hattrick.Domain.Services;

namespace Hattrick.Application.Services;

public sealed class FixtureSchedulingService : IFixtureSchedulingService
{
    public static List<Match> GenerateFixtures(List<ClubId> clubs)
    {
        EnsureEvenNumberOfClubs(clubs);

        var fixtures = new List<Match>();
        var rotation = new List<ClubId>(clubs);
        
        // lets say we have 8 clubs
        // each club must face 7 other clubs
        // how many matchdays are needed so everyone plays everyone once?  
        int matchDaysInSingleRoundRobin = clubs.Count - 1; // - 1 because each team can't play itself
        
        // how many matches can be played at the same time, without reusing teams?
        int matchesPerMatchDay = clubs.Count / 2;
        // per matchday we can have 4 matches (8 clubs / 2) 
        for (int round = 0; round < matchDaysInSingleRoundRobin; round++)
        {
            // we generate fixtures for both legs in one go
            fixtures.AddRange(
                CreateRoundFixtures(rotation, round, matchDaysInSingleRoundRobin, matchesPerMatchDay)
            );

            RotateTeams(rotation);
        }

        return fixtures;
    }

    private static void EnsureEvenNumberOfClubs(List<ClubId> clubs)
    {
        if (clubs.Count % 2 != 0)
            throw new ArgumentException("Fixture generation requires an even number of clubs.");
    }

    // Round generation
    private static IEnumerable<Match> CreateRoundFixtures(
        List<ClubId> rotation,
        int round,
        int matchDays,
        int matchesPerMatchDay)
    {
        // Here we create both legs (home and away) for each match
        for (int index = 0; index < matchesPerMatchDay; index++)
        {
            var (teamA, teamB) = PairTeams(rotation, index);
            var (home, away) = DecideHomeAndAway(teamA, teamB, round, index);

            // First leg
            yield return Match.Create(
                home,
                away,
                roundNumber: round + 1
            );

            // Return leg (mirrored)
            yield return Match.Create(
                away,
                home,
                roundNumber: round + 1 + matchDays
            );
        }
    }

    // Pairing logic
    private static (ClubId TeamA, ClubId TeamB) PairTeams(
        List<ClubId> teams,
        int index)
    {
        // Pair first with last, second with second last, etc.
        return (teams[index], teams[teams.Count - 1 - index]);
    }
    
    // Home / Away balancing
    private static (ClubId Home, ClubId Away) DecideHomeAndAway(
        ClubId teamA,
        ClubId teamB,
        int round,
        int matchIndex)
    {
        // Anchor pairing alternates by round
        if (matchIndex == 0)
            return round % 2 == 0 ? (teamA, teamB) : (teamB, teamA);

        // Other pairings alternate by round + index
        return (round + matchIndex) % 2 == 0
            ? (teamA, teamB)
            : (teamB, teamA);
    }

    // Rotation (circle method)
    private static void RotateTeams(List<ClubId> teams)
    {
        // Keep first team fixed, rotate the rest
        var last = teams[^1];
        teams.RemoveAt(teams.Count - 1);
        teams.Insert(1, last);
    }
}
