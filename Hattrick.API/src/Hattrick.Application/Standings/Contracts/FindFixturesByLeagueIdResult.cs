using Hattrick.Application.Contracts.Data;

namespace Hattrick.Application.Standings.Contracts;

public class FindFixturesByLeagueIdResult(string LeagueId, List<MatchData> Fixtures);