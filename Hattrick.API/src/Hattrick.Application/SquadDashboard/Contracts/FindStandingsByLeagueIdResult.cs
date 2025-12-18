using Hattrick.Application.Contracts.Data;

namespace Hattrick.Application.SquadDashboard.Contracts;

public record FindStandingsByLeagueIdResult(
    IList<TableEntriesData> Standings
    );