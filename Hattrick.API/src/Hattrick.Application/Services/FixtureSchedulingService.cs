using Hattrick.Domain.Clubs;
using Hattrick.Domain.Matches;
using Hattrick.Domain.Services;
using Hattrick.Domain.World;

namespace Hattrick.Application.Services;

using Hattrick.Domain.Matches;
using Hattrick.Domain.Clubs;

public class FixtureSchedulingService : IFixtureSchedulingService
{
    public static List<Match> GenerateFixtures(List<ClubId> clubIds)
    {
        ValidateClubCount(clubIds);

        var matches = new List<Match>();
        // mutable copy of the list to handle rotation
        var rotatingClubs = new List<ClubId>(clubIds);

        int roundsInSingleLeg = clubIds.Count - 1; //3
        int matchesPerRound = clubIds.Count / 2; //4

        for (int roundIndex = 0; roundIndex < roundsInSingleLeg; roundIndex++)
        {
            // variable name is incorrect, createMatchesForRound creates matches for both legs
            // name should be fixturesForPairs
            var matchesInRound = CreateMatchesForRound(roundIndex, matchesPerRound, rotatingClubs, roundsInSingleLeg);
            matches.AddRange(matchesInRound);

            RotateClubs(rotatingClubs);
        }

        return matches;
    }

    private static void ValidateClubCount(List<ClubId> clubs)
    {
        if (clubs.Count % 2 != 0)
            throw new ArgumentException("League generation requires an even number of clubs.");
    }

    private static List<Match> CreateMatchesForRound(int roundIndex, int matchesPerRound, List<ClubId> currentOrder, int roundsInSingleLeg)
    {
        var roundMatches = new List<Match>();

        for (int matchIndex = 0; matchIndex < matchesPerRound; matchIndex++)
        {
            // Identify the two teams playing each other
            var (teamA, teamB) = GetPairing(matchIndex, currentOrder);

            // Decide who plays Home to ensure balance
            var (home, away) = DetermineHomeAndAway(teamA, teamB, roundIndex, matchIndex);

            // First Leg match
            int matchDayFirstLeg = roundIndex + 1;
            roundMatches.Add(Match.Create(home, away, matchDayFirstLeg));

            // Second Leg match (Mirror the first leg)
            int matchDaySecondLeg = matchDayFirstLeg + roundsInSingleLeg;
            roundMatches.Add(Match.Create(away, home, matchDaySecondLeg));
        }

        return roundMatches;
    }

    private static (ClubId TeamA, ClubId TeamB) GetPairing(int matchIndex, List<ClubId> currentOrder)
    {
        // Top of the list vs Bottom of the list
        int indexA = matchIndex;
        int indexB = currentOrder.Count - 1 - matchIndex;
        
        return (currentOrder[indexA], currentOrder[indexB]);
    }

    // logic to prevent teams from playing too many consecutive Home or Away games.
    // alternates between home and away for each team on each leg
    // not the best way to do it, would be better to track previous matches for each team
    private static (ClubId Home, ClubId Away) DetermineHomeAndAway(ClubId teamA, ClubId teamB, int roundIndex, int matchIndex)
    {
        if (matchIndex == 0)
        {
            return roundIndex % 2 == 0 ? (teamA, teamB) : (teamB, teamA);
        }

        return (roundIndex + matchIndex) % 2 == 0 ? (teamA, teamB) : (teamB, teamA);
    }

    private static void RotateClubs(List<ClubId> clubs)
    {
        var lastTeam = clubs[^1];
        clubs.RemoveAt(clubs.Count - 1);
        clubs.Insert(1, lastTeam);
    }
}