using System.Collections.Immutable;
using Domaincrafters.Domain;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Matches;

namespace Hattrick.Domain.World;

public sealed class SeasonId(string? id = "") : UuidEntityId(id)
{
    public static SeasonId Create(string id = "") => new SeasonId(id);
}

public class Season: Entity<SeasonId>
{
    public LeagueId LeagueId { get; private set; }
    public int StartYear { get; private set; }
    public int EndYear => StartYear + 1;
    public List<MatchId> Fixtures { get; private set; } = new();
    
    public IEnumerable<TableEntry> TableEntries { get; private set; } = new List<TableEntry>();
    
    private Season(SeasonId id, LeagueId leagueId, int startYear, List<MatchId> fixtures) : base(id)
    {
        LeagueId = leagueId;
        StartYear = startYear;
        Fixtures = fixtures;
    }
    
    public static Season Create(LeagueId leagueId, int startYear, List<MatchId> fixtures)
    {
        Season season = new Season(SeasonId.Create(), leagueId, startYear, fixtures);
        season.ValidateState();
        return season;
    }
    public static Season Create(SeasonId seasonId, LeagueId leagueId, int startYear, List<MatchId> fixtures)
    {
        Season season = new Season(seasonId, leagueId, startYear, fixtures);
        season.ValidateState();
        return season;
    }
    
    public override void ValidateState()
    {
        if (LeagueId is null) throw new ArgumentNullException(nameof(LeagueId));
        if (StartYear < 1900 || StartYear > 3000)
            throw new ArgumentOutOfRangeException(nameof(StartYear), "StartYear must be between 1900 and 3000.");
        if(StartYear +1 != EndYear)
            throw new ArgumentException("EndYear must be StartYear + 1.");
        if(Fixtures is null)
            throw new ArgumentNullException(nameof(Fixtures), "No fixtures assigned to the season.");
    }

    public void AssignFixtures(IEnumerable<MatchId> fixtureMatchIds)
    {
        Fixtures.AddRange(fixtureMatchIds);
    }
    public void ProcessMatchResult(ClubId homeClubId, ClubId awayClubId, int homeGoals, int awayGoals)
    {
        TableEntry homeClubEntry = TableEntries.FirstOrDefault(te => te.ClubId == homeClubId) 
                          ?? throw new ArgumentException("Home club not found in the league table.");
        TableEntry awayClubEntry = TableEntries.FirstOrDefault(te => te.ClubId == awayClubId)
                                   ?? throw new ArgumentException("Away club not found in the league table.");
        homeClubEntry.RecordMatch(homeGoals, awayGoals);
        awayClubEntry.RecordMatch(awayGoals, homeGoals);
        SortTable();
    }

    private void SortTable()
    {
        TableEntries.OrderByDescending(te => te.Points)
                    .ThenByDescending(te => te.GoalDifference)
                    .ThenByDescending(te => te.GoalsFor)
                    .ToList()
                    .ForEach((te) => te.UpdatePosition(te.Position+1));
    }
}
