using Hattrick.Application.Contracts.Data;

namespace Hattrick.Application.Standings.Contracts;

public class FindFixturesByLeagueIdResult
{
    public List<MatchData> Fixtures { get; set; }
    
    public FindFixturesByLeagueIdResult(List<MatchData> fixtures)
    {
        Fixtures = fixtures;
    }
}