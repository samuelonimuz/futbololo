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

public interface IFindAllLeaguesQuery
{
    Task<IReadOnlyList<LeagueData>> Fetch(CancellationToken ct = default);
}