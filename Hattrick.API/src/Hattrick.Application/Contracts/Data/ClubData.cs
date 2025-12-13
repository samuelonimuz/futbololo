using Hattrick.Domain.Clubs;

namespace Hattrick.Application.Contracts.Data;

public class ClubData
{
    public required ClubId Id { get; set; }
    public required string Name { get; set; }
    public required int PlayerCount { get; set; }
    public ICollection<PlayerData> Players { get; set; } = new List<PlayerData>();
}