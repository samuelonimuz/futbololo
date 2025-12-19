using Hattrick.Application.Contracts.Data;

namespace Hattrick.Application.Standings.Contracts;

public record FindStandingsByLeagueIdResult(
    string LeagueId,
    List<TableEntryData> Standings
    );