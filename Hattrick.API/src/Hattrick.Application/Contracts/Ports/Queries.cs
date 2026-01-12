using System.ComponentModel;
using Hattrick.Application.Contracts.Data;

using Hattrick.Application.SquadDashboard;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Players;

namespace Hattrick.Application.Contracts.Ports;

public interface IFindPlayersByClubIdQuery
{
    Task<IReadOnlyList<PlayerData>> Fetch(string clubId);
}

public interface IFindLeagueByManagerIdQuery
{
    Task<LeagueData?> Fetch(string managerId);
}

public interface IFindClubByIdQuery
{
    Task<ClubData?> Fetch(string clubId);
}

public interface IFindClubWithPlayersByIdQuery
{
    Task<ClubData?> Fetch(string clubId);
}

public interface IFindAllLeaguesQuery
{
    Task<IReadOnlyList<LeagueData>> Fetch(CancellationToken ct = default);
}

public interface IFindClubsByLeagueIdQuery
{
    Task<IReadOnlyList<ClubData>> Fetch(string leagueId, CancellationToken ct = default);
}

public interface IGetContractProposalQuery
{
    Task<ContractProposalData?> Fetch(string clubId, CancellationToken ct = default);
}
public interface IFindStandingsByLeagueIdQuery
{
    Task<List<TableEntryData>?> Fetch(string leagueId, int year);
}
public interface IFindMatchesByLeagueIdQuery
{
    Task<List<MatchData>?> Fetch(string leagueId);
}

// Player 

public interface IFindPlayerByIdQuery
{
    Task<PlayerData?> Fetch(string playerId , CancellationToken ct = default);
}

public interface IGetTransferListQuery
{
    Task<(IReadOnlyList<TransferListPlayerData> Items, int TotalItems)> Fetch(
        int page,
        int pageSize,
        PlayerPosition? position,
        TransferSortField sortBy,
        Sorting  direction,
        CancellationToken ct = default
    );
}

public interface IIsShirtNumberTakenQuery
{
    Task<bool> Fetch(string clubId, int shirtNumber, CancellationToken ct = default);
}