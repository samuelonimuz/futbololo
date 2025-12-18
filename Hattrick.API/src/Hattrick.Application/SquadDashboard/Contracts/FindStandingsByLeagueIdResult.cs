using Hattrick.Application.Contracts.Data;

namespace Hattrick.Application.SquadDashboard.Contracts;

public record FindStandingsByLeagueIdResult(
    List<TableEntriesData> Standings
    );