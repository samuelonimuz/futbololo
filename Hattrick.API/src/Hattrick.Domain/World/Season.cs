using System.Collections.Immutable;
using Aornis;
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
    
    private readonly List<MatchId> _fixtures = new();
    public IReadOnlyCollection<MatchId> Fixtures => _fixtures.AsReadOnly();

    private readonly List<TableEntry> _tableEntries = new();
    public IReadOnlyCollection<TableEntry> TableEntries => _tableEntries.AsReadOnly();

    private Season() : base(default!)
    {
    }

    private Season(SeasonId id, LeagueId leagueId, int startYear, List<MatchId> fixtures) : base(id)
    {
        LeagueId = leagueId;
        StartYear = startYear;
        _fixtures = fixtures;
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
        if(_fixtures is null)
            throw new ArgumentNullException(nameof(Fixtures), "No fixtures assigned to the season.");
    }

    public void AssignFixtures(IEnumerable<MatchId> fixtureMatchIds)
    {
        _fixtures.AddRange(fixtureMatchIds);
    }
    public void ProcessMatchResult(ClubId homeClubId, ClubId awayClubId, int homeGoals, int awayGoals)
    {
        TableEntry homeClubEntry = _tableEntries.FirstOrDefault(te => te.ClubId == homeClubId) 
                                   ?? throw new ArgumentException("Home club not found in the league table.");
        TableEntry awayClubEntry = _tableEntries.FirstOrDefault(te => te.ClubId == awayClubId)
                                   ?? throw new ArgumentException("Away club not found in the league table.");
        homeClubEntry.RecordMatch(homeGoals, awayGoals);
        awayClubEntry.RecordMatch(awayGoals, homeGoals);
        SortTable();
    }

    public void ProcessLegResults(Optional<List<Match>> playedMatches)
    {
        if (!playedMatches.HasValue)
        {
            throw new ArgumentException("Provided with an empty list of matches");
        }
        else
        {
            foreach (var match in playedMatches.Value)
            {
                ProcessMatchResult(match.HomeClubId, match.AwayClubId, match.HomeGoals, match.AwayGoals);
            }
        }
    }

    public void RegisterClubs(IEnumerable<ClubId> clubIds)
    {
        foreach (var clubId in clubIds)
        {
            // Only add club if it doesn't already exist in the table
            if (_tableEntries.All(te => te.ClubId != clubId))
            {
                _tableEntries.Add(TableEntry.Create(clubId));
            }
        }
        SortTable();
    }
    private void SortTable()
    {
        var sortedEntries = _tableEntries
            .OrderByDescending(te => te.Points)
            .ThenByDescending(te => te.GoalDifference)
            .ThenByDescending(te => te.GoalsFor)
            .ToList();
        
        _tableEntries.Clear();
        _tableEntries.AddRange(sortedEntries);

        for (int i = 0; i < _tableEntries.Count; i++)
        {
            _tableEntries[i].UpdatePosition(i + 1);
        }
    }
}
