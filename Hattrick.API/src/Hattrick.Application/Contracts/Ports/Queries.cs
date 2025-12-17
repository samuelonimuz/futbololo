using Hattrick.Application.Contracts.Data;

namespace Hattrick.Application.Contracts.Ports;

public interface IFindClubWithPlayersByIdQuery
{
    Task<ClubData?> Fetch(string clubId);
}