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
    public int Year { get; private set; }
    public List<MatchId> Fixtures { get; private set; } = new();
    
    private Season(SeasonId id, LeagueId leagueId, int year, List<MatchId> fixtures) : base(id)
    {
        LeagueId = leagueId;
        Year = year;
        Fixtures = fixtures;
    }
    
    public static Season Create(LeagueId leagueId, int year, List<MatchId> fixtures)
    {
        Season season = new Season(SeasonId.Create(), leagueId, year, fixtures);
        season.ValidateState();
        return season;
    }
    public static Season Create(SeasonId seasonId, LeagueId leagueId, int year, List<MatchId> fixtures)
    {
        Season season = new Season(seasonId, leagueId, year, fixtures);
        season.ValidateState();
        return season;
    }
    
    public override void ValidateState()
    {
        throw new NotImplementedException();
    }
}
