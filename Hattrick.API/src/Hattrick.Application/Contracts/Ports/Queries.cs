using Hattrick.Application.Contracts.Data;

using Hattrick.Application.SquadDashboard;
using Hattrick.Domain.Clubs;

namespace Hattrick.Application.Contracts.Ports;

public interface IFindPlayersByClubIdQuery
{
    // Task<IReadOnlyList<PlayerData>> Fetch(string clubId);
}

public interface IFindClubWithPlayersByIdQuery
{
    Task<ClubData?> Fetch(string clubId);
}

public interface IFindStandingsByLeagueIdQuery
{
    Task<List<TableEntriesData>?> Fetch(string leagueId);
}